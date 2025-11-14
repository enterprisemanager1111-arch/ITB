// --------------------------------------------------------------------------------
// Copyright AspDotNetStorefront.com. All Rights Reserved.
// http://www.aspdotnetstorefront.com
// For details on this license please visit the product homepage at the URL above.
// THE ABOVE NOTICE MUST REMAIN INTACT. 
// --------------------------------------------------------------------------------
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using AspDotNetStorefront.Checkout;
using AspDotNetStorefront.Filters;
using AspDotNetStorefront.Models;
using AspDotNetStorefront.Payment.Wallet;
using AspDotNetStorefront.Routing;
using AspDotNetStorefrontCore;
using GatewayAuthorizeNet;

namespace AspDotNetStorefront.Controllers
{
	public class AcceptJsController : Controller
	{
		readonly IPersistedCheckoutContextProvider PersistedCheckoutContextProvider;
		readonly IWalletProvider WalletProvider;
		readonly NoticeProvider NoticeProvider;
		readonly AppConfigProvider AppConfigProvider;

		public AcceptJsController(
			IPersistedCheckoutContextProvider persistedCheckoutContextProvider, 
			IWalletProvider walletProvider,
			NoticeProvider noticeProvider,
			AppConfigProvider appConfigProvider)
		{
			PersistedCheckoutContextProvider = persistedCheckoutContextProvider;
			WalletProvider = walletProvider;
			NoticeProvider = noticeProvider;
			AppConfigProvider = appConfigProvider;
		}

		[HttpPost]
		[ExportModelStateToTempData]
		[ValidateAntiForgeryToken]
		public ActionResult AcceptJsCreditCard(AcceptJsCreditCardViewModel model)
		{
			if(!ModelState.IsValid)
			{
				NoticeProvider.PushNotice(new Notice("An Error Occurred", NoticeType.Failure));
				return RedirectToAction(ActionNames.CreditCard, ControllerNames.CheckoutCreditCard);
			}

			var customer = HttpContext.GetCustomer();

			//clear this out incase they picked a payment profile first and then came back and put in a new card
			customer.ThisCustomerSession[AppLogic.ActivePaymentProfileId] = string.Empty;

			var checkoutContext = PersistedCheckoutContextProvider.LoadCheckoutContext(customer);

			// Save the validated credit card details into the persisted checkout state
			var updatedPersistedCheckoutContext = new PersistedCheckoutContext(							
				creditCard: new CreditCardDetails(
					name: customer.Name,
					number: model.LastFour,     //Put this here so that it can display in the payment summary section of the checkout page
					issueNumber: null,
					cardType: null,
					expirationDate: null,
					startDate: null,
					cvv: null),
				eCheck: checkoutContext.ECheck,
				payPalExpress: checkoutContext.PayPalExpress,
				purchaseOrder: checkoutContext.PurchaseOrder,
				acceptJsDetailsCreditCard: new AcceptJsDetailsCreditCard(
					dataValue: model.DataValue,
					dataDescriptor: model.DataDescriptor,					
					lastFour: model.LastFour,
					expirationMonth: model.ExpirationDate.Split('/')[0],    //No special handling to check for empty values here.
					expirationYear: model.ExpirationDate.Split('/')[1],     // Better to explode here because expiration dates are required.
					cardType: ProcessTools.DetectCreditCardType(model.Bin) ?? string.Empty),    
				acceptJsDetailsECheck: checkoutContext.AcceptJsDetailsECheck,
				braintree: checkoutContext.Braintree,
				amazonPayments: null,
				termsAndConditionsAccepted: checkoutContext.TermsAndConditionsAccepted,
				over13Checked: checkoutContext.Over13Checked,
				shippingEstimateDetails: checkoutContext.ShippingEstimateDetails,
				offsiteRequiresBillingAddressId: null,
				offsiteRequiresShippingAddressId: null,
				email: checkoutContext.Email,
				selectedShippingMethodId: checkoutContext.SelectedShippingMethodId);

			PersistedCheckoutContextProvider.SaveCheckoutContext(customer, updatedPersistedCheckoutContext);

			customer.UpdateCustomer(requestedPaymentMethod: AppLogic.ro_PMCreditCard);

			try
			{
				//if wallets are disabled or the customer chose not to create a cim profile
				//then we will use the one time token in the DataDescriptor to create the charge
				if(WalletProvider.WalletsAreEnabled() && model.SaveToWallet)
				{
					string paymentProfileId = WalletProvider.CreatePaymentProfileFromOpaqueData(
						customer:customer,
						billingAddress: customer.PrimaryBillingAddress,
						dataDescriptor: model.DataDescriptor,
						dataValue: model.DataValue,
						bin: model.Bin,
						last4: model.LastFour,
						expirationDate: ParseMonthYearString(model.ExpirationDate).Value
					);

					//since we used the token in the DataValue above to create the CIM profile.
					//the token is no longer valid to use again.  Therefore we need to charge the 
					//profile id that was just created instead of trying to use the token again.					
					customer.ThisCustomerSession[AppLogic.ActivePaymentProfileId] = paymentProfileId;
				}
					
			}
			catch(WalletException walletException)
			{
				SysLog.LogException(walletException, MessageTypeEnum.GeneralException, MessageSeverityEnum.Error);
				ModelState.AddModelError("SaveToWallet", walletException.Message);
				return RedirectToAction(ActionNames.CreditCard, ControllerNames.CheckoutCreditCard);
			}

			return RedirectToAction(ActionNames.Index, ControllerNames.Checkout);
		}		

