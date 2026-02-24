// --------------------------------------------------------------------------------
// Klaviyo REST API client. Private API key from config only (never exposed to browser).
// All timestamps are ISO-8601 UTC.
// --------------------------------------------------------------------------------
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace AspDotNetStorefrontCore.Klaviyo
{
	public class KlaviyoService : IKlaviyoService
	{
		const string ApiBaseUrl = "https://a.klaviyo.com";
		const string Revision = "2024-02-15";
		const string AppSettingsKeyName = "KlaviyoPrivateApiKey";

		readonly string _privateApiKey;
		readonly HttpClient _httpClient;

		public KlaviyoService()
		{
			var key = ConfigurationManager.AppSettings[AppSettingsKeyName];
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
								Attributes = BuildProfileAttributes(request.Email, request.PhoneNumber, request.ExternalId, request.AnonymousId, request.FirstName, request.LastName, null)
							}
						},
						Properties = request.Properties ?? new Dictionary<string, object>(),
						Time = ToIso8601Utc(time),
						Value = request.Value,
						ValueCurrency = request.ValueCurrency,
						UniqueId = uniqueId
					}
				}
			};

			var json = JsonConvert.SerializeObject(payload);
			var content = new StringContent(json, Encoding.UTF8, "application/vnd.api+json");

			try
			{
				var response = _httpClient.PostAsync("/api/events", content).ConfigureAwait(false).GetAwaiter().GetResult();
				return response.StatusCode == HttpStatusCode.Accepted; // 202
			}
			catch (Exception)
			{
				return false;
			}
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

			var payload = new ProfileCreateRequest
			{
				Data = new ProfileResource
				{
					Attributes = BuildProfileAttributes(request.Email, request.PhoneNumber, request.ExternalId, null, request.FirstName, request.LastName, request.Properties)
				}
			};

			var json = JsonConvert.SerializeObject(payload);
			var content = new StringContent(json, Encoding.UTF8, "application/vnd.api+json");

			try
			{
				var response = _httpClient.PostAsync("/api/profiles", content).ConfigureAwait(false).GetAwaiter().GetResult();
				return response.StatusCode == HttpStatusCode.Created || response.StatusCode == HttpStatusCode.Accepted || response.StatusCode == HttpStatusCode.OK;
			}
			catch (Exception)
			{
				return false;
			}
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
