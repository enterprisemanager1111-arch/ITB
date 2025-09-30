using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using AspDotNetStorefrontCore;
using GatewayAcceptJs;
using GatewayAuthorizeNet;

namespace AspDotNetStorefront.Payment.Wallet
{
	public class AcceptJsWalletProvider : IWalletProvider
	{
		public bool WalletsAreEnabled()
		{
			var AppConfigProvider = DependencyResolver.Current.GetService<AppConfigProvider>();
			return new AspDotNetStorefrontGateways.Processors.AcceptJsConfigurationProvider(AppConfigProvider).IsCimEnabled;
		}

		public long GetProfileId(Customer customer)
		{
			return DataUtility.GetProfileId(customer.CustomerID);
		}

		public PaymentProfile GetPaymentProfile(Customer customer, long paymentProfileId)
		{
			var paymentProfileWrapper = DataUtility
				.GetPaymentProfileWrapper(customer.CustomerID, customer.EMail, paymentProfileId);

			if(null == paymentProfileWrapper) { return null; }

			return new PaymentProfile(
				customerId: (int)paymentProfileWrapper.CustomerId,
				email: customer.EMail,
				profileId: paymentProfileWrapper.ProfileId,
				paymentProfileId: paymentProfileId,
				creditCardNumberMasked: paymentProfileWrapper.CreditCardNumberMasked,
				cardType: paymentProfileWrapper.CardType,
				expirationMonth: paymentProfileWrapper.ExpirationMonth,
				expirationYear: paymentProfileWrapper.ExpirationYear);
		}

		public IEnumerable<PaymentProfile> GetPaymentProfiles(Customer customer)
		{
			return DataUtility
				.GetPaymentProfiles(customer.CustomerID, customer.EMail)
				.Select(paymentProfileWrapper => GetPaymentProfile(customer, paymentProfileWrapper.ProfileId));
		}

		public long CreateProfile(Customer customer)
		{
			string errorMessage;
			var profileManager = AcceptJsProfileManager.CreateProfile(
					customerId: customer.CustomerID,
					email: customer.EMail,
					errorMessage: out errorMessage);

			if(!string.IsNullOrEmpty(errorMessage))
				throw new WalletException(errorMessage);

			DataUtility.SaveProfileId(customer.CustomerID, profileManager.ProfileIdLong);

			return profileManager.ProfileIdLong;
		}

		public string CreatePaymentProfileFromOpaqueData(Customer customer, Address billingAddress, string dataDescriptor, string dataValue, string bin, string last4, DateTime expirationDate)
		{
			var profileId = GetProfileId(customer);
			if(profileId == 0)
				profileId = CreateProfile(customer);

			var profileManager = new AcceptJsProfileManager(
				customerId: customer.CustomerID,
				email: customer.EMail,
				profileId: profileId.ToString());			

			var paymentProfile = profileManager.CreatePaymentProfile(
				address: billingAddress, 
				dataDescriptor: dataDescriptor, 
				dataValue: dataValue
			);

			if(!string.IsNullOrEmpty(paymentProfile.ErrorCode))
				throw new WalletException(paymentProfile.ErrorMessage);

			//cardType is the first 6 digits of bin which is enough to get type
			string cardTypeDetected = ProcessTools.DetectCreditCardType(bin) ?? string.Empty;			

			DataUtility.SavePaymentProfile(
				customerid: customer.CustomerID,
				addressId: billingAddress.AddressID,
				paymentProfileId: paymentProfile.PaymentProfileIdLong,
				expirationMonth: expirationDate.Month.ToString(),
				expirationYear: expirationDate.Year.ToString(),
				cardType: cardTypeDetected,
				last4: last4);

			return paymentProfile.PaymentProfileId;
		}

		public string CreatePaymentProfileFromRawData(Customer customer, Address billingAddress, string cardNumber, string cvv, DateTime expirationDate)
		{
			var profileId = GetProfileId(customer);
			if(profileId == 0)
				profileId = CreateProfile(customer);

			var profileManager = new AcceptJsProfileManager(
				customerId: customer.CustomerID,
				email: customer.EMail,
				profileId: profileId.ToString());

			var paymentProfile = profileManager.CreatePaymentProfileFromRawCard(
				billingAddress: billingAddress,
				cardNumber: cardNumber,
				cvv: cvv,
				expDate:expirationDate.ToString("yyyy-MM")
			);

			if(!paymentProfile.Success || !string.IsNullOrEmpty(paymentProfile.ErrorCode))
				throw new WalletException(paymentProfile.ErrorMessage);

			//cardType is the first 6 digits of bin which is enough to get type
			string cardTypeDetected = ProcessTools.DetectCreditCardType(cardNumber) ?? string.Empty;

			DataUtility.SavePaymentProfile(
				customerid: customer.CustomerID,
				addressId: billingAddress.AddressID,
				paymentProfileId: paymentProfile.PaymentProfileIdLong,
				expirationMonth: expirationDate.Month.ToString(),
				expirationYear: expirationDate.Year.ToString(),
				cardType: cardTypeDetected,
				last4: cardNumber.Substring(cardNumber.Length - 4, 4));

			return paymentProfile.PaymentProfileId;
		}

