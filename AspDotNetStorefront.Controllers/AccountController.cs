// --------------------------------------------------------------------------------
// Copyright AspDotNetStorefront.com. All Rights Reserved.
// http://www.aspdotnetstorefront.com
// For details on this license please visit the product homepage at the URL above.
// THE ABOVE NOTICE MUST REMAIN INTACT. 
// --------------------------------------------------------------------------------
using System;
using System.Web;
using System.Web.Mvc;
using AspDotNetStorefront.Auth;
using AspDotNetStorefront.Classes;
using AspDotNetStorefront.Controllers.Classes;
using AspDotNetStorefront.Filters;
using AspDotNetStorefront.Models;
using AspDotNetStorefront.Routing;
using AspDotNetStorefrontCore;
using AspDotNetStorefrontCore.Klaviyo;

namespace AspDotNetStorefront.Controllers
{
	[SecureAccessFilter(forceHttps: true)]
	public class AccountController : Controller
	{
		readonly AccountSettings Settings;
		readonly AccountControllerHelper ControllerHelper;
		readonly NoticeProvider NoticeProvider;
		readonly IClaimsIdentityProvider ClaimsIdentityProvider;
		readonly SendWelcomeEmailProvider SendWelcomeEmailProvider;
		readonly AppConfigProvider AppConfigProvider;
		readonly CaptchaVerificationProvider CaptchaVerificationProvider;
		readonly CaptchaSettings CaptchaSettings;

		readonly Func<IClaimsIdentityProvider> ClaimsIdentityProviderFactory;

		public AccountController(NoticeProvider noticeProvider,
			IClaimsIdentityProvider claimsIdentityProvider,
			SendWelcomeEmailProvider sendWelcomeEmailProvider,
			AppConfigProvider appConfigProvider,
			CaptchaVerificationProvider captchaVerificationProvider)
		{
			Settings = new AccountSettings();
			CaptchaSettings = new CaptchaSettings();
			ControllerHelper = new AccountControllerHelper(Settings);
			NoticeProvider = noticeProvider;
			ClaimsIdentityProvider = claimsIdentityProvider;
			SendWelcomeEmailProvider = sendWelcomeEmailProvider;
			AppConfigProvider = appConfigProvider;
			CaptchaVerificationProvider = captchaVerificationProvider;
			ClaimsIdentityProviderFactory = DependencyResolver.Current.GetService<Func<IClaimsIdentityProvider>>();
		}

