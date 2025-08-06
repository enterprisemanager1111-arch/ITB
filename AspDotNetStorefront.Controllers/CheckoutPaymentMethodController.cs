// --------------------------------------------------------------------------------
// Copyright AspDotNetStorefront.com. All Rights Reserved.
// http://www.aspdotnetstorefront.com
// For details on this license please visit the product homepage at the URL above.
// THE ABOVE NOTICE MUST REMAIN INTACT.
// --------------------------------------------------------------------------------
using System.Linq;
using System.Web.Mvc;
using AspDotNetStorefront.Caching.ObjectCaching;
using AspDotNetStorefront.Checkout;
using AspDotNetStorefront.Models;
using AspDotNetStorefrontCore;
using AspDotNetStorefront.Routing;
using AspDotNetStorefrontGateways;
using AspDotNetStorefront.Filters;
using System.Data.SqlClient;

namespace AspDotNetStorefront.Controllers
{
	[SecureAccessFilter(forceHttps: true)]
	public class CheckoutPaymentMethodController : Controller
	{
		readonly ICachedShoppingCartProvider CachedShoppingCartProvider;
		readonly IPaymentOptionProvider PaymentOptionProvider;
		readonly IPersistedCheckoutContextProvider PersistedCheckoutContextProvider;

		public CheckoutPaymentMethodController(
			ICachedShoppingCartProvider cachedShoppingCartProvider,
			IPaymentOptionProvider paymentOptionProvider,
			IPersistedCheckoutContextProvider persistedCheckoutContextProvider)
		{
			CachedShoppingCartProvider = cachedShoppingCartProvider;
			PaymentOptionProvider = paymentOptionProvider;
			PersistedCheckoutContextProvider = persistedCheckoutContextProvider;
		}

		[HttpGet]
		public ActionResult PaymentMethod(bool? paymentMethodComplete)
		{
			var customer = HttpContext.GetCustomer();
			var cart = CachedShoppingCartProvider.Get(customer, CartTypeEnum.ShoppingCart, AppLogic.StoreID());
			var qualifies = true;
			foreach (var cartItem in cart.CartItems)
			{
				if (cartItem.VariantID != 0)
				{
					var RecurringIntervalType = DB.GetSqlN(@"
                        SELECT RecurringIntervalType as N
                        FROM ShoppingCart
                        WHERE ShoppingCartRecID = @ShoppingCartRecID",
						  new SqlParameter("ShoppingCartRecID", cartItem.ShoppingCartRecordID));
					var RecurringCount = DB.GetSqlN(@"
                        SELECT COUNT(VariantID) as N
                        FROM ProductVariant
                        WHERE VariantID = @VariantId and IsRecurring=1",
						 new SqlParameter("VariantId", cartItem.VariantID));
					if (RecurringCount != 0 && RecurringIntervalType > 1)
					{
						qualifies = false;
					}
				}
			}
			var paymentOptions = PaymentOptionProvider.GetPaymentOptions(customer, cart)
				.Where(paymentOption => paymentOption.Available);

			var selectedPaymentMethod = PaymentOptionProvider.GetCustomerSelectedPaymentOption(paymentOptions, customer);

			var onSitePaymentOptions = paymentOptions
				.Where(paymentOption => !paymentOption.IsOffsiteForDisplay)
				.OrderBy(paymentOption => paymentOption.DisplayOrder);

			var model = new PaymentMethodRenderModel(
				isRecurring:qualifies,
				onSitePaymentOptions: onSitePaymentOptions,
				selectedPaymentMethod: selectedPaymentMethod != null
					? selectedPaymentMethod.Info.Name
					: null,
				selectedPaymentMethodDisplayName: selectedPaymentMethod != null
					? selectedPaymentMethod.Info.DisplayName
					: null,
				paymentMethodComplete: paymentMethodComplete ?? false,
				editUrl: selectedPaymentMethod != null
					? selectedPaymentMethod.IsEditable
						? selectedPaymentMethod.EditUrl
						: null
					: null);

			return PartialView(ViewNames.PaymentMethodPartial, model);
		}