		public void CreatePaymentProfile(Customer customer, Address billingAddress, string cardType, string number, string cvv, DateTime expirationDate)
		{
			throw new NotImplementedException();
		}

		public bool DeletePaymentProfile(Customer customer, long paymentProfileId, out string message)
		{
			message = string.Empty;

			var profileId = GetProfileId(customer);			

			var profileManager = new AcceptJsProfileManager(
				customerId: customer.CustomerID,
				email: customer.EMail,
				profileId: profileId.ToString());

			if(profileManager == null)
			{
				message = "Could Not Find Profile";
				return false;
			}				

			bool success = profileManager.DeletePaymentProfile(paymentProfileId.ToString(), out message);
			if(!success)
			{
				return false;
			}

			DataUtility.DeletePaymentProfile(customer.CustomerID, paymentProfileId);
			return true;
		}

		public bool CustomerOwnsPaymentProfile(Customer customer, long paymentProfileId)
		{
			return GetPaymentProfiles(customer).Any(x => x.PaymentProfileId == paymentProfileId);
		}

		public bool UpdatePaymentProfile(Customer customer, Address billingAddress, long paymentProfileId, string dataDescriptor, string dataValue, out string errorMessage)
		{
			errorMessage = string.Empty;
			var profileId = GetProfileId(customer);

			//just checking that this profile belongs to the customer
			var paymentProfile = DataUtility.GetPaymentProfile(customer.CustomerID, paymentProfileId);
			if(null == paymentProfile || paymentProfile.AuthorizeNetProfileId <= 0)
			{
				errorMessage = "Payment Profile Not Found";
				return false;
			}

			var profileManager = new AcceptJsProfileManager(
				customerId: customer.CustomerID,
				email: customer.EMail,
				profileId: profileId.ToString());

			if(profileManager == null)
			{
				errorMessage = "Profile Manage Could Not Be Found";
				return false;
			}

			return profileManager.UpdatePaymentProfile(paymentProfileId.ToString(), billingAddress, dataDescriptor, dataValue, out errorMessage);
		}


		public bool UpdatePaymentProfile(Customer customer, long paymentProfileId, Address billingAddress, out string errorMessage)
		{
			errorMessage = string.Empty;
			var profileId = GetProfileId(customer);

			//just checking that this profile belongs to the customer
			var paymentProfile = DataUtility.GetPaymentProfile(customer.CustomerID, paymentProfileId);
			if(null == paymentProfile || paymentProfile.AuthorizeNetProfileId <= 0)
			{
				errorMessage = "Payment Profile Not Found";
				return false;
			}

			var profileManager = new AcceptJsProfileManager(
				customerId: customer.CustomerID,
				email: customer.EMail,
				profileId: profileId.ToString());

			if(profileManager == null)
			{
				errorMessage = "Profile Manage Could Not Be Found";
				return false;
			}

			return profileManager.UpdatePaymentProfile(paymentProfileId.ToString(), billingAddress, out errorMessage);
		}

		public bool UpdatePaymentProfile(Customer customer, long paymentProfileId, string dataDescriptor, string dataValue, out string errorMessage)
		{
			errorMessage = string.Empty;
			var profileId = GetProfileId(customer);

			//just checking that this profile belongs to the customer
			var paymentProfile = DataUtility.GetPaymentProfile(customer.CustomerID, paymentProfileId);
			if(null == paymentProfile || paymentProfile.AuthorizeNetProfileId <= 0)
			{
				errorMessage = "Payment Profile Not Found";
				return false;
			}

			var profileManager = new AcceptJsProfileManager(
				customerId: customer.CustomerID,
				email: customer.EMail,
				profileId: profileId.ToString());

			if(profileManager == null)
			{
				errorMessage = "Profile Manage Could Not Be Found";
				return false;
			}

			return profileManager.UpdatePaymentProfile(paymentProfileId.ToString(), dataDescriptor, dataValue, out errorMessage);
		}
	}
}
