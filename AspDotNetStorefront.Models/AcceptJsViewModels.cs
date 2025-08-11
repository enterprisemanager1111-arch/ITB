// --------------------------------------------------------------------------------
// Copyright AspDotNetStorefront.com. All Rights Reserved.
// http://www.aspdotnetstorefront.com
// For details on this license please visit the product homepage at the URL above.
// THE ABOVE NOTICE MUST REMAIN INTACT. 
// --------------------------------------------------------------------------------
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using AspDotNetStorefront.Payment.Wallet;

namespace AspDotNetStorefront.Models
{
	public class AcceptJsPostViewModel
	{
		public string DataDescriptor { get; set; }
		public string DataValue { get; set; }
		public string Bin { get; set; }
		public string ExpirationDate { get; set; }
		public string LastFour { get; set; }
	}


	public class AcceptJsRecurringEditPostViewModel : AcceptJsPostViewModel
	{
		public int RecurringOrderId { get; set; }		
		public long SelectedPaymentProfileId { get; set; }		
	}

	public class AcceptJsWalletAddPostViewModel : AcceptJsPostViewModel
	{
		public int BillingAddressId { get; set; }
	}


	public class AcceptJsWalletEditPostViewModel : AcceptJsPostViewModel
	{
		public int BillingAddressId { get; set; }	
		public long PaymentProfileId { get; set; }
	}

	public class AcceptJsRecurringEditViewModel : AcceptJsViewModel
	{
		public int RecurringOrderId { get; set; }
		public long ActivePaymentProfileId { get; set; }
		public AddressDetailViewModel Address { get; set; }
		public IEnumerable<WalletPaymentType> WalletPaymentTypes { get; set; }

		public AcceptJsRecurringEditViewModel(
			string clientKey,
			string apiLoginId,
			string scriptUrlHostedForm,
			string scriptUrlOwnForm) :base(clientKey, apiLoginId, scriptUrlHostedForm, scriptUrlOwnForm)
		{
			
		}		
	}

	public class AcceptJsWalletAddViewModel : AcceptJsViewModel
	{
		[Display(Name = "account.aspx.97")]
		[Required(ErrorMessage = "Please Select A Billing Address")]
		public int BillingAddressId
		{ get; set; }

		public readonly SelectList BillingAddressSelectList;

		public AcceptJsWalletAddViewModel(
			string clientKey,
			string apiLoginId,
			string scriptUrlHostedForm,
			string scriptUrlOwnForm,
			SelectList billingAddressSelectList) : base(clientKey, apiLoginId, scriptUrlHostedForm, scriptUrlOwnForm)
		{
			BillingAddressSelectList = billingAddressSelectList;
		}
	}

	public class AcceptJsWalletEditViewModel : AcceptJsWalletAddViewModel
	{
		public readonly long PaymentProfileId;

		public AcceptJsWalletEditViewModel(
			string clientKey,
			string apiLoginId,
			string scriptUrlHostedForm,
			string scriptUrlOwnForm,			
			SelectList billingAddressSelectList,
			long paymentProfileId) : base(clientKey, apiLoginId, scriptUrlHostedForm, scriptUrlOwnForm, billingAddressSelectList)
		{
			PaymentProfileId = paymentProfileId;
		}
	}	

	public class AcceptJsViewModel
	{
		public string ClientKey { get; }
		public string ApiLoginId { get; }
		public string ScriptUrlHostedForm { get; }
		public string ScriptUrlOwnForm { get; }		

		public bool WalletsAreEnabled
		{ get; set; }

		public bool DisplayWalletCards
		{ get; set; }

		[Display(Name = "checkout.wallet.save")]
		public bool SaveToWallet
		{ get; set; }

		[Display(Name = "You have recurring orders that require your credit card info to be kept on file. If you uncheck this box, we will be unable to continue processing your recurring orders without contacting you for payment information.")]
		public bool IsRecurringFound
		{ get; set; }

		public AcceptJsViewModel(
			string clientKey,
			string apiLoginId,
			string scriptUrlHostedForm,
			string scriptUrlOwnForm)
		{
			ClientKey = clientKey;
			ApiLoginId = apiLoginId;
			ScriptUrlHostedForm = scriptUrlHostedForm;
			ScriptUrlOwnForm = scriptUrlOwnForm;
		}
	}

	public class AcceptJsCreditCardViewModel
	{
		public string Bin { get; set; }
		public string LastFour { get; set; }
		public string DataValue { get; set; }
		public string DataDescriptor { get; set; }
		public string ExpirationDate { get; set; }

		[Display(Name = "checkout.wallet.save")]
		public bool SaveToWallet
		{ get; set; }
	}

	public class AcceptJsEcheckViewModel
	{
		public AcceptJsViewModel AcceptJsViewModel { get; }
		public ECheckViewModel ECheckViewModel { get; }
		public CheckoutECheckViewModel CheckoutECheckViewModel { get; }
		public string DataValue { get; set; }
		public string DataDescriptor { get; set; }
		public SelectList AccountTypes { get; }
		public AcceptJsEcheckViewModel(
			AcceptJsViewModel acceptJsViewModel,
			ECheckViewModel eCheckViewModel,
			CheckoutECheckViewModel checkoutECheckViewModel,
			SelectList accountTypes)
		{
			AcceptJsViewModel = acceptJsViewModel;
			ECheckViewModel = eCheckViewModel;
			CheckoutECheckViewModel = checkoutECheckViewModel;
			AccountTypes = accountTypes;
		}
	}

	public class AcceptJsEcheckPostModel
	{
		public string DataValue { get; set; }
		public string DataDescriptor { get; set; }
		public string ECheckDisplayAccountNumberLastFour { get; set; }
		public string ECheckDisplayAccountType { get; set; }
	}
}
