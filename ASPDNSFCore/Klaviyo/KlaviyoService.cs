// --------------------------------------------------------------------------------
// Klaviyo REST API client. Private API key from AppSettings.config.
// All timestamps are ISO-8601 UTC.
// --------------------------------------------------------------------------------
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace AspDotNetStorefrontCore.Klaviyo
{
	public class KlaviyoService : IKlaviyoService
	{
		const string ApiBaseUrl = "https://a.klaviyo.com";
		const string Revision = "2024-02-15";
		const string AppSettingsKeyName = "KlaviyoPrivateApiKey";
		const int MaxRetryAttempts = 3;
		const int BaseDelayMs = 500;

		readonly string _privateApiKey;
		readonly HttpClient _httpClient;

		public KlaviyoService()
		{
			var key = AppLogic.AppConfig(AppSettingsKeyName);
			_privateApiKey = string.IsNullOrWhiteSpace(key) ? null : key.Trim();

			_httpClient = new HttpClient
			{
				BaseAddress = new Uri(ApiBaseUrl),
				Timeout = TimeSpan.FromSeconds(15)
			};
			if (_privateApiKey != null)
				_httpClient.DefaultRequestHeaders.Add("Authorization", "Klaviyo-API-Key " + _privateApiKey);
			_httpClient.DefaultRequestHeaders.Add("revision", Revision);
			_httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
		}

		public static string ToIso8601Utc(DateTime dateTime)
		{
			var utc = dateTime.Kind == DateTimeKind.Utc ? dateTime : dateTime.ToUniversalTime();
			return utc.ToString("o");
		}

		public bool TrackEvent(TrackEventRequest request)
		{
			if (request == null || string.IsNullOrWhiteSpace(request.MetricName))
				return false;
			if (_privateApiKey == null)
				return false;

			var time = (request.Time ?? DateTime.UtcNow);
			var uniqueId = request.UniqueId ?? ("evt_" + time.Ticks);

			var profileProperties = AddConsentProperties(
				request.ProfileProperties ?? new Dictionary<string, object>(),
				request.EmailMarketingConsent,
				request.SmsMarketingConsent,
				request.ConsentTimestampUtc,
				request.ConsentSource);

			var payload = new EventCreateRequest
			{
				Data = new EventCreateResource
				{
					Attributes = new EventCreateAttributes
					{
						Metric = new MetricData
						{
							Data = new MetricResource
							{
								Attributes = new MetricAttributes { Name = request.MetricName }
							}
						},
						Profile = new ProfileData
						{
							Data = new ProfileResource
							{
								Attributes = BuildProfileAttributes(request.Email, request.PhoneNumber, request.ExternalId, request.AnonymousId, request.FirstName, request.LastName, profileProperties)
							}
						},
						Properties = AddConsentProperties(
							request.Properties,
							request.EmailMarketingConsent,
							request.SmsMarketingConsent,
							request.ConsentTimestampUtc,
							request.ConsentSource),
						Time = ToIso8601Utc(time),
						Value = request.Value,
						ValueCurrency = request.ValueCurrency,
						UniqueId = uniqueId
					}
				}
			};

			return ExecuteWithRetry(
				() => new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/vnd.api+json"),
				"/api/events",
				"Klaviyo TrackEvent",
				request.MetricName,
				r => r.StatusCode == HttpStatusCode.Accepted,
				() => JsonConvert.SerializeObject(payload));
		}

		public bool IdentifyProfile(IdentifyProfileRequest request)
		{
			if (request == null)
				return false;
			if (_privateApiKey == null)
				return false;
			bool hasId = !string.IsNullOrWhiteSpace(request.Email) || !string.IsNullOrWhiteSpace(request.PhoneNumber) || !string.IsNullOrWhiteSpace(request.ExternalId);
			if (!hasId)
				return false;

			var profileProperties = AddConsentProperties(
				request.Properties,
				request.EmailMarketingConsent,
				request.SmsMarketingConsent,
				request.ConsentTimestampUtc,
				request.ConsentSource);

			var payload = new ProfileCreateRequest
			{
				Data = new ProfileResource
				{
					Attributes = BuildProfileAttributes(request.Email, request.PhoneNumber, request.ExternalId, null, request.FirstName, request.LastName, profileProperties)
				}
			};

			return ExecuteWithRetry(
				() => new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/vnd.api+json"),
				"/api/profiles",
				"Klaviyo IdentifyProfile",
				request.Email ?? request.ExternalId ?? "profile",
				r => r.StatusCode == HttpStatusCode.Created || r.StatusCode == HttpStatusCode.Accepted || r.StatusCode == HttpStatusCode.OK,
				() => JsonConvert.SerializeObject(payload));
		}


		const int MaxPayloadLogLength = 2000;
		const int MaxResponseBodyLogLength = 500;

		/// <summary>Execute POST with retries. Logs sanitized request payload, response status/body, and exception via SysLog.</summary>
		bool ExecuteWithRetry(Func<HttpContent> createContent, string endpoint, string operationName, string operationDetail, Func<HttpResponseMessage, bool> isSuccess, Func<string> getPayloadForLog)
		{
			for (int attempt = 1; attempt <= MaxRetryAttempts; attempt++)
			{
				HttpContent content = null;
				try
				{
					content = createContent();
					var response = _httpClient.PostAsync(endpoint, content).ConfigureAwait(false).GetAwaiter().GetResult();

					if (isSuccess(response))
						return true;

					string responseBody = null;
					try
					{
						if (response.Content != null)
							responseBody = response.Content.ReadAsStringAsync().ConfigureAwait(false).GetAwaiter().GetResult();
					}
					catch { }

					string details = BuildErrorDetails((int)response.StatusCode, response.ReasonPhrase, responseBody, getPayloadForLog);

					if (IsTransientStatusCode(response.StatusCode))
					{
						SysLog.LogMessage(
							string.Format("[Klaviyo] {0} attempt {1}/{2} failed (transient). {3}. Response: {4} {5}.",
								operationName, attempt, MaxRetryAttempts, operationDetail, (int)response.StatusCode, response.ReasonPhrase ?? ""),
							details,
							MessageTypeEnum.Informational,
							MessageSeverityEnum.Alert);

						if (attempt < MaxRetryAttempts)
						{
							var delayMs = BaseDelayMs * (1 << (attempt - 1));
							Thread.Sleep(delayMs);
						}
					}
					else
					{
						SysLog.LogMessage(
							string.Format("[Klaviyo] {0} failed (non-transient). {1}. Response: {2} {3}.",
								operationName, operationDetail, (int)response.StatusCode, response.ReasonPhrase ?? ""),
							details,
							MessageTypeEnum.Informational,
							MessageSeverityEnum.Error);
						return false;
					}
				}
				catch (Exception ex)
				{
					bool transient = IsTransientException(ex);
					string details = BuildErrorDetails(null, null, null, getPayloadForLog);
					details = (details ?? "") + "\r\nException: " + ex.Message + (ex.InnerException != null ? " | " + ex.InnerException.Message : "");

					SysLog.LogMessage(
						string.Format("[Klaviyo] {0} attempt {1}/{2} failed. {3}. {4}",
							operationName, attempt, MaxRetryAttempts, operationDetail, transient ? "Transient." : "Non-transient."),
						details,
						MessageTypeEnum.Informational,
						transient ? MessageSeverityEnum.Alert : MessageSeverityEnum.Error);

					if (!transient)
					{
						SysLog.LogException(ex, MessageTypeEnum.GeneralException, MessageSeverityEnum.Error);
						return false;
					}
					if (attempt < MaxRetryAttempts)
					{
						var delayMs = BaseDelayMs * (1 << (attempt - 1));
						Thread.Sleep(delayMs);
					}
				}
				finally
				{
					if (content != null)
						content.Dispose();
				}
			}

			string finalDetails = BuildErrorDetails(null, null, null, getPayloadForLog);
			SysLog.LogMessage(
				string.Format("[Klaviyo] {0} failed after {1} attempts. {2}.", operationName, MaxRetryAttempts, operationDetail),
				(finalDetails ?? "") + "\r\nAll retries exhausted.",
				MessageTypeEnum.Informational,
				MessageSeverityEnum.Error);
			return false;
		}

		/// <summary>Build log details: response status, response body (truncated), and sanitized request payload. No full card numbers.</summary>
		static string BuildErrorDetails(int? responseStatusCode, string responseReasonPhrase, string responseBody, Func<string> getPayloadForLog)
		{
			var sb = new StringBuilder();
			if (responseStatusCode.HasValue)
			{
				sb.Append("ResponseStatus: ").Append(responseStatusCode.Value).Append(" ").Append(responseReasonPhrase ?? "").Append("\r\n");
				if (!string.IsNullOrEmpty(responseBody))
				{
					var body = responseBody.Length > MaxResponseBodyLogLength ? responseBody.Substring(0, MaxResponseBodyLogLength) + "..." : responseBody;
					sb.Append("ResponseBody: ").Append(Security.ScrubCCNumbers(body)).Append("\r\n");
				}
			}
			if (getPayloadForLog != null)
			{
				try
				{
					var raw = getPayloadForLog();
					if (!string.IsNullOrEmpty(raw))
					{
						var payload = raw.Length > MaxPayloadLogLength ? raw.Substring(0, MaxPayloadLogLength) + "..." : raw;
						sb.Append("RequestPayload (sanitized): ").Append(Security.ScrubCCNumbers(payload));
					}
				}
				catch (Exception ex)
				{
					sb.Append("RequestPayload: (serialization error: ").Append(ex.Message).Append(")");
				}
			}
			return sb.Length > 0 ? sb.ToString() : null;
		}

		static bool IsTransientStatusCode(HttpStatusCode status)
		{
			// 408 Request Timeout, 429 Too Many Requests, 5xx server errors
			if (status == HttpStatusCode.RequestTimeout || status == (HttpStatusCode)429)
				return true;
			if ((int)status >= 500 && (int)status <= 599)
				return true;
			return false;
		}

		static bool IsTransientException(Exception ex)
		{
			if (ex is HttpRequestException || ex is TaskCanceledException)
				return true;
			if (ex.InnerException is HttpRequestException || ex.InnerException is TaskCanceledException)
				return true;
			return false;
		}

		/// Merge consent fields into a properties dictionary using the standard Klaviyo keys:
		/// email_marketing_consent, sms_marketing_consent, consent_timestamp, consent_source.
		static Dictionary<string, object> AddConsentProperties(
			Dictionary<string, object> properties,
			bool? emailMarketingConsent,
			bool? smsMarketingConsent,
			DateTime? consentTimestampUtc,
			string consentSource)
		{
			var result = properties ?? new Dictionary<string, object>();

			if (emailMarketingConsent.HasValue)
				result["email_marketing_consent"] = emailMarketingConsent.Value;

			if (smsMarketingConsent.HasValue)
				result["sms_marketing_consent"] = smsMarketingConsent.Value;

			if (consentTimestampUtc.HasValue)
				result["consent_timestamp"] = ToIso8601Utc(consentTimestampUtc.Value);

			if (!string.IsNullOrWhiteSpace(consentSource))
				result["consent_source"] = consentSource;

			return result;
		}

		static ProfileAttributes BuildProfileAttributes(string email, string phoneNumber, string externalId, string anonymousId, string firstName, string lastName, Dictionary<string, object> properties)
		{
			var attrs = new ProfileAttributes();
			if (!string.IsNullOrWhiteSpace(email)) attrs.Email = email.Trim();
			if (!string.IsNullOrWhiteSpace(phoneNumber)) attrs.PhoneNumber = phoneNumber.Trim();
			if (!string.IsNullOrWhiteSpace(externalId)) attrs.ExternalId = externalId.Trim();
			if (!string.IsNullOrWhiteSpace(anonymousId)) attrs.AnonymousId = anonymousId.Trim();
			if (!string.IsNullOrWhiteSpace(firstName)) attrs.FirstName = firstName.Trim();
			if (!string.IsNullOrWhiteSpace(lastName)) attrs.LastName = lastName.Trim();
			if (properties != null && properties.Count > 0) attrs.Properties = properties;
			return attrs;
		}
	}
}
