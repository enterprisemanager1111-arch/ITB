// --------------------------------------------------------------------------------
// Copyright AspDotNetStorefront.com. All Rights Reserved.
// http://www.aspdotnetstorefront.com
// For details on this license please visit the product homepage at the URL above.
// THE ABOVE NOTICE MUST REMAIN INTACT. 
// --------------------------------------------------------------------------------
using System;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using AspDotNetStorefront.Checkout;
using AspDotNetStorefront.Classes;
using AspDotNetStorefront.Filters;
using AspDotNetStorefront.Models;
using AspDotNetStorefront.Payment.Wallet;
using AspDotNetStorefrontCore;
using AspDotNetStorefront.Routing;
using AspDotNetStorefront.Controllers.HostedForms;

namespace AspDotNetStorefront.Controllers
{
	[Authorize]
	[RequireCustomerRecordFilter]
	[SecureAccessFilter(forceHttps: true)]
	public class WalletController : Controller
	{	
		readonly IWalletProvider WalletProvider;
		readonly IPersistedCheckoutContextProvider PersistedCheckoutContextProvider;
		readonly NoticeProvider NoticeProvider;
		readonly ISkinProvider SkinProvider;

		public WalletController(
			IWalletProvider walletProvider,
			IPersistedCheckoutContextProvider persistedCheckoutContextProvider,
			NoticeProvider noticeProvider,
			ISkinProvider skinProvider)
		{
			WalletProvider = walletProvider;
			PersistedCheckoutContextProvider = persistedCheckoutContextProvider;
			NoticeProvider = noticeProvider;
			SkinProvider = skinProvider;
		}

		[ChildActionOnly]
		[ImportModelStateFromTempData]
		public ActionResult SelectWallet()
		{
			var customer = HttpContext.GetCustomer();
			var paymentProfiles = WalletProvider.GetPaymentProfiles(customer);

			return PartialView(new WalletSelectViewModel(
				walletPaymentTypes: paymentProfiles
					.Select(profile => new WalletPaymentType
						{
							PaymentProfileId = profile.PaymentProfileId,
							CardType = profile.CardType,
							CardNumber = profile.CreditCardNumberMasked,
							ExpirationMonth = profile.ExpirationMonth,
							ExpirationYear = profile.ExpirationYear,
							CardImage = Url.Content(string.Format("~/skins/{0}/Images/{1}",
								SkinProvider.GetSkinNameById(customer.SkinID),
								DisplayTools.GetCardImage(string.Empty, profile.CardType)))
						})));
		}

		[HttpPost]
		[ExportModelStateToTempData]
		public ActionResult SelectWallet(WalletSelectViewModel model)
		{
			if(!ModelState.IsValid)
				return RedirectToAction(ActionNames.CreditCard, ControllerNames.CheckoutCreditCard);

			var customer = HttpContext.GetCustomer();

			if(!customer.Owns.Wallet(model.SelectedPaymentProfileId))
				throw new HttpException(403, "Forbidden");

			var paymentProfile = WalletProvider.GetPaymentProfile(customer, model.SelectedPaymentProfileId);
			if(null == paymentProfile)
			{
				NoticeProvider.PushNotice(new Notice("Could Not Select Payment Method", NoticeType.Failure));
				return RedirectToAction(ActionNames.CreditCard, ControllerNames.CheckoutCreditCard);
			}

			customer.UpdateCustomer(requestedPaymentMethod: AppLogic.ro_PMCreditCard);
			customer.ThisCustomerSession[AppLogic.ActivePaymentProfileId] = model.SelectedPaymentProfileId.ToString();

			var checkoutContext = PersistedCheckoutContextProvider.LoadCheckoutContext(customer);

			var expirationDate = new DateTime(
				year: int.Parse(paymentProfile.ExpirationYear),
				month: int.Parse(paymentProfile.ExpirationMonth),
				day: 1);

			PersistedCheckoutContextProvider.SaveCheckoutContext(
				customer: customer,
				checkoutContext: new PersistedCheckoutContext(
					creditCard: new CreditCardDetails(
						name: string.Format("{0} {1}", customer.FirstName, customer.LastName),
						number: paymentProfile.CreditCardNumberMasked,
						issueNumber: null,
						cardType: paymentProfile.CardType,
						expirationDate: expirationDate,
						startDate: null,
						cvv: string.Empty),
					eCheck: checkoutContext.ECheck,
					payPalExpress: checkoutContext.PayPalExpress,
					purchaseOrder: checkoutContext.PurchaseOrder,
					acceptJsDetailsCreditCard: new AcceptJsDetailsCreditCard(
						dataValue: string.Empty,
						dataDescriptor: string.Empty,						
						lastFour: paymentProfile.CreditCardNumberMasked.Replace("*", string.Empty),
						expirationMonth: paymentProfile.ExpirationMonth,
						expirationYear: paymentProfile.ExpirationYear,
						cardType: paymentProfile.CardType),
					acceptJsDetailsECheck: checkoutContext.AcceptJsDetailsECheck,
					braintree: checkoutContext.Braintree,
					amazonPayments: null,
					termsAndConditionsAccepted: checkoutContext.TermsAndConditionsAccepted,
					over13Checked: checkoutContext.Over13Checked,
					shippingEstimateDetails: checkoutContext.ShippingEstimateDetails,
					offsiteRequiresBillingAddressId: null,
					offsiteRequiresShippingAddressId: null,
					email: checkoutContext.Email,
					selectedShippingMethodId: checkoutContext.SelectedShippingMethodId));

			return RedirectToAction(ActionNames.Index, ControllerNames.Checkout);
		}