		[HttpGet]
		[RequireCustomerRegistrationFilter]
		[ImportModelStateFromTempData]
		public ActionResult Index()
		{
			var customer = HttpContext.GetCustomer();

			var account = new AccountViewModel
			{
				FirstName = customer.FirstName,
				LastName = customer.LastName,
				Email = customer.EMail,
				EmailConfirmation = customer.EMail,
				Phone = customer.Phone,
				IsOkToEmail = customer.OKToEMail,
				IsOver13 = customer.IsOver13,
				VatRegistrationId = customer.VATRegistrationID,
				SaveCreditCardNumber = customer.StoreCCInDB
			};

			var model = ControllerHelper.BuildAccountIndexViewModel(account, customer, Url);

			return View(model);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		[RequireCustomerRegistrationFilter]
		[ExportModelStateToTempData]
		public ActionResult Index(AccountPostViewModel model)
		{
			var customer = HttpContext.GetCustomer();

			if(!ModelState.IsValid)
				return RedirectToAction(ActionNames.Index);

			if(!Customer.NewEmailPassesDuplicationRules(model.Account.Email, customer.CustomerID))
			{
				ModelState.AddModelError("Account.Email", AppLogic.GetString("createaccount_process.aspx.1"));
				return RedirectToAction(ActionNames.Index);
			}

			// The account editor only updates the password if one was specified or if the customer has not yet registered.
			if(!customer.IsRegistered || !string.IsNullOrEmpty(model.Account.Password))
			{
				switch(ControllerHelper.ValidateAccountPassword(customer, model.Account.Password, model.Account.PasswordConfirmation))
				{
					case AccountControllerHelper.PasswordValidationResult.DoesNotMatch:
						ModelState.AddModelError("Account.PasswordConfirmation", AppLogic.GetString("account.aspx.68"));
						return RedirectToAction(ActionNames.Index);

					case AccountControllerHelper.PasswordValidationResult.NotStrong:
						ModelState.AddModelError("Account.Password", AppLogic.GetString("account.aspx.69"));
						return RedirectToAction(ActionNames.Index);

					case AccountControllerHelper.PasswordValidationResult.SameAsCurrent:
						ModelState.AddModelError("Account.Password", AppLogic.GetString("signin.aspx.30"));
						return RedirectToAction(ActionNames.Index);

					case AccountControllerHelper.PasswordValidationResult.SameAsPrevious:
						ModelState.AddModelError("Account.Password", string.Format(AppLogic.GetString("signin.aspx.31"), Settings.NumberOfPreviouslyUsedPasswords));
						return RedirectToAction(ActionNames.Index);

					default:
					case AccountControllerHelper.PasswordValidationResult.Ok:
						break;
				}
			}

			var vatRegistationValidationResult = ControllerHelper.ValidateVatRegistrationId(model.Account, customer);
			if(!vatRegistationValidationResult.Ok)
			{
				NoticeProvider.PushNotice(
					AppLogic.GetString(
						vatRegistationValidationResult.Message
						?? "account.aspx.91"),
					NoticeType.Failure);

				return RedirectToAction(ActionNames.Index);
			}

			ControllerHelper.UpdateAccount(model.Account, customer);
			NoticeProvider.PushNotice(AppLogic.GetString("account.aspx.2"), NoticeType.Success);
			return RedirectToAction(ActionNames.Index);
		}

		[HttpGet]
		[ImportModelStateFromTempData]
		public ActionResult Create()
		{
			var customer = HttpContext.GetCustomer();

			// We will allow registered customers to create new accounts if they end up on the page but we won't
			// prepopulate and fields so its clear they're creating a new account. Otherwise, we'll try and fill in
			// whatever fields we might have fromt he current customer record.
			var account = !customer.IsRegistered
				? new AccountCreateViewModel
				{
					FirstName = customer.FirstName,
					LastName = customer.LastName,
					Email = customer.EMail,
					Phone = customer.Phone,
					IsOkToEmail = customer.OKToEMail,
					IsOver13 = customer.IsOver13,
					VatRegistrationId = customer.VATRegistrationID,
					SaveCreditCardNumber = customer.StoreCCInDB
				}
				: new AccountCreateViewModel();

			return View(new AccountCreateIndexViewModel(
				displayCaptcha: CaptchaSettings.RequiresCaptchaOnCreateAccount(Request),
				requireEmailConfirmation: AppConfigProvider.GetAppConfigValue<bool>("RequireEmailConfirmation"),
				displayOver13Selector: AppConfigProvider.GetAppConfigValue<bool>("RequireOver13Checked"))
			{
				Account = account,
				PrimaryBillingAddress = new AccountAddressViewModel(),
				PrimaryShippingAddress = new AccountAddressViewModel()
			});
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		[ExportModelStateToTempData]
		public ActionResult Create(AccountCreatePostModel model)
		{
			model.Account.IsOkToEmail = true;

			var customer = HttpContext.GetCustomer();

			if(!ModelState.IsValid)
				return RedirectToAction(ActionNames.Create);

			if(!Customer.NewEmailPassesDuplicationRules(model.Account.Email, customer.CustomerID))
			{
				ModelState.AddModelError(
					key: "Account.Email",
					errorMessage: AppLogic.GetString("createaccount_process.aspx.1"));
				return RedirectToAction(ActionNames.Create);
			}

			switch(ControllerHelper.ValidateAccountPassword(customer, model.Account.Password, model.Account.PasswordConfirmation))
			{
				case AccountControllerHelper.PasswordValidationResult.DoesNotMatch:
					ModelState.AddModelError(
						key: "Account.PasswordConfirmation",
						errorMessage: AppLogic.GetString("account.aspx.68"));
					return RedirectToAction(ActionNames.Create);

				case AccountControllerHelper.PasswordValidationResult.DoesNotMeetMinimum:
					ModelState.AddModelError(
						key: "Account.Password",
						errorMessage: AppLogic.GetString("signin.newpassword.normalRegexFailure"));
					return RedirectToAction(ActionNames.Create);

				case AccountControllerHelper.PasswordValidationResult.NotStrong:
					ModelState.AddModelError(
						key: "Account.Password",
						errorMessage: AppLogic.GetString("account.aspx.69"));
					return RedirectToAction(ActionNames.Create);
			}

			if(AppConfigProvider.GetAppConfigValue<bool>("RequireOver13Checked") && !model.Account.IsOver13)
			{
				ModelState.AddModelError(
					key: "Account.IsOver13",
					errorMessage: AppLogic.GetString("checkout.over13required"));
				return RedirectToAction(ActionNames.Create);
			}

			if(CaptchaSettings.RequiresCaptchaOnCreateAccount(Request))
			{
				var captchaResult = CaptchaVerificationProvider.ValidateCaptchaResponse(Request.Form[CaptchaVerificationProvider.RecaptchaFormKey], customer.LastIPAddress);

				if(!captchaResult.Success)
				{
					NoticeProvider.PushNotice(captchaResult.Error.Message, NoticeType.Failure);

					// This error isn't actually displayed; it is just used to trigger the persisting of form data for the next page load
					ModelState.AddModelError(
						key: CaptchaVerificationProvider.RecaptchaFormKey,
						errorMessage: "Captcha Failed");

					return RedirectToAction(ActionNames.Create);
				}
			}

			var registeredCustomer = ControllerHelper.CreateAccount(model.Account, customer);

			//If a customer has stuff in the shopping cart, makes sure it gets transfered to the newly created account
			ShoppingCart.TransferCartToRegisteredCustomer(customer.CustomerID, registeredCustomer.CustomerID);

			try
			{
				var klaviyo = new KlaviyoService();
				klaviyo.IdentifyProfile(new IdentifyProfileRequest
				{
					Email = registeredCustomer.EMail,
					PhoneNumber = registeredCustomer.Phone,
					ExternalId = registeredCustomer.CustomerID > 0 ? registeredCustomer.CustomerID.ToString() : null,
					FirstName = registeredCustomer.FirstName,
					LastName = registeredCustomer.LastName,
					Properties = KlaviyoProfileHelper.BuildProfilePropertiesFromCustomer(registeredCustomer),
					EmailMarketingConsent = registeredCustomer.OKToEMail,
					SmsMarketingConsent = null,
					ConsentTimestampUtc = DateTime.UtcNow,
					ConsentSource = "account_creation"
				});
			}
			catch
			{
				// Never block account creation due to analytics.
			}

			ControllerHelper.Login(
				signedInCustomer: registeredCustomer,
				profile: HttpContext.Profile,
				username: model.Account.Email,
				password: model.Account.Password,
				skinId: registeredCustomer.SkinID,
				registering: true);

			Request
				.GetOwinContext()
				.Authentication
				.SignOut();

			Request
				.GetOwinContext()
				.Authentication
				.SignIn(
					properties: new Microsoft.Owin.Security.AuthenticationProperties
					{
						IsPersistent = true
					},
					identities: ClaimsIdentityProvider
						.CreateClaimsIdentity(registeredCustomer));

			if(AppConfigProvider.GetAppConfigValue<bool>("SendWelcomeEmail"))
				SendWelcomeEmailProvider.SendWelcomeEmail(registeredCustomer);

			NoticeProvider.PushNotice(AppLogic.GetString("createaccount.aspx.86"), NoticeType.Success);
			return RedirectToAction(ActionNames.Index);
		}

		[AllowInMaintenanceMode]
		[PageTypeFilter(PageTypes.Signin)]
		public ActionResult SignIn(int? errorMessage = null, string returnUrl = null)
		{
			var queryStringErrorMessage = ControllerHelper.GetQueryStringErrorMessage(errorMessage);
			if(!String.IsNullOrEmpty(queryStringErrorMessage))
				NoticeProvider.PushNotice(queryStringErrorMessage, NoticeType.Failure);

			return View(new AccountSignInViewModel(
				returnUrl: returnUrl,
				displayCaptcha: CaptchaSettings.RequiresCaptchaOnStoreLogin(Request),
				passwordResetAvailable: ControllerHelper.IsPasswordResetAvailable()));
		}

		[HttpPost]
		[AllowInMaintenanceMode]
		[PageTypeFilter(PageTypes.Signin)]
		public ActionResult SignIn(AccountSignInViewModel model, string returnUrl = null, int? errorMessage = null)
		{
			if(!ModelState.IsValid)
			{
				return View(new AccountSignInViewModel(
					source: model,
					returnUrl: returnUrl,
					displayCaptcha: CaptchaSettings.RequiresCaptchaOnStoreLogin(Request),
					passwordResetAvailable: ControllerHelper.IsPasswordResetAvailable()));
			}

			var signedInCustomer = HttpContext.GetCustomer();

			if(CaptchaSettings.RequiresCaptchaOnStoreLogin(Request))
			{
				var captchaResult = CaptchaVerificationProvider.ValidateCaptchaResponse(Request.Form[CaptchaVerificationProvider.RecaptchaFormKey], signedInCustomer.LastIPAddress);

				if(!captchaResult.Success)
				{
					NoticeProvider.PushNotice(captchaResult.Error.Message, NoticeType.Failure);

					return View(new AccountSignInViewModel(
						source: model,
						returnUrl: returnUrl,
						displayCaptcha: CaptchaSettings.RequiresCaptchaOnStoreLogin(Request),
						passwordResetAvailable: ControllerHelper.IsPasswordResetAvailable()));
				}
			}

			// Login
			var result = ControllerHelper.Login(
				signedInCustomer: signedInCustomer,
				profile: HttpContext.Profile,
				username: model.Email,
				password: model.Password,
				skinId: signedInCustomer.SkinID);

			if(result.State == AccountControllerHelper.ResultState.Error)
			{
				NoticeProvider.PushNotice(result.Message, NoticeType.Failure);

				return View(new AccountSignInViewModel(
					source: model,
					returnUrl: returnUrl,
					displayCaptcha: CaptchaSettings.RequiresCaptchaOnStoreLogin(Request),
					passwordResetAvailable: ControllerHelper.IsPasswordResetAvailable()));
			}
			else if(result.State == AccountControllerHelper.ResultState.PasswordChangeRequired)
			{
				NoticeProvider.PushNotice(result.Message, NoticeType.Info);
				return RedirectToAction(
					actionName: ActionNames.ChangePassword,
					routeValues: new
					{
						email = model.Email,
						returnUrl = returnUrl
					});
			}

			var targetCustomer = new Customer(model.Email);
			var identity = ClaimsIdentityProvider.CreateClaimsIdentity(targetCustomer);

			Request
				.GetOwinContext()
				.Authentication
				.SignIn(
					properties: new Microsoft.Owin.Security.AuthenticationProperties
					{
						IsPersistent = model.PersistLogin
					},
					identities: identity);

			if(!String.IsNullOrEmpty(result.Message))
				NoticeProvider.PushNotice(result.Message, NoticeType.Info);

			var safeReturnUrl = Url.MakeSafeReturnUrl(returnUrl);

			return Redirect(safeReturnUrl);
		}

		public ActionResult ChangePassword(string email = null, string returnUrl = null, int? errorMessage = null)
		{
			var queryStringErrorMessage = ControllerHelper.GetQueryStringErrorMessage(errorMessage);
			if(!String.IsNullOrEmpty(queryStringErrorMessage))
				NoticeProvider.PushNotice(queryStringErrorMessage, NoticeType.Failure);

			return View(new AccountChangePasswordViewModel(
				returnUrl: returnUrl,
				passwordResetAvailable: ControllerHelper.IsPasswordResetAvailable())
			{
				Email = email
			});
		}

		[HttpPost, ValidateAntiForgeryToken]
		public ActionResult ChangePassword(AccountChangePasswordViewModel model, string returnUrl = null)
		{
			if(!ModelState.IsValid)
				return View(new AccountChangePasswordViewModel(
					source: model,
					returnUrl: returnUrl,
					passwordResetAvailable: ControllerHelper.IsPasswordResetAvailable()));

			var signedInCustomer = HttpContext.GetCustomer();

			var result = ControllerHelper.ChangePassword(
				signedInCustomer: signedInCustomer,
				username: model.Email,
				oldPassword: model.OldPassword,
				newPassword: model.NewPassword,
				newPasswordConfirmation: model.NewPassword,
				skinId: signedInCustomer.SkinID);

			if(result.State == AccountControllerHelper.ResultState.Error)
			{
				NoticeProvider.PushNotice(result.Message, NoticeType.Failure);
				return View(new AccountChangePasswordViewModel(
					source: model,
					returnUrl: returnUrl,
					passwordResetAvailable: ControllerHelper.IsPasswordResetAvailable()));
			}

			var targetCustomer = new Customer(model.Email);
			var identity = ClaimsIdentityProvider.CreateClaimsIdentity(targetCustomer);

			Request
				.GetOwinContext()
				.Authentication
				.SignIn(identity);

			if(!string.IsNullOrEmpty(result.Message))
				NoticeProvider.PushNotice(result.Message, NoticeType.Info);

			var safeReturnUrl = Url.MakeSafeReturnUrl(returnUrl);

			return Redirect(safeReturnUrl);
		}

		public ActionResult SignOut()
		{
			var signedInCustomer = HttpContext.GetCustomer();
			if(signedInCustomer.IsAdminUser)
				Security.LogEvent("Store Logout Success", "", signedInCustomer.CustomerID, signedInCustomer.CustomerID, signedInCustomer.CurrentSessionID);

			signedInCustomer.Logout();

			Request
				.GetOwinContext()
				.Authentication
				.SignOut(AuthValues.CookiesAuthenticationType);

			return RedirectToAction(ActionNames.Index, ControllerNames.Home);
		}

		[HttpPost, ValidateAntiForgeryToken]
		public ActionResult ResetPassword(AccountResetPasswordViewModel model, string returnUrl = null)
		{
			if(!ModelState.IsValid)
				return View(
					viewName: "signIn",
					model: new AccountSignInViewModel(
						returnUrl: returnUrl,
						displayCaptcha: CaptchaSettings.RequiresCaptchaOnStoreLogin(Request),
						passwordResetAvailable: ControllerHelper.IsPasswordResetAvailable()));

			var signedInCustomer = HttpContext.GetCustomer();

			var result = ControllerHelper.RequestNewPassword(
				signedInCustomer: signedInCustomer,
				email: model.Email,
				skinId: signedInCustomer.SkinID);

			if(result.State == AccountControllerHelper.ResultState.Error)
				NoticeProvider.PushNotice(result.Message, NoticeType.Failure);
			else
				NoticeProvider.PushNotice(result.Message, NoticeType.Success);

			return View(
				viewName: "signIn",
				model: new AccountSignInViewModel(
					returnUrl: returnUrl,
						displayCaptcha: CaptchaSettings.RequiresCaptchaOnStoreLogin(Request),
						passwordResetAvailable: ControllerHelper.IsPasswordResetAvailable()));
		}

		[Authorize]
		public ActionResult Reorder(int orderId)
		{
			var customer = HttpContext.GetCustomer();

			var order = new Order(orderId);
			if(order == null)
				return HttpNotFound();

			if(!customer.IsAdminUser && customer.CustomerID != order.CustomerID)
				return HttpNotFound();

			string result;
			if(!Order.BuildReOrder(null, customer, order.OrderNumber, out result))
			{
				NoticeProvider.PushNotice(result, NoticeType.Failure);
				return RedirectToAction(ActionNames.Index);
			}

			return RedirectToAction(ActionNames.Index, ControllerNames.Checkout);
		}

		[HttpGet]
		public ActionResult EndImpersonatedSession()
		{
			Customer impersonatedUser = Customer.Current;//this is the customer we are impersonating        	
			Customer adminUser = null;//this is the admin doing the impersonation		
			string impersonationValue = impersonatedUser.ThisCustomerSession[AppLogic.ImpersonationSessionKey];

			if(!string.IsNullOrWhiteSpace(impersonationValue))
			{
				int adminCustomerId = 0;
				if(int.TryParse(impersonationValue, out adminCustomerId))
				{
					adminUser = new Customer(adminCustomerId);
				}
			}

			if(null == adminUser || !(adminUser.IsAdminSuperUser || adminUser.IsAdminUser))
			{
				return RedirectToAction(ActionNames.Index);
			}

			var claimsIdentityProvider = ClaimsIdentityProviderFactory();
			var identity = claimsIdentityProvider.CreateClaimsIdentity(adminUser);

			// Record the impersonation in the log
			Security.LogEvent("Impersonation End Success",
				string.Format("{0} ended impersonating {1}", adminUser.EMail, impersonatedUser.EMail),
				impersonatedUser.CustomerID,
				adminUser.CustomerID,
				adminUser.CurrentSessionID);

			impersonatedUser.ThisCustomerSession.UpdateCustomerSession(null, null);
			impersonatedUser.ThisCustomerSession.ClearVal(AppLogic.ImpersonationSessionKey);

			// Log out the current customer
			impersonatedUser.Logout();
			Request
				.GetOwinContext()
				.Authentication
				.SignOut();

			// Log in the admin
			Request
				.GetOwinContext()
				.Authentication
				.SignIn(
					properties: new Microsoft.Owin.Security.AuthenticationProperties
					{
						IsPersistent = false
					},
					identities: identity);

			AppLogic.ExecuteSigninLogic(null, adminUser);
			adminUser.ThisCustomerSession.UpdateCustomerSession(null, null);
			adminUser.ThisCustomerSession.ClearVal(AppLogic.ImpersonationSessionKey);

			//redirect to admin
			return Redirect($"/{AppLogic.AdminDir()}");
		}
	}
}
