using AspDotNetStorefrontCore;
using AspDotNetStorefront.Models;

namespace AspDotNetStorefront.Controllers.HostedForms
{
	public interface IPaymentGatewayHostedForm
	{
		string GetRecurringOrderEditViewName();		
		object GetCheckoutViewModel(Customer customer);
		object GetRecurringOrderViewModel(Customer customer, int orderId, AddressDetailViewModel addressDetailViewModel);
	}
}
