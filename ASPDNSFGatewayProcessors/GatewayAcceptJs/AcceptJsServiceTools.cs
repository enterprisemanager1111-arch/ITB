using System;
using System.Linq;
using AuthorizeNet.Api.Contracts.V1;

namespace GatewayAcceptJs
{
	public class AcceptJsServiceTools
	{
		public static customerProfileType CreateCustomerProfileType(int customerId, string email, string description)
		{
			return new customerProfileType()
			{
				email = email,
				merchantCustomerId = customerId.ToString(),
				description = description
			};
		}

		public static customerPaymentProfileType CreatePaymentProfileType(customerAddressType addressType, paymentType paymentType)
		{
			return new customerPaymentProfileType()
			{
				billTo = addressType,
				payment = paymentType
			};
		}

		public static paymentType CreatePaymentType(string dataDescriptor, string dataValue)
		{
			opaqueDataType opaque = new opaqueDataType()
			{
				dataDescriptor = dataDescriptor,
				dataValue = dataValue
			};

			return new paymentType()
			{
				Item = opaque
			};
		}

		public static AcceptJsCimResponse ParseDirectResponse(string responseText)
		{
			if(string.IsNullOrEmpty(responseText))
			{
				return new AcceptJsCimResponse()
				{
					Success = false
				};
			}

			var responseSplit = responseText.Split(',').Select(s => s.Trim()).ToArray();
			if(responseSplit.Length <= 1)
			{
				responseSplit = responseText.Split('|').Select(s => s.Trim()).ToArray();
			}
			if(responseSplit.Length <= 1)
			{
				return new AcceptJsCimResponse()
				{
					Success = false
				};
			}

			String responseCode = responseSplit[2];
			String authResponseText = responseSplit[3];
			String approvalCode = responseSplit[4];
			String avsResult = responseSplit[5];
			String transID = responseSplit[6];

			return new AcceptJsCimResponse()
			{
				AuthCode = approvalCode,
				AvsCode = avsResult,
				AuthMessage = authResponseText,
				Success = responseCode == "1",
				TransactionId = transID
			};
		}

	}
}
