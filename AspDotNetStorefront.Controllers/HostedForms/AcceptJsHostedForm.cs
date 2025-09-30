using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Mvc;
using AspDotNetStorefront.Caching.ObjectCaching;
using AspDotNetStorefront.Classes;
using AspDotNetStorefront.Models;
using AspDotNetStorefront.Payment.Wallet;
using AspDotNetStorefrontCore;

namespace AspDotNetStorefront.Controllers.HostedForms
{
	public class AcceptJsHostedForm : IPaymentGatewayHostedForm
	{
		const string SelectListValueField = "Value";
		const string SelectListDataField = "Text";

		AppConfigProvider AppConfigProvider;
		IWalletProvider WalletProvider;
		ICachedShoppingCartProvider CachedShoppingCartProvider;
		ISkinProvider SkinProvider;

		public AcceptJsHostedForm()
		{
			AppConfigProvider = DependencyResolver.Current.GetService<AppConfigProvider>();
			CachedShoppingCartProvider = DependencyResolver.Current.GetService<ICachedShoppingCartProvider>();
			WalletProvider = DependencyResolver.Current.GetService<IWalletProvider>();
			SkinProvider = DependencyResolver.Current.GetService<ISkinProvider>();
		}		

		public string GetRecurringOrderEditViewName()
		{
			const string AcceptJsHostedForm = nameof(AcceptJsHostedForm);
			return AcceptJsHostedForm;
		}

		public string GetWalletAddViewName()
		{
			const string AcceptJsAddHostedForm = nameof(AcceptJsAddHostedForm);
			return AcceptJsAddHostedForm;
		}

		public string GetWalletEditViewName()
		{
			const string AcceptJsEditHostedForm = nameof(AcceptJsEditHostedForm);
			return AcceptJsEditHostedForm;
		}

		public object GetWalletAddViewModel(Customer customer)
		{
			var billingAddressList = BuildBillingAddressesSelectList(customer.CustomerID);
			var model = BuildAcceptJsViewModel(customer);
			return new AcceptJsWalletAddViewModel(
				model.ClientKey,
				model.ApiLoginId,
				model.ScriptUrlHostedForm,
				model.ScriptUrlOwnForm,
				billingAddressList);
		}

		public object GetCheckoutViewModel(Customer customer)
		{
			return BuildAcceptJsViewModel(customer);
		}

		public object GetWalletEditViewModel(Customer customer, long paymentProfileId)
		{			
			return BuildAcceptJsWalletEditViewModel(customer, paymentProfileId);
		}		

		public object GetRecurringOrderViewModel(Customer customer, int orderId, AddressDetailViewModel addressViewModel)
		{
			return BuildAcceptJsViewModel(customer, orderId, addressViewModel);
		}

		AcceptJsWalletEditViewModel BuildAcceptJsWalletEditViewModel(Customer customer, long paymentProfileId)
		{
			var billingAddressList = BuildBillingAddressesSelectList(customer.CustomerID);			
			var model = BuildAcceptJsViewModel(customer);
			return new AcceptJsWalletEditViewModel(
				model.ClientKey,
				model.ApiLoginId,
				model.ScriptUrlHostedForm,
				model.ScriptUrlOwnForm,				
				billingAddressList,
				paymentProfileId);			
		}

		AcceptJsRecurringEditViewModel BuildAcceptJsViewModel(Customer customer, int orderId, AddressDetailViewModel addressViewModel)
		{
			var model = BuildAcceptJsViewModel(customer);			
			var paymentProfiles = WalletProvider.GetPaymentProfiles(customer);

			var pp = paymentProfiles
					.Select(profile => new WalletPaymentType
					{
						PaymentProfileId = profile.PaymentProfileId,
						CardType = profile.CardType,
						CardNumber = profile.CreditCardNumberMasked,
						ExpirationMonth = profile.ExpirationMonth,
						ExpirationYear = profile.ExpirationYear,
						CardImage = DependencyResolver.Current.GetService<UrlHelper>().Content(string.Format("~/skins/{0}/Images/{1}",
								SkinProvider.GetSkinNameById(customer.SkinID),
								DisplayTools.GetCardImage(string.Empty, profile.CardType)))
					});

			return new AcceptJsRecurringEditViewModel(model.ClientKey, model.ApiLoginId, model.ScriptUrlHostedForm, model.ScriptUrlOwnForm)
			{
				RecurringOrderId = orderId,
				Address = addressViewModel,
				ActivePaymentProfileId = Order.GetActivePaymentProfileId(orderId),
				WalletPaymentTypes = pp
			};
		}

