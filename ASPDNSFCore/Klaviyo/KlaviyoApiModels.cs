// --------------------------------------------------------------------------------
// Klaviyo REST API request/response DTOs for Events and Profiles.
// API docs: https://developers.klaviyo.com
// --------------------------------------------------------------------------------
using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace AspDotNetStorefrontCore.Klaviyo
{
	[JsonObject]
	public class EventCreateRequest
	{
		[JsonProperty("data")]
		public EventCreateResource Data { get; set; }
	}

	[JsonObject]
	public class EventCreateResource
	{
		[JsonProperty("type")]
		public string Type => "event";

		[JsonProperty("attributes")]
		public EventCreateAttributes Attributes { get; set; }
	}

	[JsonObject]
	public class EventCreateAttributes
	{
		[JsonProperty("metric")]
		public MetricData Metric { get; set; }

		[JsonProperty("profile")]
		public ProfileData Profile { get; set; }

		[JsonProperty("properties")]
		public Dictionary<string, object> Properties { get; set; }

		[JsonProperty("time")]
		public string Time { get; set; }

		[JsonProperty("value")]
		public decimal? Value { get; set; }

		[JsonProperty("value_currency")]
		public string ValueCurrency { get; set; }

		[JsonProperty("unique_id")]
		public string UniqueId { get; set; }
	}

	[JsonObject]
	public class MetricData
	{
		[JsonProperty("data")]
		public MetricResource Data { get; set; }
	}

	[JsonObject]
	public class MetricResource
	{
		[JsonProperty("type")]
		public string Type => "metric";

		[JsonProperty("attributes")]
		public MetricAttributes Attributes { get; set; }
	}

	[JsonObject]
	public class MetricAttributes
	{
		[JsonProperty("name")]
		public string Name { get; set; }
	}

	[JsonObject]
	public class ProfileData
	{
		[JsonProperty("data")]
		public ProfileResource Data { get; set; }
	}

	[JsonObject]
	public class ProfileResource
	{
		[JsonProperty("type")]
		public string Type => "profile";

		[JsonProperty("id")]
		public string Id { get; set; }

		[JsonProperty("attributes")]
		public ProfileAttributes Attributes { get; set; }
	}

	[JsonObject]
	public class ProfileAttributes
	{
		[JsonProperty("email")]
		public string Email { get; set; }

		[JsonProperty("phone_number")]
		public string PhoneNumber { get; set; }

		[JsonProperty("external_id")]
		public string ExternalId { get; set; }

		[JsonProperty("anonymous_id")]
		public string AnonymousId { get; set; }

		[JsonProperty("first_name")]
		public string FirstName { get; set; }

		[JsonProperty("last_name")]
		public string LastName { get; set; }

		[JsonProperty("properties")]
		public Dictionary<string, object> Properties { get; set; }
	}

	[JsonObject]
	public class ProfileCreateRequest
	{
		[JsonProperty("data")]
		public ProfileResource Data { get; set; }
	}

	/// Input for tracking an event with minimal required fields.
	public class TrackEventRequest
	{
		public string MetricName { get; set; }

		public string Email { get; set; }
		public string PhoneNumber { get; set; }
		public string ExternalId { get; set; }
		public string AnonymousId { get; set; }

		public string FirstName { get; set; }
		public string LastName { get; set; }

		public Dictionary<string, object> Properties { get; set; }
		public DateTime? Time { get; set; }
		public decimal? Value { get; set; }
		public string ValueCurrency { get; set; }
		public string UniqueId { get; set; }
	}

	public class IdentifyProfileRequest
	{
		public string Email { get; set; }
		public string PhoneNumber { get; set; }
		public string ExternalId { get; set; }
		public string FirstName { get; set; }
		public string LastName { get; set; }

		public Dictionary<string, object> Properties { get; set; }
	}
}
