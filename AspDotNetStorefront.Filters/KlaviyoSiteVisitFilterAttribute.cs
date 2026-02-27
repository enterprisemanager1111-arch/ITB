// --------------------------------------------------------------------------------
// Klaviyo Site Visit filter
// Fires a single "Site Visit" (HVS) event per session for storefront requests.
// --------------------------------------------------------------------------------
using System;
using System.Web;
using System.Web.Mvc;
using AspDotNetStorefrontCore;
using AspDotNetStorefrontCore.Klaviyo;

namespace AspDotNetStorefront.Filters
{
	public class KlaviyoSiteVisitFilterAttribute : ActionFilterAttribute
	{
		const string SessionFlag = "KlaviyoSiteVisitFired";

		public override void OnActionExecuting(ActionExecutingContext filterContext)
		{
			var httpContext = filterContext?.HttpContext;
			if(httpContext == null || httpContext.Session == null)
				return;

			// Skip admin area
			var adminDir = AppLogic.AppConfig("AdminDir");
			if(!string.IsNullOrWhiteSpace(adminDir)
				&& httpContext.Request.AppRelativeCurrentExecutionFilePath.StartsWith("~/" + adminDir, StringComparison.OrdinalIgnoreCase))
				return;

			// Fire once per session
			if(httpContext.Session[SessionFlag] != null)
				return;

			var customer = httpContext.GetCustomer();
			var klaviyo = new KlaviyoService();

			var request = new TrackEventRequest
			{
				MetricName = "HVS – Site Visit",
				Email = customer?.EMail,
				ExternalId = customer != null && customer.CustomerID > 0
					? customer.CustomerID.ToString()
					: null,
				AnonymousId = httpContext.Session.SessionID,
				Time = DateTime.UtcNow,
				EmailMarketingConsent = customer?.OKToEMail,
				SmsMarketingConsent = null,
				ConsentTimestampUtc = DateTime.UtcNow,
				ConsentSource = "site_visit",
				Properties = new System.Collections.Generic.Dictionary<string, object>
				{
					{ "page", httpContext.Request.Url?.AbsoluteUri ?? string.Empty },
					{ "user_agent", httpContext.Request.UserAgent ?? string.Empty }
				}
			};

			klaviyo.TrackEvent(request);

			httpContext.Session[SessionFlag] = true;
		}
	}
}

