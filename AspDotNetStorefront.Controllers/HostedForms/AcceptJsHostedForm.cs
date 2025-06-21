using System.Data.SqlClient;
using System.Linq;
using System.Web.Mvc;
using AspDotNetStorefront.Caching.ObjectCaching;
using AspDotNetStorefront.Models;
using AspDotNetStorefront.Payment.Wallet;
using AspDotNetStorefrontCore;

namespace AspDotNetStorefront.Controllers.HostedForms
{
	public class AcceptJsHostedForm : IPaymentGatewayHostedForm
	{
		AppConfigProvider AppConfigProvider;
		IWalletProvider WalletProvider;
		ICachedShoppingCartProvider CachedShoppingCartProvider;

		public AcceptJsHostedForm()
		{
			AppConfigProvider = DependencyResolver.Current.GetService<AppConfigProvider>();
			CachedShoppingCartProvider = DependencyResolver.Current.GetService<ICachedShoppingCartProvider>();
			WalletProvider = DependencyResolver.Current.GetService<IWalletProvider>();
		}		

		public string GetRecurringOrderEditViewName()
		{
			const string AcceptJsHostedForm = nameof(AcceptJsHostedForm);
			return AcceptJsHostedForm;
		}

		public object GetCheckoutViewModel(Customer customer)
		{
			return BuildAcceptJsViewModel(customer);
		}

		public object GetRecurringOrderViewModel(Customer customer, int orderId, AddressDetailViewModel addressDetailViewModel)
		{
			return BuildAcceptJsViewModel(customer, orderId, addressDetailViewModel);
		}

		AcceptJsRecurringViewModel BuildAcceptJsViewModel(Customer customer, int orderId, AddressDetailViewModel addressDetailViewModel)
		{
			var model = BuildAcceptJsViewModel(customer);
			model.RecurringOrderId = orderId;
			model.Address = addressDetailViewModel;
			
			return model;
		}

		AcceptJsRecurringViewModel BuildAcceptJsViewModel(Customer customer)
		{
			var liveMode = AppLogic.AppConfigBool("UseLiveTransactions");

			var acceptJsModel = new AcceptJsRecurringViewModel(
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
		
	}
}
