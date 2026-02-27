// --------------------------------------------------------------------------------
// Klaviyo Site Visit filter (HVS – Site Visit)
// Fires once per session with page_url, page_type, referrer for site abandonment / re-engagement.
// --------------------------------------------------------------------------------
using System;
using System.Web;
using System.Web.Mvc;
using AspDotNetStorefrontCore;
using AspDotNetStorefrontCore.Klaviyo;
using AspDotNetStorefront.Routing;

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
				FirstName = customer?.FirstName,
				LastName = customer?.LastName,
				ExternalId = customer != null && customer.CustomerID > 0
					? customer.CustomerID.ToString()
					: null,
				AnonymousId = httpContext.Session.SessionID,
				Time = DateTime.UtcNow,
				EmailMarketingConsent = customer?.OKToEMail,
				SmsMarketingConsent = null,
				ConsentTimestampUtc = DateTime.UtcNow,
				ConsentSource = "site_visit",
				ProfileProperties = KlaviyoProfileHelper.BuildProfilePropertiesFromCustomer(customer),
				Properties = new System.Collections.Generic.Dictionary<string, object>
				{
					{ "page_url", httpContext.Request.Url?.AbsoluteUri ?? string.Empty },
					{ "page_type", DerivePageType(filterContext) },
					{ "referrer", httpContext.Request.UrlReferrer != null ? httpContext.Request.UrlReferrer.ToString() : string.Empty }
				}
			};

			klaviyo.TrackEvent(request);

			httpContext.Session[SessionFlag] = true;
		}

		static string DerivePageType(ActionExecutingContext filterContext)
		{
			var routeData = filterContext?.RequestContext?.RouteData?.Values;
			if(routeData == null || !routeData.ContainsKey(RouteDataKeys.Controller))
				return "other";

			var controller = (routeData[RouteDataKeys.Controller] ?? string.Empty).ToString();
			var action = routeData.ContainsKey(RouteDataKeys.Action)
				? (routeData[RouteDataKeys.Action] ?? string.Empty).ToString()
				: string.Empty;

			if(controller.Equals(ControllerNames.Home, StringComparison.OrdinalIgnoreCase)
				&& action.Equals(ActionNames.Index, StringComparison.OrdinalIgnoreCase))
				return "home";

			if(controller.Equals(ControllerNames.Entity, StringComparison.OrdinalIgnoreCase))
				return "category";

			if(controller.Equals(ControllerNames.News, StringComparison.OrdinalIgnoreCase)
				|| controller.Equals(ControllerNames.Topic, StringComparison.OrdinalIgnoreCase)
				|| controller.Equals(ControllerNames.XmlPackage, StringComparison.OrdinalIgnoreCase))
				return "content";

			return "other";
		}
	}
}

