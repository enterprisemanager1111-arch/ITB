// --------------------------------------------------------------------------------
// Klaviyo REST API request/response DTOs for Events and Profiles.
// API docs: https://developers.klaviyo.com
// --------------------------------------------------------------------------------
using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;

namespace AspDotNetStorefrontCore.Klaviyo
{
	public enum KlaviyoEventKind
	{
		Unknown = 0,
		SiteVisit,
		ViewedProduct,
		AddedToCart,
		StartedCheckout,
		PlacedOrder,
		SubscriptionStarted,
		FulfilledOrder,
		CancelledOrder,
		RefundedOrder,
	}

	public class KlaviyoEventItem
	{
		public int? ProductId { get; set; }

		public int? VariantId { get; set; }

		public string ProductName { get; set; }

		public string Sku { get; set; }

		public string Category { get; set; }

		public decimal? UnitPrice { get; set; }

		public int Quantity { get; set; }

		public decimal? LineTotal { get; set; }
	}

	public static class KlaviyoPayloadNormalizer
	{
		// Mirrors GA4 item fields while preserving server-side product keys.
		public static Dictionary<string, object> NormalizeProduct(KlaviyoEventItem item, string currency = null)
		{
			if(item == null)
				return new Dictionary<string, object>();

			var productId = item.ProductId ?? 0;
			var variantId = item.VariantId ?? 0;

			return new Dictionary<string, object>
			{
				{ "product_id", productId },
				{ "variant_id", variantId },
				{ "item_id", string.Format("{0}_{1}", productId, variantId) },
				{ "product_name", item.ProductName ?? string.Empty },
				{ "item_name", item.ProductName ?? string.Empty },
				{ "sku", item.Sku ?? string.Empty },
				{ "price", item.UnitPrice ?? 0m },
				{ "category", item.Category ?? string.Empty },
				{ "item_category", item.Category ?? string.Empty },
				{ "quantity", item.Quantity },
				{ "line_total", item.LineTotal ?? 0m },
				{ "currency", currency ?? string.Empty }
			};
		}

		public static List<Dictionary<string, object>> NormalizeProducts(IEnumerable<KlaviyoEventItem> items, string currency = null)
		{
			return (items ?? Enumerable.Empty<KlaviyoEventItem>())
				.Select(item => NormalizeProduct(item, currency))
				.ToList();
		}

		// Mirrors GA4 CartDetails.
		public static Dictionary<string, object> NormalizeCartDetails(string cartId, decimal? subtotal, int itemCount, string currency)
		{
			return new Dictionary<string, object>
			{
				{ "cart_id", cartId ?? string.Empty },
				{ "subtotal", subtotal ?? 0m },
				{ "item_count", itemCount },
				{ "currency", currency ?? string.Empty }
			};
		}
	}

	public class KlaviyoEventPayload
	{
		public KlaviyoEventKind EventType { get; set; }

		public string EventNameOverride { get; set; }

		public DateTime OccurredAtUtc { get; set; }

		public string CartId { get; set; }

		public string OrderId { get; set; }

		public decimal? OrderAmount { get; set; }

		public string Currency { get; set; }


		public IList<KlaviyoEventItem> Items { get; set; }

		public string CustomerEmail { get; set; }

		public string CustomerExternalId { get; set; }

		public string CustomerPhoneNumber { get; set; }

		public bool? EmailMarketingConsent { get; set; }

		public bool? SmsMarketingConsent { get; set; }

		public DateTime? ConsentTimestampUtc { get; set; }

		public string ConsentSource { get; set; }


		public Dictionary<string, object> ExtraProperties { get; set; }
	}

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

		public Dictionary<string, object> ProfileProperties { get; set; }

		public Dictionary<string, object> Properties { get; set; }

		// Consent fields to be merged into Properties using standard Klaviyo keys:
		// email_marketing_consent, sms_marketing_consent, consent_timestamp, consent_source
		public bool? EmailMarketingConsent { get; set; }
		public bool? SmsMarketingConsent { get; set; }
		public DateTime? ConsentTimestampUtc { get; set; }
		public string ConsentSource { get; set; }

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

		// Consent fields to be merged into Properties using standard Klaviyo keys.
		public bool? EmailMarketingConsent { get; set; }
		public bool? SmsMarketingConsent { get; set; }
		public DateTime? ConsentTimestampUtc { get; set; }
		public string ConsentSource { get; set; }
	}
}