		AcceptJsViewModel BuildAcceptJsViewModel(Customer customer)
		{
			var liveMode = AppLogic.AppConfigBool("UseLiveTransactions");

			var acceptJsModel = new AcceptJsRecurringEditViewModel(
				clientKey: liveMode
					? AppConfigProvider.GetAppConfigValue("AcceptJs.Live.ClientKey")
					: AppConfigProvider.GetAppConfigValue("AcceptJs.Test.ClientKey"),
				apiLoginId: liveMode
					? AppConfigProvider.GetAppConfigValue("AcceptJs.Live.ApiLoginId")
					: AppConfigProvider.GetAppConfigValue("AcceptJs.Test.ApiLoginId"),
				scriptUrlHostedForm: liveMode
					? AppConfigProvider.GetAppConfigValue("AcceptJs.Form.Hosted.Live.Url")
					: AppConfigProvider.GetAppConfigValue("AcceptJs.Form.Hosted.Test.Url"),
				scriptUrlOwnForm: liveMode
					? AppConfigProvider.GetAppConfigValue("AcceptJs.Form.Own.Live.Url")
					: AppConfigProvider.GetAppConfigValue("AcceptJs.Form.Own.Test.Url"));

			var walletsAreEnabled = customer.IsRegistered && WalletProvider.WalletsAreEnabled();
			var displayWalletCards = walletsAreEnabled && WalletProvider.GetPaymentProfiles(customer).Any();

			var qualifies = false;
			var cart = CachedShoppingCartProvider.Get(customer, CartTypeEnum.ShoppingCart, AppLogic.StoreID());
			foreach(var item in cart.CartItems)
			{
				if(item.VariantID != 0)
				{
					var RecurringIntervalType = DB.GetSqlN(@"
                        SELECT RecurringIntervalType as N
                        FROM ShoppingCart
                        WHERE ShoppingCartRecID = @ShoppingCartRecID",
						  new SqlParameter("ShoppingCartRecID", item.ShoppingCartRecordID));
					var RecurringCount = DB.GetSqlN(@"
                        SELECT COUNT(VariantID) as N
                        FROM ProductVariant
                        WHERE VariantID = @VariantId and IsRecurring=1",
						 new SqlParameter("VariantId", item.VariantID));
					if(RecurringCount != 0 && RecurringIntervalType > 1)
					{
						qualifies = true;
					}
				}
			}

			acceptJsModel.WalletsAreEnabled = walletsAreEnabled;
			acceptJsModel.DisplayWalletCards = displayWalletCards;
			acceptJsModel.IsRecurringFound = qualifies;
			acceptJsModel.SaveToWallet = qualifies;

			return acceptJsModel;
		}

		SelectList BuildBillingAddressesSelectList(int customerId, string selectedValue = null)
		{
			var selectListItems = new List<SelectListItem>();
			selectListItems.Add(new SelectListItem()
			{
				Text="== Select Billing Address =="
			});

			using(var connection = new SqlConnection(DB.GetDBConn()))
			{
				connection.Open();

				var query = @"select AddressID, Address1, City, State, Zip, Country
							from Address
							where CustomerID = @customerId
								and (OffsiteSource = '' or OffsiteSource is null)
								and Deleted = 0";

				using(var reader = DB.GetRS(query, connection, new SqlParameter("@customerId", customerId)))
					while(reader.Read())
						selectListItems.Add(new SelectListItem
						{
							Value = reader["AddressID"].ToString(),
							Text = string.Format("{0}, {1}, {2} {3} {4}",
									reader["Address1"],
									reader["City"],
									reader["State"],
									reader["Zip"],
									reader["Country"])
						});
			}

			return new SelectList(
				items: selectListItems,
				dataValueField: SelectListValueField,
				dataTextField: SelectListDataField,
				selectedValue: selectedValue);
		}

		
	}
}
