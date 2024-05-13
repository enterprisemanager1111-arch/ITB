using System;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace AspDotNetStorefront.Filters
{
    public class AwinCookieFilterAttribute : FilterAttribute, IActionFilter
    {
        public void OnActionExecuting(ActionExecutingContext filterContext)
        {
            const string cookieName = "_awin_awc";
            const int durationDays = 1;

            string clickId = HttpContext.Current.Request.QueryString["awc"];

            if (!string.IsNullOrEmpty(clickId))
            {
                HttpCookie cookie = new HttpCookie(cookieName);
                cookie.Value = HttpContext.Current.Server.UrlEncode(clickId);
                cookie.Expires = DateTime.Now.AddDays(durationDays);
                cookie.HttpOnly = true;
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
