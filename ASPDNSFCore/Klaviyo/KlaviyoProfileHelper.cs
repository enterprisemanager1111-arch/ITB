// --------------------------------------------------------------------------------
// Klaviyo profile helper: build profile properties (e.g. address) from Customer.
// --------------------------------------------------------------------------------
using System.Collections.Generic;

namespace AspDotNetStorefrontCore.Klaviyo
{
	public static class KlaviyoProfileHelper
	{
		public static Dictionary<string, object> BuildProfilePropertiesFromCustomer(Customer customer)
		{
			var result = new Dictionary<string, object>();
			if (customer == null)
				return result;

			Address address = null;
			try
			{
				if (customer.PrimaryBillingAddressID > 0)
					address = customer.PrimaryBillingAddress;
			}
			catch
			{
				// Avoid breaking callers if address load fails
			}

			if (address == null)
				return result;

			result["address_1"] = address.Address1 ?? string.Empty;
			result["city"] = address.City ?? string.Empty;
			result["state"] = address.State ?? string.Empty;
			result["zip"] = address.Zip ?? string.Empty;
			result["country"] = address.Country ?? string.Empty;
			return result;
		}
	}
}
