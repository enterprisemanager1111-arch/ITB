using System;
using System.Text.RegularExpressions;
using AspDotNetStorefrontCore;
using AuthorizeNet.Api.Contracts.V1;

namespace GatewayAcceptJs
{
	public class AcceptJsProfileManager
	{
		public string ProfileId { get; protected set; }

		public long ProfileIdLong
		{
			get
			{
				if(long.TryParse(ProfileId, out var parsedId))
				{
					return parsedId;
				}
				return 0;
			}
		}

		public int CustomerId { get; protected set; }
		public string Email { get; protected set; }

		public validationModeEnum ValidationMode
		{ get { return AspDotNetStorefrontCore.AppLogic.AppConfigBool("AcceptJs.CIM.UseSandbox") ? validationModeEnum.testMode : validationModeEnum.liveMode; } }


		public AcceptJsProfileManager(int customerId, string email, string profileId)
		{
			if(!IsValidAuthorizeNetId(profileId))
				throw new ArgumentException("Profile ID is empty");

			this.Email = email;
			this.CustomerId = customerId;
			this.ProfileId = profileId;
		}

		//Profile Ids are strings not integers, but they will only contain numerical digits
		public static bool IsValidAuthorizeNetId(string id)
		{
			if(string.IsNullOrWhiteSpace(id))
			{
				return false;
			}

			// Check if it contains only numerical-digits
			return Regex.IsMatch(id, @"^\d+$");
		}

		public static AcceptJsProfileManager CreateProfile(int customerId, string email, out string errorMessage)
		{
			errorMessage = string.Empty;

			string profileDescription = GetProfileDescription(storeName: string.Empty);			

			var response = AcceptJsApiExecutor.CreateCustomerProfile(customerId, email, profileDescription);			

			AcceptJsProfileManager profile = null;

			//If we have a duplicate customer record try to delete it and re-create
			//This should solve issues caused by auth.net accounts being switched for the site
			if(response.messages.resultCode == messageTypeEnum.Error && response.messages.message[0].code.ToUpper() == "E00039")
			{
				//if we have a duplicate account try to get the account profile from the error message
				string[] strAry = response.messages.message[0].text.Split(' ');
				foreach(string str in strAry)
				{
					if(!string.IsNullOrWhiteSpace(str))
					{
						SysLog.LogMessage(str, str, MessageTypeEnum.DatabaseException, MessageSeverityEnum.Error);
						//if we have an existing profile then delete it and start over						
						var deleteResponse = AcceptJsApiExecutor.DeleteProfile(str);
						if(null != deleteResponse?.messages && deleteResponse.messages.resultCode == messageTypeEnum.Ok)
							response = AcceptJsApiExecutor.CreateCustomerProfile(customerId, email, profileDescription);
					}
				}
			}

			if(response.messages.resultCode == messageTypeEnum.Ok)
				profile = new AcceptJsProfileManager(customerId, email, response.customerProfileId);
			else if(response.messages.resultCode == messageTypeEnum.Error)
				errorMessage = response.messages.message[0].text;

			return profile;
		}

		public AcceptJsCimResponse CreatePaymentProfile(Address address, string dataDescriptor, string dataValue)
		{
			customerAddressType ctAddress = ConvertAspAddress(address);
			var response = AcceptJsApiExecutor.CreateCustomerPaymentProfile(this.ProfileId, dataDescriptor, dataValue, ctAddress);

			var cimResponse = AcceptJsServiceTools.ParseDirectResponse(response.validationDirectResponse);
			if(response.messages.resultCode == messageTypeEnum.Error)
			{
				cimResponse.ErrorMessage = response.messages.message[0].text;
				cimResponse.ErrorCode = response.messages.message[0].code;
				cimResponse.Success = false;
			}
			cimResponse.PaymentProfileId = response.customerPaymentProfileId;
			return cimResponse;
		}