		[HttpGet]
		public ActionResult AlternativePaymentMethods(bool? paymentMethodComplete)
		{
			var customer = HttpContext.GetCustomer();
			var cart = new ShoppingCart(customer.SkinID, customer, CartTypeEnum.ShoppingCart, 0, false,0);
			var qualifies = true;
			foreach (var cartItem in cart.CartItems)
			{
				if (cartItem.VariantID != 0)
				{
					var RecurringIntervalType = DB.GetSqlN(@"
                        SELECT RecurringIntervalType as N
                        FROM ShoppingCart
                        WHERE ShoppingCartRecID = @ShoppingCartRecID",
						  new SqlParameter("ShoppingCartRecID", cartItem.ShoppingCartRecordID));
					var RecurringCount = DB.GetSqlN(@"
                        SELECT COUNT(VariantID) as N
                        FROM ProductVariant
                        WHERE VariantID = @VariantId and IsRecurring=1",
						 new SqlParameter("VariantId", cartItem.VariantID));
					if (RecurringCount != 0 && RecurringIntervalType > 1)
					{
						qualifies = false;
					}
				}
			}
			var alternatePaymentOptions = PaymentOptionProvider.GetPaymentOptions(customer, cart)
				.Where(po => po.Available)
				.Where(po => po.IsOffsiteForDisplay)
				.OrderBy(po => po.DisplayOrder);

			var selectedPaymentMethod = PaymentOptionProvider.GetCustomerSelectedPaymentOption(alternatePaymentOptions, customer);

			var model = new PaymentMethodRenderModel(
				isRecurring: qualifies,
				alternatePaymentOptions: alternatePaymentOptions,
				selectedPaymentMethod: selectedPaymentMethod != null
					? selectedPaymentMethod.Info.Name
					: null,
				selectedPaymentMethodDisplayName: selectedPaymentMethod != null
					? selectedPaymentMethod.Info.DisplayName
					: null,
				paymentMethodComplete: paymentMethodComplete ?? false,
				editUrl: selectedPaymentMethod != null
					? selectedPaymentMethod.EditUrl
					: null);

			return PartialView(ViewNames.AlternativePaymentMethodsPartial, model);
		}

		public ActionResult SetPaymentMethod(string selectedPaymentMethod = null)
		{
			var customer = HttpContext.GetCustomer();

			var checkoutContext = PersistedCheckoutContextProvider.LoadCheckoutContext(customer);

			var updatedCheckoutContext = new PersistedCheckoutContext(
				creditCard: checkoutContext.CreditCard,
				eCheck: checkoutContext.ECheck,
				payPalExpress: checkoutContext.PayPalExpress,
				purchaseOrder: checkoutContext.PurchaseOrder,
				acceptJsDetailsCreditCard: checkoutContext.AcceptJsDetailsCreditCard,
				acceptJsDetailsECheck: checkoutContext.AcceptJsDetailsECheck,
				braintree: checkoutContext.Braintree,
				amazonPayments: checkoutContext.AmazonPayments,
				termsAndConditionsAccepted: checkoutContext.TermsAndConditionsAccepted,
				over13Checked: checkoutContext.Over13Checked,
				shippingEstimateDetails: checkoutContext.ShippingEstimateDetails,
				offsiteRequiresBillingAddressId: null,
				offsiteRequiresShippingAddressId: null,
				email: checkoutContext.Email,
				selectedShippingMethodId: checkoutContext.SelectedShippingMethodId);

			PersistedCheckoutContextProvider.SaveCheckoutContext(customer, updatedCheckoutContext);

			//Update the customer record
			if(selectedPaymentMethod != null && selectedPaymentMethod != customer.RequestedPaymentMethod)
				customer.UpdateCustomer(requestedPaymentMethod: selectedPaymentMethod);

			return RedirectToAction(ActionNames.Index, ControllerNames.Checkout);
		}
	}
}