		[HttpGet]
		public ActionResult Index()
		{
			if(!WalletProvider.WalletsAreEnabled())
			{
				NoticeProvider.PushNotice(AppLogic.GetString("checkout.wallet.disabled"), NoticeType.Warning);
				return RedirectToAction(ActionNames.Index, ControllerNames.Account);
			}

			var customer = HttpContext.GetCustomer();

			if(!CustomerHasAvailableAddresses(customer))
			{
				NoticeProvider.PushNotice(
					message: AppLogic.GetString("account.aspx.92"),
					type: NoticeType.Failure);

				return RedirectToAction(ActionNames.Index, ControllerNames.Account);
			}

			return View(new WalletIndexViewModel(
				paymentTypes: WalletProvider
					.GetPaymentProfiles(customer)
					.Select(p => new WalletPaymentType
					{
						CardType = p.CardType,
						CardImage = DisplayTools.GetCardImage(
							imagePath: VirtualPathUtility.ToAbsolute(string.Format("~/skins/{0}/images/", SkinProvider.GetSkinNameById(customer.SkinID).ToLower())),
							cardName: p.CardType),
						CardNumber = p.CreditCardNumberMasked,
						ExpirationMonth = p.ExpirationMonth,
						ExpirationYear = p.ExpirationYear,
						PaymentProfileId = p.PaymentProfileId
					})));
		}

		[HttpGet]
		[SecureAccessFilter(forceHttps: true)]
		public ActionResult Add()
		{
			if(!WalletProvider.WalletsAreEnabled())
			{
				NoticeProvider.PushNotice(
					message: AppLogic.GetString("checkout.wallet.disabled"),
					type: NoticeType.Failure);

				return RedirectToAction(ActionNames.Index, ControllerNames.Account);
			}

			var customer = HttpContext.GetCustomer();
			if(!CustomerHasAvailableAddresses(customer))
			{
				NoticeProvider.PushNotice(
					message: AppLogic.GetString("account.aspx.92"),
					type: NoticeType.Failure);

				return RedirectToAction(ActionNames.Index, ControllerNames.Account);
			}

			var gatewayForm = PaymentGatewayFormFactory.GetActiveForm(AppLogic.ActivePaymentGatewayCleaned());
			var viewModel = gatewayForm.GetWalletAddViewModel(customer);
			var view = gatewayForm.GetWalletAddViewName();

			return View(view, viewModel);
		}

