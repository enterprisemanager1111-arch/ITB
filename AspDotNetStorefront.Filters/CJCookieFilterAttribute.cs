using System;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using AspDotNetStorefrontCore;

namespace AspDotNetStorefront.Filters
{
    /// <summary>
    /// CJ Cookie Click ID Server Side Creation.
    /// firstparty cookies created using a JavaScript method have known tracking limitations due to Apple ITP
    /// </summary>
    public class CJCookieFilterAttribute : FilterAttribute, IActionFilter
    {
        public void OnActionExecuting(ActionExecutingContext filterContext)
        {
            const string cookieName = "cje";
            const int durationMonths = 13;

            string clickId = HttpContext.Current.Request.QueryString["cjevent"];

            if (!string.IsNullOrEmpty(clickId))
            {
                HttpCookie cookie = new HttpCookie(cookieName);
                cookie.Value = HttpContext.Current.Server.UrlEncode(clickId);
                cookie.Expires = DateTime.Now.AddMonths(durationMonths);
                cookie.HttpOnly = false;
                cookie.Domain = AppLogic.AppConfig("hvs.cjcookie.domain");
                cookie.Secure = true;
                if (HttpContext.Current.Response.Cookies.AllKeys.Contains(cookieName))
                {
                    HttpContext.Current.Response.Cookies.Set(cookie);
                }
                else
                {
                    HttpContext.Current.Response.Cookies.Add(cookie);
                }
            }
        }

        public void OnActionExecuted(ActionExecutedContext filterContext)
        { }
    }
}
