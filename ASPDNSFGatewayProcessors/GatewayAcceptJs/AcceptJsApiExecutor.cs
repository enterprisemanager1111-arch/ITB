using AspDotNetStorefrontGateways.Processors;
using AuthorizeNet.Api.Contracts.V1;
using AuthorizeNet.Api.Controllers;
using AuthorizeNet.Api.Controllers.Bases;

namespace GatewayAcceptJs
{
	public static class AcceptJsApiExecutor
	{
		static AcceptJsApiExecutor()
		{
			var config = new AcceptJsConfigurationProvider();

			// Set up API credentials once
			ApiOperationBase<ANetApiRequest, ANetApiResponse>.MerchantAuthentication =
				new merchantAuthenticationType()
				{
					name = config.ActiveApiLoginId,
					ItemElementName = ItemChoiceType.transactionKey,
					Item = config.ActiveTransactionKey
				};

			// Specify whether we are in SANDBOX or PRODUCTION
			ApiOperationBase<ANetApiRequest, ANetApiResponse>.RunEnvironment =
				config.CimSandboxEnabled ?
				AuthorizeNet.Environment.SANDBOX :
				AuthorizeNet.Environment.PRODUCTION;
		}

		public static createCustomerProfileResponse CreateCustomerProfile(int customerId, string email, string profileDescription)
		{
			var customerProfile = AcceptJsServiceTools.CreateCustomerProfileType(customerId, email, profileDescription);
			var request = new createCustomerProfileRequest
			{
				profile = customerProfile,
				validationMode = validationModeEnum.none
			};

			var controller = new createCustomerProfileController(request);
			controller.Execute();

			return controller.GetApiResponse();
		}

		public static deleteCustomerProfileResponse DeleteProfile(string profileId)
		{
			var request = new deleteCustomerProfileRequest
			{
				customerProfileId = profileId
			};

			var controller = new deleteCustomerProfileController(request);
			controller.Execute();

			return controller.GetApiResponse();
		}

		public static createCustomerPaymentProfileResponse CreateCustomerPaymentProfile(string profileId, string dataDescriptor, string dataValue, customerAddressType address)
		{
			var paymentType = AcceptJsServiceTools.CreatePaymentType(dataDescriptor, dataValue);
			var paymentProfileType = AcceptJsServiceTools.CreatePaymentProfileType(address, paymentType);

			var paymentProfile = new customerPaymentProfileType
			{
				customerType = customerTypeEnum.individual,
				billTo = paymentProfileType.billTo,
				payment = paymentProfileType.payment
			};

			var request = new createCustomerPaymentProfileRequest
			{
				customerProfileId = profileId,
				paymentProfile = paymentProfile,
				validationMode = validationModeEnum.none
			};

			var controller = new createCustomerPaymentProfileController(request);
			controller.Execute();

			return controller.GetApiResponse();
		}

		public static getCustomerPaymentProfileResponse GetCustomerPaymentProfile(string profileId, string paymentProfileId)
		{
			var request = new getCustomerPaymentProfileRequest
			{
				customerProfileId = profileId,
				customerPaymentProfileId = paymentProfileId
			};

			var controller = new getCustomerPaymentProfileController(request);
			controller.Execute();

			return controller.GetApiResponse();
		}

		public static deleteCustomerPaymentProfileResponse DeleteCustomerPaymentProfile(string profileId, string paymentProfileId)
		{
			var request = new deleteCustomerPaymentProfileRequest
			{
				customerProfileId = profileId,
				customerPaymentProfileId = paymentProfileId
			};

			var controller = new deleteCustomerPaymentProfileController(request);
			controller.Execute();

			return controller.GetApiResponse();
		}
	}
}