		[HttpGet]
		[SecureAccessFilter(forceHttps: true)]
		public ActionResult Edit(long? id)
		{
			if(!id.HasValue)
			{
				NoticeProvider.PushNotice(
					message: "Could not find payment method",
					type: NoticeType.Failure);

				return RedirectToAction(ActionNames.Index, ControllerNames.Wallet);
			}

			if(!WalletProvider.WalletsAreEnabled())
			{
				NoticeProvider.PushNotice(
					message: AppLogic.GetString("checkout.wallet.disabled"),
					type: NoticeType.Failure);

				return RedirectToAction(ActionNames.Index, ControllerNames.Account);
			}

			var customer = HttpContext.GetCustomer();
			if(!CustomerHasAvailableAddresses(customer))
			{
				NoticeProvider.PushNotice(
					message: AppLogic.GetString("account.aspx.92"),
					type: NoticeType.Failure);

				return RedirectToAction(ActionNames.Index, ControllerNames.Account);
			}

			if(!WalletProvider.CustomerOwnsPaymentProfile(customer, id.Value))
			{
				NoticeProvider.PushNotice(
					message: "Could not find payment method",
					type: NoticeType.Failure);

				return RedirectToAction(ActionNames.Index, ControllerNames.Wallet);
			}

			var gatewayForm = PaymentGatewayFormFactory.GetActiveForm(AppLogic.ActivePaymentGatewayCleaned());
			var viewModel = gatewayForm.GetWalletEditViewModel(customer, id.Value);
			var view = gatewayForm.GetWalletEditViewName();

			return View(view, viewModel);
		}		

		[HttpGet]
		public ActionResult Delete(long id)
		{
			var customer = HttpContext.GetCustomer();
			if(!customer.Owns.Wallet(id))
				throw new HttpException(403, "Forbidden");

			if(!WalletProvider.WalletsAreEnabled())
			{
				NoticeProvider.PushNotice(
					message: AppLogic.GetString("checkout.wallet.disabled"),
					type: NoticeType.Warning);

				return RedirectToAction(ActionNames.Index, ControllerNames.Account);
			}

			if(!CanDeletePaymentProfile(customer.CustomerID, id))
			{
				NoticeProvider.PushNotice(
					message: AppLogic.GetString("checkout.wallet.delete.hasrecurring"),
					type: NoticeType.Failure);

				return RedirectToAction(ActionNames.Index, ControllerNames.Wallet);
			}

			string message = string.Empty;
			if(!WalletProvider.DeletePaymentProfile(customer, id, out message))
			{
				NoticeProvider.PushNotice(
					message: message,
					type: NoticeType.Failure);
			}

			return RedirectToAction(ActionNames.Index, ControllerNames.Wallet);
		}		

		[ChildActionOnly]
		[ImportModelStateFromTempData]
		public ActionResult WalletOptionList()
		{
			var customer = HttpContext.GetCustomer();
			var paymentProfiles = WalletProvider.GetPaymentProfiles(customer);

			return PartialView(new WalletSelectViewModel(
				walletPaymentTypes: paymentProfiles
					.Select(profile => new WalletPaymentType
					{
						PaymentProfileId = profile.PaymentProfileId,
						CardType = profile.CardType,
						CardNumber = profile.CreditCardNumberMasked,
						ExpirationMonth = profile.ExpirationMonth,
						ExpirationYear = profile.ExpirationYear,
						CardImage = Url.Content(string.Format("~/skins/{0}/Images/{1}",
								SkinProvider.GetSkinNameById(customer.SkinID),
								DisplayTools.GetCardImage(string.Empty, profile.CardType)))
					})));
		}

		bool CanDeletePaymentProfile(int customerId, long paymentProfileId)
		{
			const string sql = @"
				SELECT 
					CASE 
						WHEN @paymentProfileId = 0 THEN 0
						WHEN EXISTS (
							SELECT 1
							FROM Orders
							WHERE CustomerID = @customerId
							  AND ISNULL(AuthorizeNetProfileId, 0) = @paymentProfileId
						) THEN 1
						ELSE 0
					END AS N
			";

			//default to false since we can't make the check
			if(customerId <= 0 || paymentProfileId <=0 )
			{
				return false;
			}

			return DB.GetSqlN(sql, new SqlParameter[]
			{
				new SqlParameter("@customerId", customerId),
				new SqlParameter("@paymentProfileId", paymentProfileId)
			}) == 0;
		}			

		bool CustomerHasAvailableAddresses(Customer customer)
		{
			var addressCount = DB.GetSqlN(
				@"select count(*) as N 
					from Address 
					where CustomerId = @customerId
						and (OffsiteSource = '' or OffsiteSource is null)
						and Deleted = 0",
				new SqlParameter("@customerId", customer.CustomerID));

			return addressCount > 0;
		}
	}
}