		public AcceptJsCimResponse CreatePaymentProfileFromRawCard(Address billingAddress, string cardNumber, string cvv, string expDate)
		{
			string cardExpDate = string.Format("{0}-{1}", billingAddress.CardExpirationYear, billingAddress.CardExpirationMonth.PadLeft(2, '0'));
			customerAddressType ctAddress = ConvertAspAddress(billingAddress);
			creditCardType creditCardType = new creditCardType()
			{
				cardNumber = cardNumber,
				cardCode = string.IsNullOrWhiteSpace(cvv) ? null : cvv,
				expirationDate = cardExpDate
			};

			var response = AcceptJsApiExecutor.CreateCustomerPaymentProfileFromRawCard(this.ProfileId, creditCardType, ctAddress);

			var cimResponse = AcceptJsServiceTools.ParseDirectResponse(response.validationDirectResponse);
			if(response.messages.resultCode == messageTypeEnum.Error)
			{
				cimResponse.ErrorMessage = response.messages.message[0].text;
				cimResponse.ErrorCode = response.messages.message[0].code;
				cimResponse.Success = false;
			}
			cimResponse.PaymentProfileId = response.customerPaymentProfileId;
			return cimResponse;
		}

		public customerPaymentProfileMaskedType GetPaymentProfile(string paymentProfileId)
		{
			var response = AcceptJsApiExecutor.GetCustomerPaymentProfile(this.ProfileId, paymentProfileId);
			
			if(response.messages.resultCode == messageTypeEnum.Error)
				return null;

			return response.paymentProfile;
		}

		/// <summary>
		/// Update both card and billing info
		/// </summary>
		/// <param name="paymentProfileId"></param>
		/// <param name="billingAddress"></param>
		/// <param name="dataDescriptor"></param>
		/// <param name="dataValue"></param>
		/// <param name="errorMessage"></param>
		/// <returns></returns>
		public bool UpdatePaymentProfile(string paymentProfileId, Address billingAddress, string dataDescriptor, string dataValue, out string errorMessage)
		{
			errorMessage = string.Empty;

			customerAddressType billTo = ConvertAspAddress(billingAddress);
			var response = AcceptJsApiExecutor.UpdatePaymentProfile(this.ProfileId, paymentProfileId, billTo, dataDescriptor, dataValue);

			if(response.messages.resultCode == messageTypeEnum.Error)
			{
				errorMessage = response.messages.message[0].text;
				return false;
			}

			return true;
		}

		/// <summary>
		/// Update just the billing info
		/// </summary>
		/// <param name="paymentProfileId"></param>
		/// <param name="billingAddress"></param>
		/// <param name="errorMessage"></param>
		/// <returns></returns>
		public bool UpdatePaymentProfile(string paymentProfileId, Address billingAddress, out string errorMessage)
		{
			errorMessage = string.Empty;

			customerAddressType billTo = ConvertAspAddress(billingAddress);
			var response = AcceptJsApiExecutor.UpdatePaymentProfileAddressInfo(this.ProfileId, paymentProfileId, billTo);

			if(response.messages.resultCode == messageTypeEnum.Error)
			{
				errorMessage = response.messages.message[0].text;
				return false;
			}

			return true;
		}

		/// <summary>
		/// Update just the card info
		/// </summary>
		/// <param name="paymentProfileId"></param>
		/// <param name="dataDescriptor"></param>
		/// <param name="dataValue"></param>
		/// <param name="errorMessage"></param>
		/// <returns></returns>
		public bool UpdatePaymentProfile(string paymentProfileId, string dataDescriptor, string dataValue, out string errorMessage)
		{
			errorMessage = string.Empty;

			var response = AcceptJsApiExecutor.UpdatePaymentProfileCardInfo(this.ProfileId, paymentProfileId, dataDescriptor, dataValue);

			if(response.messages.resultCode == messageTypeEnum.Error)
			{
				errorMessage = response.messages.message[0].text;
				return false;
			}				

			return true;
		}

		public bool DeletePaymentProfile(string paymentProfileId, out string message)
		{
			message = string.Empty;
			var response = AcceptJsApiExecutor.DeleteCustomerPaymentProfile(this.ProfileId, paymentProfileId);
			if(response.messages.resultCode != messageTypeEnum.Ok)
			{
				message = response.messages.message[0].text;
				return false;
			}
			return true;
		}

		public static string GetProfileDescription(string storeName)
		{
			storeName = string.IsNullOrWhiteSpace(storeName)
				? AspDotNetStorefrontCore.AppLogic.AppConfig("StoreName")
				: storeName;

			return String.Format("{0} CIM Profile", storeName);
		}

		private customerAddressType ConvertAspAddress(Address address)
		{
			return new customerAddressType()
			{
				address = address.Address1,
				city = address.City,
				company = address.Company,
				country = address.Country,
				faxNumber = address.Fax,
				firstName = address.FirstName,
				lastName = address.LastName,
				phoneNumber = address.Phone,
				state = address.State,
				zip = address.Zip
			};
		}
	}
}
