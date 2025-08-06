using AspDotNetStorefrontCore;

namespace AspDotNetStorefront.Checkout.AppliedPaymentMethodCleanup
{
	public class AcceptJsAppliedPaymentMethodCleanup : IAppliedPaymentMethodCleanup
	{
		readonly IPersistedCheckoutContextProvider PersistedCheckoutContextProvider;

		public AcceptJsAppliedPaymentMethodCleanup(IPersistedCheckoutContextProvider persistedCheckoutContextProvider)
		{
			PersistedCheckoutContextProvider = persistedCheckoutContextProvider;
		}

		public void Cleanup(AppliedPaymentMethodCleanupContext context)
		{
			if(context.PaymentMethod != AppLogic.ro_PMCreditCard)
				return;

			if(context.Status == AppLogic.ro_OK)
				return;

			//clear the token data from acceptJsDetailsCreditCard
			var checkoutContext = PersistedCheckoutContextProvider.LoadCheckoutContext(context.Customer);
			var updatedCheckoutContext = new PersistedCheckoutContext(
				creditCard: checkoutContext.CreditCard,
				eCheck: checkoutContext.ECheck,
				payPalExpress: null,
				purchaseOrder: checkoutContext.PurchaseOrder,
				acceptJsDetailsCreditCard: null,
				acceptJsDetailsECheck: checkoutContext.AcceptJsDetailsECheck,
				braintree: checkoutContext.Braintree,
				amazonPayments: checkoutContext.AmazonPayments,
				termsAndConditionsAccepted: checkoutContext.TermsAndConditionsAccepted,
				over13Checked: checkoutContext.Over13Checked,
				shippingEstimateDetails: checkoutContext.ShippingEstimateDetails,
				offsiteRequiresBillingAddressId: checkoutContext.OffsiteRequiresBillingAddressId,
				offsiteRequiresShippingAddressId: checkoutContext.OffsiteRequiresShippingAddressId,
				email: checkoutContext.Email,
				selectedShippingMethodId: checkoutContext.SelectedShippingMethodId);

			PersistedCheckoutContextProvider.SaveCheckoutContext(context.Customer, updatedCheckoutContext);
			context.Customer.UpdateCustomer(requestedPaymentMethod: string.Empty);
		}
	}
}
