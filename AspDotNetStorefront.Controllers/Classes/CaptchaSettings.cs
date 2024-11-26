// --------------------------------------------------------------------------------
// Copyright AspDotNetStorefront.com. All Rights Reserved.
// http://www.aspdotnetstorefront.com
// For details on this license please visit the product homepage at the URL above.
// THE ABOVE NOTICE MUST REMAIN INTACT. 
// --------------------------------------------------------------------------------
using System.Linq;
using System.Web;
using AspDotNetStorefrontCore;

namespace AspDotNetStorefront.Classes
{
	public class CaptchaSettings
	{
		public readonly string ReCaptchaSiteKey;
		public readonly string ReCaptchaSecretKey;

		public readonly bool RequireCaptchaOnLogin;
		public readonly string RequireCaptchaOnLoginIpFilter;

		public readonly bool RequireCaptchaOnCreateAccount;
		public readonly string RequireCaptchaOnCreateAccountIpFilter;

		public readonly bool RequireCaptchaOnCheckout;
		public readonly string RequireCaptchaOnCheckoutIpFilter;

		public readonly bool RequireCaptchaOnContactForm;
		public readonly string RequireCaptchaOnContactFormIpFilter;

		readonly bool CaptchaEnabled;

		public CaptchaSettings()
		{
			ReCaptchaSiteKey = AppLogic.AppConfig("reCAPTCHA.SiteKey");
			ReCaptchaSecretKey = AppLogic.AppConfig("reCAPTCHA.SecretKey");

			RequireCaptchaOnLogin = AppLogic.AppConfigBool("reCAPTCHA.RequiredOnStoreLogin");
			RequireCaptchaOnLoginIpFilter = AppLogic.AppConfig("reCAPTCHA.RequiredOnStoreLoginIpFilter");

			RequireCaptchaOnCreateAccount = AppLogic.AppConfigBool("reCAPTCHA.RequiredOnCreateAccount");
			RequireCaptchaOnCreateAccountIpFilter = AppLogic.AppConfig("reCAPTCHA.RequiredOnCreateAccountIpFilter");

			RequireCaptchaOnCheckout = AppLogic.AppConfigBool("reCAPTCHA.RequiredOnCheckout");
			RequireCaptchaOnCheckoutIpFilter = AppLogic.AppConfig("reCAPTCHA.RequiredOnCheckoutIpFilter");

			RequireCaptchaOnContactForm = AppLogic.AppConfigBool("reCAPTCHA.RequiredOnContactForm");
			RequireCaptchaOnContactFormIpFilter = AppLogic.AppConfig("reCAPTCHA.RequiredOnContactFormIpFilter");

			CaptchaEnabled = !string.IsNullOrEmpty(ReCaptchaSiteKey) && !string.IsNullOrEmpty(ReCaptchaSecretKey);
		}

		public bool RequiresCaptchaOnStoreLogin(HttpRequestBase request)
		{
			return RequiresCaptcha(request, CaptchaEnabled, RequireCaptchaOnLogin, RequireCaptchaOnLoginIpFilter);
		}

		public bool RequiresCaptchaOnCreateAccount(HttpRequestBase request)
		{
			return RequiresCaptcha(request, CaptchaEnabled, RequireCaptchaOnCreateAccount, RequireCaptchaOnCreateAccountIpFilter);
		}

		public bool RequiresCaptchaOnCheckout(HttpRequestBase request)
		{
			return RequiresCaptcha(request, CaptchaEnabled, RequireCaptchaOnCheckout, RequireCaptchaOnCheckoutIpFilter);
		}

		public bool RequiresCaptchaOnContactForm(HttpRequestBase request)
		{
			return RequiresCaptcha(request, CaptchaEnabled, RequireCaptchaOnContactForm, RequireCaptchaOnContactFormIpFilter);
		}

		private bool RequiresCaptcha(HttpRequestBase request, bool captchaEnabled, bool requireCaptcha, string ipFilter)
		{
			if(!captchaEnabled)
			{
				return false;
			}

			if(!requireCaptcha)
			{
				return false;
			}

			if(string.IsNullOrWhiteSpace(ipFilter))
			{
				return true;
			}

			//if clientIp is in the filter then captcha is not required
			string clientIp = GetClientIpAddress(request);
			return !IsIpInFilter(clientIp, ipFilter);
		}

		private string GetClientIpAddress(HttpRequestBase request)
		{
			// Check for the Cloudflare header first
			string ip = request.Headers["CF-Connecting-IP"];

			if(!string.IsNullOrEmpty(ip))
			{
				return ip;
			}

			// Fall back to X-Forwarded-For if Cloudflare header is missing
			ip = request.ServerVariables["HTTP_X_FORWARDED_FOR"];
			if(!string.IsNullOrEmpty(ip))
			{
				string[] addresses = ip.Split(',');
				return addresses.Length > 0 ? addresses[0].Trim() : request.ServerVariables["REMOTE_ADDR"];
			}

			// Finally, fall back to REMOTE_ADDR
			return request.ServerVariables["REMOTE_ADDR"];
		}

		private bool IsIpInFilter(string ip, string ipFilter)
		{
			if(string.IsNullOrEmpty(ip) || string.IsNullOrEmpty(ipFilter))
			{
				return false;
			}

			// Split the IP filter into an array and check if the IP exists in the filter
			var allowedIps = ipFilter.Split(',').Select(i => i.Trim());
			return allowedIps.Contains(ip);
		}

	}
}