		[HttpPost]
		[ExportModelStateToTempData]
		public ActionResult AcceptJsECheck(AcceptJsEcheckPostModel model)
		{
			var customer = HttpContext.GetCustomer();

			var checkoutContext = PersistedCheckoutContextProvider.LoadCheckoutContext(customer);

			// Save the validated eCheck details into the persisted checkout state.
			// ECheckDetails are null because we have already sent data to AcceptJs.
			// All we need now is the DataValue and DataDescriptor to complete the transaction.					
			var updatedPersistedCheckoutContext = new PersistedCheckoutContext(
				creditCard: checkoutContext.CreditCard,
				eCheck: new ECheckDetails(
					nameOnAccount: null,
					accountNumber: null,
					routingNumber: null,
					accountType: null),
				payPalExpress: checkoutContext.PayPalExpress,
				purchaseOrder: checkoutContext.PurchaseOrder,
				acceptJsDetailsCreditCard: checkoutContext.AcceptJsDetailsCreditCard,    // Better to explode here because expiration dates are required.
				acceptJsDetailsECheck: new AcceptJsDetailsECheck(
					dataValue: model.DataValue,
					dataDescriptor: model.DataDescriptor,
					eCheckDisplayAccountNumberLastFour: model.ECheckDisplayAccountNumberLastFour,
					eCheckDisplayAccountType: model.ECheckDisplayAccountType),
				braintree: checkoutContext.Braintree,
				amazonPayments: null,
				termsAndConditionsAccepted: checkoutContext.TermsAndConditionsAccepted,
				over13Checked: checkoutContext.Over13Checked,
				shippingEstimateDetails: checkoutContext.ShippingEstimateDetails,
				offsiteRequiresBillingAddressId: null,
				offsiteRequiresShippingAddressId: null,
				email: checkoutContext.Email,
				selectedShippingMethodId: checkoutContext.SelectedShippingMethodId);

			PersistedCheckoutContextProvider.SaveCheckoutContext(customer, updatedPersistedCheckoutContext);

			customer.UpdateCustomer(requestedPaymentMethod: AppLogic.ro_PMECheck);

			return RedirectToAction(ActionNames.Index, ControllerNames.Checkout);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public ActionResult RecurringOrderEdit(AcceptJsRecurringEditPostViewModel model)
		{
			if(!ModelState.IsValid)
			{
				NoticeProvider.PushNotice(new Notice("An Error Occurred", NoticeType.Failure));
				return RedirectToAction(ActionNames.Index, ControllerNames.RecurringOrder);
			}

			var customer = HttpContext.GetCustomer();
			if(!customer.Owns.RecurringOrder(model.RecurringOrderId))
				throw new HttpException(403, "Forbidden");

			if(!WalletProvider.WalletsAreEnabled())
			{
				NoticeProvider.PushNotice(new Notice("Wallets Are Not Enabled", NoticeType.Failure));
				return RedirectToAction(ActionNames.Index, ControllerNames.RecurringOrder);
			}			

			if(0 >= model.SelectedPaymentProfileId || !WalletProvider.CustomerOwnsPaymentProfile(customer, model.SelectedPaymentProfileId))
			{
				NoticeProvider.PushNotice(new Notice("Must Choose A Wallet To Update Billing Details", NoticeType.Failure));
				return RedirectToAction(ActionNames.Index, ControllerNames.RecurringOrder);
			}
			
			//switch the payment profile id on the order
			Order.UpdateActivePaymentProfileId(model.RecurringOrderId, model.SelectedPaymentProfileId);

			NoticeProvider.PushNotice(new Notice($"Payment Data Updated Successfully For Order {model.RecurringOrderId}", NoticeType.Success));
			return RedirectToAction(ActionNames.Index, ControllerNames.RecurringOrder);			
		}

		[HttpPost]
		public ActionResult WalletAdd(AcceptJsWalletAddPostViewModel model)
		{
			if(!ModelState.IsValid)
			{
				NoticeProvider.PushNotice(new Notice("An Error Occurred", NoticeType.Failure));
				return RedirectToAction(ActionNames.Index, ControllerNames.Wallet);
			}

			//missing opaque data
			if(string.IsNullOrWhiteSpace(model.DataDescriptor) || string.IsNullOrWhiteSpace(model.DataValue) || model.BillingAddressId <= 0)
			{
				NoticeProvider.PushNotice(new Notice("Invalid data", NoticeType.Failure));
				return RedirectToAction(ActionNames.Index, ControllerNames.Wallet);
			}

			if(!WalletProvider.WalletsAreEnabled())
			{
				NoticeProvider.PushNotice(new Notice("Wallets Are Not Enabled", NoticeType.Failure));
				return RedirectToAction(ActionNames.Index, ControllerNames.Wallet);
			}

			Address billingAddress = new Address();
			billingAddress.LoadFromDB(model.BillingAddressId);
			if(billingAddress.AddressID <= 0)
			{
				NoticeProvider.PushNotice(new Notice("Address not found", NoticeType.Failure));
				return RedirectToAction(ActionNames.Index, ControllerNames.Wallet);
			}

			var customer = HttpContext.GetCustomer();

			try
			{
				//create payment profile
				WalletProvider.CreatePaymentProfileFromOpaqueData(
					customer: customer,
					billingAddress: customer.PrimaryBillingAddress,
					dataDescriptor: model.DataDescriptor,
					dataValue: model.DataValue,
					bin: model.Bin,
					last4: model.LastFour,
					expirationDate: ParseMonthYearString(model.ExpirationDate).Value
				);
			}
			catch(Exception ex)
			{
				SysLog.LogException(ex, MessageTypeEnum.GeneralException, MessageSeverityEnum.Error);

				NoticeProvider.PushNotice(new Notice("An Error Occurred", NoticeType.Failure));
				return RedirectToAction(ActionNames.Index, ControllerNames.Wallet);
			}

			NoticeProvider.PushNotice(new Notice("Payment method created successfully!", NoticeType.Success));
			return RedirectToAction(ActionNames.Index, ControllerNames.Wallet);
		}

		[HttpPost]
		public ActionResult WalletEdit(AcceptJsWalletEditPostViewModel model)
		{
			if(!ModelState.IsValid)
			{
				NoticeProvider.PushNotice(new Notice("An Error Occurred", NoticeType.Failure));
				return RedirectToAction(ActionNames.Index, ControllerNames.Wallet);
			}

			//missing opaque data
			if(string.IsNullOrWhiteSpace(model.DataDescriptor) || string.IsNullOrWhiteSpace(model.DataValue) || model.BillingAddressId <= 0)					
			{
				NoticeProvider.PushNotice(new Notice("Invalid data", NoticeType.Failure));
				return RedirectToAction(ActionNames.Index, ControllerNames.Wallet);
			}			

			if(!WalletProvider.WalletsAreEnabled())
			{
				NoticeProvider.PushNotice(new Notice("Wallets Are Not Enabled", NoticeType.Failure));
				return RedirectToAction(ActionNames.Index, ControllerNames.Wallet);
			}

			var customer = HttpContext.GetCustomer();
			if(!WalletProvider.CustomerOwnsPaymentProfile(customer, model.PaymentProfileId))
			{
				NoticeProvider.PushNotice(new Notice("Payment profile not found", NoticeType.Failure));
				return RedirectToAction(ActionNames.Index, ControllerNames.Wallet);
			}

			Address billingAddress = new Address();
			billingAddress.LoadFromDB(model.BillingAddressId);
			if(billingAddress.AddressID <= 0)
			{
				NoticeProvider.PushNotice(new Notice("Address not found", NoticeType.Failure));
				return RedirectToAction(ActionNames.Index, ControllerNames.Wallet);
			}

			//update profile
			string errorMessage = string.Empty;
			if(!WalletProvider.UpdatePaymentProfile(customer, billingAddress, model.PaymentProfileId, model.DataDescriptor, model.DataValue, out errorMessage))
			{
				NoticeProvider.PushNotice(new Notice(errorMessage, NoticeType.Failure));
				return RedirectToAction(ActionNames.Index, ControllerNames.Wallet);
			}

			if(!UpdateCimProfile(customer, model.PaymentProfileId, model.BillingAddressId, model.Bin, model.LastFour, model.ExpirationDate))
			{
				NoticeProvider.PushNotice(new Notice("Payment method updated successfully! But could not update display data.", NoticeType.Warning));
				return RedirectToAction(ActionNames.Index, ControllerNames.Wallet);
			}

			NoticeProvider.PushNotice(new Notice("Payment method updated successfully!", NoticeType.Success));
			return RedirectToAction(ActionNames.Index, ControllerNames.Wallet);
		}

		[HttpGet]
		public ActionResult rConvertGroup()
		{
			List<int> orderNumbs = GetOrderList();
			var customer = HttpContext.GetCustomer();
			if(!customer.IsAdminSuperUser)
			{
				return RedirectToAction(ActionNames.Index, ControllerNames.Home);
			}

			StringBuilder sb = new StringBuilder();
			foreach(var onum in orderNumbs)
			{				
				sb.AppendLine($"<div>Begin Conversion: Order {onum}</div>");
				try
				{
					Order o = new Order(onum);
					List<int> customerList = new List<int>();
					customerList.Add(o.CustomerID);
					foreach(var cId in customerList)
					{
						var orderCustomer = new Customer(cId);
						if(null == orderCustomer || !orderCustomer.IsRegistered || orderCustomer.CustomerID <= 0)
						{
							sb.AppendLine($"<div>bad customer: {cId} </div>");
							continue;
						}

						long profileId = WalletProvider.GetProfileId(orderCustomer);
						if(profileId > 0)
						{
							sb.AppendLine($"<div>has profile: [CustomerID:{cId}] [ProfileID:{profileId}]</div>");
							continue;
						}

						Address billingAddress = new Address();
						billingAddress.LoadFromDB(orderCustomer.PrimaryBillingAddressID);
						if(billingAddress.AddressID <= 0)
						{
							sb.AppendLine($"<div>Billing Address Not Found: {orderCustomer.EMail}</div>");
							continue;
						}

						if(null == orderCustomer || orderCustomer.CustomerID <= 0)
						{
							sb.AppendLine($"<div>Customer Does Not Exist: {orderCustomer.EMail}</div>");
							continue;
						}

						if(null == orderCustomer.PrimaryBillingAddress)
						{
							sb.AppendLine($"<div>Customer Primary Billing Empty: CustomerID: {orderCustomer.CustomerID}</div>");
							continue;
						}


						string expDate = $"{billingAddress.CardExpirationYear}-{billingAddress.CardExpirationMonth.PadLeft(2, '0')}";

						sb.AppendLine($"ExpDate: {expDate}");

						var dt = DateTime.ParseExact(
							expDate,
							"yy-MM",
							CultureInfo.InvariantCulture
						);

						sb.AppendLine($"Converted: {dt.ToShortDateString()}");

						//create payment profile
						string paymentProfileId = WalletProvider.CreatePaymentProfileFromRawData(
							customer: orderCustomer,
							billingAddress: orderCustomer.PrimaryBillingAddress,
							cardNumber: orderCustomer.PrimaryBillingAddress.CardNumber,
							cvv: orderCustomer.PrimaryBillingAddress.ExtensionData,
							expirationDate: dt
						);

						Order.SetConfirmationPaymentProfile(o.OrderNumber, paymentProfileId);
						sb.AppendLine($"<div>Profile Response: {paymentProfileId}</div>");
					}
				}
				catch(Exception ex)
				{
					sb.AppendLine($"<div>Error: {ex.Message}</div>");
					SysLog.LogException(ex, MessageTypeEnum.GeneralException, MessageSeverityEnum.Error);
				}

				sb.AppendLine("<div>End Conversion</div><br/><br/>");			
			}
			string returnVal = sb.ToString();
			var resultAppConfig = AppConfigProvider.GetAppConfigContextless("moco.cardconversion.result.DO.NOT.TOUCH");
			AppConfigProvider.UpdateAppConfig(resultAppConfig.AppConfigId, configValue: returnVal);
			return Content(returnVal);
		}

		private bool UpdateCimProfile(Customer customer, long paymentProfileId, int billingAddressId, string bin, string last4, string expirationDate)
		{
			try
			{
				const string sql = @"
					update CIM_AddressPaymentProfileMap
					set ExpirationMonth = @expMonth,
					ExpirationYear = @expYear,
					Last4 = @last4,
					CardType = @cardType,
					AddressId = @billingAddressId
					where CustomerId = @customerId 
					and AuthorizeNetProfileId = @paymentProfileId
				";

				DateTime? expData = ParseMonthYearString(expirationDate);
				string cardType = ProcessTools.DetectCreditCardType(bin) ?? string.Empty;				

				DB.ExecuteSQL(sql, new System.Data.SqlClient.SqlParameter[]
				{
					new System.Data.SqlClient.SqlParameter("@customerId", customer.CustomerID),
					new System.Data.SqlClient.SqlParameter("@paymentProfileId", paymentProfileId),
					new System.Data.SqlClient.SqlParameter("@billingAddressId", billingAddressId),
					new System.Data.SqlClient.SqlParameter("@cardType", cardType),
					new System.Data.SqlClient.SqlParameter("@last4", last4),
					new System.Data.SqlClient.SqlParameter("@expYear", expData.HasValue ? expData.Value.Year.ToString() : string.Empty),
					new System.Data.SqlClient.SqlParameter("@expMonth", expData.HasValue ? expData.Value.Month.ToString() : string.Empty)
				});
			}
			catch(Exception e)
			{
				SysLog.LogException(e, MessageTypeEnum.GeneralException, MessageSeverityEnum.Error);
				return false;
			}

			return true;
		}

		/// <summary>
		/// Converts a mm/yy formatted string to a DateTime?
		/// </summary>
		/// <param name="monthYear">A string formatted as mm/yy or mm/yyyy</param>
		/// <returns>A DateTime if the value could be parsed, or null otherwise</returns>
		DateTime? ParseMonthYearString(string monthYear)
		{
			if(string.IsNullOrEmpty(monthYear))
				return null;

			var splitValues = monthYear
				.Split(
					new[] { '/', '-' },
					StringSplitOptions.RemoveEmptyEntries)
				.Select(value => value.Trim())
				.ToArray();

			if(splitValues.Length != 2)
				return null;

			int month;
			if(!int.TryParse(splitValues[0], out month))
				return null;

			int year;
			if(!int.TryParse(splitValues[1], out year))
				return null;

			// If it's a two digit year, assume it's this century.
			// Probable Y2.1K bug.
			var yearOffset = year < 100
				? 2000
				: 0;

			try
			{
				return new DateTime(yearOffset + year, month, 1);
			}
			catch
			{
				return null;
			}
		}

		List<int> GetOrderList()
		{
			string orderListRaw = AppLogic.AppConfig("moco.cardconversion.DO.NOT.TOUCH");
			return orderListRaw.Split(',').Select(x => int.Parse(x.Trim())).ToList();
		}
	}
}
