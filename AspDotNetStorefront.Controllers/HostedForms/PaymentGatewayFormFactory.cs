using System;
using AspDotNetStorefrontGateways;

namespace AspDotNetStorefront.Controllers.HostedForms
{
	public static class PaymentGatewayFormFactory
	{
		public static IPaymentGatewayHostedForm GetActiveForm(string gateway)
		{
			IPaymentGatewayHostedForm formPartial = null;

			switch(gateway)
			{
				case Gateway.ro_GWACCEPTJS:
					formPartial = new AcceptJsHostedForm();
					break;
				default: formPartial = null; break;
			};

			if(null == formPartial)
			{
				throw new InvalidOperationException("Unsupported Gateway");
			}

			return formPartial;
		}
	}
}
