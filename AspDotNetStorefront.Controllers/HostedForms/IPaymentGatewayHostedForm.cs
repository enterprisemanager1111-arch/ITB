using AspDotNetStorefrontCore;
using AspDotNetStorefront.Models;

namespace AspDotNetStorefront.Controllers.HostedForms
{
	public interface IPaymentGatewayHostedForm
	{
		string GetRecurringOrderEditViewName();
		string GetWalletAddViewName();
		string GetWalletEditViewName();
		object GetCheckoutViewModel(Customer customer);
		object GetRecurringOrderViewModel(Customer customer, int orderId, AddressDetailViewModel addressViewModel);
		object GetWalletEditViewModel(Customer customer, long id);
		object GetWalletAddViewModel(Customer customer);
	}
}
