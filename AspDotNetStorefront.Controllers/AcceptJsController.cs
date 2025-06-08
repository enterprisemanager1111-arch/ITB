// --------------------------------------------------------------------------------
// Copyright AspDotNetStorefront.com. All Rights Reserved.
// http://www.aspdotnetstorefront.com
// For details on this license please visit the product homepage at the URL above.
// THE ABOVE NOTICE MUST REMAIN INTACT. 
// --------------------------------------------------------------------------------
using System.Web.Mvc;
using AspDotNetStorefront.Checkout;
using AspDotNetStorefront.Filters;
using AspDotNetStorefront.Models;
using AspDotNetStorefront.Routing;
using AspDotNetStorefrontCore;

namespace AspDotNetStorefront.Controllers
{
	public class AcceptJsController : Controller
	{
		readonly IPersistedCheckoutContextProvider PersistedCheckoutContextProvider;

		public AcceptJsController(IPersistedCheckoutContextProvider persistedCheckoutContextProvider)
		{
			PersistedCheckoutContextProvider = persistedCheckoutContextProvider;
		}

		[HttpPost]
		[ExportModelStateToTempData]
		[ValidateAntiForgeryToken]
		public ActionResult AcceptJsCreditCard(AcceptJsCreditCardViewModel model)
		{
			var customer = HttpContext.GetCustomer();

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
					expirationYear: model.ExpirationDate.Split('/')[1]),    // Better to explode here because expiration dates are required.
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
	}
}
