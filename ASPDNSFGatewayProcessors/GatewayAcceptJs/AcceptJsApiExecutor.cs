using AuthorizeNet.Api.Contracts.V1;
using AuthorizeNet.Api.Controllers;
using AuthorizeNet.Api.Controllers.Bases;
using AspDotNetStorefrontGateways.Processors;
using Newtonsoft.Json;
using System;

namespace GatewayAcceptJs
{
	//There is a possible scenario with this where you may get a duplicate transaction error.
	//this is due to auth.net duplicate window setting.  The default is 120 seconds
	//If you submit a transaction with the same amount, credit card number, and merchant
	//account, within 120 seconds (2 minutes) of a previous transaction, Authorize.Net may
	//reject it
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

			var paymentProfile = new customerPaymentProfileType
			{
				customerType = customerTypeEnum.individual,
				billTo = address,
				payment = paymentType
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

		public static createTransactionResponse ChargePaymentProfile(int orderNumber, int customerId, decimal orderTotal, string customerProfileId, string paymentProfileId, transactionTypeEnum transactionMode, out string transactionCommand)
		{
			//create a customer payment profile
			customerProfilePaymentType profileToCharge = new customerProfilePaymentType();
			profileToCharge.customerProfileId = customerProfileId;
			profileToCharge.paymentProfile = new paymentProfile { paymentProfileId = paymentProfileId };
			
			var transactionRequest = new transactionRequestType
			{
				transactionType = transactionMode.ToString(),
				amount = orderTotal,
				profile = profileToCharge,
				order = new orderType
				{
					invoiceNumber = orderNumber.ToString()
				}
			};

			try
			{
				transactionCommand = JsonConvert.SerializeObject(transactionRequest);
			}
			catch
			{
				transactionCommand = string.Empty;
			}

			var request = new createTransactionRequest { transactionRequest = transactionRequest };

			// instantiate the collector that will call the service
			var controller = new createTransactionController(request);
			controller.Execute();

			// get the response from the service (errors contained if any)
			return controller.GetApiResponse();
		}

		public static updateCustomerPaymentProfileResponse UpdatePaymentProfileAddressInfo(string customerProfileId, string paymentProfileId, customerAddressType billingAddress)
		{
			var request = new updateCustomerPaymentProfileRequest
			{
				customerProfileId = customerProfileId,
				paymentProfile = new customerPaymentProfileExType
				{
					customerPaymentProfileId = paymentProfileId,
					billTo = billingAddress
				},
				validationMode = validationModeEnum.none
			};

			var controller = new updateCustomerPaymentProfileController(request);
			controller.Execute();

			return controller.GetApiResponse();
		}

		public static updateCustomerPaymentProfileResponse UpdatePaymentProfileCardInfo(string customerProfileId, string paymentProfileId, string dataDescriptor, string dataValue)
		{
			var request = new updateCustomerPaymentProfileRequest
			{
				customerProfileId = customerProfileId,
				paymentProfile = new customerPaymentProfileExType
				{
					customerPaymentProfileId = paymentProfileId,
					payment = new paymentType
					{
						Item = new opaqueDataType
						{
							dataDescriptor = dataDescriptor,
							dataValue = dataValue
						}
					}
				},
				validationMode = validationModeEnum.none
			};

			var controller = new updateCustomerPaymentProfileController(request);
			controller.Execute();

			return controller.GetApiResponse();
		}

		public static updateCustomerPaymentProfileResponse UpdatePaymentProfile(string customerProfileId, string paymentProfileId, customerAddressType billingAddress, string dataDescriptor, string dataValue)
		{
			var request = new updateCustomerPaymentProfileRequest
			{
				customerProfileId = customerProfileId,
				paymentProfile = new customerPaymentProfileExType
				{
					customerPaymentProfileId = paymentProfileId,
					billTo = billingAddress,
					payment = new paymentType
					{
						Item = new opaqueDataType
						{
							dataDescriptor = dataDescriptor,
							dataValue = dataValue
						}
					}
				},
				validationMode = validationModeEnum.none
			};

			var controller = new updateCustomerPaymentProfileController(request);
			controller.Execute();

			return controller.GetApiResponse();
		}

		public static createTransactionResponse ChargeCreditCardRaw(creditCardType creditCardType, decimal amount, string orderNumber, transactionTypeEnum transactionMode, customerAddressType billingAddress, out string transactionCommand)
		{
			var transactionRequest = new transactionRequestType
			{
				transactionType = transactionMode.ToString(), 
				amount = amount,				
				order = new orderType
				{
					invoiceNumber = orderNumber
				}
			};

			try
			{
				transactionCommand = JsonConvert.SerializeObject(transactionRequest);
			}
			catch(Exception e)
			{
				transactionCommand = string.Empty;
			}

			//setting these after so the data doesn't end up in request logs
			transactionRequest.payment = new paymentType { Item = creditCardType };
			transactionRequest.billTo = billingAddress;

			var request = new createTransactionRequest
			{
				transactionRequest = transactionRequest
			};

			// Execute request
			var controller = new createTransactionController(request);
			controller.Execute();		

			var apiResponse = controller.GetApiResponse();
			if(!ControllerExecuteIsValid(apiResponse, controller, out string errorMessage))
			{
				throw new Exception(errorMessage);
			}

			return apiResponse;
		}
		
		public static bool ControllerExecuteIsValid<TQ, TS>(TS apiResponse, ApiOperationBase<TQ, TS> controller, out string errorMessage)
			where TQ : ANetApiRequest
			where TS : ANetApiResponse
		{
			errorMessage = string.Empty;

			try
			{
				//no response from auth.net
				if(null == apiResponse)
				{
					//try to get error details
					var errorResponse = controller.GetErrorResponse();
					if(errorResponse != null && errorResponse.messages?.message?.Length > 0)
					{
						var error = errorResponse.messages.message[0];
						errorMessage = $"Null API response. Error Code: {error.code}, Message: {error.text}";
						return false;
					}

					errorMessage = "Null API response from Authorize.Net and no error details available.";
					return false;
				}

				//valid response
				return true;
			}
			catch(Exception ex)
			{
				errorMessage = $"Exception during controller execution: {ex.Message}";				
			}

			return false;
		}

	}
}

