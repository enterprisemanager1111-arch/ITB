// --------------------------------------------------------------------------------
// Copyright AspDotNetStorefront.com. All Rights Reserved.
// http://www.aspdotnetstorefront.com
// For details on this license please visit the product homepage at the URL above.
// THE ABOVE NOTICE MUST REMAIN INTACT. 
// --------------------------------------------------------------------------------
using AspDotNetStorefrontCore;

namespace AspDotNetStorefront.Classes
{
    public class CaptchaSettings
    {
        public readonly string ReCaptchaVerifyURL;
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

        public CaptchaSettings()
        {
            ReCaptchaVerifyURL = AppLogic.AppConfig("reCAPTCHA.VerifyURL");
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
        }

        public bool CaptchaIsConfigured()
        {
            return !string.IsNullOrEmpty(ReCaptchaSiteKey)
                && !string.IsNullOrEmpty(ReCaptchaSecretKey);
        }
    }
}
