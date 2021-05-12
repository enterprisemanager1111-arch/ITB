
#define VERSION_SF_10_01

#if (VERSION_SF_09_51 || VERSION_SF_10_00 || VERSION_SF_10_01 || VERSION_SF_10_02 || VERSION_SF_10_03 || VERSION_SF_10_04 || VERSION_SF_10_05 || VERSION_SF_10_06 || VERSION_SF_10_07 || VERSION_SF_10_08 || VERSION_SF_10_09 || VERSION_SF_10_10 || VERSION_SF_10_11 || VERSION_SF_10_12 || VERSION_SF_10_13 || VERSION_SF_10_14 || VERSION_SF_10_15)
using AspDotNetStorefrontCore;
#else
using AspDotNetStorefront.Core;
#endif

using Moco.ActiveCampaign.ApiWrapper.Entities;
using Moco.ActiveCampaign.ApiWrapper.Entities.Automations;
using Moco.ActiveCampaign.ApiWrapper.Entities.Contacts;
using Moco.ActiveCampaign.ApiWrapper.Entities.DeepDataIntegrations;
using Moco.ActiveCampaign.ApiWrapper.Entities.Users;
using Moco.ActiveCampaign.ApiWrapper.Interfaces;
using Moco.ActiveCampaign.ApiWrapper.Services.Automations;
using Moco.ActiveCampaign.ApiWrapper.Services.Contacts;
using Moco.ActiveCampaign.ApiWrapper.Services.DeepDataIntegrations;
using Moco.Log;

using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Linq;

using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Reflection;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
#if (!VERSION_SF_09_51)
using System.Web.Mvc;
using System.ComponentModel;
using System.Diagnostics;
using System.Net.Http;
#endif
using System.Web.UI;
using System.Xml;

namespace Moco.ActiveCampaign.Prefix
{

	public partial class ActiveCampaignPage : Page
	{

		#region VARIABLES

		#region CONSTANTS

		protected const string APPCONFIG_ACTIVECAMPAIGN_ACCOUNTNAME_NAME = "moco.activecampaign.account.name";
		protected const string APPCONFIG_ACTIVECAMPAIGN_API_NAME = "moco.activecampaign.apikey";
		protected const string APPCONFIG_ACTIVECAMPAIGN_DEFAULTLISTID_NAME = "moco.activecampaign.default.listid";
		protected const string APPCONFIG_ACTIVECAMPAIGN_URL_VERSION2_NAME = "moco.activecampaign.url.version2";
		protected const string APPCONFIG_ACTIVECAMPAIGN_URL_VERSION3_NAME = "moco.activecampaign.url.version3";
		protected const string APPCONFIG_ACTIVECAMPAIGN_CONNECTIONID_NAME = "moco.activecampaign.connectionid";
		protected const string APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_ENABLE_NAME = "moco.activecampaign.sitetracking.enable";
		protected const string APPCONFIG_ACTIVECAMPAIGN_EVENTS_URL_NAME = "moco.activecampaign.events.url.";
		protected const string APPCONFIG_ACTIVECAMPAIGN_EVENTS_XMLPACKAGE_NAME = "moco.activecampaign.events.xml.";
		protected const string APPCONFIG_ACTIVECAMPAIGN_LOG_GRAY_FACILITY_NAME = "moco.activecampaign.log.gray.facility.name";
		protected const string APPCONFIG_ACTIVECAMPAIGN_LOG_GRAY_URL_NAME = "moco.activecampaign.log.gray.url.name";
		protected const string APPCONFIG_ACTIVECAMPAIGN_DISABLE_UPDATECUSTOMER_UPDATEECONSHOPPINGCART_NAME = "moco.activecampaign.disable.updatecustomer.updateeconshoppingcart";
		protected const string APPCONFIG_GROUPNAME = "activecampaign";
		protected const string APPCONFIG_ACTIVECAMPAIGN_API_DESCRIPTION = "ActiveCampaign ApiKey";
		protected const string APPCONFIG_ACTIVECAMPAIGN_API_TYPE = "string";
		protected const string APPCONFIG_ACTIVECAMPAIGN_ACCOUNTNAME_DESCRIPTION = "ActiveCampaign AccountName";
		protected const string APPCONFIG_ACTIVECAMPAIGN_ACCOUNTNAME_TYPE = "string";
		protected const string APPCONFIG_ACTIVECAMPAIGN_DEFAULTLISTID_DESCRIPTION = "ActiveCampaign Default ListId";
		protected const string APPCONFIG_ACTIVECAMPAIGN_DEFAULTLISTID_TYPE = "string";
		protected const string APPCONFIG_ACTIVECAMPAIGN_URL_VERSION2_DESCRIPTION = "ActiveCampaign Url Version 2";
		protected const string APPCONFIG_ACTIVECAMPAIGN_URL_VERSION2_TYPE = "string";
		protected const string APPCONFIG_ACTIVECAMPAIGN_URL_VERSION3_DESCRIPTION = "ActiveCampaign Url Version 3";
		protected const string APPCONFIG_ACTIVECAMPAIGN_URL_VERSION3_TYPE = "string";
		protected const string APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_ENABLE_DESCRIPTION = "ActiveCampaign Site Tracking Enable";
		protected const string APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_ENABLE_TYPE = "boolean";
		protected const string APPCONFIG_ACTIVECAMPAIGN_DISABLE_UPDATECUSTOMER_UPDATEECONSHOPPINGCART_DESCRIPTION = "ActiveCampaign Disable UpdateCustomer's UpdateEconShoppingCart";
		protected const string APPCONFIG_ACTIVECAMPAIGN_DISABLE_UPDATECUSTOMER_UPDATEECONSHOPPINGCART_TYPE = "boolean";
		protected const string APPCONFIG_ACTIVECAMPAIGN_CONNECTIONID_DESCRIPTION = "ActiveCampaign ConnectionId";
		protected const string APPCONFIG_ACTIVECAMPAIGN_CONNECTIONID_TYPE = "int";
		protected const string APPCONFIG_ACTIVECAMPAIGN_LOG_GRAY_FACILITY_DESCRIPTION = "Moco Gray Log Facility Name, leave blank if dont want to use moco's gray log";
		protected const string APPCONFIG_ACTIVECAMPAIGN_LOG_GRAY_FACILITY_TYPE = "string";
		protected const string APPCONFIG_ACTIVECAMPAIGN_LOG_GRAY_FACILITY_VALUE = "active_campaign";
		protected const string APPCONFIG_ACTIVECAMPAIGN_LOG_GRAY_URL_DESCRIPTION = "Moco Gray Log Facility Name, leave blank if dont want to use moco's gray log";
		protected const string APPCONFIG_ACTIVECAMPAIGN_LOG_GRAY_URL_TYPE = "string";
		protected const string APPCONFIG_ACTIVECAMPAIGN_LOG_GRAY_URL_VALUE = "http://log.moco.biz:12202/gelf";
		protected const string APPCONFIG_ACTIVECAMPAIGN_DISABLE_GRAYLOG_NAME = "moco.activecampaign.disable.graylog";
		protected const string APPCONFIG_ACTIVECAMPAIGN_DISABLE_ACTIVECAMPAIGN_NAME = "moco.activecampaign.disable.activecampaign";
		protected const string APPCONFIG_ACTIVECAMPAIGN_DISABLE_ACTIVECAMPAIGN_DEEPDATA_NAME = "moco.activecampaign.disable.activecampaign.deepdata";
		protected const string APPCONFIG_ACTIVECAMPAIGN_DISABLE_ACTIVECAMPAIGN_CUSTOMER_NAME = "moco.activecampaign.disable.activecampaign.customer";
		protected const string APPCONFIG_ACTIVECAMPAIGN_USE_STOREFRONT_ORDERS_NAME = "moco.activecampaign.use.storefront.orders";
		protected const string APPCONFIG_ACTIVECAMPAIGN_USE_STOREFRONT_CUSTOMERS_NAME = "moco.activecampaign.use.storefront.customers";
		protected const string APPCONFIG_ACTIVECAMPAIGN_ECONORDER_CLEARAFTER_DAYS_NAME = "moco.activecampaign.econorder.clearafter.days";
		protected const string APPCONFIG_ACTIVECAMPAIGN_DISABLE_GRAYLOG_DESCRIPTION = "Disable graylog";
		protected const string APPCONFIG_ACTIVECAMPAIGN_DISABLE_ACTIVECAMPAIGN_DESCRIPTION = "Disable Active Campaign from working";
		protected const string APPCONFIG_ACTIVECAMPAIGN_DISABLE_ACTIVECAMPAIGN_DEEPDATA_DESCRIPTION = "Disable Active Campaigns DeepData";
		protected const string APPCONFIG_ACTIVECAMPAIGN_DISABLE_ACTIVECAMPAIGN_CUSTOMER_DESCRIPTION = "Disable Active Campaigns Customers";
		protected const string APPCONFIG_ACTIVECAMPAIGN_USE_STOREFRONT_ORDERS_DESCRIPTION = "Use StoreFront's Order Object Instead of reading directly from database";
		protected const string APPCONFIG_ACTIVECAMPAIGN_USE_STOREFRONT_CUSTOMERS_DESCRIPTION = "Use StoreFront's Customer Object Instead of reading directly from database";
		protected const string APPCONFIG_ACTIVECAMPAIGN_ECONORDER_CLEARAFTER_DAYS_DESCRIPTION = "Remove someone deep data's order after certain number of days";
		protected const string APPCONFIG_ACTIVECAMPAIGN_DISABLE_GRAYLOG_TYPE = "boolean";
		protected const string APPCONFIG_ACTIVECAMPAIGN_DISABLE_ACTIVECAMPAIGN_TYPE = "boolean";
		protected const string APPCONFIG_ACTIVECAMPAIGN_DISABLE_ACTIVECAMPAIGN_DEEPDATA_TYPE = "boolean";
		protected const string APPCONFIG_ACTIVECAMPAIGN_DISABLE_ACTIVECAMPAIGN_CUSTOMER_TYPE = "boolean";
		protected const string APPCONFIG_ACTIVECAMPAIGN_USE_STOREFRONT_ORDERS_TYPE = "boolean";
		protected const string APPCONFIG_ACTIVECAMPAIGN_USE_STOREFRONT_CUSTOMERS_TYPE = "boolean";
		protected const string APPCONFIG_ACTIVECAMPAIGN_ECONORDER_CLEARAFTER_DAYS_TYPE = "double";
		protected const string APPCONFIG_ACTIVECAMPAIGN_DISABLE_GRAYLOG_VALUE = "true";
		protected const string APPCONFIG_ACTIVECAMPAIGN_DISABLE_ACTIVECAMPAIGN_VALUE = "false";
		protected const string APPCONFIG_ACTIVECAMPAIGN_DISABLE_ACTIVECAMPAIGN_DEEPDATA_VALUE = "false";
		protected const string APPCONFIG_ACTIVECAMPAIGN_DISABLE_ACTIVECAMPAIGN_CUSTOMER_VALUE = "false";
		protected const string APPCONFIG_ACTIVECAMPAIGN_USE_STOREFRONT_ORDERS_VALUE = "true";
		protected const string APPCONFIG_ACTIVECAMPAIGN_USE_STOREFRONT_CUSTOMERS_VALUE = "true";
		protected const string APPCONFIG_ACTIVECAMPAIGN_CONNECTIONONLYONE_NAME = "moco.activecampaign.connectiononlyone";
		protected const string APPCONFIG_ACTIVECAMPAIGN_CONNECTIONONLYONE_DESCRIPTION = "One store connection for the entire website";
		protected const string APPCONFIG_ACTIVECAMPAIGN_CONNECTIONONLYONE_TYPE = "boolean";
		protected const string APPCONFIG_ACTIVECAMPAIGN_CONNECTIONONLYONE_VALUE = "false";
		protected const string APPCONFIG_ACTIVECAMPAIGN_XMLPACKGE_USECUSTOMER_NAME = "moco.activecampaign.xmlpackage.usecustomer";
		protected const string APPCONFIG_ACTIVECAMPAIGN_XMLPACKGE_USECUSTOMER_DESCRIPTION = "Use Customer XmlPackage";
		protected const string APPCONFIG_ACTIVECAMPAIGN_XMLPACKGE_USECUSTOMER_TYPE = "boolean";
		protected const string APPCONFIG_ACTIVECAMPAIGN_XMLPACKGE_USECUSTOMER_VALUE = "false";
		protected const string APPCONFIG_ACTIVECAMPAIGN_URL_SIGNIN_NAME = "moco.activecampaign.url.signin";
		protected const string APPCONFIG_ACTIVECAMPAIGN_URL_SIGNIN_DESCRIPTION = "Relative URL for sign in page";
		protected const string APPCONFIG_ACTIVECAMPAIGN_URL_SIGNIN_TYPE = "string";
		protected const string APPCONFIG_ACTIVECAMPAIGN_URL_SIGNIN_VALUE = "/Account/Signin";
		protected const string APPCONFIG_ACTIVECAMPAIGN_URL_CHECKOUT_NAME = "moco.activecampaign.url.checkout";
		protected const string APPCONFIG_ACTIVECAMPAIGN_URL_CHECKOUT_DESCRIPTION = "Relative URL for checkout page";
		protected const string APPCONFIG_ACTIVECAMPAIGN_URL_CHECKOUT_TYPE = "string";
		protected const string APPCONFIG_ACTIVECAMPAIGN_URL_CHECKOUT_VALUE = "/Checkout";
		protected const string APPCONFIG_ACTIVECAMPAIGN_DISABLE_SIGNUP_NAME = "moco.activecampaign.disable.signup";
		protected const string APPCONFIG_ACTIVECAMPAIGN_DISABLE_SIGNUP_DESCRIPTION = "Disable sign";
		protected const string APPCONFIG_ACTIVECAMPAIGN_DISABLE_SIGNUP_TYPE = "boolean";
		protected const string APPCONFIG_ACTIVECAMPAIGN_DISABLE_SIGNUP_VALUE = "false";
		protected const string APPCONFIG_ACTIVECAMPAIGN_DISABLE_SITETRACKING_NAME = "moco.activecampaign.disable.sitetracking";
		protected const string APPCONFIG_ACTIVECAMPAIGN_DISABLE_SITETRACKING_DESCRIPTION = "Disable SiteTracking Script from loading";
		protected const string APPCONFIG_ACTIVECAMPAIGN_DISABLE_SITETRACKING_TYPE = "boolean";
		protected const string APPCONFIG_ACTIVECAMPAIGN_DISABLE_SITETRACKING_VALUE = "false";
		protected const string APPCONFIG_ACTIVECAMPAIGN_ECONORDER_AFFILIATE_CONNECTION_NAME = "moco.activecampaign.econorder.affiliate.connection";
		protected const string APPCONFIG_ACTIVECAMPAIGN_ECONORDER_AFFILIATE_CONNECTION_DESCRIPTION = "Create or Get Connection Id by Affiliate";
		protected const string APPCONFIG_ACTIVECAMPAIGN_ECONORDER_AFFILIATE_CONNECTION_TYPE = "boolean";
		protected const string APPCONFIG_ACTIVECAMPAIGN_ECONORDER_AFFILIATE_CONNECTION_VALUE = "false";
		protected const string STRINGRESOURCE_ACTIVECAMPAIGN_SQL_BATCH_CUSTOMER_NAME = "moco.activecampaign.sql.batch.customer";
		protected const string STRINGRESOURCE_ACTIVECAMPAIGN_SQL_BATCH_CUSTOMER_VALUE = "SELECT c.CustomerID FROM dbo.Customer AS c WHERE RTRIM(LTRIM(ISNULL(c.EMAIL,''))) <> '' AND c.Active = 1 AND c.Deleted = 0 AND (c.CreatedOn >= @date_start) AND (c.CreatedOn <= @date_end) AND (c.StoreId = @store_id OR 0 = @store_id) ORDER BY c.CustomerID desc";
		protected const string STRINGRESOURCE_ACTIVECAMPAIGN_SQL_BATCH_ORDER_NAME = "moco.activecampaign.sql.batch.order";
		protected const string STRINGRESOURCE_ACTIVECAMPAIGN_SQL_BATCH_ORDER_VALUE = "SELECT o.StoreID, o.OrderNumber FROM dbo.Orders AS o WHERE o.Deleted = 0 AND (o.CreatedOn >= @date_start) AND (o.CreatedOn <= @date_end) AND (o.StoreId = @store_id OR 0 = @store_id) ORDER BY o.OrderNumber desc";
		protected const string APPCONFIG_ACTIVECAMPAIGN_AUTOMATION_ABANDONCART_NAME = "moco.activecampaign.automation.abandoned";
		protected const string APPCONFIG_ACTIVECAMPAIGN_AUTOMATION_ABANDONCART_DESCRIPTION = "Automations that have abandoned carts in them";
		protected const string APPCONFIG_ACTIVECAMPAIGN_AUTOMATION_ABANDONCART_TYPE = "string";
		protected const string APPCONFIG_ACTIVECAMPAIGN_AUTOMATION_ABANDONCART_VALUE = "";
		protected const string APPCONFIG_ACTIVECAMPAIGN_LOG_INTERNAL_ERRORS_NAME = "moco.activecampaign.log.internalerrors";
		protected const string APPCONFIG_ACTIVECAMPAIGN_LOG_INTERNAL_ERRORS_DESCRIPTION = "Log Error from active that are internal store front errors";
		protected const string APPCONFIG_ACTIVECAMPAIGN_LOG_INTERNAL_ERRORS_TYPE = "boolean";
		protected const string APPCONFIG_ACTIVECAMPAIGN_LOG_INTERNAL_ERRORS_VALUE = "false";
		protected const string APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_SCRIPT_NAME = "moco.activecampaign.sitetracking.script";
		protected const string APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_SCRIPT_DESCRIPTION = "Script used to track active users and reported to active campaign, for marking research";
		protected const string APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_SCRIPT_TYPE = "string";
		protected const string APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_SCRIPT_VALUE = "";
		protected const string APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_SCRIPT_NAME = "moco.activecampaign.sitetracking.replace.script";
		protected const string APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_SCRIPT_DESCRIPTION = "Replace part tracking script to enable it and track registered customer by their email";
		protected const string APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_SCRIPT_TYPE = "string";
		protected const string APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_SCRIPT_VALUE = "'setTrackByDefault', SCRIPT_ENABLE); vgo('setEmail', 'CUSTOMER_EMAIL'";
		protected const string APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_CUSTOMER_NAME = "moco.activecampaign.sitetracking.replace.customer";
		protected const string APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_CUSTOMER_DESCRIPTION = "Token to replace with customer's email";
		protected const string APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_CUSTOMER_TYPE = "string";
		protected const string APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_CUSTOMER_VALUE = "CUSTOMER_EMAIL";
		protected const string APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_ENABLE_NAME = "moco.activecampaign.sitetracking.replace.enable";
		protected const string APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_ENABLE_DESCRIPTION = "Token to replace wither to enable site tracking";
		protected const string APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_ENABLE_TYPE = "string";
		protected const string APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_ENABLE_VALUE = "SCRIPT_ENABLE";
		protected const string APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_FIND_NAME = "moco.activecampaign.sitetracking.replace.find";
		protected const string APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_FIND_DESCRIPTION = "Find text in script to be replaced with";
		protected const string APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_FIND_TYPE = "string";
		protected const string APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_FIND_VALUE = "'setTrackByDefault', true";
		protected const string EVENT_NAMES_NEEDED = "'AddToCart','RemoveFromCart','CreateCustomer','UpdateCustomer','NewOrder','OrderVoided','OrderShipped'";
		protected const string URL_ACTIVECAMPAIGN_ADMIN = "https://{0}.activehosted.com/admin/";
		protected const string URL_ACTIVECAMPAIGN_VERSION2 = "https://{0}.activehosted.com/admin/api.php";
		protected const string URL_ACTIVECAMPAIGN_VERSION3 = "https://{0}.api-us1.com/api/3/";
		protected const string ACTIVECAMPAIGN_DEFAULTLISTNAME = "Master";
		protected const string WEB_FILE_NAME_ADMIN = "adhoccharge.aspx";
		protected const string ABANDONED_CART_START_TRIGGER = "AbandonedCartStartTrigger";
		protected const int BATCH_DEFAULT_CUSTOMER_OFFSET_IN_DAYS = 60;
		protected const int BATCH_DEFAULT_ABANDONEDCART_OFFSET_IN_DAYS = 60;
		protected const int BATCH_DEFAULT_ORDERS_OFFSET_IN_DAYS_GREATERTHAN = 60;
		protected const int BATCH_DEFAULT_ORDERS_OFFSET_IN_DAYS_LESSERTHAN = 0;
		protected const int DEFAULT_NEW_EVENT_TIMEOUT_IN_MILLISECONDS = 1000 * 60 * 5;
		protected const decimal CURRENT_VERSION = 1.35M;
		protected const decimal CART_DIFFERENT_IN_PERCENTAGES = 0.75M;
		protected const string BATCH_START = "\r\n\t";
		protected const string BATCH_INDENT = "\t";
		protected const string BATCH_SEPERATOR = "= ";
		protected const string QUERY_PASSKEY = "MOCO_ACTIVECAMPAIGN";
		protected const string CACHE_CUSTOMER_INFO_KEY = "MOCO.ACTIVECAMPAIGN.CUSTOMER.INFO";
		protected const string CACHE_CUSTOMER_CART_KEY = "MOCO.ACTIVECAMPAIGN.CUSTOMER.CART";
		protected const string JSON_APPCONFIG_DEFAULT = "[USES_DEFAULT_VALUE]";
		protected const string XML_PACKAGE_CUSTOMER = "moco.activecampaign.customer.xml.config";
		protected const string DEFAULT_LOCALE = "en-US";

#if (VERSION_SF_09_51)
		protected const string RELATIVE_FILE_PATH = "/ActiveCampaign.aspx";
#else
		protected const string RELATIVE_FILE_PATH = "/Skins/ActiveCampaign.aspx";
#endif


		#endregion

		protected readonly string APPCONFIG_ACTIVECAMPAIGN_ECONORDER_CLEARAFTER_DAYS_VALUE = "1";

		#endregion

		public ActiveCampaignPage()
		{
			int storeId = DefaultStoreAppConfigId();
			AppConfigProvider appConfigProvider = CreateAppConfigProvider();
			APPCONFIG_ACTIVECAMPAIGN_ECONORDER_CLEARAFTER_DAYS_VALUE = AppConfigValueString(appConfigProvider, "AgeCartDays", storeId);
		}

		#region METHODS

		#region PROTECTED

		#region WEBPAGE EVENTS 

		protected void Saves_Click(object sender, EventArgs e)
		{
			SaveSettings(true);
		}

		protected void Save_Click(object sender, EventArgs e)
		{
			SaveSettings(false);
		}

		protected void Page_Load(object sender, EventArgs e)
		{
			HttpStatusCodeResult returnValue = new HttpStatusCodeResult(HttpStatusCode.Forbidden);

			NameValueCollection queries = Request.QueryString;
			string activate = CommonLogic.QueryStringCanBeDangerousContent("Activate");
			bool post = "POST" == Context.Request.HttpMethod;
			bool get = "GET" == Context.Request.HttpMethod;
			bool ssl = Request.Url.Scheme.ToLower().Equals("https");
			AppConfigProvider appConfigProvider = CreateAppConfigProvider();
			AcCustomer customer = CreateAcCustomer(appConfigProvider, DefaultStoreAppConfigId(), Context);
			ILog log = CreateLog();

			form1.Visible = false;
			pnlBatchStart.Visible = false;
			pnlBatchEnd.Visible = false;
			pnlBatch.Visible = false;
			pnlConfig.Visible = false;
			pnlConn.Visible = false;
			pnlSetup.Visible = false;
			pnlTest.Visible = false;
			pnlSite.Visible = false;
			pnlEventTable.Visible = false;
			pnlAuto.Visible = false;

			bool load = false;

			if (customer.IsRegistered && (customer.IsAdminUser || customer.IsAdminSuperUser))
			{
				form1.Visible = true;
				load = true;
				int storeId = DefaultStoreAppConfigId();
				if (DoesAppconfigExistAndNotEmpty(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_ACCOUNTNAME_NAME, storeId, null))
				{
					btnLink.NavigateUrl = string.Format(URL_ACTIVECAMPAIGN_ADMIN, AppConfigValueString(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_ACCOUNTNAME_NAME, storeId));
				}
				lblCurrentVersion.Text = "(" + CURRENT_VERSION.ToString("v00.00") + ") " + StoreFrontVersion();
				returnValue = new HttpStatusCodeResult(HttpStatusCode.OK);
			}

			if (!IsNullOrWhiteSpace(activate))
			{
				switch (activate.ToLower())
				{
					case "batch":
						if (load)
						{
							pnlBatch.Visible = true;
							pnlBatchStart.Visible = true;
							RunBatchStart(log, appConfigProvider, customer);
						}
						break;
					case "batch_customer":
						if (load)
						{
							pnlBatch.Visible = true;
							pnlBatchEnd.Visible = true;
							RunBatchEnd(log, appConfigProvider, false, false);
						}
						break;
					case "batch_orders":
						if (load)
						{
							pnlBatch.Visible = true;
							pnlBatchStart.Visible = true;
							RunBatchStart(log, appConfigProvider, customer);
						}
						break;
					case "setup":
						if (load)
						{
							pnlSetup.Visible = true;
							RunEnable(log, appConfigProvider, customer, queries);
						}
						break;
					case "conn":
						if (load)
						{
							pnlConn.Visible = true;
							RunConn(log, appConfigProvider, customer, queries);
						}
						break;
					case "config":
						if (load)
						{
							pnlConfig.Visible = true;
							RunConfig(log, appConfigProvider, customer, queries);
						}
						break;
					case "test":
						if (load)
						{
							pnlTest.Visible = true;
							RunTest(log, appConfigProvider, customer, queries);
						}
						break;
					case "site":
						if (load)
						{
							pnlSite.Visible = true;
							RunSite(log, appConfigProvider, customer, queries);
						}
						break;
					case "event_table":
						if (load)
						{
							pnlEventTable.Visible = true;
							RunEventTable(log, appConfigProvider, customer, queries);
						}
						break;
					case "events":
						if (post)
						{
							RunEvent(log, appConfigProvider);
							returnValue = new HttpStatusCodeResult(HttpStatusCode.OK);
						}
						break;
					case "webhook":
						if (post)
						{
							RunWebhook(log, appConfigProvider, queries);
							returnValue = new HttpStatusCodeResult(HttpStatusCode.OK);
						}
						break;
					case "plugin_info":
						RunPluginInfo(log, appConfigProvider, queries);
						returnValue = new HttpStatusCodeResult(HttpStatusCode.OK);
						break;
					case "site_tracking":
						RunSiteTrackingInfo(log, appConfigProvider, queries);
						returnValue = new HttpStatusCodeResult(HttpStatusCode.OK);
						break;
					case "status_info":
						returnValue = new HttpStatusCodeResult(HttpStatusCode.BadRequest);
						if (RunStatusInfo(log, appConfigProvider, queries))
						{
							returnValue = new HttpStatusCodeResult(HttpStatusCode.OK);
						}
						break;
					case "automation":
						if (load)
						{
							pnlAuto.Visible = true;
							RunAutomations(log, appConfigProvider, queries);
							returnValue = new HttpStatusCodeResult(HttpStatusCode.OK);
						}
						break;
					case "addtocart":

						if (customer.IsRegistered)
						{
							RunAddToCart(log, appConfigProvider, customer, queries);
							returnValue = new HttpStatusCodeResult(HttpStatusCode.OK);
						}
						else
						{
							string urlRedirect = AppConfigValueStringWithDefault(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_URL_SIGNIN_NAME, CurrentStoreID(), null, APPCONFIG_ACTIVECAMPAIGN_URL_SIGNIN_VALUE);
							if (queries.AllKeys.Contains("Token"))
							{
								string token = queries["Token"];

								if (!IsNullOrWhiteSpace(token))
								{
									urlRedirect += "?returnUrl=" + HtmlEncode(OrderUrlForEcomOrder(false, HtmlEncode(token)));
								}
							}
							Redirect(Context, urlRedirect);
						}
						returnValue = new HttpStatusCodeResult(HttpStatusCode.OK);
						break;
					default:
						break;
				}
			}

			Response.StatusCode = returnValue.StatusCode;
			Response.StatusDescription = returnValue.StatusDescription;
		}

		protected void Save_Auto_Click(object sender, EventArgs e)
		{
			AppConfigProvider appConfigProvider = CreateAppConfigProvider();
			int storeIdForAppConfig = DefaultStoreAppConfigId();
			ILog log = CreateGrayLog(appConfigProvider);

			try
			{
				if (null != sender && sender is System.Web.UI.WebControls.Button)
				{
					int id = 0;
					if (!string.IsNullOrWhiteSpace(lstAutomations.SelectedValue) && int.TryParse(lstAutomations.SelectedValue, out id))
					{

						List<string> automationIds = new List<string>();
						string values = AppConfigValueString(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_AUTOMATION_ABANDONCART_NAME, storeIdForAppConfig);

						if (!string.IsNullOrWhiteSpace(values))
						{
							automationIds = values.Replace(" ", "").Split(',').ToList();
						}

						if (chkAutoAbandonedCart.Checked)
						{
							if (!automationIds.Contains(id.ToString()))
							{
								automationIds.Add(id.ToString());
								UpdateAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_AUTOMATION_ABANDONCART_NAME, string.Join(",", automationIds), storeIdForAppConfig);


							}
						}
						else
						{

							if (automationIds.Contains(id.ToString()))
							{
								automationIds.Remove(id.ToString());
								UpdateAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_AUTOMATION_ABANDONCART_NAME, string.Join(",", automationIds), storeIdForAppConfig);

							}
						}

						UpdateAutomationListing(log, CreateActiveCampaignInfo(log, appConfigProvider, storeIdForAppConfig), automationIds);
					}
				}

			}
			catch (Exception ex)
			{
				string methodName = "Save_Auto_Click";
				Exception myEx = CreateException(ex, methodName);

				LogExceptionWithExceptionData(log, appConfigProvider, storeIdForAppConfig, CreateActiveCampaignInfo(log, appConfigProvider, storeIdForAppConfig, false), methodName, myEx);
			}
		}

		protected void TabSetupButton_Click(object sender, EventArgs e)
		{
			Response.Redirect(Request.Url.AbsolutePath + "?Activate=setup");
		}

		protected void TabConnButton_Click(object sender, EventArgs e)
		{
			Response.Redirect(Request.Url.AbsolutePath + "?Activate=conn");
		}

		protected void TabConfigButton_Click(object sender, EventArgs e)
		{
			Response.Redirect(Request.Url.AbsolutePath + "?Activate=config");
		}

		protected void TabBatchButton_Click(object sender, EventArgs e)
		{
			Response.Redirect(Request.Url.AbsolutePath + "?Activate=batch");
		}

		protected void ConnDeleteButton_Click(object sender, EventArgs e)
		{
			if (null != sender && sender is System.Web.UI.WebControls.Button)
			{
				string arguement = ((System.Web.UI.WebControls.Button)sender).CommandArgument;

				if (!string.IsNullOrWhiteSpace(((System.Web.UI.WebControls.Button)sender).CommandArgument))
				{
					ConnectionService connectionService = CreateConnectionService(CreateActiveCampaignInfo(CreateLog(), CreateAppConfigProvider(), DefaultStoreAppConfigId()));
					connectionService.Delete(int.Parse(arguement));
				}
			}

		}

		protected void ConnUpdateButton_Click(object sender, EventArgs e)
		{
			if (null != sender && sender is System.Web.UI.WebControls.Button)
			{
				string arguement = ((System.Web.UI.WebControls.Button)sender).CommandArgument;

				if (!string.IsNullOrWhiteSpace(((System.Web.UI.WebControls.Button)sender).CommandArgument))
				{
					System.Web.UI.WebControls.TableRow row = (System.Web.UI.WebControls.TableRow)((System.Web.UI.WebControls.Button)sender).Parent.Parent;
					System.Web.UI.WebControls.Table tabe = ((System.Web.UI.WebControls.Table)row.Parent);
					var txtName = ((System.Web.UI.WebControls.TextBox)row.Controls[1].Controls[0]).Text;
					int rowIndex = tabe.Rows.GetRowIndex(row);
					var txtService = ((System.Web.UI.WebControls.TextBox)tabe.Rows[rowIndex + 1].Controls[1].Controls[0]).Text;
					ConnectionService connectionService = CreateConnectionService(CreateActiveCampaignInfo(CreateLog(), CreateAppConfigProvider(), DefaultStoreAppConfigId()));
					Connection conn = connectionService.Get(int.Parse(arguement));
					if (null != conn)
					{
						conn.Service = txtService;
						conn.Name = txtName;
						connectionService.Update(conn.Id, conn);
					}
				}
			}
		}

		protected void TabTestButton_Click(object sender, EventArgs e)
		{
			Response.Redirect(Request.Url.AbsolutePath + "?Activate=test");
		}

		protected void Tester_G_Click(object sender, EventArgs e)
		{

			bool ran = false;

			try
			{
				AppConfigProvider appConfigProvider = CreateAppConfigProvider();
				int storeId = DefaultStoreID();
				ILog myLog = CreateGrayLog(appConfigProvider);

				if (null != myLog)
				{
					string methodName = "Tester_G_Click";
					ran = myLog.Log(LogLevel.Info, () => methodName, null, LogPairs(appConfigProvider, storeId));
				}

			}
			catch (Exception ex)
			{
				StoreFrontLogException(ex, MessageTypeEnum.Unknown, MessageSeverityEnum.Error);
			}

			if (ran)
			{
				btnTesterG.ForeColor = System.Drawing.Color.Green;
			}
			else
			{
				btnTesterG.ForeColor = System.Drawing.Color.Red;
			}
		}

		protected void Tester_E_Click(object sender, EventArgs e)
		{

			bool ran = false;

			AppConfigProvider appConfigProvider = CreateAppConfigProvider();
			int storeId = DefaultStoreAppConfigId();
			AcCustomer customer = CreateAcCustomer(appConfigProvider, DefaultStoreAppConfigId(), Context);
			ILog log = CreateLog();

			try
			{
				try
				{
					try
					{
						throw new Exception("Tester_E_Click");
					}
					catch (Exception ex)
					{
						string methodName = "CreateEcomOrderProduct";
						Exception myEx = CreateException(ex, methodName);
						checkAndAddExceptionData(myEx, methodName + "_item.ImageFileNameOverride", "null");
						checkAndAddExceptionData(myEx, methodName + "_item.SKU", "fire");
						checkAndAddExceptionData(myEx, methodName + "_item.ProductName", "item.ProductNameeed");
						checkAndAddExceptionData(myEx, methodName + "_item.ProductID", "");
						checkAndAddExceptionData(myEx, methodName + "_item", "[NULL]");
						checkAndAddExceptionData(myEx, methodName + "_returnValue.ImageUrl", "Some url");
						checkAndAddExceptionData(myEx, methodName + "_returnValue.ProductUrl", "ANother url");
						checkAndAddExceptionData(myEx, methodName + "_returnValue.Name", "Name");
						checkAndAddExceptionData(myEx, methodName + "_returnValue.ExternalId", 3333);
						checkAndAddExceptionData(myEx, methodName + "_returnValue.Price", 10);
						checkAndAddExceptionData(myEx, methodName + "_returnValue.Quantity", 12);
						checkAndAddExceptionData(myEx, methodName + "_stepA", "testingA");
						checkAndAddExceptionData(myEx, methodName + "_stepB", "testingB");
						 
						if (ex == myEx)
						{
							throw;
						}
						else
						{
							throw myEx;
						}
					}
				}
				catch (Exception ex)
				{
					string methodName = "RunEventAddToCart";
					Exception myEx = CreateException(ex, methodName);
					checkAndAddExceptionData(myEx, methodName + "_customerId", 3);
					checkAndAddExceptionData(myEx, methodName + "_productId", 44);
					checkAndAddExceptionData(myEx, methodName + "_variantId", 55);
					checkAndAddExceptionData(myEx, methodName + "_chosenSize", -1);
					checkAndAddExceptionData(myEx, methodName + "_chosenColor", null);
					 
					if (ex == myEx)
					{
						throw;
					}
					else
					{
						throw myEx;
					}
				}
			}
			catch (Exception ex)
			{
				string methodName = "Tester_E_Click";
				Exception myEx = CreateException(ex, methodName);
				checkAndAddExceptionData(myEx, methodName + "_tester", 3);

				ran = LogExceptionWithExceptionData(log, appConfigProvider, storeId, CreateActiveCampaignInfo(log, appConfigProvider, storeId, false), "Tester_E_Click", myEx);
			}

			if (ran)
			{
				btnTesterE.ForeColor = System.Drawing.Color.Green;
			}
			else
			{
				btnTesterE.ForeColor = System.Drawing.Color.Red;
			}

		}

		protected void TabSiteButton_Click(object sender, EventArgs e)
		{
			Response.Redirect(Request.Url.AbsolutePath + "?Activate=site");
		}

		protected void TabEventTableButton_Click(object sender, EventArgs e)
		{
			Response.Redirect(Request.Url.AbsolutePath + "?Activate=event_table");
		}

		protected void Site_Load_Click(object sender, EventArgs e)
		{
			AppConfigProvider appConfigProvider = CreateAppConfigProvider();
			int storeId = DefaultStoreAppConfigId();
			ILog log = CreateLog();
			//txtSiteScript.Text = TopicContents(APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_SCRIPT_NAME);
		}

		protected void Site_Download_Click(object sender, EventArgs e)
		{
			AppConfigProvider appConfigProvider = CreateAppConfigProvider();
			int storeId = DefaultStoreAppConfigId();
			ILog log = CreateLog();

			AcCustomer customer = CreateAcCustomer(appConfigProvider, storeId, Context);
			//txtSiteScript.Text = SiteTrackingCode(appConfigProvider, log);
			SetupSiteTrackingCode(appConfigProvider, storeId, log, customer);
		}

		protected void Site_Save_Click(object sender, EventArgs e)
		{
			AppConfigProvider appConfigProvider = CreateAppConfigProvider();
			//AddOrUpdateTopic(APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_SCRIPT_NAME, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_SCRIPT_DESCRIPTION, DefaultStoreAppConfigId(), txtSiteScript.Text);
			//AddOrUpdateAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_SCRIPT_NAME, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_SCRIPT_DESCRIPTION, txtSiteScript.Text, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_SCRIPT_TYPE, "", APPCONFIG_GROUPNAME, false, DefaultStoreAppConfigId());
		}

		protected void Conn_Service_Click(object sender, EventArgs e)
		{
			AppConfigProvider appConfigProvider = CreateAppConfigProvider();
			// txtSiteScript.Text = AppConfigValueStringWithDefault(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_CONTENT_NAME, DefaultStoreAppConfigId(), false, ""); 
		}

		protected void Conn_Update_Click(object sender, EventArgs e)
		{
			AppConfigProvider appConfigProvider = CreateAppConfigProvider();
			// txtSiteScript.Text = AppConfigValueStringWithDefault(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_CONTENT_NAME, DefaultStoreAppConfigId(), false, ""); 
		}

		protected void BatchCustomers_Click(object sender, EventArgs e)
		{
			AppConfigProvider appConfigProvider = CreateAppConfigProvider();
			ILog log = CreateLog();
			pnlBatchStart.Visible = false;
			pnlBatchEnd.Visible = true;
			RunBatchEnd(log, appConfigProvider, false, false);
		}

		protected void BatchOrders_Click(object sender, EventArgs e)
		{
			AppConfigProvider appConfigProvider = CreateAppConfigProvider();
			ILog log = CreateLog();
			pnlBatchStart.Visible = false;
			pnlBatchEnd.Visible = true;
			RunBatchEnd(log, appConfigProvider, true, false);
		}

		protected void BatchDeleteCustomers_Click(object sender, EventArgs e)
		{
			AppConfigProvider appConfigProvider = CreateAppConfigProvider();
			ILog log = CreateLog();
			pnlBatchStart.Visible = false;
			pnlBatchEnd.Visible = true;
			RunBatchEnd(log, appConfigProvider, false, true);
		}

		protected void BatchDeleteOrders_Click(object sender, EventArgs e)
		{
			AppConfigProvider appConfigProvider = CreateAppConfigProvider();
			ILog log = CreateLog();
			pnlBatchStart.Visible = false;
			pnlBatchEnd.Visible = true;
			RunBatchEnd(log, appConfigProvider, true, true);
		}


		protected void Automation_Click(object sender, EventArgs e)
		{
			Response.Redirect(Request.Url.AbsolutePath + "?Activate=automation");
		}

		#endregion

		#region RUN 

		protected void RunTest(ILog log, AppConfigProvider appConfigProvider, AcCustomer customer, NameValueCollection queries)
		{

			btnTesterE.ForeColor = System.Drawing.Color.Black;
			btnTesterG.ForeColor = System.Drawing.Color.Black;

			ILog myGreyLog = CreateGrayLog(appConfigProvider);
			ILog my4Log = null;

			try
			{
				my4Log = new Log4NetLogger();
			}
			catch (Exception)
			{
				//LOG 4 NET NOT INSTALLED
			}

			chkErrorLogGreyLog.Checked = null != myGreyLog;
			chkErrorLogLog4Net.Checked = null != my4Log;
			chkErrorLogStoreFront.Checked = true;

		}

		protected void RunConfig(ILog log, AppConfigProvider appConfigProvider, AcCustomer customer, NameValueCollection queries)
		{
			DebugLog(log, "RunConfig", queries);
			int storeId = DefaultStoreAppConfigId();

			Dictionary<string, string> appconfig = OtherAppconfigsByNameDescription();
			foreach (var eachName in appconfig.Keys)
			{
				AddControlsToRunConfig(
					new System.Web.UI.WebControls.Literal() { Text = eachName },
					new System.Web.UI.WebControls.Literal() { Text = AppConfigValueString(appConfigProvider, eachName, storeId) },
					new System.Web.UI.WebControls.Literal() { Text = appconfig[eachName] },
					new System.Web.UI.WebControls.Literal() { Text = AppConfigNameCount(appConfigProvider, eachName).ToString() },
					new System.Web.UI.WebControls.HyperLink() { CssClass = "appconfig_key_link", Target = "_blank", Text = "View", NavigateUrl = AppConfigUrl(appConfigProvider, eachName, storeId, true) }
					);
			}
			UpdateEventSetupControls(appConfigProvider, DefaultStoreAppConfigId());

		}

		protected void RunConn(ILog log, AppConfigProvider appConfigProvider, AcCustomer customer, NameValueCollection queries)
		{
			DebugLog(log, "RunConn", queries);
			//pnlConn.Controls.Add()
			var myStores = GetStoreList();
			int storeId = DefaultStoreAppConfigId();
			ActiveCampaignInfo info = null;
			ConnectionService connectionService = null;
			int limit = 20;
			int storeToId = 0;
			IEnumerable<Connection> connections = null;
			System.Web.UI.WebControls.ListItem myItem = null;

			try
			{
				info = CreateActiveCampaignInfo(log, appConfigProvider, storeId);
				connectionService = CreateConnectionService(info);

				if (0 == lstConnConnections.Items.Count)
				{
					lstConnConnections.Items.Clear();
					lstConnConnections.Items.Add(new System.Web.UI.WebControls.ListItem() { Text = "---", Value = "-1", Selected = true });

					Dictionary<int, Store> idToStores = new Dictionary<int, Store>();
					foreach (var eachStore in myStores)
					{

						storeToId = AppConfigValueInt(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_CONNECTIONID_NAME, eachStore.StoreID, false, -1);
						if (-1 != storeToId)
						{
							idToStores.Add(storeToId, eachStore);
						}
					}

					for (int offset = 0; 0 != limit; offset += 20)
					{
						connections = connectionService.GetAllConnections(limit, offset);
						if (limit != connections.Count())
						{
							limit = 0;
						}

						foreach (var eachConnection in connections)
						{
							myItem = new System.Web.UI.WebControls.ListItem() { Text = eachConnection.Name, Value = eachConnection.Id.ToString() };
							myItem.Attributes.Add("ExternalId", eachConnection.ExternalId);
							myItem.Attributes.Add("LogoUrl", eachConnection.LogoUrl);
							myItem.Attributes.Add("Name", eachConnection.Name);
							myItem.Attributes.Add("Service", eachConnection.Service);
							myItem.Attributes.Add("Status", eachConnection.Status.ToString());
							myItem.Attributes.Add("SyncStatus", eachConnection.SyncStatus.ToString());

							if (idToStores.Keys.Contains(eachConnection.Id))
							{
								myItem.Attributes.Add("StoreId", idToStores[eachConnection.Id].StoreID.ToString("00"));
								myItem.Attributes.Add("StoreName", idToStores[eachConnection.Id].Name);
								myItem.Attributes.Add("StoreUrl", idToStores[eachConnection.Id].ProductionURI);
							}
							else
							{
								myItem.Attributes.Add("StoreId", "");
								myItem.Attributes.Add("StoreName", "");
								myItem.Attributes.Add("StoreUrl", "");
							}

							lstConnConnections.Items.Add(myItem);
						}
					}
				}
			}
			catch (Exception ex)
			{
				string methodName = "RunConn";
				Exception myEx = CreateException(ex, methodName); ;

				checkAndAddExceptionData(myEx, methodName + "_storeId", storeId);

				LogExceptionWithExceptionData(log, appConfigProvider, storeId, info, methodName, myEx);

			}

			UpdateEventSetupControls(appConfigProvider, DefaultStoreAppConfigId());

		}

		protected void RunAutomations(ILog log, AppConfigProvider appConfigProvider, NameValueCollection queries)
		{

			int storeIdForAppConfig = DefaultStoreAppConfigId();
			int storeId = CurrentStoreID();
			DebugLog(log, "RunAutomations");


			ActiveCampaignInfo info = null;
			System.Web.UI.WebControls.ListItem myItem = null;

			try
			{
				info = CreateActiveCampaignInfo(log, appConfigProvider, storeIdForAppConfig);
				List<string> automationIds = new List<string>();
				string values = AppConfigValueString(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_AUTOMATION_ABANDONCART_NAME, storeIdForAppConfig);
				if (!string.IsNullOrWhiteSpace(values))
				{
					automationIds = values.Replace(" ", "").Split(',').ToList();
				}

				if (0 != lstAutomations.Items.Count)
				{
					if (!IsPostBack)
					{
						for (int b = 0; b < lstAutomations.Items.Count; b++)
						{
							lstAutomations.Items[b].Attributes["ChkAbandoned"] = (automationIds.Contains(lstAutomations.Items[b].Value.ToString()) ? "true" : "false");
						}
					}

				}
				else
				{
					UpdateAutomationListing(log, info, automationIds);
				}

			}
			catch (Exception ex)
			{
				log.Log(LogLevel.Error, () => ex.Message, ex, null);
			}


			UpdateEventSetupControls(appConfigProvider, DefaultStoreAppConfigId());

		}

		protected void RunWebhook(ILog log, AppConfigProvider appConfigProvider, NameValueCollection queries)
		{
			bool returnValue = false;

			var formValues = Request.Form;
			int storeIdForAppConfig = DefaultStoreAppConfigId();
			int storeId = CurrentStoreID();
			DebugLog(log, "RunWebhook", formValues);

			if (AppConfigValueString(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_API_NAME, storeId, true) == queries["API"])
			{
				try
				{

					switch (formValues["type"])
					{
						case "subscribe":
						case "unsubscribe":
						case "contact_note":
						case "contact_tag_added":
						case "update":
							returnValue = RunWebhookContact(log, appConfigProvider, queries, formValues["type"], formValues, storeIdForAppConfig, storeId);
							break;
						case "sent":
						case "share":
						case "open":
						case "forward":
							returnValue = RunWebhookCampaign(log, appConfigProvider, queries, formValues["type"], formValues, storeIdForAppConfig, storeId);
							break;
						case "deal_pipeline_add":
						case "deal_stage_add":
						case "deal_tasktype_add":
							returnValue = RunWebhookDeal(log, appConfigProvider, queries, formValues["type"], formValues, storeIdForAppConfig, storeId);
							break;
						case "bounce":
						case "reply":
						case "link":
							returnValue = RunWebhookEmail(log, appConfigProvider, queries, formValues["type"], formValues, storeIdForAppConfig, storeId);
							break;
						case "list_add":
							returnValue = RunWebhookOther(log, appConfigProvider, queries, formValues["type"], formValues, storeIdForAppConfig, storeId);
							break;
					}
				}
				catch (Exception ex)
				{
					LogException(log, formValues, ex, "RunSubscribed");
				}
			}

			Response.Clear();
			Response.ContentType = "application/json; charset=utf-8";
			Response.Write(JsonConvert.SerializeObject(returnValue));
			Response.End();

		}

		protected bool RunWebhookOther(ILog log, AppConfigProvider appConfigProvider, NameValueCollection queries, string type, NameValueCollection formValues, int storeIdForAppConfig, int storeId)
		{
			bool returnValue = false;

			string emailAddress = "";
			string temp = "";
			int listId = 0;
			AcCustomer customer = null;
			EcomCustomerService service;

			if (int.TryParse(formValues["list"], out listId))
			{

				if (ValidAcCustomer(customer))
				{
					switch (type)
					{
						case "list_add":
							//formValues["list[sender_url]"]; 
							//formValues["list[sender_country]"]; 
							//formValues["list[sender_addr1]"]; 
							//formValues["list[sender_reminder]"]; 
							//formValues["list[sender_city]"]; 
							//formValues["list[sender_addr2]"]; 
							//formValues["list[sender_state]"]; 
							//formValues["list[sender_zip]"];   
							returnValue = true;
							break;
					}
				}
			}

			return returnValue;
		}

		protected bool RunWebhookEmail(ILog log, AppConfigProvider appConfigProvider, NameValueCollection queries, string type, NameValueCollection formValues, int storeIdForAppConfig, int storeId)
		{
			bool returnValue = false;

			string emailAddress = "";
			string temp = "";
			int listId = 0;
			AcCustomer customer = null;
			EcomCustomerService service;

			if (int.TryParse(formValues["list"], out listId))
			{
				//formValues["campaign[id]"];
				//formValues["contact[first_name]"];
				//formValues["contact[last_name]"];
				//formValues["contact[ip]"];
				emailAddress = formValues["contact[email]"];
				customer = CreateAcCustomer(log, appConfigProvider, storeIdForAppConfig, storeId, emailAddress);

				if (ValidAcCustomer(customer))
				{
					switch (type)
					{
						case "bounce":
							//formValues["bounce[type]"];
							//formValues["bounce[code]"];
							//formValues["bounce[description]"]; 
							returnValue = true;
							break;
						case "reply":
							//formValues["result"];
							//formValues["message"]; 
							returnValue = true;
							break;
						case "link":
							//formValues["link[id]"];
							//formValues["link[url]"]; 
							returnValue = true;
							break;
					}
				}
			}

			return returnValue;
		}

		protected bool RunWebhookContact(ILog log, AppConfigProvider appConfigProvider, NameValueCollection queries, string type, NameValueCollection formValues, int storeIdForAppConfig, int storeId)
		{
			bool returnValue = false;

			string emailAddress = "";
			string temp = "";
			int listId = 0;
			AcCustomer customer = null;
			EcomCustomerService service;

			if (int.TryParse(formValues["list"], out listId))
			{
				//formValues["contact[first_name]"];
				//formValues["contact[last_name]"];
				//formValues["contact[ip]"];
				emailAddress = formValues["contact[email]"];
				customer = CreateAcCustomer(log, appConfigProvider, storeIdForAppConfig, storeId, emailAddress );

				if (ValidAcCustomer(customer))
				{
					switch (type)
					{
						case "subscribe":

							if (!customer.OKToEMail)
							{
								customer.OKToEMail = true;
								UpdateCustomer(customer, okToEmail: customer.OKToEMail);
								returnValue = true;
							}
							break;
						case "unsubscribe":

							if (customer.OKToEMail)
							{
								customer.OKToEMail = false;
								UpdateCustomer(customer, okToEmail: customer.OKToEMail);
								returnValue = true;
							}
							break;
						case "contact_note":
							temp = formValues["note"];
							returnValue = true;
							break;
						case "contact_tag_added":
							temp = formValues["tag"];
							returnValue = true;
							break;
						case "update":
							returnValue = true;
							break;
					}
				}
			}

			return returnValue;
		}

		protected bool RunWebhookCampaign(ILog log, AppConfigProvider appConfigProvider, NameValueCollection queries, string type, NameValueCollection formValues, int storeIdForAppConfig, int storeId)
		{
			bool returnValue = false;

			string emailAddress = "";
			string temp = "";
			int listId = 0;
			AcCustomer customer = null;
			EcomCustomerService service;

			if (int.TryParse(formValues["list"], out listId))
			{
				emailAddress = formValues["contact[email]"];
				switch (type)
				{
					case "sent":
						//formValues["campaign[id]"];
						//formValues["campaign[status]"];
						//formValues["campaign[recipients]"];
						//formValues["campaign[type]"]; 
						returnValue = true;
						break;
					case "share":
						//formValues["campaign[id]"];
						//formValues["contact[id]"];
						//formValues["contact[email]"];
						//formValues["contact[first_name]"];
						//formValues["contact[last_name]"];
						//formValues["contact[ip]"];
						//formValues["share[network]"];
						//formValues["share[network_id]"];
						//formValues["share[content]"]; 
						returnValue = true;
						break;
					case "open":
						//formValues["campaign[id]"];
						//formValues["contact[id]"];
						//formValues["contact[email]"];
						//formValues["contact[first_name]"];
						//formValues["contact[last_name]"];
						//formValues["contact[ip]"];
						returnValue = true;
						break;
					case "forward":
						//formValues["campaign[id]"];
						//formValues["contact[id]"];
						//formValues["contact[email]"];
						//formValues["contact[first_name]"];
						//formValues["contact[last_name]"];
						//formValues["contact[ip]"];
						//formValues["forward[count]"]; 
						returnValue = true;
						break;
				}
			}

			return returnValue;
		}

		protected bool RunWebhookDeal(ILog log, AppConfigProvider appConfigProvider, NameValueCollection queries, string type, NameValueCollection formValues, int storeIdForAppConfig, int storeId)
		{
			bool returnValue = false;

			string emailAddress = "";
			string temp = "";
			int listId = 0;
			AcCustomer customer = null;
			EcomCustomerService service;

			if (int.TryParse(formValues["list"], out listId))
			{
				emailAddress = formValues["contact[email]"];
				switch (type)
				{
					case "deal_pipeline_add":
						//formValues["pipeline[id]"];
						//formValues["pipeline[title]"]; 
						returnValue = true;
						break;
					case "deal_stage_add":
						//formValues["stage[color]"];
						//formValues["stage[id]"];
						//formValues["stage[title]"]; 
						returnValue = true;
						break;
					case "deal_tasktype_add":
						//formValues["tasktype[id]"];
						//formValues["tasktype[title]"]; 
						returnValue = true;
						break;
				}
			}

			return returnValue;
		}

		protected bool RunSiteTrackingInfo(ILog log, AppConfigProvider appConfigProvider, NameValueCollection queries)
		{
			bool returnValue = true;
			string context = "";

			try
			{
				int customerId = 0;
				if (!string.IsNullOrWhiteSpace(queries["CustomerId"]) && int.TryParse(queries["CustomerId"], out customerId))
				{

				}
				context = GetTrackingScript(log, appConfigProvider, customerId);

			}
			catch (Exception ex)
			{
				returnValue = false;
			}

			Response.Clear();
			Response.ContentType = "application/xml; charset=utf-8";
			Response.Write(string.IsNullOrWhiteSpace(context) ? "<script>var setup = 'ActiveCampianSiteTracking';</script>" : context);
			Response.End();

			return returnValue;
		}

		protected bool RunStatusInfo(ILog log, AppConfigProvider appConfigProvider, NameValueCollection queries)
		{
			bool returnValue = false;

			int storeIdForAppConfig = DefaultStoreAppConfigId();
			ActiveCampaignInfo info = null;
			int sampleRate = 10;
			int maxErrors = 3;

			try
			{

				if (queries["API"] == AppConfigValueString(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_API_NAME, storeIdForAppConfig))
				{
					DateTime endDate = DateTime.Now;
					DateTime startDate = endDate.AddHours(-24);

					if (!string.IsNullOrWhiteSpace(queries["DATE_RANGE"]))
					{
						string value = queries["DATE_RANGE"];

						switch (value)
						{
							case "LAST_MONTH":
								endDate = new DateTime(endDate.Year, endDate.Month, 1);
								startDate = endDate.AddMonths(-1);
								break;
							case "LAST_WEEK":
								endDate = endDate.AddDays(-(int)endDate.DayOfWeek - 6);
								startDate = endDate.AddDays(-7);
								break;
							case "LAST_DAY":
								endDate = new DateTime(endDate.Year, endDate.Month, endDate.Day);
								startDate = endDate.AddHours(-24);
								break;
							case "LAST_HOUR":
								endDate = new DateTime(endDate.Year, endDate.Month, endDate.Day, endDate.Hour, 0, 0);
								startDate = endDate.AddHours(-1);
								break;
							case "NOW_MONTH":
								startDate = new DateTime(endDate.Year, endDate.Month, 1);
								break;
							case "NOW_WEEK":
								startDate = endDate.AddDays(-(int)endDate.DayOfWeek - 6);
								break;
							case "NOW_DAY":
								startDate = new DateTime(endDate.Year, endDate.Month, endDate.Day);
								break;
							case "NOW_HOUR":
								startDate = new DateTime(endDate.Year, endDate.Month, endDate.Day, endDate.Hour, 0, 0);
								break;
						}
					}

					if (!string.IsNullOrWhiteSpace(queries["SAMPLE_RATE"]))
					{
						int.TryParse(queries["SAMPLE_RATE"], out sampleRate);
					}

					if (!string.IsNullOrWhiteSpace(queries["MAX_ISSUES"]))
					{
						int.TryParse(queries["MAX_ISSUES"], out maxErrors);
					}

					var stores = GetStoreList().Where(x => x.Published && !x.Deleted);
					info = CreateActiveCampaignInfo(log, appConfigProvider, storeIdForAppConfig);

					string action = queries["ACTION"].ToUpper();

					switch (action)
					{
						default:
							int orderTotal = 0;
							int orderGood = 0;
							Dictionary<int, List<int>> storesToOrders = OrdersByStores(appConfigProvider, startDate, endDate, sampleRate);

							foreach (var eachStore in storesToOrders.Keys)
							{
								info = CreateActiveCampaignInfo(log, appConfigProvider, eachStore);
								foreach (var eachOrder in storesToOrders[eachStore])
								{
									try
									{
										System.Threading.Thread.Sleep(500);
										orderTotal++;
										EcomOrderService ecomOrderService = CreateEcomOrderService(info);
										IEnumerable<EcomOrderWrapper> orders = ecomOrderService.GetEcomOrderByOrderid(eachOrder);

										if (null != orders && 0 != orders.Count())
										{
											List<EcomOrderWrapper> myOrders = orders.ToList();
											if (0 != myOrders.Count
												&& null != myOrders[0]
												&& null != myOrders[0].EcomOrders
												&& 0 != myOrders[0].EcomOrders.Count())
											{
												orderGood++;
											}
										}
									}
									catch (Exception ex2)
									{
										//I DONT CARE 
									}
								}

							}

							returnValue = (maxErrors >= orderTotal - orderGood);

							break;
					}
				}
			}
			catch (Exception ex)
			{
				string methodName = "RunStatusInfo";
				Exception myEx = CreateException(ex, methodName); ;

				checkAndAddExceptionData(myEx, methodName + "_storeIdForAppConfig", storeIdForAppConfig);

				LogExceptionWithExceptionData(log, appConfigProvider, storeIdForAppConfig, info, methodName, myEx);

			}

			Response.Clear();

			return returnValue;
		}

		protected void RunPluginInfo(ILog log, AppConfigProvider appConfigProvider, NameValueCollection queries)
		{

			int storeIdForAppConfig = DefaultStoreAppConfigId();
			string writeContext = JsonConvert.SerializeObject(false);
			ActiveCampaignInfo info = null;

			try
			{

				if (queries["API"] == AppConfigValueString(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_API_NAME, storeIdForAppConfig))
				{

					FullPluginInfo upi = null;
					var stores = GetStoreList().Where(x => x.Published && !x.Deleted);
					SitePluginInfo tempStore = null;
					info = CreateActiveCampaignInfo(log, appConfigProvider, storeIdForAppConfig);

					upi = new FullPluginInfo()
					{
						PluginVersionNumber = CURRENT_VERSION,
						StoreFrontVersion = StoreFrontVersion(),
						Valid = ValidActiveCampaignInfo(info),
						Api = AppConfigValueString(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_API_NAME, storeIdForAppConfig),
						AccountName = AppConfigValueString(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_ACCOUNTNAME_NAME, storeIdForAppConfig),
						DefaultListingId = AppConfigValueString(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_DEFAULTLISTID_NAME, storeIdForAppConfig),
						Version2 = AppConfigValueString(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_URL_VERSION2_NAME, storeIdForAppConfig),
						Version3 = AppConfigValueString(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_URL_VERSION3_NAME, storeIdForAppConfig),
						ConnectionId = AppConfigValueString(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_CONNECTIONID_NAME, storeIdForAppConfig),
						SiteTrackingEnabled = AppConfigValueString(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_ENABLE_NAME, storeIdForAppConfig),
						SiteCount = stores.Count(),
						Sites = new List<SitePluginInfo>(),
						Appconfigs = OtherAppconfigsByNameDescription().Select(x => new AppConfigPluginInfo() { Name = x.Key, Value = AppConfigValueString(appConfigProvider, x.Key, storeIdForAppConfig) }).ToList(),
					};

					foreach (var eachSite in stores)
					{
						tempStore = new SitePluginInfo()
						{
							Valid = ValidActiveCampaignInfo(info),
							Api = AppConfigValueStringWithDefault(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_API_NAME, storeIdForAppConfig, false, JSON_APPCONFIG_DEFAULT),
							AccountName = AppConfigValueStringWithDefault(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_ACCOUNTNAME_NAME, storeIdForAppConfig, false, JSON_APPCONFIG_DEFAULT),
							DefaultListingId = AppConfigValueStringWithDefault(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_DEFAULTLISTID_NAME, storeIdForAppConfig, false, JSON_APPCONFIG_DEFAULT),
							Version2 = AppConfigValueStringWithDefault(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_URL_VERSION2_NAME, storeIdForAppConfig, false, JSON_APPCONFIG_DEFAULT),
							Version3 = AppConfigValueStringWithDefault(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_URL_VERSION3_NAME, storeIdForAppConfig, false, JSON_APPCONFIG_DEFAULT),
							ConnectionId = AppConfigValueStringWithDefault(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_CONNECTIONID_NAME, storeIdForAppConfig, false, JSON_APPCONFIG_DEFAULT),
							SiteTrackingEnabled = AppConfigValueStringWithDefault(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_ENABLE_NAME, storeIdForAppConfig, false, JSON_APPCONFIG_DEFAULT),
							Id = eachSite.StoreID,
							Name = eachSite.Name,
							Url = eachSite.ProductionURI,
							Published = eachSite.Published,
						};

						if (!(JSON_APPCONFIG_DEFAULT == tempStore.Api
							&& JSON_APPCONFIG_DEFAULT == tempStore.AccountName
							&& JSON_APPCONFIG_DEFAULT == tempStore.DefaultListingId
							&& JSON_APPCONFIG_DEFAULT == tempStore.Version2
							&& JSON_APPCONFIG_DEFAULT == tempStore.Version3
							&& JSON_APPCONFIG_DEFAULT == tempStore.ConnectionId
							&& JSON_APPCONFIG_DEFAULT == tempStore.SiteTrackingEnabled))
						{
							upi.Sites.Add(tempStore);
						}
					}
					writeContext = JsonConvert.SerializeObject(upi);
				}
			}
			catch (Exception ex)
			{
				string methodName = "RunPluginInfo";
				Exception myEx = CreateException(ex, methodName); ;

				checkAndAddExceptionData(myEx, methodName + "_storeIdForAppConfig", storeIdForAppConfig);
				checkAndAddExceptionData(myEx, methodName + "_writeContext", writeContext);

				LogExceptionWithExceptionData(log, appConfigProvider, storeIdForAppConfig, info, methodName, myEx);

			}

			Response.Clear();
			Response.ContentType = "application/json; charset=utf-8";
			Response.Write(writeContext);
			Response.End();

		}

		protected void RunEventTable(ILog log, AppConfigProvider appConfigProvider, AcCustomer customer, NameValueCollection queries)
		{

			using (var conn = DB.dbConn())
			{
				conn.Open();
				string sql = string.Format("SELECT eh.EventID, eh.EventName, eh.CalloutURL, eh.XmlPackage, eh.Debug, eh.Active, eh.UpdatedOn, ISNULL(ac_url.ConfigValue,'') AS override_CalloutURL , ISNULL(ac_url.AppConfigID,'') AS override_CalloutURL_id, ISNULL(ac_xml.ConfigValue,'') AS override_XmlPackage, ISNULL(ac_xml.AppConfigID,'') AS override_XmlPackage_id FROM dbo.EventHandler AS eh LEFT JOIN dbo.AppConfig AS ac_url ON ac_url.Name like '{0}' + eh.EventName LEFT JOIN dbo.AppConfig AS ac_xml ON ac_xml.Name like '{1}' + eh.EventName ORDER BY EventID", APPCONFIG_ACTIVECAMPAIGN_EVENTS_URL_NAME, APPCONFIG_ACTIVECAMPAIGN_EVENTS_XMLPACKAGE_NAME);
				using (IDataReader rs = DB.GetRS(sql, conn))
				{
					while (rs.Read())
					{
						AddControlsToRunTester(
							new System.Web.UI.WebControls.Literal() { Text = rs.FieldInt("EventID").ToString() },
							new System.Web.UI.WebControls.Literal() { Text = rs.Field("EventName") },
							new System.Web.UI.WebControls.Literal() { Text = rs.Field("CalloutURL") },
							new System.Web.UI.WebControls.Literal() { Text = rs.Field("XmlPackage") },
							new System.Web.UI.WebControls.Literal() { Text = rs.Field("override_CalloutURL") },
							0 == rs.GetInt32(rs.GetOrdinal("override_CalloutURL_id")) ? null : new System.Web.UI.WebControls.HyperLink() { CssClass = "appconfig_key_link", Target = "_blank", Text = "View", NavigateUrl = AppConfigUrl(rs.GetInt32(rs.GetOrdinal("override_CalloutURL_id"))) },
							new System.Web.UI.WebControls.Literal() { Text = rs.Field("override_XmlPackage") },
							0 == rs.GetInt32(rs.GetOrdinal("override_XmlPackage_id")) ? null : new System.Web.UI.WebControls.HyperLink() { CssClass = "appconfig_key_link", Target = "_blank", Text = "View", NavigateUrl = AppConfigUrl(rs.GetInt32(rs.GetOrdinal("override_XmlPackage_id"))) },
							new System.Web.UI.WebControls.Literal() { Text = rs.FieldBool("Debug").ToString() },
							new System.Web.UI.WebControls.Literal() { Text = rs.FieldBool("Active").ToString() },
							new System.Web.UI.WebControls.Literal() { Text = rs.FieldDateTime("UpdatedOn").ToString("yyyy-MM-dd HH-mm-ss") });
					}
				}
			}

			UpdateEventSetupControls(appConfigProvider, DefaultStoreAppConfigId());

		}

		protected void RunSite(ILog log, AppConfigProvider appConfigProvider, AcCustomer customer, NameValueCollection queries)
		{
			int storeId = DefaultStoreAppConfigId();
			if (!IsPostBack)
			{
				txtScriptReplaceFind.Text = AppConfigValueString(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_FIND_NAME, storeId, null);
				txtScriptReplaceScript.Text = AppConfigValueString(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_SCRIPT_NAME, storeId, null);
				txtScriptReplaceCustomer.Text = AppConfigValueString(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_CUSTOMER_NAME, storeId, null);
				txtScriptReplaceEnabled.Text = AppConfigValueString(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_ENABLE_NAME, storeId, null);
				txtScriptEnable.Text = AppConfigValueString(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_ENABLE_NAME, storeId, null);
				lblScriptFull.Text = Server.HtmlEncode(TopicContents(APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_SCRIPT_NAME)).Replace("\r\n", "\n").Replace("\r", "\n").Replace("\n", "\n<br />"); 
			}

			hypScriptFull.NavigateUrl = TopicUrl(APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_SCRIPT_NAME);
			hypScriptReplaceFind.NavigateUrl = AppConfigUrl(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_FIND_NAME, storeId, null);
			hypScriptReplaceScript.NavigateUrl = AppConfigUrl(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_SCRIPT_NAME, storeId, null);
			hypScriptReplaceCustomer.NavigateUrl = AppConfigUrl(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_CUSTOMER_NAME, storeId, null);
			hypScriptReplaceEnabled.NavigateUrl = AppConfigUrl(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_ENABLE_NAME, storeId, null);
			hypScriptEnable.NavigateUrl = AppConfigUrl(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_ENABLE_NAME, storeId, null);

		}

		protected void RunBatchStart(ILog log, AppConfigProvider appConfigProvider, AcCustomer customer)
		{
			DebugLog(log, "RunBatch");

			try
			{

				if (0 == cmbBatchStores.Items.Count)
				{
					txtBatchEmails.Text = customer.EMail.Replace("\r\n", "").Trim();
					txtBatchStart.Text = DateTime.Now.AddDays(-1 * BATCH_DEFAULT_CUSTOMER_OFFSET_IN_DAYS).ToString("yyyy-MM-dd");
					txtBatchEnd.Text = DateTime.Now.ToString("yyyy-MM-dd");

					hypBatchCustomers.NavigateUrl = StringResourceUrl(STRINGRESOURCE_ACTIVECAMPAIGN_SQL_BATCH_CUSTOMER_NAME);
					hypBatchOrders.NavigateUrl = StringResourceUrl(STRINGRESOURCE_ACTIVECAMPAIGN_SQL_BATCH_ORDER_NAME);

					cmbBatchStores.Items.Clear();
					cmbBatchStores.Items.Add(new System.Web.UI.WebControls.ListItem("All Stores", "0"));
					foreach (var eachStore in GetStoreList())
					{
						cmbBatchStores.Items.Add(new System.Web.UI.WebControls.ListItem(eachStore.Name, eachStore.StoreID.ToString()));
					}
				}

			}
			catch (Exception ex)
			{
				LogException(log, ex);

			}
		}

		protected void RunBatchEnd(ILog log, AppConfigProvider appConfigProvider, bool orders, bool delete)
		{

			DebugLog(log, "RunBatchEnd");

			try
			{
				Dictionary<int, ActiveCampaignInfo> storeInfo = new Dictionary<int, ActiveCampaignInfo>();
				DateTime startTime = DateTime.Now;

				lblStartTime.Text = startTime.ToString("hh:mm:ss tt");
				string emailAddresses = txtBatchEmails.Text.Replace("\r\n", ",").Trim(" , ".ToCharArray());
				int storeId = int.Parse(cmbBatchStores.SelectedValue);

				if (orders)
				{
					lblCount.Text = RunBatchOrders(log, appConfigProvider, storeInfo, txtBatchStart.Text, txtBatchEnd.Text, storeId, emailAddresses, delete).ToString("0,0") + " Order(s) Batched";
				}
				else
				{
					lblCount.Text = RunBatchCustomers(log, appConfigProvider, storeInfo, txtBatchStart.Text, txtBatchEnd.Text, storeId, emailAddresses, delete).ToString("0,0") + " Customer(s) Batched";
				}

				lblEndTime.Text = DateTime.Now.ToString("hh:mm:ss tt");

				lblTotalTime.Text = (DateTime.Now - startTime).TotalMinutes.ToString("0.00") + " min(s)";

			}
			catch (Exception ex)
			{
				LogException(log, ex);

			}
		}

		protected void RunEnable(ILog log, AppConfigProvider appConfigProvider, AcCustomer customer, NameValueCollection queries)
		{

			pnlSetup.Visible = true;

			DebugLog(log, "RunEnable");
			ResetCache();

			int storeId = DefaultStoreAppConfigId();

			if (!IsPostBack)
			{

				bool firstTime = !DoesAppconfigExist(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_ACCOUNTNAME_NAME, storeId);

				using (var conn = CreateDbConnection())
				{
					conn.Open();

					using (var reader = CreateDataReader("SELECT LOWER(EventName) as EventName, CalloutURL, XmlPackage FROM dbo.EventHandler WHERE  LEN(CalloutURL)>5 AND NOT(CalloutURL like '%" + RELATIVE_FILE_PATH + "%') AND 1 = Active AND EventName IN (" + EVENT_NAMES_NEEDED + ")", conn, new System.Data.SqlClient.SqlParameter[0]))
					{
						while (reader.Read())
						{
							AddAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_EVENTS_URL_NAME + reader["EventName"], "ActiveCampaign OLD Event ", reader["CalloutURL"].ToString(), "string", "", "activecampaign", false, storeId, false);
							AddAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_EVENTS_XMLPACKAGE_NAME + reader["EventName"], "ActiveCampaign OLD Event ", reader["XmlPackage"].ToString(), "string", "", "activecampaign", false, storeId, false);
						}
					}
				}

				string sql = "UPDATE EventHandler SET CalloutURL = '{0}" + RELATIVE_FILE_PATH + "?Activate=events', Active = 1    WHERE EventName IN(" + EVENT_NAMES_NEEDED + ")";

				string domain = GetStoreHTTPLocation(true).TrimEnd('/');
				DB.ExecuteSQL(string.Format(sql, domain));

				AddAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_API_NAME, APPCONFIG_ACTIVECAMPAIGN_API_DESCRIPTION, "", APPCONFIG_ACTIVECAMPAIGN_API_TYPE, "", APPCONFIG_GROUPNAME, false, storeId);
				AddAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_ACCOUNTNAME_NAME, APPCONFIG_ACTIVECAMPAIGN_ACCOUNTNAME_DESCRIPTION, "", APPCONFIG_ACTIVECAMPAIGN_ACCOUNTNAME_TYPE, "", APPCONFIG_GROUPNAME, false, storeId);
				AddAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_DEFAULTLISTID_NAME, APPCONFIG_ACTIVECAMPAIGN_DEFAULTLISTID_DESCRIPTION, "", APPCONFIG_ACTIVECAMPAIGN_DEFAULTLISTID_TYPE, "", APPCONFIG_GROUPNAME, false, storeId);
				AddAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_URL_VERSION2_NAME, APPCONFIG_ACTIVECAMPAIGN_URL_VERSION2_DESCRIPTION, "", APPCONFIG_ACTIVECAMPAIGN_URL_VERSION2_TYPE, "", APPCONFIG_GROUPNAME, false, storeId);
				AddAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_URL_VERSION3_NAME, APPCONFIG_ACTIVECAMPAIGN_URL_VERSION3_DESCRIPTION, "", APPCONFIG_ACTIVECAMPAIGN_URL_VERSION3_TYPE, "", APPCONFIG_GROUPNAME, false, storeId);
				AddAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_CONNECTIONID_NAME, APPCONFIG_ACTIVECAMPAIGN_CONNECTIONID_DESCRIPTION, "", APPCONFIG_ACTIVECAMPAIGN_CONNECTIONID_TYPE, "", APPCONFIG_GROUPNAME, false, storeId);
				AddAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_ENABLE_NAME, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_ENABLE_DESCRIPTION, "false", APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_ENABLE_TYPE, "", APPCONFIG_GROUPNAME, false, storeId);

				txtApiKey.Text = AppConfigValueString(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_API_NAME, storeId);
				txtAccountName.Text = AppConfigValueString(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_ACCOUNTNAME_NAME, storeId);

				txtUrlVersion2.Text = AppConfigValueString(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_URL_VERSION2_NAME, storeId);
				txtUrlVersion3.Text = AppConfigValueString(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_URL_VERSION3_NAME, storeId);

				chkEnableSiteTracking.Checked = AppConfigValueBool(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_ENABLE_NAME, storeId);

				chkConnectionOnePer.Checked = AppConfigValueBool(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_CONNECTIONONLYONE_NAME, storeId, null, "true" == APPCONFIG_ACTIVECAMPAIGN_CONNECTIONONLYONE_VALUE);
				 
				if (!DoesTopicExistAndNotEmpty(APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_SCRIPT_NAME))
				{
					SetupSiteTrackingCode(appConfigProvider, storeId, log, customer);
				}

				if (!IsNullOrWhiteSpace(txtUrlVersion3.Text) && !IsNullOrWhiteSpace(txtApiKey.Text))
				{
					string defaultId = AppConfigValueString(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_DEFAULTLISTID_NAME, storeId);
					Dictionary<string, string> dic = GetLists(log, txtUrlVersion3.Text, txtApiKey.Text, ACTIVECAMPAIGN_DEFAULTLISTNAME);
					foreach (var eachKey in dic.Keys)
					{
						cmbDefaultListID.Items.Add(new System.Web.UI.WebControls.ListItem(dic[eachKey], eachKey));
						if (eachKey == defaultId)
						{
							cmbDefaultListID.SelectedValue = eachKey;
						}
					}
				}


			}
			else
			{
				ILog myLog = CreateGrayLog(appConfigProvider);

				if (null != myLog)
				{
					string methodName = "RunEnable";
					myLog.Log(LogLevel.Info, () => methodName, null, LogPairs(appConfigProvider, storeId));
				}
			}

			AddAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_CONNECTIONONLYONE_NAME, APPCONFIG_ACTIVECAMPAIGN_CONNECTIONONLYONE_DESCRIPTION, APPCONFIG_ACTIVECAMPAIGN_CONNECTIONONLYONE_VALUE, APPCONFIG_ACTIVECAMPAIGN_CONNECTIONONLYONE_TYPE, "", APPCONFIG_GROUPNAME, false, storeId, false);
			AddAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_LOG_GRAY_FACILITY_NAME, APPCONFIG_ACTIVECAMPAIGN_LOG_GRAY_FACILITY_DESCRIPTION, APPCONFIG_ACTIVECAMPAIGN_LOG_GRAY_FACILITY_VALUE, APPCONFIG_ACTIVECAMPAIGN_LOG_GRAY_FACILITY_TYPE, "", APPCONFIG_GROUPNAME, false, storeId, false);
			AddAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_LOG_GRAY_URL_NAME, APPCONFIG_ACTIVECAMPAIGN_LOG_GRAY_URL_DESCRIPTION, APPCONFIG_ACTIVECAMPAIGN_LOG_GRAY_URL_VALUE, APPCONFIG_ACTIVECAMPAIGN_LOG_GRAY_URL_TYPE, "", APPCONFIG_GROUPNAME, false, storeId, false);
			AddAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_DISABLE_UPDATECUSTOMER_UPDATEECONSHOPPINGCART_NAME, APPCONFIG_ACTIVECAMPAIGN_DISABLE_UPDATECUSTOMER_UPDATEECONSHOPPINGCART_DESCRIPTION, "false", APPCONFIG_ACTIVECAMPAIGN_DISABLE_UPDATECUSTOMER_UPDATEECONSHOPPINGCART_TYPE, "", APPCONFIG_GROUPNAME, false, storeId, false);
			AddAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_DISABLE_GRAYLOG_NAME, APPCONFIG_ACTIVECAMPAIGN_DISABLE_GRAYLOG_DESCRIPTION, APPCONFIG_ACTIVECAMPAIGN_DISABLE_GRAYLOG_VALUE, APPCONFIG_ACTIVECAMPAIGN_DISABLE_GRAYLOG_TYPE, "", APPCONFIG_GROUPNAME, false, storeId, false);
			AddAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_DISABLE_ACTIVECAMPAIGN_NAME, APPCONFIG_ACTIVECAMPAIGN_DISABLE_ACTIVECAMPAIGN_DESCRIPTION, APPCONFIG_ACTIVECAMPAIGN_DISABLE_ACTIVECAMPAIGN_VALUE, APPCONFIG_ACTIVECAMPAIGN_DISABLE_ACTIVECAMPAIGN_TYPE, "", APPCONFIG_GROUPNAME, false, storeId, false);
			AddAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_DISABLE_ACTIVECAMPAIGN_DEEPDATA_NAME, APPCONFIG_ACTIVECAMPAIGN_DISABLE_ACTIVECAMPAIGN_DEEPDATA_DESCRIPTION, APPCONFIG_ACTIVECAMPAIGN_DISABLE_ACTIVECAMPAIGN_DEEPDATA_VALUE, APPCONFIG_ACTIVECAMPAIGN_DISABLE_ACTIVECAMPAIGN_DEEPDATA_TYPE, "", APPCONFIG_GROUPNAME, false, storeId, false);
			AddAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_DISABLE_ACTIVECAMPAIGN_CUSTOMER_NAME, APPCONFIG_ACTIVECAMPAIGN_DISABLE_ACTIVECAMPAIGN_CUSTOMER_DESCRIPTION, APPCONFIG_ACTIVECAMPAIGN_DISABLE_ACTIVECAMPAIGN_CUSTOMER_VALUE, APPCONFIG_ACTIVECAMPAIGN_DISABLE_ACTIVECAMPAIGN_CUSTOMER_TYPE, "", APPCONFIG_GROUPNAME, false, storeId, false);
			AddAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_USE_STOREFRONT_ORDERS_NAME, APPCONFIG_ACTIVECAMPAIGN_USE_STOREFRONT_ORDERS_DESCRIPTION, APPCONFIG_ACTIVECAMPAIGN_USE_STOREFRONT_ORDERS_VALUE, APPCONFIG_ACTIVECAMPAIGN_USE_STOREFRONT_ORDERS_TYPE, "", APPCONFIG_GROUPNAME, false, storeId, false);
			AddAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_USE_STOREFRONT_CUSTOMERS_NAME, APPCONFIG_ACTIVECAMPAIGN_USE_STOREFRONT_CUSTOMERS_DESCRIPTION, APPCONFIG_ACTIVECAMPAIGN_USE_STOREFRONT_CUSTOMERS_VALUE, APPCONFIG_ACTIVECAMPAIGN_USE_STOREFRONT_CUSTOMERS_TYPE, "", APPCONFIG_GROUPNAME, false, storeId, false);
			AddAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_ECONORDER_CLEARAFTER_DAYS_NAME, APPCONFIG_ACTIVECAMPAIGN_ECONORDER_CLEARAFTER_DAYS_DESCRIPTION, APPCONFIG_ACTIVECAMPAIGN_ECONORDER_CLEARAFTER_DAYS_VALUE, APPCONFIG_ACTIVECAMPAIGN_ECONORDER_CLEARAFTER_DAYS_TYPE, "", APPCONFIG_GROUPNAME, false, storeId, false);
			AddAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_XMLPACKGE_USECUSTOMER_NAME, APPCONFIG_ACTIVECAMPAIGN_XMLPACKGE_USECUSTOMER_DESCRIPTION, APPCONFIG_ACTIVECAMPAIGN_XMLPACKGE_USECUSTOMER_VALUE, APPCONFIG_ACTIVECAMPAIGN_XMLPACKGE_USECUSTOMER_TYPE, "", APPCONFIG_GROUPNAME, false, storeId, false);
			AddAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_AUTOMATION_ABANDONCART_NAME, APPCONFIG_ACTIVECAMPAIGN_AUTOMATION_ABANDONCART_DESCRIPTION, APPCONFIG_ACTIVECAMPAIGN_AUTOMATION_ABANDONCART_VALUE, APPCONFIG_ACTIVECAMPAIGN_AUTOMATION_ABANDONCART_TYPE, "", APPCONFIG_GROUPNAME, false, storeId, false);

			AddAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_DISABLE_SITETRACKING_NAME, APPCONFIG_ACTIVECAMPAIGN_DISABLE_SITETRACKING_DESCRIPTION, APPCONFIG_ACTIVECAMPAIGN_DISABLE_SITETRACKING_VALUE, APPCONFIG_ACTIVECAMPAIGN_DISABLE_SITETRACKING_TYPE, "", APPCONFIG_GROUPNAME, false, storeId, false);
			AddAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_DISABLE_SIGNUP_NAME, APPCONFIG_ACTIVECAMPAIGN_DISABLE_SIGNUP_DESCRIPTION, APPCONFIG_ACTIVECAMPAIGN_DISABLE_SIGNUP_VALUE, APPCONFIG_ACTIVECAMPAIGN_DISABLE_SIGNUP_TYPE, "", APPCONFIG_GROUPNAME, false, storeId, false);
			AddAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_URL_SIGNIN_NAME, APPCONFIG_ACTIVECAMPAIGN_URL_SIGNIN_DESCRIPTION, APPCONFIG_ACTIVECAMPAIGN_URL_SIGNIN_VALUE, APPCONFIG_ACTIVECAMPAIGN_URL_SIGNIN_TYPE, "", APPCONFIG_GROUPNAME, false, storeId, false);
			AddAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_URL_CHECKOUT_NAME, APPCONFIG_ACTIVECAMPAIGN_URL_CHECKOUT_DESCRIPTION, APPCONFIG_ACTIVECAMPAIGN_URL_CHECKOUT_VALUE, APPCONFIG_ACTIVECAMPAIGN_URL_CHECKOUT_TYPE, "", APPCONFIG_GROUPNAME, false, storeId, false);
			AddAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_ECONORDER_AFFILIATE_CONNECTION_NAME, APPCONFIG_ACTIVECAMPAIGN_ECONORDER_AFFILIATE_CONNECTION_DESCRIPTION, APPCONFIG_ACTIVECAMPAIGN_ECONORDER_AFFILIATE_CONNECTION_VALUE, APPCONFIG_ACTIVECAMPAIGN_ECONORDER_AFFILIATE_CONNECTION_TYPE, "", APPCONFIG_GROUPNAME, false, storeId, false);
			AddAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_LOG_INTERNAL_ERRORS_NAME, APPCONFIG_ACTIVECAMPAIGN_LOG_INTERNAL_ERRORS_DESCRIPTION, APPCONFIG_ACTIVECAMPAIGN_LOG_INTERNAL_ERRORS_VALUE, APPCONFIG_ACTIVECAMPAIGN_LOG_INTERNAL_ERRORS_TYPE, "", APPCONFIG_GROUPNAME, false, storeId, false);

			AddAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_SCRIPT_NAME, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_SCRIPT_DESCRIPTION, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_SCRIPT_VALUE, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_SCRIPT_TYPE, "", APPCONFIG_GROUPNAME, false, storeId, false);
			AddAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_CUSTOMER_NAME, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_CUSTOMER_DESCRIPTION, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_CUSTOMER_VALUE, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_CUSTOMER_TYPE, "", APPCONFIG_GROUPNAME, false, storeId, false);
			AddAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_ENABLE_NAME, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_ENABLE_DESCRIPTION, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_ENABLE_VALUE, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_ENABLE_TYPE, "", APPCONFIG_GROUPNAME, false, storeId, false);
			AddAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_FIND_NAME, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_FIND_DESCRIPTION, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_FIND_VALUE, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_FIND_TYPE, "", APPCONFIG_GROUPNAME, false, storeId, false);

			AddStringResource(STRINGRESOURCE_ACTIVECAMPAIGN_SQL_BATCH_CUSTOMER_NAME, STRINGRESOURCE_ACTIVECAMPAIGN_SQL_BATCH_CUSTOMER_VALUE);
			AddStringResource(STRINGRESOURCE_ACTIVECAMPAIGN_SQL_BATCH_ORDER_NAME, STRINGRESOURCE_ACTIVECAMPAIGN_SQL_BATCH_ORDER_VALUE);

			UpdateEventSetupControls(appConfigProvider, storeId);

			NameValueCollection contentValues = null;
			string contentStateFieldData = null;

			ActiveCampaignInfo aci = CreateActiveCampaignInfo(log, appConfigProvider, storeId, false);

			contentValues = CreateFieldContentV2(log, aci, "State", "STATE");
			contentStateFieldData = ContentFromNameValueCollection("&", contentValues);
			AdditionalFieldSyncV2(aci.UrlVersion2, contentStateFieldData);

			contentValues = CreateFieldContentV2(log, aci, "Last Store Id Visited", "LAST_STORE_ID_VISITED");
			contentStateFieldData = ContentFromNameValueCollection("&", contentValues);
			AdditionalFieldSyncV2(aci.UrlVersion2, contentStateFieldData);

			contentValues = CreateFieldContentV2(log, aci, "First Purchase", "FIRST_PURCHASE");
			contentStateFieldData = ContentFromNameValueCollection("&", contentValues);
			AdditionalFieldSyncV2(aci.UrlVersion2, contentStateFieldData);

			contentValues = CreateFieldContentV2(log, aci, "Last Order Id", "LASTORDERID");
			contentStateFieldData = ContentFromNameValueCollection("&", contentValues);
			AdditionalFieldSyncV2(aci.UrlVersion2, contentStateFieldData);

		}

		protected void RunEvent(ILog log, AppConfigProvider appConfigProvider)
		{

			string eventName = "NOT LOADED";
			int storeId = -1;
			var storeUrl = "";
			var eventUrl = eventName;
			var eventXml = eventName;
			var otherStore = eventName;
			XmlDocument xml = null;
			AspdnsfEventHandler aspdnsfEvent = null;
			ActiveCampaignInfo info = null;

			try
			{

				xml = LoadFormDataXml();
				if(xml.SelectSingleNode("/EventNotification/EventStore") != null)
                {
					storeId = int.Parse(xml.SelectSingleNode("/EventNotification/EventStore").InnerText);
				}
				if(xml.SelectSingleNode("/EventNotification/EventStoreUrl") != null)
                {
					storeUrl = xml.SelectSingleNode("/EventNotification/EventStoreUrl").InnerText;
				}
				
				XmlNode eventNode = xml.SelectSingleNode("/EventNotification/Event");
				eventName = eventNode.InnerText;
				XmlNode eventData = xml.SelectSingleNode("//EventData");

				if (storeId != CurrentStoreID())
				{
					
					//we are on the wrong store, send this to the right one. 
					otherStore = string.Format("{0}{1}", xml.SelectSingleNode("/EventNotification/EventStoreUrl").InnerText.TrimEnd('/'), RELATIVE_FILE_PATH + "?Activate=events");
					string content = xml.OuterXml;
					HttpStatusCode code = RequestHelper(log, appConfigProvider, content, "POST", otherStore);
				}
				else
				{

					eventUrl = AppConfigValueString(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_EVENTS_URL_NAME + eventName.ToLower(), DefaultStoreID());
					eventXml = AppConfigValueString(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_EVENTS_XMLPACKAGE_NAME + eventName.ToLower(), DefaultStoreID());

					if (!string.IsNullOrEmpty(eventUrl) && !string.IsNullOrEmpty(eventXml))
					{
						aspdnsfEvent = new AspdnsfEventHandler(-1, eventName.ToLower(), eventUrl, eventXml, true, false);
					}

					info = CreateActiveCampaignInfo(log, appConfigProvider, storeId);

					switch (eventName)
					{

						case "AddToCart":
							RunEventAddToCart(log, appConfigProvider, eventData, info, storeId, aspdnsfEvent);
							break;
						case "RemoveFromCart":
							RunEventRemoveFromCart(log, appConfigProvider, eventData, info, storeId, aspdnsfEvent);
							break;

						case "CreateAccount":
							//NOT USED
							//RunEventCreateAccount(log,appConfigProvider,  eventData, info, storeId, aspdnsfEvent);
							break;
						case "CreateCustomer":
							RunEventCreateCustomer(log, appConfigProvider, eventData, info, storeId, aspdnsfEvent);
							break;
						case "DeleteCustomer":
							//NOT USED
							//RunEventDeleteCustomer(log,appConfigProvider,  eventData, info, storeId, aspdnsfEvent);
							break;
						case "NukeCustomer":
							//ONLY IF WSI SAYS SO
							RunEventNukeCustomer(log, appConfigProvider, eventData, info, storeId, aspdnsfEvent);
							break;
						case "UpdateCustomer":
							RunEventUpdateCustomer(log, appConfigProvider, eventData, info, storeId, aspdnsfEvent);
							break;

						case "NewOrder":
							RunEventNewOrder(log, appConfigProvider, eventData, info, storeId, aspdnsfEvent);
							break;
						case "OrderDeleted":
							//NOT USED
							//RunEventOrderDeleted(log,appConfigProvider,  eventData, info, storeId, aspdnsfEvent);
							break;
						case "OrderRefunded":
							//NOT USED
							//RunEventOrderRefunded(log,appConfigProvider,  eventData, info, storeId, aspdnsfEvent);
							break;
						case "OrderShipped":
							RunEventOrderShipped(log, appConfigProvider, eventData, info, storeId, aspdnsfEvent);
							break;
						case "OrderVoided":
							RunEventOrderVoided(log, appConfigProvider, eventData, info, storeId, aspdnsfEvent);
							break;
					}
				}
			}
			catch (Exception ex)
			{
				LogRunEventException(log, appConfigProvider, eventName, storeId, storeUrl, eventUrl, eventXml, otherStore, info, ex);
			}

			Response.Clear();
			Response.ContentType = "application/json; charset=utf-8";
			Response.Write(JsonConvert.SerializeObject(""));
			Response.End();
		}

		protected void RunAddToCart(ILog log, AppConfigProvider appConfigProvider, AcCustomer customer, NameValueCollection queries)
		{

			DebugLog(log, "RunAddToCart");

			string urlRedirect = AppConfigValueStringWithDefault(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_URL_CHECKOUT_NAME, CurrentStoreID(), null, APPCONFIG_ACTIVECAMPAIGN_URL_CHECKOUT_VALUE);
			//AbandonedCart ac = null;

			//if (queries.AllKeys.Contains("Token"))
			//{
			//    string token = queries["Token"];

			//    if (!IsNullOrWhiteSpace(token))
			//    {
			//        ac = AbandonedCartFromToken(token);
			//    }
			//}

			//if (null != ac)
			//{
			//    ShoppingCart shoppingCart = new ShoppingCart(customer.SkinID, customer, CartTypeEnum.ShoppingCart, 0, false);
			//    List<int> shoppingCartRecordIDs = (from tableA in shoppingCart.CartItems
			//                                       select tableA.ShoppingCartRecordID).ToList();

			//    var a = shoppingCartRecordIDs.Except(ac.ShoppingCartRecordIDs).Count();
			//    var b = ac.ShoppingCartRecordIDs.Except(shoppingCartRecordIDs).Count();

			//    if (0 == a && 0 == b)
			//    {
			//        urlRedirect = "/Checkout";
			//    }

			//}

			Redirect(Context, urlRedirect);

		}

		#endregion

		#region EVENTS BY AUTOMATIONS

		protected void UpdateAutomationListing(ILog log, ActiveCampaignInfo info, List<string> automationIds)
		{
			try
			{
				chkAutoAbandonedCart.Checked = false;
				System.Web.UI.WebControls.ListItem myItem;
				AutomationService services = null;
				AutomationInfo automation = null;
				services = new AutomationService(info.ApiKey, info.UrlVersion3, false);
				lstAutomations.Items.Clear();
				automation = services.GetAll();
				myItem = new System.Web.UI.WebControls.ListItem() { Text = "No Automations Selected", Value = "-1" };
				if (null != automation && null != automation.Automations)
				{
					foreach (var eachAutomation in automation.Automations)
					{
						//document.getElementById('chkAutoAbandonedCart').checked = "true" == item.options[item.selectedIndex].getAttribute('ChkAbandoned'); 
						if (null != eachAutomation)
						{
							myItem = new System.Web.UI.WebControls.ListItem() { Text = eachAutomation.Name, Value = eachAutomation.Id.ToString() };
							myItem.Attributes.Add("AutomationName", eachAutomation.Name);
							myItem.Attributes.Add("Defaultscreenshot", eachAutomation.Defaultscreenshot);
							myItem.Attributes.Add("Status", eachAutomation.Status.ToString());
							myItem.Attributes.Add("Entered", eachAutomation.Entered.ToString());
							myItem.Attributes.Add("Exited", eachAutomation.Exited.ToString());
							myItem.Attributes.Add("Mdate", (eachAutomation.Mdate.HasValue ? eachAutomation.Mdate.Value.ToString("yyyy-MM-dd") : ""));
							myItem.Attributes.Add("Cdate", (eachAutomation.Cdate.HasValue ? eachAutomation.Cdate.Value.ToString("yyyy-MM-dd") : ""));
							myItem.Attributes.Add("ChkAbandoned", (automationIds.Contains(eachAutomation.Id.ToString()) ? "true" : "false"));

							lstAutomations.Items.Add(myItem);
						}
					}
				}
			}
			catch (Exception ex)
			{
				log.Log(LogLevel.Error, () => ex.Message, ex, null);
			}

		}

		#endregion

		#region EVENTS BY CONFIG

		protected Dictionary<string, string> OtherAppconfigsByNameDescription()
		{
			Dictionary<string, string> returnValue = new Dictionary<string, string>();

			List<string> eventNames = OverrideEventNames();

			foreach (var eachEventName in eventNames)
			{

				if (!returnValue.ContainsKey(eachEventName))
				{
					returnValue.Add(eachEventName, "REROUTE EVENT NAME");
				}

				if (!returnValue.ContainsKey(APPCONFIG_ACTIVECAMPAIGN_EVENTS_XMLPACKAGE_NAME + eachEventName.Replace(APPCONFIG_ACTIVECAMPAIGN_EVENTS_URL_NAME, "")))
				{
					returnValue.Add(APPCONFIG_ACTIVECAMPAIGN_EVENTS_XMLPACKAGE_NAME + eachEventName.Replace(APPCONFIG_ACTIVECAMPAIGN_EVENTS_URL_NAME, ""), "REROUTE EVENT XMLPACKAGE");
				}
			}

			if (!returnValue.ContainsKey(APPCONFIG_ACTIVECAMPAIGN_CONNECTIONONLYONE_NAME))
			{
				returnValue.Add(APPCONFIG_ACTIVECAMPAIGN_CONNECTIONONLYONE_NAME, APPCONFIG_ACTIVECAMPAIGN_CONNECTIONONLYONE_DESCRIPTION);
			}

			if (!returnValue.ContainsKey(APPCONFIG_ACTIVECAMPAIGN_DISABLE_ACTIVECAMPAIGN_CUSTOMER_NAME))
			{
				returnValue.Add(APPCONFIG_ACTIVECAMPAIGN_DISABLE_ACTIVECAMPAIGN_CUSTOMER_NAME, APPCONFIG_ACTIVECAMPAIGN_DISABLE_ACTIVECAMPAIGN_CUSTOMER_DESCRIPTION);
			}

			if (!returnValue.ContainsKey(APPCONFIG_ACTIVECAMPAIGN_DISABLE_ACTIVECAMPAIGN_DEEPDATA_NAME))
			{
				returnValue.Add(APPCONFIG_ACTIVECAMPAIGN_DISABLE_ACTIVECAMPAIGN_DEEPDATA_NAME, APPCONFIG_ACTIVECAMPAIGN_DISABLE_ACTIVECAMPAIGN_DEEPDATA_DESCRIPTION);
			}

			if (!returnValue.ContainsKey(APPCONFIG_ACTIVECAMPAIGN_ACCOUNTNAME_NAME))
			{
				returnValue.Add(APPCONFIG_ACTIVECAMPAIGN_ACCOUNTNAME_NAME, APPCONFIG_ACTIVECAMPAIGN_ACCOUNTNAME_DESCRIPTION);
			}

			if (!returnValue.ContainsKey(APPCONFIG_ACTIVECAMPAIGN_API_NAME))
			{
				returnValue.Add(APPCONFIG_ACTIVECAMPAIGN_API_NAME, APPCONFIG_ACTIVECAMPAIGN_API_DESCRIPTION);
			}

			if (!returnValue.ContainsKey(APPCONFIG_ACTIVECAMPAIGN_DEFAULTLISTID_NAME))
			{
				returnValue.Add(APPCONFIG_ACTIVECAMPAIGN_DEFAULTLISTID_NAME, APPCONFIG_ACTIVECAMPAIGN_DEFAULTLISTID_DESCRIPTION);
			}

			if (!returnValue.ContainsKey(APPCONFIG_ACTIVECAMPAIGN_URL_VERSION2_NAME))
			{
				returnValue.Add(APPCONFIG_ACTIVECAMPAIGN_URL_VERSION2_NAME, APPCONFIG_ACTIVECAMPAIGN_URL_VERSION2_DESCRIPTION);
			}

			if (!returnValue.ContainsKey(APPCONFIG_ACTIVECAMPAIGN_URL_VERSION3_NAME))
			{
				returnValue.Add(APPCONFIG_ACTIVECAMPAIGN_URL_VERSION3_NAME, APPCONFIG_ACTIVECAMPAIGN_URL_VERSION3_DESCRIPTION);
			}

			if (!returnValue.ContainsKey(APPCONFIG_ACTIVECAMPAIGN_CONNECTIONID_NAME))
			{
				returnValue.Add(APPCONFIG_ACTIVECAMPAIGN_CONNECTIONID_NAME, APPCONFIG_ACTIVECAMPAIGN_CONNECTIONID_DESCRIPTION);
			}

			if (!returnValue.ContainsKey(APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_ENABLE_NAME))
			{
				returnValue.Add(APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_ENABLE_NAME, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_ENABLE_DESCRIPTION);
			}

			if (!returnValue.ContainsKey(APPCONFIG_ACTIVECAMPAIGN_LOG_GRAY_FACILITY_NAME))
			{
				returnValue.Add(APPCONFIG_ACTIVECAMPAIGN_LOG_GRAY_FACILITY_NAME, APPCONFIG_ACTIVECAMPAIGN_LOG_GRAY_FACILITY_DESCRIPTION);
			}

			if (!returnValue.ContainsKey(APPCONFIG_ACTIVECAMPAIGN_LOG_GRAY_URL_NAME))
			{
				returnValue.Add(APPCONFIG_ACTIVECAMPAIGN_LOG_GRAY_URL_NAME, APPCONFIG_ACTIVECAMPAIGN_LOG_GRAY_URL_DESCRIPTION);
			}

			if (!returnValue.ContainsKey(APPCONFIG_ACTIVECAMPAIGN_DISABLE_UPDATECUSTOMER_UPDATEECONSHOPPINGCART_NAME))
			{
				returnValue.Add(APPCONFIG_ACTIVECAMPAIGN_DISABLE_UPDATECUSTOMER_UPDATEECONSHOPPINGCART_NAME, APPCONFIG_ACTIVECAMPAIGN_DISABLE_UPDATECUSTOMER_UPDATEECONSHOPPINGCART_DESCRIPTION);
			}

			//if (!returnValue.ContainsKey(APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_CONTENT_NAME))
			//{
			//    returnValue.Add(APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_CONTENT_NAME, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_CONTENT_DESCRIPTION);
			//}

			//if (!returnValue.ContainsKey(APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_FROM_EMAIL_NAME))
			//{
			//    returnValue.Add(APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_FROM_EMAIL_NAME, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_FROM_EMAIL_DESCRIPTION);
			//}

			//if (!returnValue.ContainsKey(APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_FROM_ENABLE_NAME))
			//{
			//    returnValue.Add(APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_FROM_ENABLE_NAME, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_FROM_ENABLE_DESCRIPTION);
			//}

			//if (!returnValue.ContainsKey(APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_BY_ENABLE_NAME))
			//{
			//    returnValue.Add(APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_BY_ENABLE_NAME, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_BY_ENABLE_DESCRIPTION);
			//}

			//if (!returnValue.ContainsKey(APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_BY_EMAIL_NAME))
			//{
			//    returnValue.Add(APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_BY_EMAIL_NAME, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_BY_EMAIL_DESCRIPTION);
			//} 

			if (!returnValue.ContainsKey(APPCONFIG_ACTIVECAMPAIGN_DISABLE_ACTIVECAMPAIGN_NAME))
			{
				returnValue.Add(APPCONFIG_ACTIVECAMPAIGN_DISABLE_ACTIVECAMPAIGN_NAME, APPCONFIG_ACTIVECAMPAIGN_DISABLE_ACTIVECAMPAIGN_DESCRIPTION);
			}

			if (!returnValue.ContainsKey(APPCONFIG_ACTIVECAMPAIGN_DISABLE_GRAYLOG_NAME))
			{
				returnValue.Add(APPCONFIG_ACTIVECAMPAIGN_DISABLE_GRAYLOG_NAME, APPCONFIG_ACTIVECAMPAIGN_DISABLE_GRAYLOG_DESCRIPTION);
			}

			if (!returnValue.ContainsKey(APPCONFIG_ACTIVECAMPAIGN_DISABLE_UPDATECUSTOMER_UPDATEECONSHOPPINGCART_NAME))
			{
				returnValue.Add(APPCONFIG_ACTIVECAMPAIGN_DISABLE_UPDATECUSTOMER_UPDATEECONSHOPPINGCART_NAME, APPCONFIG_ACTIVECAMPAIGN_DISABLE_UPDATECUSTOMER_UPDATEECONSHOPPINGCART_DESCRIPTION);
			}

			if (!returnValue.ContainsKey(APPCONFIG_ACTIVECAMPAIGN_ECONORDER_CLEARAFTER_DAYS_NAME))
			{
				returnValue.Add(APPCONFIG_ACTIVECAMPAIGN_ECONORDER_CLEARAFTER_DAYS_NAME, APPCONFIG_ACTIVECAMPAIGN_ECONORDER_CLEARAFTER_DAYS_DESCRIPTION);
			}

			if (!returnValue.ContainsKey(APPCONFIG_ACTIVECAMPAIGN_LOG_GRAY_FACILITY_NAME))
			{
				returnValue.Add(APPCONFIG_ACTIVECAMPAIGN_LOG_GRAY_FACILITY_NAME, APPCONFIG_ACTIVECAMPAIGN_LOG_GRAY_FACILITY_DESCRIPTION);
			}

			if (!returnValue.ContainsKey(APPCONFIG_ACTIVECAMPAIGN_LOG_GRAY_URL_NAME))
			{
				returnValue.Add(APPCONFIG_ACTIVECAMPAIGN_LOG_GRAY_URL_NAME, APPCONFIG_ACTIVECAMPAIGN_LOG_GRAY_URL_DESCRIPTION);
			}

			if (!returnValue.ContainsKey(APPCONFIG_ACTIVECAMPAIGN_USE_STOREFRONT_CUSTOMERS_NAME))
			{
				returnValue.Add(APPCONFIG_ACTIVECAMPAIGN_USE_STOREFRONT_CUSTOMERS_NAME, APPCONFIG_ACTIVECAMPAIGN_USE_STOREFRONT_CUSTOMERS_DESCRIPTION);
			}

			if (!returnValue.ContainsKey(APPCONFIG_ACTIVECAMPAIGN_USE_STOREFRONT_ORDERS_NAME))
			{
				returnValue.Add(APPCONFIG_ACTIVECAMPAIGN_USE_STOREFRONT_ORDERS_NAME, APPCONFIG_ACTIVECAMPAIGN_USE_STOREFRONT_ORDERS_DESCRIPTION);
			}

			if (!returnValue.ContainsKey(APPCONFIG_ACTIVECAMPAIGN_XMLPACKGE_USECUSTOMER_NAME))
			{
				returnValue.Add(APPCONFIG_ACTIVECAMPAIGN_XMLPACKGE_USECUSTOMER_NAME, APPCONFIG_ACTIVECAMPAIGN_XMLPACKGE_USECUSTOMER_DESCRIPTION);
			}

			if (!returnValue.ContainsKey(APPCONFIG_ACTIVECAMPAIGN_AUTOMATION_ABANDONCART_NAME))
			{
				returnValue.Add(APPCONFIG_ACTIVECAMPAIGN_AUTOMATION_ABANDONCART_NAME, APPCONFIG_ACTIVECAMPAIGN_AUTOMATION_ABANDONCART_DESCRIPTION);
			}

			if (!returnValue.ContainsKey(APPCONFIG_ACTIVECAMPAIGN_DISABLE_SIGNUP_NAME))
			{
				returnValue.Add(APPCONFIG_ACTIVECAMPAIGN_DISABLE_SIGNUP_NAME, APPCONFIG_ACTIVECAMPAIGN_DISABLE_SIGNUP_DESCRIPTION);
			}

			if (!returnValue.ContainsKey(APPCONFIG_ACTIVECAMPAIGN_URL_SIGNIN_NAME))
			{
				returnValue.Add(APPCONFIG_ACTIVECAMPAIGN_URL_SIGNIN_NAME, APPCONFIG_ACTIVECAMPAIGN_URL_SIGNIN_DESCRIPTION);
			}

			if (!returnValue.ContainsKey(APPCONFIG_ACTIVECAMPAIGN_URL_CHECKOUT_NAME))
			{
				returnValue.Add(APPCONFIG_ACTIVECAMPAIGN_URL_CHECKOUT_NAME, APPCONFIG_ACTIVECAMPAIGN_URL_CHECKOUT_DESCRIPTION);
			}

			if (!returnValue.ContainsKey(APPCONFIG_ACTIVECAMPAIGN_ECONORDER_AFFILIATE_CONNECTION_NAME))
			{
				returnValue.Add(APPCONFIG_ACTIVECAMPAIGN_ECONORDER_AFFILIATE_CONNECTION_NAME, APPCONFIG_ACTIVECAMPAIGN_ECONORDER_AFFILIATE_CONNECTION_DESCRIPTION);
			}

			if (!returnValue.ContainsKey(APPCONFIG_ACTIVECAMPAIGN_DISABLE_SITETRACKING_NAME))
			{
				returnValue.Add(APPCONFIG_ACTIVECAMPAIGN_DISABLE_SITETRACKING_NAME, APPCONFIG_ACTIVECAMPAIGN_DISABLE_SITETRACKING_DESCRIPTION);
			}

			if (!returnValue.ContainsKey(APPCONFIG_ACTIVECAMPAIGN_LOG_INTERNAL_ERRORS_NAME))
			{
				returnValue.Add(APPCONFIG_ACTIVECAMPAIGN_LOG_INTERNAL_ERRORS_NAME, APPCONFIG_ACTIVECAMPAIGN_LOG_INTERNAL_ERRORS_DESCRIPTION);
			}

			if (!returnValue.ContainsKey(APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_SCRIPT_NAME))
			{
				returnValue.Add(APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_SCRIPT_NAME, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_SCRIPT_DESCRIPTION);
			}

			if (!returnValue.ContainsKey(APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_SCRIPT_NAME))
			{
				returnValue.Add(APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_SCRIPT_NAME, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_SCRIPT_DESCRIPTION);
			}

			if (!returnValue.ContainsKey(APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_CUSTOMER_NAME))
			{
				returnValue.Add(APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_CUSTOMER_NAME, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_CUSTOMER_DESCRIPTION);
			}

			if (!returnValue.ContainsKey(APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_ENABLE_NAME))
			{
				returnValue.Add(APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_ENABLE_NAME, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_ENABLE_DESCRIPTION);
			}

			if (!returnValue.ContainsKey(APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_FIND_NAME))
			{
				returnValue.Add(APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_FIND_NAME, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_FIND_DESCRIPTION);
			}

			return returnValue;
		}

		protected List<string> OverrideEventNames()
		{
			List<string> eventNames = new List<string>();
			using (var conn = CreateDbConnection())
			{
				conn.Open();

				using (var reader = CreateDataReader("SELECT Name FROM dbo.AppConfig where name like '" + APPCONFIG_ACTIVECAMPAIGN_EVENTS_URL_NAME + "%'", conn, new System.Data.SqlClient.SqlParameter[0]))
				{
					while (reader.Read())
					{
						eventNames.Add(reader["Name"].ToString());
					}
				}
			}

			return eventNames;
		}

		protected void AddControlsToRunConfig(System.Web.UI.WebControls.Literal txtName, System.Web.UI.WebControls.Literal txtValue, System.Web.UI.WebControls.Literal txtDescription, System.Web.UI.WebControls.Literal txtUsed, System.Web.UI.WebControls.HyperLink linkEdit)
		{
			System.Web.UI.WebControls.TableCell cell = null;

			tableConfig.Rows.Add(new System.Web.UI.WebControls.TableRow());
			cell = new System.Web.UI.WebControls.TableCell();
			cell.Controls.Add(txtName);
			cell.CssClass = "config_txt_name";
			tableConfig.Rows[tableConfig.Rows.Count - 1].Cells.Add(cell);

			cell = new System.Web.UI.WebControls.TableCell();
			cell.Controls.Add(txtValue);
			cell.CssClass = "config_txt_value";
			tableConfig.Rows[tableConfig.Rows.Count - 1].Cells.Add(cell);

			cell = new System.Web.UI.WebControls.TableCell();
			cell.Controls.Add(txtDescription);
			cell.CssClass = "config_txt_description";
			tableConfig.Rows[tableConfig.Rows.Count - 1].Cells.Add(cell);

			cell = new System.Web.UI.WebControls.TableCell();
			cell.Controls.Add(txtUsed);
			cell.CssClass = "config_txt_count";
			tableConfig.Rows[tableConfig.Rows.Count - 1].Cells.Add(cell);

			cell = new System.Web.UI.WebControls.TableCell();
			cell.Controls.Add(linkEdit);
			cell.CssClass = "config_link";
			tableConfig.Rows[tableConfig.Rows.Count - 1].Cells.Add(cell);
		}

		protected void AddControlsToRunTester(System.Web.UI.WebControls.Literal txtId, System.Web.UI.WebControls.Literal txtName, System.Web.UI.WebControls.Literal txtCallOut, System.Web.UI.WebControls.Literal txtXmlPackage, System.Web.UI.WebControls.Literal txtOverrideCallOut, System.Web.UI.WebControls.HyperLink lnkOverrideCallOutId, System.Web.UI.WebControls.Literal txtOverrideXmlPackage, System.Web.UI.WebControls.HyperLink lnkOverrideXmlPackageId, System.Web.UI.WebControls.Literal txtDedug, System.Web.UI.WebControls.Literal txtActive, System.Web.UI.WebControls.Literal txtUpgrade)
		{
			System.Web.UI.WebControls.TableCell cell = null;

			tableEventAll.Rows.Add(new System.Web.UI.WebControls.TableRow());
			cell = new System.Web.UI.WebControls.TableCell();
			cell.Controls.Add(txtId);
			cell.CssClass = "tester_txt_id";
			tableEventAll.Rows[tableEventAll.Rows.Count - 1].Cells.Add(cell);

			cell = new System.Web.UI.WebControls.TableCell();
			cell.Controls.Add(txtName);
			cell.CssClass = "tester_txt_name";
			tableEventAll.Rows[tableEventAll.Rows.Count - 1].Cells.Add(cell);

			cell = new System.Web.UI.WebControls.TableCell();
			cell.Controls.Add(txtCallOut);
			cell.CssClass = "tester_txt_callout";
			tableEventAll.Rows[tableEventAll.Rows.Count - 1].Cells.Add(cell);

			cell = new System.Web.UI.WebControls.TableCell();
			cell.Controls.Add(txtOverrideCallOut);
			cell.CssClass = "tester_txt_callout_override";
			tableEventAll.Rows[tableEventAll.Rows.Count - 1].Cells.Add(cell);

			cell = new System.Web.UI.WebControls.TableCell();
			if (null != lnkOverrideCallOutId)
			{
				cell.Controls.Add(lnkOverrideCallOutId);
			}
			cell.CssClass = "tester_hyp_callout_override";
			tableEventAll.Rows[tableEventAll.Rows.Count - 1].Cells.Add(cell);

			cell = new System.Web.UI.WebControls.TableCell();
			cell.Controls.Add(txtXmlPackage);
			cell.CssClass = "tester_txt_xmlpackage";
			tableEventAll.Rows[tableEventAll.Rows.Count - 1].Cells.Add(cell);

			cell = new System.Web.UI.WebControls.TableCell();
			cell.Controls.Add(txtOverrideXmlPackage);
			cell.CssClass = "tester_txt_xmlpackage_override";
			tableEventAll.Rows[tableEventAll.Rows.Count - 1].Cells.Add(cell);

			cell = new System.Web.UI.WebControls.TableCell();
			if (null != lnkOverrideXmlPackageId)
			{
				cell.Controls.Add(lnkOverrideXmlPackageId);
			}
			cell.CssClass = "tester_hyp_xmlpackage_override";
			tableEventAll.Rows[tableEventAll.Rows.Count - 1].Cells.Add(cell);

			cell = new System.Web.UI.WebControls.TableCell();
			cell.Controls.Add(txtDedug);
			cell.CssClass = "tester_txt_debug";
			tableEventAll.Rows[tableEventAll.Rows.Count - 1].Cells.Add(cell);

			cell = new System.Web.UI.WebControls.TableCell();
			cell.Controls.Add(txtActive);
			cell.CssClass = "tester_txt_active";
			tableEventAll.Rows[tableEventAll.Rows.Count - 1].Cells.Add(cell);

			cell = new System.Web.UI.WebControls.TableCell();
			cell.Controls.Add(txtUpgrade);
			cell.CssClass = "tester_txt_upgrade";
			tableEventAll.Rows[tableEventAll.Rows.Count - 1].Cells.Add(cell);

		}

		#endregion

		#region EVENTS BY BATCH 


		protected int RunBatchCustomers(ILog log, AppConfigProvider appConfigProvider, Dictionary<int, ActiveCampaignInfo> storeInfo, string dateStart, string dateEnd, int storeId, string emailAddresses, bool deleteCustomers)
		{
			int returnValue = 0;

			List<int> customerIds = new List<int>();
			DateTime dateTime = DateTime.Now; ;
			AcCustomer myCustomer = null;
			Dictionary<int, List<AcCustomer>> customers = new Dictionary<int, List<AcCustomer>>();

			if (string.IsNullOrWhiteSpace(emailAddresses))
			{
				emailAddresses = CreateAcCustomer(appConfigProvider, DefaultStoreAppConfigId(), Context).EMail;
			}

			using (var conn = CreateDbConnection())
			{
				conn.Open();

				SqlParameter[] sqlParameters = new SqlParameter[3]
				{
					new SqlParameter("@date_start", dateStart),
					new SqlParameter("@date_end", dateEnd),
					new SqlParameter("@store_id", storeId)
				};

				using (var reader = CreateDataReader(StringResourceValue(STRINGRESOURCE_ACTIVECAMPAIGN_SQL_BATCH_CUSTOMER_NAME), conn, sqlParameters))
				{
					while (reader.Read())
					{
						customerIds.Add(DB.RSFieldInt(reader, "CustomerID"));
					}
				}
			}

			foreach (var eachCustomerId in customerIds)
			{
				try
				{

					myCustomer = CreateAcCustomer(log, appConfigProvider, DefaultStoreAppConfigId(), eachCustomerId);
					if (!customers.ContainsKey(myCustomer.StoreID))
					{
						customers.Add(myCustomer.StoreID, new List<AcCustomer>());
					}
					customers[myCustomer.StoreID].Add(myCustomer);

					returnValue++;
				}
				catch (Exception ex)
				{
					Exception myEx = new Exception(ex.Message, ex);
					checkAndAddExceptionData(myEx, "RunBatchCustomers" + "_customerId", eachCustomerId);

					LogException(log, myEx);
				}
			}

			returnValue = customers.Values.Sum(list => list.Count);

			if (0 < returnValue)
			{

				System.Threading.Thread runner = new System.Threading.Thread(delegate ()
				{
					WorkBatchCustomers(log, appConfigProvider, emailAddresses, customers, deleteCustomers, dateStart, dateEnd);
				})
				{
					IsBackground = true
				};
				runner.Start();
			}

			return returnValue;
		}

		protected int RunBatchOrders(ILog log, AppConfigProvider appConfigProvider, Dictionary<int, ActiveCampaignInfo> storeInfo, string dateStart, string dateEnd, int storeId, string emailAddresses, bool deleteOrders)
		{
			int returnValue = 0;

			AcOrder myOrder = null;
			StringBuilder sb = new StringBuilder();
			DateTime dateTime = DateTime.MinValue;
			int tempId = 0;

			if (string.IsNullOrWhiteSpace(emailAddresses))
			{
				emailAddresses = CreateAcCustomer(appConfigProvider, DefaultStoreAppConfigId(), Context).EMail;
			}

			Dictionary<int, List<int>> orderIds = new Dictionary<int, List<int>>();
			using (var conn = CreateDbConnection())
			{
				conn.Open();

				SqlParameter[] sqlParameters = new SqlParameter[3]
				{
					new SqlParameter("@date_start", dateStart),
					new SqlParameter("@date_end", dateEnd),
					new SqlParameter("@store_id", storeId)
				};

				using (var reader = CreateDataReader(StringResourceValue(STRINGRESOURCE_ACTIVECAMPAIGN_SQL_BATCH_ORDER_NAME), conn, sqlParameters))
				{
					while (reader.Read())
					{
						tempId = RSFieldInt(reader, "StoreID");
						if (!orderIds.ContainsKey(tempId))
						{
							orderIds.Add(tempId, new List<int>());
						}
						orderIds[tempId].Add(RSFieldInt(reader, "OrderNumber"));
					}
				}
			}

			returnValue = orderIds.Values.Sum(list => list.Count);

			if (0 < returnValue)
			{
				Dictionary<int, AcCustomer> customers = new Dictionary<int, AcCustomer>();
				Dictionary<int, List<OrderInfo>> orders = new Dictionary<int, List<OrderInfo>>();
				foreach (var eachStore in orderIds.Keys)
				{
					foreach (var eachOrder in orderIds[eachStore])
					{
						tempId = -1;
						try
						{
							myOrder = CreateAcOrder(log, appConfigProvider, eachStore, eachOrder);
							tempId = myOrder.CustomerID;
							if (!customers.ContainsKey(tempId))
							{
								customers.Add(tempId, CreateAcCustomer(log, appConfigProvider, eachStore, tempId));
							}
							if (!orders.ContainsKey(eachStore))
							{
								orders.Add(eachStore, new List<OrderInfo>());
							}
							orders[eachStore].Add(new OrderInfo()
							{
								AcOrder = myOrder,
								Customer = customers[tempId],
							});

						}
						catch (Exception ex)
						{
							string methodName = "RunBatchOrders";
							Exception myEx = CreateException(ex, methodName);

							checkAndAddExceptionData(myEx, methodName + "_OrderId", eachOrder);
							checkAndAddExceptionData(myEx, methodName + "_CustomerId", tempId);
							checkAndAddExceptionData(myEx, methodName + "_StoreId", eachStore);

							LogException(log, myEx);
						}
					}
				}

				System.Threading.Thread runner = new System.Threading.Thread(delegate ()
				{
					WorkBatchOrders(log, appConfigProvider, emailAddresses, orders, deleteOrders, dateStart, dateEnd);
				})
				{
					IsBackground = true
				};
				runner.Start();
			}

			return returnValue;
		}

		#endregion

		#region EVENTS BY XML

		protected XmlDocument LoadFormDataXml()
		{
			XmlDocument returnValue = new XmlDocument();

			StringBuilder sb = new StringBuilder();
			int streamLength;
			int streamRead;
			Stream s = Request.InputStream;
			streamLength = Convert.ToInt32(s.Length);
			Byte[] streamArray = new Byte[streamLength];
			streamRead = s.Read(streamArray, 0, streamLength);
			for (int i = 0; i < streamLength; i++)
			{
				sb.Append(Convert.ToChar(streamArray[i]));
			}
			try
			{
				returnValue.LoadXml(sb.ToString());
			}
			catch (Exception ex)
			{
				StoreFrontLogException(ex, MessageTypeEnum.GeneralException, MessageSeverityEnum.Error);
			}

			return returnValue;
		}

		#region CART

		protected void RunEventAddToCart(ILog log, AppConfigProvider appConfigProvider, XmlNode eventData, ActiveCampaignInfo info, int storeId, AspdnsfEventHandler aspdnsfEvent)
		{

			int customerId = 0;
			int productId = 0;
			int variantId = 0;
			string chosenSize = "";
			string chosenColor = "";

			try
			{
				customerId = int.Parse(eventData["CustomerID"].InnerText);
				productId = int.Parse(eventData["ProductID"].InnerText);
				variantId = int.Parse(eventData["VariantID"].InnerText);
				chosenSize = eventData["ChosenSize"].InnerText;
				chosenColor = eventData["ChosenColor"].InnerText;

				CallEvent(log, string.Format(@"&AddToCart=true&VariantID={0}&ProductID={1}&ChosenColor={2}&ChosenSize={3}", variantId, productId, chosenColor, chosenSize), storeId, aspdnsfEvent);

				AcCustomer customer = CreateAcCustomer(log, appConfigProvider, storeId, customerId);
				Product product = new Product(productId);
				ProductVariant productVariant = new ProductVariant(variantId);

				if (ValidActiveCampaignInfo(info))
				{

					RunEventAddToCart(log, appConfigProvider, info, storeId, SourceType.RealTime, customer, chosenSize, chosenColor, product, productVariant);
				}

			}
			catch (Exception ex)
			{
				string methodName = "RunEventAddToCart";
				Exception myEx = CreateException(ex, methodName);
				checkAndAddExceptionData(myEx, methodName + "_customerId", customerId);
				checkAndAddExceptionData(myEx, methodName + "_productId", productId);
				checkAndAddExceptionData(myEx, methodName + "_variantId", variantId);
				checkAndAddExceptionData(myEx, methodName + "_chosenSize", chosenSize);
				checkAndAddExceptionData(myEx, methodName + "_chosenColor", chosenColor);

				if (ex == myEx)
				{
					throw;
				}
				else
				{
					throw myEx;
				}
			}

		}

		protected void RunEventRemoveFromCart(ILog log, AppConfigProvider appConfigProvider, XmlNode eventData, ActiveCampaignInfo info, int storeId, AspdnsfEventHandler aspdnsfEvent)
		{

			int productId = 0;
			int variantId = 0;
			int customerId = 0;

			try
			{
				variantId = int.Parse(eventData["VariantID"].InnerText);
				customerId = int.Parse(eventData["CustomerID"].InnerText);
				if (!string.IsNullOrWhiteSpace(eventData["ProductID"].InnerText))
				{
					productId = int.Parse(eventData["ProductID"].InnerText);
				}

				CallEvent(log, string.Format("&RemoveFromCart=true&VariantID={0}&ProductID={1}", variantId, productId), storeId, aspdnsfEvent);

				Product product = null;
				ProductVariant productVariant = new ProductVariant(variantId);
				AcCustomer customer = CreateAcCustomer(log, appConfigProvider, storeId, customerId);

				if (0 == productId)
				{
					productId = productVariant.ProductID;
				}
				product = new Product(productId);

				if (ValidActiveCampaignInfo(info))
				{
					RunEventRemoveFromCart(log, appConfigProvider, info, storeId, SourceType.RealTime, customer, product, productVariant);
				}
			}
			catch (Exception ex)
			{
				string methodName = "RunEventRemoveFromCart";
				Exception myEx = CreateException(ex, methodName);
				checkAndAddExceptionData(myEx, methodName + "_productId", productId);
				checkAndAddExceptionData(myEx, methodName + "_variantId", variantId);
				checkAndAddExceptionData(myEx, methodName + "_customerId", customerId);

				if (ex == myEx)
				{
					throw;
				}
				else
				{
					throw myEx;
				}
			}

		}

		#endregion

		#region CUSTOMER

		//NOT IN USE
		protected void RunEventCreateAccount(ILog log, AppConfigProvider appConfigProvider, XmlNode eventData, ActiveCampaignInfo info, int storeId, AspdnsfEventHandler aspdnsfEvent)
		{

			int customerId = 0;

			try
			{
				customerId = int.Parse(eventData["CustomerID"].InnerText);

				CallEvent(log, String.Format("&CreateCustomer=true&CreatedCustomerID={0}", customerId), storeId, aspdnsfEvent);

				AcCustomer customer = CreateAcCustomer(log, appConfigProvider, storeId, customerId);

				if (ValidActiveCampaignInfo(info))
				{
					RunEventCreateAccount(log, appConfigProvider, info, storeId, SourceType.RealTime, customer);
				}
			}
			catch (Exception ex)
			{
				string methodName = "RunEventCreateAccount";
				Exception myEx = CreateException(ex, methodName);
				checkAndAddExceptionData(myEx, methodName + "_customerId", customerId);

				if (ex == myEx)
				{
					throw;
				}
				else
				{
					throw myEx;
				}
			}

		}

		protected void RunEventCreateCustomer(ILog log, AppConfigProvider appConfigProvider, XmlNode eventData, ActiveCampaignInfo info, int storeId, AspdnsfEventHandler aspdnsfEvent)
		{

			int customerId = 0;

			try
			{
				customerId = int.Parse(eventData["CustomerID"].InnerText);

				CallEvent(log, String.Format("&CreateCustomer=true&CreatedCustomerID={0}", customerId), storeId, aspdnsfEvent);

				AcCustomer customer = CreateAcCustomer(log, appConfigProvider, storeId, customerId);

				if (ValidActiveCampaignInfo(info))
				{
					RunEventCreateCustomer(log, appConfigProvider, info, storeId, SourceType.RealTime, customer);
				}
			}
			catch (Exception ex)
			{
				string methodName = "RunEventCreateCustomer";
				Exception myEx = CreateException(ex, methodName);
				checkAndAddExceptionData(myEx, methodName + "_customerId", customerId);

				throw myEx;
			}

		}

		//NOT IN USE
		protected void RunEventDeleteCustomer(ILog log, AppConfigProvider appConfigProvider, XmlNode eventData, ActiveCampaignInfo info, int storeId, AspdnsfEventHandler aspdnsfEvent)
		{

			int customerId = 0;

			try
			{
				customerId = int.Parse(eventData["CustomerID"].InnerText);

				//CallEvent(log, string.Format("&RemoveFromCart=true&VariantID={0}&ProductID={1}", variantId, productId), storeId, aspdnsfEvent);

				AcCustomer customer = CreateAcCustomer(log, appConfigProvider, storeId, customerId);

				if (ValidActiveCampaignInfo(info))
				{
					RunEventDeleteCustomer(log, appConfigProvider, info, storeId, SourceType.RealTime, customer);
				}
			}
			catch (Exception ex)
			{
				string methodName = "RunEventDeleteCustomer";
				Exception myEx = CreateException(ex, methodName);
				checkAndAddExceptionData(myEx, methodName + "_customerId", customerId);

				if (ex == myEx)
				{
					throw;
				}
				else
				{
					throw myEx;
				}
			}

		}

		protected void RunEventNukeCustomer(ILog log, AppConfigProvider appConfigProvider, XmlNode eventData, ActiveCampaignInfo info, int storeId, AspdnsfEventHandler aspdnsfEvent)
		{

			int customerId = 0;
			try
			{
				customerId = int.Parse(eventData["CustomerID"].InnerText);

				CallEvent(log, "&NukeCustomer=true", storeId, aspdnsfEvent);

				AcCustomer customer = CreateAcCustomer(log, appConfigProvider, storeId, customerId);

				if (ValidActiveCampaignInfo(info))
				{
					RunEventNukeCustomer(log, appConfigProvider, info, storeId, SourceType.RealTime, customer);
				}
			}
			catch (Exception ex)
			{
				string methodName = "RunEventNukeCustomer";
				Exception myEx = CreateException(ex, methodName);
				checkAndAddExceptionData(myEx, methodName + "_customerId", customerId);

				if (ex == myEx)
				{
					throw;
				}
				else
				{
					throw myEx;
				}
			}

		}

		protected void RunEventUpdateCustomer(ILog log, AppConfigProvider appConfigProvider, XmlNode eventData, ActiveCampaignInfo info, int storeId, AspdnsfEventHandler aspdnsfEvent)
		{

			int customerId = 0;

			try
			{
				customerId = int.Parse(eventData["CustomerID"].InnerText);

				CallEvent(log, "&UpdateCustomer=true&UpdatedCustomerID=" + customerId.ToString(), storeId, aspdnsfEvent);

				AcCustomer customer = CreateAcCustomer(log, appConfigProvider, storeId, customerId);

				if (ValidActiveCampaignInfo(info))
				{
					RunEventUpdateCustomer(log, appConfigProvider, info, storeId, SourceType.RealTime, customer);
				}
			}
			catch (Exception ex)
			{
				string methodName = "RunEventUpdateCustomer";
				Exception myEx = CreateException(ex, methodName);
				checkAndAddExceptionData(myEx, methodName + "_customerId", customerId);

				if (ex == myEx)
				{
					throw;
				}
				else
				{
					throw myEx;
				}
			}

		}

		#endregion

		#region ORDERS

		protected void RunEventNewOrder(ILog log, AppConfigProvider appConfigProvider, XmlNode eventData, ActiveCampaignInfo info, int storeId, AspdnsfEventHandler aspdnsfEvent)
		{

			int customerId = 0;
			int orderNumber = 0;

			try
			{

				orderNumber = int.Parse(eventData["OrderNumber"].InnerText);

				CallEvent(log, "&NewOrder=true&OrderNumber=" + orderNumber.ToString(), storeId, aspdnsfEvent);

				AcOrder order = CreateAcOrder(log, appConfigProvider, storeId, orderNumber);
				customerId = order.CustomerID;
				AcCustomer customer = CreateAcCustomer(log, appConfigProvider, storeId, customerId);

				if (ValidActiveCampaignInfo(info))
				{
					RunEventNewOrder(log, appConfigProvider, info, storeId, SourceType.RealTime, customer, order);
				}
			}
			catch (Exception ex)
			{
				string methodName = "RunEventNewOrder";
				Exception myEx = CreateException(ex, methodName);
				checkAndAddExceptionData(myEx, methodName + "_orderNumber", orderNumber);
				checkAndAddExceptionData(myEx, methodName + "_customerId", customerId);

				if (ex == myEx)
				{
					throw;
				}
				else
				{
					throw myEx;
				}
			}

		}

		//NOT IN USE
		protected void RunEventOrderDeleted(ILog log, AppConfigProvider appConfigProvider, XmlNode eventData, ActiveCampaignInfo info, int storeId, AspdnsfEventHandler aspdnsfEvent)
		{

			int customerId = 0;
			int orderNumber = 0;

			try
			{


				orderNumber = int.Parse(eventData["OrderNumber"].InnerText);

				//CallEvent(log, "&NewOrder=true&OrderNumber=" + orderNumber.ToString(), storeId, aspdnsfEvent);

				AcOrder order = CreateAcOrder(log, appConfigProvider, storeId, orderNumber);
				AcCustomer customer = CreateAcCustomer(log, appConfigProvider, storeId, order.CustomerID);

				if (ValidActiveCampaignInfo(info))
				{
					RunEventOrderDeleted(log, appConfigProvider, info, storeId, SourceType.RealTime, customer, order);
				}
			}
			catch (Exception ex)
			{
				string methodName = "RunEventOrderDeleted";
				Exception myEx = CreateException(ex, methodName);
				checkAndAddExceptionData(myEx, methodName + "_orderNumber", orderNumber);
				checkAndAddExceptionData(myEx, methodName + "_customerId", customerId);

				if (ex == myEx)
				{
					throw;
				}
				else
				{
					throw myEx;
				}
			}

		}

		//NOT IN USE
		protected void RunEventOrderRefunded(ILog log, AppConfigProvider appConfigProvider, XmlNode eventData, ActiveCampaignInfo info, int storeId, AspdnsfEventHandler aspdnsfEvent)
		{

			int customerId = 0;
			int orderNumber = 0;

			try
			{


				orderNumber = int.Parse(eventData["OrderNumber"].InnerText);

				//CallEvent(log, "&NewOrder=true&OrderNumber=" + orderNumber.ToString(), storeId, aspdnsfEvent);

				AcOrder order = CreateAcOrder(log, appConfigProvider, storeId, orderNumber);
				AcCustomer customer = CreateAcCustomer(log, appConfigProvider, storeId, order.CustomerID);

				if (ValidActiveCampaignInfo(info))
				{
					RunEventOrderRefunded(log, appConfigProvider, info, storeId, SourceType.RealTime, customer, order);
				}
			}
			catch (Exception ex)
			{
				string methodName = "RunEventOrderRefunded";
				Exception myEx = CreateException(ex, methodName);
				checkAndAddExceptionData(myEx, methodName + "_orderNumber", orderNumber);
				checkAndAddExceptionData(myEx, methodName + "_customerId", customerId);

				if (ex == myEx)
				{
					throw;
				}
				else
				{
					throw myEx;
				}
			}

		}

		protected void RunEventOrderShipped(ILog log, AppConfigProvider appConfigProvider, XmlNode eventData, ActiveCampaignInfo info, int storeId, AspdnsfEventHandler aspdnsfEvent)
		{

			int customerId = 0;
			int orderNumber = 0;

			try
			{


				orderNumber = int.Parse(eventData["OrderNumber"].InnerText);

				//CallEvent(log, "&NewOrder=true&OrderNumber=" + orderNumber.ToString(), storeId, aspdnsfEvent);

				AcOrder order = CreateAcOrder(log, appConfigProvider, storeId, orderNumber);
				AcCustomer customer = CreateAcCustomer(log, appConfigProvider, storeId, order.CustomerID);

				if (ValidActiveCampaignInfo(info))
				{
					RunEventOrderShipped(log, appConfigProvider, info, storeId, SourceType.RealTime, customer, order);
				}
			}
			catch (Exception ex)
			{
				string methodName = "RunEventOrderShipped";
				Exception myEx = CreateException(ex, methodName);
				checkAndAddExceptionData(myEx, methodName + "_orderNumber", orderNumber);
				checkAndAddExceptionData(myEx, methodName + "_customerId", customerId);

				if (ex == myEx)
				{
					throw;
				}
				else
				{
					throw myEx;
				}
			}

		}

		protected void RunEventOrderVoided(ILog log, AppConfigProvider appConfigProvider, XmlNode eventData, ActiveCampaignInfo info, int storeId, AspdnsfEventHandler aspdnsfEvent)
		{

			int customerId = 0;
			int orderNumber = 0;

			try
			{

				orderNumber = int.Parse(eventData["OrderNumber"].InnerText);

				//CallEvent(log, "&NewOrder=true&OrderNumber=" + orderNumber.ToString(), storeId, aspdnsfEvent);

				AcOrder order = CreateAcOrder(log, appConfigProvider, storeId, orderNumber);
				customerId = order.CustomerID;
				AcCustomer customer = CreateAcCustomer(log, appConfigProvider, storeId, order.CustomerID);

				if (ValidActiveCampaignInfo(info))
				{
					RunEventOrderVoided(log, appConfigProvider, info, storeId, SourceType.RealTime, customer, order);
				}
			}
			catch (Exception ex)
			{
				string methodName = "RunEventOrderVoided";
				Exception myEx = CreateException(ex, methodName);
				checkAndAddExceptionData(myEx, methodName + "_orderNumber", orderNumber);
				checkAndAddExceptionData(myEx, methodName + "_customerId", customerId);

				if (ex == myEx)
				{
					throw;
				}
				else
				{
					throw myEx;
				}
			}

		}

		#endregion

		#endregion

		#region EVENTS BY OBJECTS

		#region CART

		protected void RunEventAddToCart(ILog log, AppConfigProvider appConfigProvider, ActiveCampaignInfo info, int storeId, SourceType source, AcCustomer customer, string chosenSize, string chosenColor, Product product, ProductVariant productVariant)
		{
			if (ValidAcCustomer(customer))
			{
				FullShoppingCart sc = CreateFullShoppingCart(customer, CartTypeEnum.ShoppingCart, 0, false, storeId);
				UpdateEconShoppingCart(log, appConfigProvider, info, storeId, source, customer, sc, true, product.ProductID, productVariant.VariantID);
			}

		}

		protected void RunEventRemoveFromCart(ILog log, AppConfigProvider appConfigProvider, ActiveCampaignInfo info, int storeId, SourceType source, AcCustomer customer, Product product, ProductVariant productVariant)
		{

			if (ValidAcCustomer(customer))
			{
				FullShoppingCart sc = CreateFullShoppingCart(customer, CartTypeEnum.ShoppingCart, 0, false, storeId);
				UpdateEconShoppingCart(log, appConfigProvider, info, storeId, source, customer, sc, false, product.ProductID, productVariant.VariantID);
			}

		}

		#endregion

		#region CUSTOMER

		protected void RunEventCreateAccount(ILog log, AppConfigProvider appConfigProvider, ActiveCampaignInfo info, int storeId, SourceType source, AcCustomer customer)
		{

			if (ValidAcCustomer(customer))
			{
				UpdateCustomerVersion2(log, appConfigProvider, info, storeId, false, false, source, customer, new List<BasicCartItem>(), "RunEventCreateAccount");
			}

		}

		protected void RunEventCreateCustomer(ILog log, AppConfigProvider appConfigProvider, ActiveCampaignInfo info, int storeId, SourceType source, AcCustomer customer)
		{

			if (ValidAcCustomer(customer))
			{
				FullShoppingCart sc = CreateFullShoppingCart(customer, CartTypeEnum.ShoppingCart, 0, false, storeId);

				UpdateCustomerVersion2(log, appConfigProvider, info, storeId, false, false, source, customer, sc.CartItems, "RunEventCreateCustomer");
				UpdateEconShoppingCart(log, appConfigProvider, info, storeId, source, customer, sc);

			}

		}

		protected void RunEventDeleteCustomer(ILog log, AppConfigProvider appConfigProvider, ActiveCampaignInfo info, int storeId, SourceType source, AcCustomer customer)
		{

			if (ValidAcCustomer(customer))
			{
				NameValueCollection contentValues = ContactContentV2WithCustomer(log, info, storeId, customer);
				UpdateOrInsertNameValueCollection(log, contentValues, "api_action", "contact_delete");
				string contentData = ContentFromNameValueCollection("&", contentValues);
				ContactSyncV2(info.UrlVersion2, contentData, customer.CustomerID, "RunEventDeleteCustomer");

			}

		}

		protected void RunEventNukeCustomer(ILog log, AppConfigProvider appConfigProvider, ActiveCampaignInfo info, int storeId, SourceType source, AcCustomer customer)
		{

			if (ValidAcCustomer(customer))
			{
				NameValueCollection contentValues = ContactContentV2WithCustomer(log, info, storeId, customer);
				DebugLog(log, "RunEventNukeCustomer", contentValues);
				UpdateOrInsertNameValueCollection(log, contentValues, "api_action", "contact_delete");
				string contentData = ContentFromNameValueCollection("&", contentValues);
				ContactSyncV2(info.UrlVersion2, contentData, customer.CustomerID, "RunEventNukeCustomer");

			}

		}

		protected void RunEventUpdateCustomer(ILog log, AppConfigProvider appConfigProvider, ActiveCampaignInfo info, int storeId, SourceType source, AcCustomer customer)
		{
			if (ValidAcCustomer(customer))
			{

				List<BasicCartItem> cartItems = new List<BasicCartItem>();

				if (SourceType.RealTime == source)
				{

					if (!AppConfigValueBool(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_DISABLE_UPDATECUSTOMER_UPDATEECONSHOPPINGCART_NAME, 0, null, false))
					{

						FullShoppingCart sc = CreateFullShoppingCart(customer, CartTypeEnum.ShoppingCart, 0, false, storeId);
						cartItems = sc.CartItems;
						UpdateEconShoppingCart(log, appConfigProvider, info, storeId, source, customer, sc);
					}
				}

				UpdateCustomerVersion2(log, appConfigProvider, info, storeId, false, false, source, customer, cartItems, "RunEventUpdateCustomer");
			}
		}

		#endregion

		#region ORDERS

		protected void RunEventNewOrder(ILog log, AppConfigProvider appConfigProvider, ActiveCampaignInfo info, int storeId, SourceType source, AcCustomer customer, AcOrder order)
		{

			string methodName = "RunEventNewOrder";
			string steps = "";

			try
			{

				if (ValidAcCustomer(customer))
				{
					steps = "A";

					EcomOrderService service = CreateEcomOrderService(info);
					steps = "B";

					UpdateCustomerVersion2(log, appConfigProvider, info, storeId, true, true, source, customer, order.ShoppingCart.CartItems, methodName, order.OrderNumber);
					steps = "C";

					if (SourceType.Sync == source)
					{
						System.Threading.Thread.Sleep(500);
					}

					ClearAbondonCart(log, appConfigProvider, info, storeId, source, customer, service);
					steps = "D";

					EcomOrderWrapper requestData = CreateEcomOrderWrapper(log, appConfigProvider, info, source, customer, order);
					steps = "E"; 

					EcomOrderWrapper responseData = service.Create(requestData);
					steps = "F";

					DebugLog(log, methodName + ":Create", requestData, responseData);
					steps = "G";
				}
			}
			catch (Exception ex)
			{
				if (ex is ActiveCampaignApiRequestException)
				{ 
					if ((((ActiveCampaignApiRequestException)ex).Duplicate) )
					{
						return;
					}
				}

				Exception myEx = CreateException(ex, methodName);
				checkAndAddExceptionData(myEx, methodName + "_steps", steps);

				if (order.UseStoreFront)
				{
					for (int i = 0; null != order.CartItems && i < order.CartItems.Count; i++)
					{
						if (null == order.CartItems[i])
						{
							checkAndAddExceptionData(myEx, methodName + "_CartItems[" + i.ToString("00") + "]", null);
						}
						else
						{
							checkAndAddExceptionData(myEx, methodName + "_CartItems[" + i.ToString("00") + "].ProductID", order.CartItems[i].ProductID);
							checkAndAddExceptionData(myEx, methodName + "_CartItems[" + i.ToString("00") + "].Price", order.CartItems[i].Price);
							checkAndAddExceptionData(myEx, methodName + "_CartItems[" + i.ToString("00") + "].Quantity", order.CartItems[i].Quantity);
							checkAndAddExceptionData(myEx, methodName + "_CartItems[" + i.ToString("00") + "].ProductName", order.CartItems[i].ProductName);
						}
					}
				}
				else
				{
					for (int i = 0; i < order.ShoppingCart.CartItems.Count; i++)
					{
						if (null == order.ShoppingCart.CartItems[i])
						{
							checkAndAddExceptionData(myEx, methodName + "_CartItems[" + i.ToString("00") + "]", null);
						}
						else
						{
							checkAndAddExceptionData(myEx, methodName + "_CartItems[" + i.ToString("00") + "].ProductID", order.ShoppingCart.CartItems[i].ProductID);
							checkAndAddExceptionData(myEx, methodName + "_CartItems[" + i.ToString("00") + "].Price", CartItemCost((FullCartItem)order.ShoppingCart.CartItems[i]));
							checkAndAddExceptionData(myEx, methodName + "_CartItems[" + i.ToString("00") + "].Quantity", order.ShoppingCart.CartItems[i].Quantity);
							checkAndAddExceptionData(myEx, methodName + "_CartItems[" + i.ToString("00") + "].ProductName", ((FullCartItem)order.ShoppingCart.CartItems[i]).ProductName);
						}
					}
				}

				if (ex == myEx)
				{
					throw;
				}
				else
				{
					throw myEx;
				} 
			}

		}

		protected bool RunEventOrderDeleted(ILog log, AppConfigProvider appConfigProvider, ActiveCampaignInfo info, int storeId, SourceType source, AcCustomer customer, AcOrder order)
		{
			bool returnValue = false;

			string methodName = "RunEventOrderDeleted";
			string steps = ""; 

			try
			{

				if (ValidAcCustomer(customer))
				{
					steps = "A";

					EcomOrderService service = CreateEcomOrderService(info);
					steps = "B"; 

					IEnumerable<EcomOrderWrapper> orders = service.GetEcomOrderByOrderid(order.OrderNumber); 
					steps = "C";

					if (null != orders && 0 < orders.Count())
					{
						steps = "D";
						foreach(var eachOrder in orders)
						{

							steps = "E";
							if (null != eachOrder && null != eachOrder.EcomOrders)
							{

								steps = "F";
								foreach (var eachSubOrder in eachOrder.EcomOrders)
								{

									steps = "G";
									if (null != eachSubOrder && 0 != eachSubOrder.Id)
									{

										steps = "H";
										service.Delete(eachSubOrder.Id);
										returnValue = true;
									}
								}
							}
						} 
					}

					steps = "I"; 
				}
			}
			catch (Exception ex)
			{ 

				Exception myEx = CreateException(ex, methodName);
				checkAndAddExceptionData(myEx, methodName + "_steps", steps); 

				if (ex == myEx)
				{
					throw;
				}
				else
				{
					throw myEx;
				}
			}

			return returnValue;
		}

		protected void RunEventOrderRefunded(ILog log, AppConfigProvider appConfigProvider, ActiveCampaignInfo info, int storeId, SourceType source, AcCustomer customer, AcOrder order)
		{

		}

		protected void RunEventOrderShipped(ILog log, AppConfigProvider appConfigProvider, ActiveCampaignInfo info, int storeId, SourceType source, AcCustomer customer, AcOrder order)
		{
			if (ValidAcCustomer(customer))
			{

				UpdateCustomerVersion2(log, appConfigProvider, info, storeId, true, true, source, customer, order.ShoppingCart.CartItems, "RunEventOrderShipped", order.OrderNumber);

			}

		}

		protected void RunEventOrderVoided(ILog log, AppConfigProvider appConfigProvider, ActiveCampaignInfo info, int storeId, SourceType source, AcCustomer customer, AcOrder order)
		{
			if (ValidAcCustomer(customer))
			{

				UpdateCustomerVersion2(log, appConfigProvider, info, storeId, true, true, source, customer, order.ShoppingCart.CartItems, "RunEventOrderVoided", order.OrderNumber);

			}
		}

		#endregion

		#endregion

		#region MISC

		protected void UpdateCustomerVersion2(ILog log, AppConfigProvider appConfigProvider, ActiveCampaignInfo info, int storeId, bool skipCache, bool updateFieldsAndTagsOnly, SourceType source, AcCustomer customer, List<BasicCartItem> cartItems, string methodName, int? orderId = null)
		{
			//CacheCustomerInfoUpdate

			bool run = false;
			if (SourceType.RealTime == source && !skipCache)
			{

				string cacheValue = GenerateCacheCustomerInfo(customer);
				string currentValue = CacheCustomerInfoByKey(customer.CustomerID);
				if (cacheValue != currentValue)
				{
					run = true;
					CacheCustomerInfoUpdate(customer.CustomerID, cacheValue);
				}
			}
			else
			{
				run = true;
			}

			if (run)
			{

				NameValueCollection contentValues = null;
				if (!updateFieldsAndTagsOnly)
				{
					contentValues = ContactContentV2WithCustomer(log, info, storeId, customer);
				}
				else
				{
					contentValues = ContactContentV2WithEmail(log, info, storeId, customer.EMail);
				}

				UpdatedContactContentV2(log, appConfigProvider, info, storeId, source, customer, cartItems, orderId, contentValues, methodName);

				DebugLog(log, methodName, contentValues);
				string contentData = ContentFromNameValueCollection("&", contentValues);
				ContactSyncV2(info.UrlVersion2, contentData, customer.CustomerID, methodName);

			}

		}

		protected bool IsListsSame(List<int> listA, List<int> listB)
		{
			bool returnValue = false;

			var a = listA.Except(listB).Count();
			var b = listB.Except(listA).Count();

			returnValue = (0 == a && 0 == b);

			return returnValue;
		}

		protected AcCustomer CreateAcCustomer(AppConfigProvider appConfigProvider, int storeIdForAppConfig, HttpContext context)
		{
			return CreateAcCustomerFromCustomer(appConfigProvider, storeIdForAppConfig, CreateCustomer(context));
		}

        protected AcCustomer CreateAcCustomer(ILog log, AppConfigProvider appConfigProvider, int storeIdForAppConfig, int storeId, string emailAddress)
        {
            AcCustomer returnValue = null;

            bool useStoreFront = false;

            if (!string.IsNullOrEmpty(emailAddress))
            {
                if (useStoreFront)
                {
                    Customer customer = CreateCustomer(emailAddress);
                    returnValue = CreateAcCustomerFromCustomer(appConfigProvider, storeIdForAppConfig, customer);
                }
			}
			else
			{
				Dictionary<int, AcCustomer>  myAcCustomers = CreateAcCustomerDic(log, appConfigProvider, storeIdForAppConfig, string.Format(" c.email like '{0}", emailAddress, storeId));
				if (0 < myAcCustomers.Count)
				{
					List<AcCustomer> myCustomers = myAcCustomers.Select(x => x.Value).ToList();

					returnValue = myCustomers.Where(x => x.StoreID == storeId).FirstOrDefault();

					if (null == returnValue)
					{
						returnValue = myCustomers.Where(x => x.StoreID == 1).FirstOrDefault();
					}

					if (null == returnValue)
					{
						returnValue = myCustomers.FirstOrDefault();
					}
				}
			}

            return returnValue;
        }

		protected AcCustomer CreateAcCustomer(ILog log, AppConfigProvider appConfigProvider, int storeIdForAppConfig, int customerId)
		{
			AcCustomer returnValue = null;

			bool useStoreFront = false;

			if (useStoreFront)
			{
				Customer customer = CreateCustomer(customerId);
				returnValue = CreateAcCustomerFromCustomer(appConfigProvider, storeIdForAppConfig, customer);
			} 
			else
			{
				Dictionary<int, AcCustomer> myAcCustomers = CreateAcCustomerDic(log, appConfigProvider, storeIdForAppConfig, string.Format(" c.CustomerID = {0}", customerId));
				if (0 < myAcCustomers.Count)
				{
					returnValue = myAcCustomers.Select(x => x.Value).FirstOrDefault();
				}
			}

			return returnValue;
		}

		protected AcCustomer CreateAcCustomerFromCustomer(AppConfigProvider appConfigProvider, int storeIdForAppConfig, Customer customer)
		{
			return new AcCustomer()
			{
				IsRegistered = customer.IsRegistered,
				IsAdminUser = customer.IsAdminUser,
				IsAdminSuperUser = customer.IsAdminSuperUser,
				OKToEMail = customer.OKToEMail,
				CustomerID = customer.CustomerID,
				PrimaryBillingAddress = CreateBasicAddressFromAddress(customer.PrimaryBillingAddress),
				FirstName = customer.FirstName,
				LastName = customer.LastName,
				CustomerLevelName = customer.CustomerLevelName,
				Phone = customer.Phone,
				EMail = customer.EMail,
				LocaleSetting = customer.LocaleSetting,
				SkinID = customer.SkinID,
				StoreID = customer.StoreID
			};
        }


		protected string GetAcOrderSql(ILog log, AppConfigProvider appConfigProvider, int storeIdForAppConfig, string sqlWhereCustomers)
		{
			return string.Format(" SELECT IsRegistered, IsAdmin, OkToEmail, c.CustomerID, ISNULL(c.FirstName, '') AS FirstName, ISNULL(c.LastName, '') AS LastName, ISNULL(cl.Name, '') AS CustomerLevelName , ISNULL(c.Phone, '') AS Phone , ISNULL(c.Email, '') AS Email , ISNULL(c.LocaleSetting, '') AS LocaleSetting , c.SkinID, c.StoreID, ISNULL(a.AddressID, -1) AS Address_AddressID , ISNULL(a.ResidenceType, 0) AS Address_ResidenceType , ISNULL(a.FirstName, '') AS Address_FirstName , ISNULL(a.LastName, '') AS Address_LastName , ISNULL(a.Address1, '') AS Address_Address1  , ISNULL(a.City, '') AS Address_City , ISNULL(a.Company, '') AS Address_Company , ISNULL(a.State, '') AS Address_State , ISNULL(a.Zip, '') AS Address_Zip , ISNULL(a.Phone, '') AS Address_Phone , ISNULL(a.Country, '') AS Address_Country FROM dbo.Customer AS c LEFT JOIN dbo.CustomerLevel AS cl ON cl.CustomerLevelID = c.CustomerLevelID LEFT JOIN dbo.Address AS a ON a.AddressID = c.BillingAddressID WHERE {0}", sqlWhereCustomers);
		}

		protected int CountAcOrder(ILog log, AppConfigProvider appConfigProvider, int storeIdForAppConfig, string sqlWhereCustomers)
		{
			int returnValue = 0;

			bool useStoreFront = AppConfigValueBool(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_USE_STOREFRONT_ORDERS_NAME, storeIdForAppConfig, null, true); 
			string sql = string.Join("SELECT COUNT(*) as my_count FROM ({0}) AS fool", GetAcOrderSql(log, appConfigProvider, storeIdForAppConfig, sqlWhereCustomers)); 

			try
			{
				using (var conn = CreateDbConnection())
				{
					conn.Open();

					using (var reader = CreateDataReader(sql, conn, new SqlParameter[0]))
					{
						while (reader.Read())
						{
							returnValue = RSFieldInt(reader, "my_count");
						}
					}
				}
			}
			catch (Exception ex)
			{
				string methodName = "CountAcOrder";
				Exception myEx = CreateException(ex, methodName);

				checkAndAddExceptionData(myEx, methodName + "_sql", sql);

				LogException(log, myEx);
			}

			return returnValue;
		}

		protected Dictionary<int, AcCustomer> CreateAcCustomerDic(ILog log, AppConfigProvider appConfigProvider, int storeIdForAppConfig, string sqlWhereCustomers)  
        { 
            Dictionary<int, AcCustomer> returnValue = new Dictionary<int, AcCustomer>();

            bool useStoreFront = AppConfigValueBool(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_USE_STOREFRONT_ORDERS_NAME, storeIdForAppConfig, null, true);
            int loop = 0;
			int customerId = 0;
			int addressId = 0;
			int residenceTypeId = 0;
			AcCustomer tempCustomer = null;
			string sql = GetAcOrderSql(log, appConfigProvider, storeIdForAppConfig, sqlWhereCustomers);


			try
            {
                using (var conn = CreateDbConnection())
                {
                    conn.Open();

                    using (var reader = CreateDataReader(sql, conn, new SqlParameter[0]))
                    {
                        while (reader.Read())
						{

							loop++;
							try
                            {
                                customerId = RSFieldInt(reader, "CustomerID");
                                if (!returnValue.ContainsKey(customerId))
                                {
									tempCustomer = new AcCustomer()
									{
										Customer = null,
										CustomerID = customerId,
										CustomerLevelName = RSField(reader, "CustomerLevelName"),
										FirstName = RSField(reader, "FirstName"),
										LastName = RSField(reader, "LastName"),
										EMail = RSField(reader, "Email"),
										Phone = RSField(reader, "Phone"),
										IsAdminSuperUser = 3 == RSFieldTinyInt(reader, "IsAdmin"),
										IsAdminUser = 1 == RSFieldTinyInt(reader, "IsAdmin"),
										IsRegistered = RSFieldBool(reader, "IsRegistered"),
										OKToEMail = RSFieldBool(reader, "OkToEmail"),
										StoreID = RSFieldInt(reader, "StoreID"),
										SkinID = RSFieldInt(reader, "SkinID"),
										LocaleSetting = RSField(reader, "LocaleSetting"),
									};

									addressId = RSFieldInt(reader, "Address_AddressID");

									if (0 < addressId)
									{
										residenceTypeId = RSFieldInt(reader, "Address_ResidenceType");
										tempCustomer.PrimaryBillingAddress = new BasicAddress()
										{
											AddressId = addressId,
											Address1 = RSField(reader, "Address_Address1"),
											City = RSField(reader, "Address_City"),
											State = RSField(reader, "Address_State"),
											ZipCode = RSField(reader, "Address_Zip"),
											Phone = RSField(reader, "Address_Phone"),
											FirstName = RSField(reader, "Address_FirstName"),
											LastName = RSField(reader, "Address_LastName"),
											Company = RSField(reader, "Address_Company"),
											CountryID = RSField(reader, "Address_Country"),
											ResidenceType = 1 == residenceTypeId ? ResidenceTypes.Residential : 2 == residenceTypeId ? ResidenceTypes.Commercial : ResidenceTypes.Unknown,
										};
									}
									else
									{
										tempCustomer.PrimaryBillingAddress = new BasicAddress()
										{
											AddressId = 0,
											Address1 = "",
											City = "",
											State = "",
											ZipCode = "",
											Phone = "",
											FirstName = "",
											LastName = "",
											Company = "",
											CountryID = "",
											ResidenceType = ResidenceTypes.Unknown,
										};
									}

									returnValue.Add(customerId, tempCustomer);

								}

							}
                            catch (Exception ex)
                            {
                                string methodName = "CreateAcCustomerArray";
                                Exception myEx = CreateException(ex, methodName);

								checkAndAddExceptionData(myEx, methodName + "_loop", loop);
								checkAndAddExceptionData(myEx, methodName + "_customerId", customerId);

								LogException(log, myEx); 
                            }

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                string methodName = "CreateAcCustomerDic";
                Exception myEx = CreateException(ex, methodName);

                checkAndAddExceptionData(myEx, methodName + "_sql", sql);

                LogException(log, myEx);
            } 

            return returnValue;
        }

        protected BasicAddress CreateBasicAddressFromAddress(
#if (VERSION_SF_09_51)
				   AspDotNetStorefrontCore.Address address
#else
			Address address
#endif
			)
		{
			BasicAddress returnValue = null;

			if (null != address)
			{
				returnValue = new BasicAddress()
				{
					AddressId = address.AddressID,
					Company = address.Company,
					FirstName = address.FirstName,
					LastName = address.LastName,
					Phone = address.Phone,
					ResidenceType = address.ResidenceType,
					State = address.State,
					ZipCode = address.Zip,
					City = address.City,
					Address1 = address.Address1,
				};
			}
			else
			{

				returnValue = new BasicAddress()
				{
					AddressId = null,
					Company = "",
					FirstName = "",
					LastName = "",
					Phone = "",
					ResidenceType = ResidenceTypes.Unknown,
					State = "",
					ZipCode = "",
					City = "",
					Address1 = "",
				};
			}

			return returnValue;
		}

		protected DateTime UtcNow()
		{
			return DateTime.UtcNow;
		}

		public bool IsNullOrWhiteSpace(string value)
		{
			return string.IsNullOrWhiteSpace(value);
		}

		public string StoreLiveUrl()
		{
			return Context.Request.Url.AbsoluteUri.Replace(Context.Request.Url.PathAndQuery, "").TrimEnd('/');
		}

		public string StoreLiveUrl(string pathQuery, string defaultIfInvalidPathQuery = "")
		{
			string returnValue = defaultIfInvalidPathQuery;

			if (!IsNullOrWhiteSpace(pathQuery))
			{
				if (pathQuery.IndexOf("https:", StringComparison.OrdinalIgnoreCase)>-1 || pathQuery.IndexOf("http:", StringComparison.OrdinalIgnoreCase) > -1)
				{
					returnValue =pathQuery;
				}
				else
				{
					returnValue = StoreLiveUrl() + '/' + pathQuery.TrimStart('/');
				}
			}

			return returnValue;
		}

		public void Redirect(HttpContext context, string url)
		{
			context.Response.Redirect(url);
		}

		public string HtmlEncode(string url)
		{
			return HttpUtility.UrlEncode(url);
		}

		public byte[] ObjectToByteArray(Object obj)
		{
			byte[] returnValue = new byte[0];
			BinaryFormatter bf = new BinaryFormatter();
			using (var ms = new MemoryStream())
			{
				bf.Serialize(ms, obj);
				returnValue = ms.ToArray();
			}

			return returnValue;
		}

		public Object ByteArrayToObject(byte[] arrBytes)
		{
			object returnValue = null;
			using (var memStream = new MemoryStream())
			{
				var binForm = new BinaryFormatter();
				memStream.Write(arrBytes, 0, arrBytes.Length);
				memStream.Seek(0, SeekOrigin.Begin);
				returnValue = binForm.Deserialize(memStream);
				return returnValue;
			}
		}

		public byte[] CompressByteArray(byte[] bitOfBits)
		{
			byte[] returnValue = null;

			using (MemoryStream output = new MemoryStream())
			{
				using (DeflateStream dstream = new DeflateStream(output, CompressionLevel.Optimal))
				{
					dstream.Write(bitOfBits, 0, bitOfBits.Length);
				}
				returnValue = output.ToArray();
			}

			return returnValue;
		}

		protected string XmlSerialize<T>(T data)
		{
			string returnValue = "";

			using (var stringwriter = new System.IO.StringWriter())
			{
				var serializer = new System.Xml.Serialization.XmlSerializer(typeof(T));
				serializer.Serialize(stringwriter, data);
				returnValue = stringwriter.ToString();
			}

			return returnValue;
		}

		protected T XmlDeserialize<T>(string xmlText)
		{
			T returnValue = default(T);

			var stringReader = new System.IO.StringReader(xmlText);
			var serializer = new System.Xml.Serialization.XmlSerializer(typeof(T));
			returnValue = (T)serializer.Deserialize(stringReader);

			return returnValue;
		}

		protected string TokenFromShoppingCart(FullShoppingCart cart)
		{
			string returnValue = "";

			OldAbandonedCart ab = new OldAbandonedCart()
			{
				CustomerId = cart.Customer.CustomerID,
				ShoppingCartRecordIDs = (from tableA in cart.CartItems
										 where tableA.ShoppingCartRecId.HasValue
										 select tableA.ShoppingCartRecId.Value).ToList()
			};

			byte[] bytCustomerId = BitConverter.GetBytes(ab.CustomerId);
			byte[] bytShoppingCartRecordIDs = System.Text.Encoding.UTF8.GetBytes(string.Join(",", ab.ShoppingCartRecordIDs));

			byte[] bytRequest = new byte[bytCustomerId.Length + bytShoppingCartRecordIDs.Length];
			System.Buffer.BlockCopy(bytCustomerId, 0, bytRequest, 0, bytCustomerId.Length);
			System.Buffer.BlockCopy(bytShoppingCartRecordIDs, 0, bytRequest, bytCustomerId.Length, bytShoppingCartRecordIDs.Length);

			returnValue = HtmlEncode(Convert.ToBase64String(bytRequest));


			return returnValue;
		}

		protected OldAbandonedCart AbandonedCartFromToken(string token)
		{
			OldAbandonedCart returnValue = null;
			byte[] bytRequest = null;

			try
			{
				bytRequest = Convert.FromBase64String(token);
			}
			catch (FormatException fe)
			{

				if (token.Contains(" "))
				{
					token = token.Replace(" ", "+");
					bytRequest = Convert.FromBase64String(token);
				}
				else
				{
					throw new FormatException("Unable to counter formatting exception", fe);
				}
			}

			byte[] bytCustomerId = new byte[sizeof(int)];
			byte[] bytShoppingCartRecordIDs = new byte[bytRequest.Length - (bytCustomerId.Length)];

			System.Buffer.BlockCopy(bytRequest, 0, bytCustomerId, 0, bytCustomerId.Length);
			System.Buffer.BlockCopy(bytRequest, bytCustomerId.Length, bytShoppingCartRecordIDs, 0, bytShoppingCartRecordIDs.Length);

			returnValue = new OldAbandonedCart
			{
				CustomerId = BitConverter.ToInt32(bytCustomerId, 0),
				ShoppingCartRecordIDs = (from tableA in System.Text.Encoding.UTF8.GetString(bytShoppingCartRecordIDs).Split(',')
										 select int.Parse(tableA)).ToList()
			};

			return returnValue;
		}

		protected Exception CreateException(Exception ex, string methodName, string message = null)
		{
			return ex;
		} 

		protected void checkAndAddExceptionData(Exception ex, object key, object value)
		{
			if (!ex.Data.Contains(key))
			{
				ex.Data.Add(key, value);
			}
			else
			{

			}
		}

		protected void AddExceptionDataStore(AppConfigProvider appConfigProvider, int storeId, string methodName, Exception ex)
		{
			checkAndAddExceptionData(ex, methodName + "_storeId", storeId);

			int defaultStoreId = DefaultStoreID();
			int myStoreId = CurrentStoreID();
			checkAndAddExceptionData(ex, methodName + "_default_liveServer", AppConfigValueString(appConfigProvider, "LiveServer", defaultStoreId));
			checkAndAddExceptionData(ex, methodName + "_default_storeName", AppConfigValueString(appConfigProvider, "StoreName", defaultStoreId));

			var store = StoreFromStoreId(myStoreId);
			if (null != store)
			{
				checkAndAddExceptionData(ex, methodName + "_store.StoreID", store.StoreID);
				checkAndAddExceptionData(ex, methodName + "_store.ProductionURI", store.ProductionURI);
				checkAndAddExceptionData(ex, methodName + "_store.Name", store.Name);

				var skinProvider = new SkinProvider();
				var skin = skinProvider.GetSkinById(store.SkinID);

				if (null != skin)
				{
					checkAndAddExceptionData(ex, methodName + "_store.Skin.SkinID", skin.Id);
					checkAndAddExceptionData(ex, methodName + "_store.Skin.Name", skin.Name);
					checkAndAddExceptionData(ex, methodName + "_store.Skin.DisplayName", skin.DisplayName);
				}
				else
				{
					checkAndAddExceptionData(ex, methodName + "_store.Skin", null);
				}
			}
			else
			{
				checkAndAddExceptionData(ex, methodName + "_store", null);
			}
		}

		protected void LogRunEventException(ILog log, AppConfigProvider appConfigProvider, string eventName, int storeId, string storeUrl, string eventUrl, string eventXml, string otherStore, ActiveCampaignInfo info, Exception ex)
		{

			string methodName = "RunEvent";
			Exception myEx = CreateException(ex, methodName); ;

			checkAndAddExceptionData(myEx, methodName + "_eventName", eventName);
			checkAndAddExceptionData(myEx, methodName + "_storeId", storeId);
			checkAndAddExceptionData(myEx, methodName + "_storeUrl", storeUrl);
			checkAndAddExceptionData(myEx, methodName + "_eventUrl", eventUrl);
			checkAndAddExceptionData(myEx, methodName + "_eventXml", eventXml);

			LogExceptionWithExceptionData(log, appConfigProvider, storeId, info, methodName, myEx);

		}

		protected bool LogExceptionWithExceptionData(ILog log, AppConfigProvider appConfigProvider, int storeId, ActiveCampaignInfo info, string methodName, Exception ex)
		{
			bool returnValue = false;

			AddExceptionDataStore(appConfigProvider, storeId, methodName, ex);
			AddExceptionDataForActiveCampaignInfo(appConfigProvider, info, methodName, ex);

			checkAndAddExceptionData(ex, methodName + "_CURRENT_VERSION", CURRENT_VERSION);
			checkAndAddExceptionData(ex, methodName + "_storeFrontVersion", StoreFrontVersion());

			returnValue = LogException(log, ex);

			return returnValue;
		}

		protected void AddExceptionDataForActiveCampaignInfo(AppConfigProvider appConfigProvider, ActiveCampaignInfo info, string methodName, Exception ex)
		{
			if (null != info)
			{
				checkAndAddExceptionData(ex, methodName + "_info.DefaultListID", info.DefaultListID);
				checkAndAddExceptionData(ex, methodName + "_info.SiteTrackingEnable", info.SiteTrackingEnable);
				checkAndAddExceptionData(ex, methodName + "_info.AccountName", info.AccountName);
				checkAndAddExceptionData(ex, methodName + "_info.ConnectionId", info.ConnectionId);
			}
			else
			{
				checkAndAddExceptionData(ex, methodName + "_info", null);
			}
		}

		protected void WorkBatchOrders(ILog log, AppConfigProvider appConfigProvider, string emailAddresses, Dictionary<int, List<OrderInfo>> orderIds, bool deleteOrders, string dateStart, string dateEnd)
		{
			 
			StringBuilder sb = new StringBuilder();
			DateTime dateTime = DateTime.MinValue; 
			Dictionary<int, ActiveCampaignInfo> storeInfo = new Dictionary<int, ActiveCampaignInfo>();
			DateTime current = DateTime.Now;
			DateTime started = DateTime.Now;
			string liveServer = LiveServer();
			int[] myKeys = orderIds.Keys.ToArray();
			OrderInfo[] myOrderIds = null;
			int total = orderIds.Values.Sum(list => list.Count);
			int counter = 0;
			int good = 0;
			int errors = 0;
			int deleted = 0;
			List<int> badOrderIds = new List<int>();
			string range = " (Range " + (dateStart ?? "") + " to " + (dateEnd ?? "") + ")";

			current = DateTime.Now;
			sb = new StringBuilder("Results");
			sb.Append(BATCH_START + "Url" + BATCH_SEPERATOR + liveServer);
			sb.Append(BATCH_START + "BatchStart" + BATCH_SEPERATOR + (dateStart ?? ""));
			sb.Append(BATCH_START + "BatchEnd" + BATCH_SEPERATOR + (dateEnd ?? ""));
			sb.Append(BATCH_START + "StartTime" + BATCH_SEPERATOR + current.ToString("HH:mm:ss"));
			sb.Append(BATCH_START + "TotalOrders" + BATCH_SEPERATOR + total.ToString("000"));
			sb.Append(BATCH_START + "StoresIds" + BATCH_SEPERATOR + "[" + string.Join(",", myKeys) + "]");
			SendEmail(appConfigProvider, emailAddresses, "Order Batch - Started" + range, sb.ToString());

			for (int x = 0; x < myKeys.Length; x++)
			{

				if (!storeInfo.ContainsKey(myKeys[x]))
				{
					storeInfo.Add(myKeys[x], CreateActiveCampaignInfo(log, appConfigProvider, myKeys[x]));
				}

				liveServer = LiveServer();

				myOrderIds = orderIds[myKeys[x]].ToArray();
				for (int y = 0; y < myOrderIds.Length; y++)
				{ 
					try
					{
						if (DateTime.Now.Subtract(current).TotalMinutes >= 5)
						{
							current = DateTime.Now;
							sb = new StringBuilder("Results");
							sb.Append(BATCH_START + "Url" + BATCH_SEPERATOR + liveServer);
							sb.Append(BATCH_START + "BatchStart" + BATCH_SEPERATOR + (dateEnd ?? ""));
							sb.Append(BATCH_START + "BatchEnd" + BATCH_SEPERATOR + (dateEnd ?? ""));
							sb.Append(BATCH_START + "Time" + BATCH_SEPERATOR + current.ToString("HH:mm:ss"));
							sb.Append(BATCH_START + "TotalTime" + BATCH_SEPERATOR + (current - started).TotalMinutes.ToString("0.00") + "min(s)");
							sb.Append(BATCH_START + "Orders" + BATCH_SEPERATOR + total.ToString("000"));
							sb.Append(BATCH_START + BATCH_INDENT + "#Current" + BATCH_SEPERATOR + counter.ToString("000"));

							if (deleteOrders)
							{
								sb.Append(BATCH_START + BATCH_INDENT + "#Deleted" + BATCH_SEPERATOR + deleted.ToString("000"));
								sb.Append(BATCH_START + BATCH_INDENT + "#NonDeleted" + BATCH_SEPERATOR + (counter - deleted).ToString("000"));
							}
							else
							{
								sb.Append(BATCH_START + BATCH_INDENT + "#Imported" + BATCH_SEPERATOR + good.ToString("000"));
							}

							sb.Append(BATCH_START + BATCH_INDENT + "#Problems" + BATCH_SEPERATOR + errors.ToString("000"));
							SendEmail(appConfigProvider, emailAddresses, "Order Batch - Update " + (((double)counter) / total).ToString("0.0%"), sb.ToString());


						}

						if (deleteOrders)
						{
							if (RunEventOrderDeleted(log, appConfigProvider, storeInfo[myKeys[x]], myKeys[x], SourceType.Sync, myOrderIds[y].Customer, myOrderIds[y].AcOrder))
							{
								deleted++;
							}
						}
						else
						{
							RunEventNewOrder(log, appConfigProvider, storeInfo[myKeys[x]], myKeys[x], SourceType.Sync, myOrderIds[y].Customer, myOrderIds[y].AcOrder);
							good++;
						}

						System.Threading.Thread.Sleep(500);

					}
					catch (Exception ex)
					{
						string methodName = "RunBatchOrders";
						Exception myEx = CreateException(ex, methodName);
						badOrderIds.Add(myOrderIds[y].AcOrder.OrderNumber);

						checkAndAddExceptionData(myEx, methodName + "_OrderPlacment", y);
						checkAndAddExceptionData(myEx, methodName + "_StorePlacment", x);
						checkAndAddExceptionData(myEx, methodName + "_StoreId", myKeys[x]);
						checkAndAddExceptionData(myEx, methodName + "_orderNumber", myOrderIds[y].AcOrder.OrderNumber);
						checkAndAddExceptionData(myEx, methodName + "_customerId", myOrderIds[y].AcOrder.CustomerID);

						LogException(log, myEx);
						errors++;
					}
					counter++;
				}
			}

			current = DateTime.Now;
			sb = new StringBuilder("Results");
			sb.Append(BATCH_START + "Url" + BATCH_SEPERATOR + liveServer);
			sb.Append(BATCH_START + "BatchStart" + BATCH_SEPERATOR + (dateStart ?? ""));
			sb.Append(BATCH_START + "BatchEnd" + BATCH_SEPERATOR + (dateEnd ?? ""));
			sb.Append(BATCH_START + "Time" + BATCH_SEPERATOR + current.ToString("HH:mm:ss"));
			sb.Append(BATCH_START + "TotalTime" + BATCH_SEPERATOR + (current - started).TotalMinutes.ToString("0.00") + "min(s)");
			sb.Append(BATCH_START + "Orders" + BATCH_SEPERATOR + total.ToString("000"));

			if (deleteOrders)
			{
				sb.Append(BATCH_START + BATCH_INDENT + "#Deleted" + BATCH_SEPERATOR + deleted.ToString("000"));
				sb.Append(BATCH_START + BATCH_INDENT + "#NonDeleted" + BATCH_SEPERATOR + (counter - deleted).ToString("000"));
			}
			else
			{
				sb.Append(BATCH_START + BATCH_INDENT + "#Imported" + BATCH_SEPERATOR + good.ToString("000"));
			}

			sb.Append(BATCH_START + BATCH_INDENT + "#Problems" + BATCH_SEPERATOR + errors.ToString("000"));
			sb.Append(BATCH_START + BATCH_INDENT + "Problems" + BATCH_SEPERATOR + "[" + string.Join(",", badOrderIds) + "]");

			SendEmail(appConfigProvider, emailAddresses, "Order Batch - Finished" + range, sb.ToString());

		}

		protected void WorkBatchCustomers(ILog log, AppConfigProvider appConfigProvider, string emailAddresses, Dictionary<int, List<AcCustomer>> customerIds, bool deleteCustomers, string dateStart, string dateEnd)
		{

			StringBuilder sb = new StringBuilder();
			DateTime dateTime = DateTime.MinValue;
			Dictionary<int, ActiveCampaignInfo> storeInfo = new Dictionary<int, ActiveCampaignInfo>();
			DateTime current = DateTime.Now;
			DateTime started = DateTime.Now;
			string liveServer = LiveServer();
			int[] myKeys = customerIds.Keys.ToArray();
			AcCustomer[] myCustomers = null;
			int total = customerIds.Values.Sum(list => list.Count);
			int counter = 0;
			int good = 0;
			int errors = 0;
			int deleted = 0; 
			List<int> badCustomerIds = new List<int>();
			string range = " (Range " + (dateStart ?? "") + " to " + (dateEnd ?? "") + ")";
			 
			current = DateTime.Now;
			sb = new StringBuilder("Results");
			sb.Append(BATCH_START + "Url" + BATCH_SEPERATOR + liveServer);
			sb.Append(BATCH_START + "BatchStart" + BATCH_SEPERATOR + (dateStart ?? ""));
			sb.Append(BATCH_START + "BatchEnd" + BATCH_SEPERATOR + (dateEnd ?? ""));
			sb.Append(BATCH_START + "StartTime" + BATCH_SEPERATOR + current.ToString("HH:mm:ss"));
			sb.Append(BATCH_START + "TotalCustomer" + BATCH_SEPERATOR + total.ToString("000"));
			sb.Append(BATCH_START + "StoresIds" + BATCH_SEPERATOR + "[" + string.Join(",", myKeys) + "]");
			SendEmail(appConfigProvider, emailAddresses, "Customer Batch - Started" + range, sb.ToString());

			for (int x = 0; x < myKeys.Length; x++)
			{

				if (!storeInfo.ContainsKey(myKeys[x]))
				{
					storeInfo.Add(myKeys[x], CreateActiveCampaignInfo(log, appConfigProvider, myKeys[x]));
				}

				liveServer = LiveServer();


				myCustomers = customerIds[myKeys[x]].ToArray();
				for (int y = 0; y < myCustomers.Length; y++)
				{ 
					try
					{
						if (DateTime.Now.Subtract(current).TotalMinutes >= 5)
						{
							current = DateTime.Now;
							sb = new StringBuilder("Results");
							sb.Append(BATCH_START + "Url" + BATCH_SEPERATOR + liveServer);
							sb.Append(BATCH_START + "BatchStart" + BATCH_SEPERATOR + (dateEnd ?? ""));
							sb.Append(BATCH_START + "BatchEnd" + BATCH_SEPERATOR + (dateEnd ?? ""));
							sb.Append(BATCH_START + "Time" + BATCH_SEPERATOR + current.ToString("HH:mm:ss"));
							sb.Append(BATCH_START + "TotalTime" + BATCH_SEPERATOR + (current - started).TotalMinutes.ToString("0.00") + "min(s)");
							sb.Append(BATCH_START + "Customers" + BATCH_SEPERATOR + total.ToString("000"));
							sb.Append(BATCH_START + BATCH_INDENT + "#Current" + BATCH_SEPERATOR + counter.ToString("000"));

							if (deleteCustomers)
							{
								sb.Append(BATCH_START + BATCH_INDENT + "#Deleted" + BATCH_SEPERATOR + deleted.ToString("000"));
								sb.Append(BATCH_START + BATCH_INDENT + "#NonDeleted" + BATCH_SEPERATOR + (counter - deleted).ToString("000"));
							}
							else
							{
								sb.Append(BATCH_START + BATCH_INDENT + "#Imported" + BATCH_SEPERATOR + good.ToString("000")); 
							}

							sb.Append(BATCH_START + BATCH_INDENT + "#Problems" + BATCH_SEPERATOR + errors.ToString("000"));
							SendEmail(appConfigProvider, emailAddresses, "Customer Batch - Update " + (((double)counter) / total).ToString("0.0%"), sb.ToString());

						}
						if (deleteCustomers)
						{
							
						}
						else
						{
							UpdateCustomerVersion2(log, appConfigProvider, storeInfo[myKeys[x]], myCustomers[y].StoreID, true, false, SourceType.Sync, myCustomers[y], new List<BasicCartItem>(), "WorkBatchCustomers", null);
							good++;
						}

					}
					catch (Exception ex)
					{
						string methodName = "RunBatchOrders";
						Exception myEx = CreateException(ex, methodName);
						badCustomerIds.Add(myCustomers[y].CustomerID);

						checkAndAddExceptionData(myEx, methodName + "_OrderPlacment", y);
						checkAndAddExceptionData(myEx, methodName + "_StorePlacment", x);
						checkAndAddExceptionData(myEx, methodName + "_StoreId", myKeys[x]);
						checkAndAddExceptionData(myEx, methodName + "_customerId", myCustomers[y].CustomerID);

						LogException(log, myEx);
						errors++;
					}
					counter++;
				}
			}

			current = DateTime.Now;
			sb = new StringBuilder("Results");
			sb.Append(BATCH_START + "Url" + BATCH_SEPERATOR + liveServer);
			sb.Append(BATCH_START + "BatchStart" + BATCH_SEPERATOR + (dateStart ?? ""));
			sb.Append(BATCH_START + "BatchEnd" + BATCH_SEPERATOR + (dateEnd ?? ""));
			sb.Append(BATCH_START + "Time" + BATCH_SEPERATOR + current.ToString("HH:mm:ss"));
			sb.Append(BATCH_START + "TotalTime" + BATCH_SEPERATOR + (current - started).TotalMinutes.ToString("0.00") + "min(s)");
			sb.Append(BATCH_START + "Customer" + BATCH_SEPERATOR + total.ToString("000"));

			if (deleteCustomers)
			{
				sb.Append(BATCH_START + BATCH_INDENT + "#Deleted" + BATCH_SEPERATOR + deleted.ToString("000"));
				sb.Append(BATCH_START + BATCH_INDENT + "#NonDeleted" + BATCH_SEPERATOR + (counter - deleted).ToString("000"));
			}
			else
			{
				sb.Append(BATCH_START + BATCH_INDENT + "#Imported" + BATCH_SEPERATOR + good.ToString("000"));
			}
			 
			sb.Append(BATCH_START + BATCH_INDENT + "#Problems" + BATCH_SEPERATOR + errors.ToString("000"));
			sb.Append(BATCH_START + BATCH_INDENT + "Problems" + BATCH_SEPERATOR + "[" + string.Join(",", badCustomerIds) + "]");

			SendEmail(appConfigProvider, emailAddresses, "Customer Batch - Finished" + range, sb.ToString());

		}

		protected string GetExceptionData(Exception ex)
		{
			StringBuilder returnValue = new StringBuilder();

			if (null != ex && null != ex.Data && 0 != ex.Data.Count)
			{
				foreach (var eachKey in ex.Data.Keys)
				{
					returnValue.Append("\r\n\tKEY " + eachKey.ToString() + ":\t");

					if (null != ex.Data[eachKey])
					{
						//bool found = false;
						//foreach (var eachType in ex.Data[eachKey].GetType().GetInterfaces())
						//{
						//	switch (eachType.Name)
						//	{
						//		case "IEnumerable":
						//			returnValue.Append("[" + string.Join(",", ex.Data[eachKey]).Cast<object>().Select(x => x.ToString()) + "]");
						//			found = true;
						//			break;
						//	}
						//}

						//if (!found)
						//{
						//	returnValue.Append(ex.Data[eachKey].ToString());
						//}
						returnValue.Append(ex.Data[eachKey].ToString());
					}
					else
					{
						returnValue.Append("{NULL}");
					}
				}

				returnValue.Append(GetExceptionData(ex.InnerException));
			}

			return returnValue.ToString();
		}

		protected System.Web.UI.WebControls.ListItem CreateListItemByStore(AppConfigProvider appConfigProvider, Store store, bool? overrideSelected = null)
		{

			System.Web.UI.WebControls.ListItem returnValue = null;

			bool selected = DoesAppconfigExistAndNotEmpty(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_API_NAME, store.StoreID, true) &&
				DoesAppconfigExistAndNotEmpty(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_ACCOUNTNAME_NAME, store.StoreID, true);

			if (overrideSelected.HasValue)
			{
				selected = overrideSelected.Value;
			}

			returnValue = new System.Web.UI.WebControls.ListItem(store.Name, store.StoreID.ToString(), true)
			{
				Selected = selected
			};
			returnValue.Attributes.Add("class", "store_enable");

			return returnValue;
		}

		protected void UpdateEventSetupControls(AppConfigProvider appConfigProvider, int storeId)
		{


			if (!IsNullOrWhiteSpace(txtAccountName.Text))
			{
				//lblEnableStores.Visible = true;
				hypEnableSiteTracking.Visible = true;
				hypUrlVersion3.Visible = true;
				hypUrlVersion2.Visible = true;
				hypDefaultListId.Visible = true;
				hypAccountName.Visible = true;
				hypApiKey.Visible = true;
				//chkEnableStores.Visible = true;

				//btnLink.Visible = true;
				//btnLink.NavigateUrl = string.Format(URL_ACTIVECAMPAIGN_ADMIN, txtAccountName.Text);

				txtUrlVersion2.Visible = true;
				txtUrlVersion3.Visible = true;
				cmbDefaultListID.Visible = true;

				lblDefaultListID.Visible = true;
				lblUrlVersion2.Visible = true;
				lblUrlVersion3.Visible = true;

				hypEnableSiteTracking.NavigateUrl = AppConfigUrl(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_ENABLE_NAME, storeId, true);
				hypConnectionOnePer.NavigateUrl = AppConfigUrl(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_CONNECTIONONLYONE_NAME, storeId, true);
				hypUrlVersion3.NavigateUrl = AppConfigUrl(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_URL_VERSION3_NAME, storeId, true);
				hypUrlVersion2.NavigateUrl = AppConfigUrl(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_URL_VERSION2_NAME, storeId, true);
				hypDefaultListId.NavigateUrl = AppConfigUrl(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_DEFAULTLISTID_NAME, storeId, true);
				hypAccountName.NavigateUrl = AppConfigUrl(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_ACCOUNTNAME_NAME, storeId, true);
				hypApiKey.NavigateUrl = AppConfigUrl(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_API_NAME, storeId, true);
				//btnSaves.Visible = true;
				//btnSave.Text = "Save to All Stores";
				//btnSave.Width = new System.Web.UI.WebControls.Unit(200, System.Web.UI.WebControls.UnitType.Pixel);
			}
			else
			{
				//lblEnableStores.Visible = false;
				hypEnableSiteTracking.Visible = false;
				hypConnectionOnePer.Visible = false;
				hypUrlVersion3.Visible = false;
				hypUrlVersion2.Visible = false;
				hypDefaultListId.Visible = false;
				hypAccountName.Visible = false;
				hypApiKey.Visible = false;
				//chkEnableStores.Visible = false;

				//btnLink.Visible = false;
				txtUrlVersion2.Visible = false;
				txtUrlVersion3.Visible = false;
				cmbDefaultListID.Visible = false;

				lblDefaultListID.Visible = false;
				lblUrlVersion2.Visible = false;
				lblUrlVersion3.Visible = false;
				//btnSaves.Visible = false;
				//btnSave.Text = "Save";
				//btnSave.Width = new System.Web.UI.WebControls.Unit(75, System.Web.UI.WebControls.UnitType.Pixel);
			}
		}

		protected void SaveSettings(bool all)
		{

			Customer customer = CreateCustomer(Context);
			ILog log = CreateLog();

			if (customer.IsRegistered && (customer.IsAdminUser || customer.IsAdminSuperUser) && !IsNullOrWhiteSpace(txtAccountName.Text) && !IsNullOrWhiteSpace(txtApiKey.Text))
			{
				try
				{

					UpdateUrlVersionIfNotSetAndAccountIs();
					Dictionary<string, string> dic;
					AppConfigProvider appConfigProvider = CreateAppConfigProvider();

					int storeId = DefaultStoreAppConfigId();

					AddAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_CONNECTIONONLYONE_NAME, APPCONFIG_ACTIVECAMPAIGN_CONNECTIONONLYONE_DESCRIPTION, APPCONFIG_ACTIVECAMPAIGN_CONNECTIONONLYONE_VALUE, APPCONFIG_ACTIVECAMPAIGN_CONNECTIONONLYONE_TYPE, "", APPCONFIG_GROUPNAME, false, storeId, false);
					AddAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_LOG_GRAY_FACILITY_NAME, APPCONFIG_ACTIVECAMPAIGN_LOG_GRAY_FACILITY_DESCRIPTION, APPCONFIG_ACTIVECAMPAIGN_LOG_GRAY_FACILITY_VALUE, APPCONFIG_ACTIVECAMPAIGN_LOG_GRAY_FACILITY_TYPE, "", APPCONFIG_GROUPNAME, false, storeId, false);
					AddAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_LOG_GRAY_URL_NAME, APPCONFIG_ACTIVECAMPAIGN_LOG_GRAY_URL_DESCRIPTION, APPCONFIG_ACTIVECAMPAIGN_LOG_GRAY_URL_VALUE, APPCONFIG_ACTIVECAMPAIGN_LOG_GRAY_URL_TYPE, "", APPCONFIG_GROUPNAME, false, storeId, false);
					AddAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_DISABLE_UPDATECUSTOMER_UPDATEECONSHOPPINGCART_NAME, APPCONFIG_ACTIVECAMPAIGN_DISABLE_UPDATECUSTOMER_UPDATEECONSHOPPINGCART_DESCRIPTION, "false", APPCONFIG_ACTIVECAMPAIGN_DISABLE_UPDATECUSTOMER_UPDATEECONSHOPPINGCART_TYPE, "", APPCONFIG_GROUPNAME, false, storeId, false);
					AddAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_DISABLE_GRAYLOG_NAME, APPCONFIG_ACTIVECAMPAIGN_DISABLE_GRAYLOG_DESCRIPTION, APPCONFIG_ACTIVECAMPAIGN_DISABLE_GRAYLOG_VALUE, APPCONFIG_ACTIVECAMPAIGN_DISABLE_GRAYLOG_TYPE, "", APPCONFIG_GROUPNAME, false, storeId, false);
					AddAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_DISABLE_ACTIVECAMPAIGN_NAME, APPCONFIG_ACTIVECAMPAIGN_DISABLE_ACTIVECAMPAIGN_DESCRIPTION, APPCONFIG_ACTIVECAMPAIGN_DISABLE_ACTIVECAMPAIGN_VALUE, APPCONFIG_ACTIVECAMPAIGN_DISABLE_ACTIVECAMPAIGN_TYPE, "", APPCONFIG_GROUPNAME, false, storeId, false);
					AddAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_DISABLE_ACTIVECAMPAIGN_DEEPDATA_NAME, APPCONFIG_ACTIVECAMPAIGN_DISABLE_ACTIVECAMPAIGN_DEEPDATA_DESCRIPTION, APPCONFIG_ACTIVECAMPAIGN_DISABLE_ACTIVECAMPAIGN_DEEPDATA_VALUE, APPCONFIG_ACTIVECAMPAIGN_DISABLE_ACTIVECAMPAIGN_DEEPDATA_TYPE, "", APPCONFIG_GROUPNAME, false, storeId, false);
					AddAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_DISABLE_ACTIVECAMPAIGN_CUSTOMER_NAME, APPCONFIG_ACTIVECAMPAIGN_DISABLE_ACTIVECAMPAIGN_CUSTOMER_DESCRIPTION, APPCONFIG_ACTIVECAMPAIGN_DISABLE_ACTIVECAMPAIGN_CUSTOMER_VALUE, APPCONFIG_ACTIVECAMPAIGN_DISABLE_ACTIVECAMPAIGN_CUSTOMER_TYPE, "", APPCONFIG_GROUPNAME, false, storeId, false);
					AddAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_USE_STOREFRONT_ORDERS_NAME, APPCONFIG_ACTIVECAMPAIGN_USE_STOREFRONT_ORDERS_DESCRIPTION, APPCONFIG_ACTIVECAMPAIGN_USE_STOREFRONT_ORDERS_VALUE, APPCONFIG_ACTIVECAMPAIGN_USE_STOREFRONT_ORDERS_TYPE, "", APPCONFIG_GROUPNAME, false, storeId, false);
					AddAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_USE_STOREFRONT_CUSTOMERS_NAME, APPCONFIG_ACTIVECAMPAIGN_USE_STOREFRONT_CUSTOMERS_DESCRIPTION, APPCONFIG_ACTIVECAMPAIGN_USE_STOREFRONT_CUSTOMERS_VALUE, APPCONFIG_ACTIVECAMPAIGN_USE_STOREFRONT_CUSTOMERS_TYPE, "", APPCONFIG_GROUPNAME, false, storeId, false);
					AddAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_ECONORDER_CLEARAFTER_DAYS_NAME, APPCONFIG_ACTIVECAMPAIGN_ECONORDER_CLEARAFTER_DAYS_DESCRIPTION, APPCONFIG_ACTIVECAMPAIGN_ECONORDER_CLEARAFTER_DAYS_VALUE, APPCONFIG_ACTIVECAMPAIGN_ECONORDER_CLEARAFTER_DAYS_TYPE, "", APPCONFIG_GROUPNAME, false, storeId, false);
					AddAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_CONNECTIONONLYONE_NAME, APPCONFIG_ACTIVECAMPAIGN_CONNECTIONONLYONE_DESCRIPTION, chkConnectionOnePer.Checked.ToString().ToLower(), APPCONFIG_ACTIVECAMPAIGN_CONNECTIONONLYONE_TYPE, "", APPCONFIG_GROUPNAME, false, storeId, false);
					AddAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_XMLPACKGE_USECUSTOMER_NAME, APPCONFIG_ACTIVECAMPAIGN_XMLPACKGE_USECUSTOMER_DESCRIPTION, APPCONFIG_ACTIVECAMPAIGN_XMLPACKGE_USECUSTOMER_VALUE, APPCONFIG_ACTIVECAMPAIGN_XMLPACKGE_USECUSTOMER_TYPE, "", APPCONFIG_GROUPNAME, false, storeId, false);

					AddAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_DISABLE_SITETRACKING_NAME, APPCONFIG_ACTIVECAMPAIGN_DISABLE_SITETRACKING_DESCRIPTION, APPCONFIG_ACTIVECAMPAIGN_DISABLE_SITETRACKING_VALUE, APPCONFIG_ACTIVECAMPAIGN_DISABLE_SITETRACKING_TYPE, "", APPCONFIG_GROUPNAME, false, storeId, false);
					AddAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_AUTOMATION_ABANDONCART_NAME, APPCONFIG_ACTIVECAMPAIGN_AUTOMATION_ABANDONCART_DESCRIPTION, APPCONFIG_ACTIVECAMPAIGN_AUTOMATION_ABANDONCART_VALUE, APPCONFIG_ACTIVECAMPAIGN_AUTOMATION_ABANDONCART_TYPE, "", APPCONFIG_GROUPNAME, false, storeId, false);
					AddAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_DISABLE_SIGNUP_NAME, APPCONFIG_ACTIVECAMPAIGN_DISABLE_SIGNUP_DESCRIPTION, APPCONFIG_ACTIVECAMPAIGN_DISABLE_SIGNUP_VALUE, APPCONFIG_ACTIVECAMPAIGN_DISABLE_SIGNUP_TYPE, "", APPCONFIG_GROUPNAME, false, storeId, false);
					AddAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_URL_SIGNIN_NAME, APPCONFIG_ACTIVECAMPAIGN_URL_SIGNIN_DESCRIPTION, APPCONFIG_ACTIVECAMPAIGN_URL_SIGNIN_VALUE, APPCONFIG_ACTIVECAMPAIGN_URL_SIGNIN_TYPE, "", APPCONFIG_GROUPNAME, false, storeId, false);
					AddAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_URL_CHECKOUT_NAME, APPCONFIG_ACTIVECAMPAIGN_URL_CHECKOUT_DESCRIPTION, APPCONFIG_ACTIVECAMPAIGN_URL_CHECKOUT_VALUE, APPCONFIG_ACTIVECAMPAIGN_URL_CHECKOUT_TYPE, "", APPCONFIG_GROUPNAME, false, storeId, false);
					AddAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_ECONORDER_AFFILIATE_CONNECTION_NAME, APPCONFIG_ACTIVECAMPAIGN_ECONORDER_AFFILIATE_CONNECTION_DESCRIPTION, APPCONFIG_ACTIVECAMPAIGN_ECONORDER_AFFILIATE_CONNECTION_VALUE, APPCONFIG_ACTIVECAMPAIGN_ECONORDER_AFFILIATE_CONNECTION_TYPE, "", APPCONFIG_GROUPNAME, false, storeId, false);
					AddAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_LOG_INTERNAL_ERRORS_NAME, APPCONFIG_ACTIVECAMPAIGN_LOG_INTERNAL_ERRORS_DESCRIPTION, APPCONFIG_ACTIVECAMPAIGN_LOG_INTERNAL_ERRORS_VALUE, APPCONFIG_ACTIVECAMPAIGN_LOG_INTERNAL_ERRORS_TYPE, "", APPCONFIG_GROUPNAME, false, storeId, false);

					AddAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_SCRIPT_NAME, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_SCRIPT_DESCRIPTION, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_SCRIPT_VALUE, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_SCRIPT_TYPE, "", APPCONFIG_GROUPNAME, false, storeId, false);
					AddAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_CUSTOMER_NAME, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_CUSTOMER_DESCRIPTION, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_CUSTOMER_VALUE, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_CUSTOMER_TYPE, "", APPCONFIG_GROUPNAME, false, storeId, false);
					AddAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_ENABLE_NAME, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_ENABLE_DESCRIPTION, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_ENABLE_VALUE, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_ENABLE_TYPE, "", APPCONFIG_GROUPNAME, false, storeId, false);
					AddAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_FIND_NAME, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_FIND_DESCRIPTION, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_FIND_VALUE, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_FIND_TYPE, "", APPCONFIG_GROUPNAME, false, storeId, false);

					var stores = GetStoreList();

					ActiveCampaignInfo aci = CreateActiveCampaignInfoAndDefaultListings(log, out dic);
					cmbDefaultListID.SelectedValue = aci.DefaultListID;
					UpdateActiveCampaignsAppConfigs(appConfigProvider, aci, 0);

					foreach (var eachStore in (from tableA in stores
											   orderby tableA.IsDefault descending, tableA.Name ascending
											   select tableA))
					{

						if (eachStore.Published && !eachStore.Deleted)
						{

							try
							{
								aci.ConnectionId = CreateConnectionId(appConfigProvider, eachStore.StoreID, aci);
							}
							catch (Exception ex)
							{
								string methodName = "SaveSettings";
								Exception myEx = CreateException(ex, methodName, "Cant get connection id");

								checkAndAddExceptionData(myEx, methodName + "_all", all);

								LogException(log, myEx);
							}

							if (all)
							{
								UpdateActiveCampaignsAppConfigs(appConfigProvider, aci, eachStore.StoreID);

							}
						}
					}
					 
					NameValueCollection contentValues = null;
					string contentStateFieldData = null;

					contentValues = CreateFieldContentV2(log, aci, "State", "STATE");
					contentStateFieldData = ContentFromNameValueCollection("&", contentValues);
					AdditionalFieldSyncV2(aci.UrlVersion2, contentStateFieldData);

					contentValues = CreateFieldContentV2(log, aci, "Last Store Id Visited", "LAST_STORE_ID_VISITED");
					contentStateFieldData = ContentFromNameValueCollection("&", contentValues);
					AdditionalFieldSyncV2(aci.UrlVersion2, contentStateFieldData);

					contentValues = CreateFieldContentV2(log, aci, "First Purchase", "FIRST_PURCHASE");
					contentStateFieldData = ContentFromNameValueCollection("&", contentValues);
					AdditionalFieldSyncV2(aci.UrlVersion2, contentStateFieldData);

					contentValues = CreateFieldContentV2(log, aci, "Last Order Id", "LASTORDERID");
					contentStateFieldData = ContentFromNameValueCollection("&", contentValues);
					AdditionalFieldSyncV2(aci.UrlVersion2, contentStateFieldData); 

					ResetCache();
					EnableDisableStoreBaseOnAccountName(appConfigProvider, aci, stores);
				}
				catch (Exception ex)
				{
					string methodName = "SaveSettings";
					Exception myEx = CreateException(ex, methodName);
					checkAndAddExceptionData(myEx, methodName + "_all", all);

					LogException(log, myEx);
				}
			}

		}

		protected ActiveCampaignInfo CreateActiveCampaignInfoAndDefaultListings(ILog log, out Dictionary<string, string> dic)
		{
			ActiveCampaignInfo returnValue = null;

			dic = GetLists(log, txtUrlVersion3.Text, txtApiKey.Text, ACTIVECAMPAIGN_DEFAULTLISTNAME);
			string defaultListId = "";
			foreach (var eachKey in dic.Keys)
			{
				if (IsNullOrWhiteSpace(defaultListId))
				{
					defaultListId = eachKey;
				}
			}

			returnValue = new ActiveCampaignInfo()
			{
				ApiKey = txtApiKey.Text.Trim(),
				AccountName = txtAccountName.Text.Trim(),
				DefaultListID = !IsNullOrWhiteSpace(cmbDefaultListID.SelectedValue) ? cmbDefaultListID.SelectedValue.Trim() : defaultListId,
				UrlVersion3 = txtUrlVersion3.Text,
				UrlVersion2 = txtUrlVersion2.Text,
				SiteTrackingEnable = chkEnableSiteTracking.Checked,
				ConnectionId = 0
			};

			if (!IsNullOrWhiteSpace(txtUrlVersion3.Text) && !IsNullOrWhiteSpace(txtApiKey.Text))
			{
				cmbDefaultListID.Items.Clear();
				foreach (var eachKey in dic.Keys)
				{
					cmbDefaultListID.Items.Add(new System.Web.UI.WebControls.ListItem(dic[eachKey], eachKey));
				}
			}

			return returnValue;
		}

		protected void UpdateUrlVersionIfNotSetAndAccountIs()
		{
			if (!IsNullOrWhiteSpace(txtAccountName.Text))
			{
				if (IsNullOrWhiteSpace(txtUrlVersion3.Text) || txtUrlVersion3.Text.Contains("[ACCOUNT_NAME]"))
				{
					txtUrlVersion3.Text = string.Format(URL_ACTIVECAMPAIGN_VERSION3, txtAccountName.Text);
				}

				if (IsNullOrWhiteSpace(txtUrlVersion2.Text) || txtUrlVersion2.Text.Contains("[ACCOUNT_NAME]"))
				{
					txtUrlVersion2.Text = string.Format(URL_ACTIVECAMPAIGN_VERSION2, txtAccountName.Text);
				}

			}
		}

		protected void UpdateActiveCampaignsAppConfigs(AppConfigProvider appConfigProvider, ActiveCampaignInfo aci, int storeId)
		{
			AddOrUpdateAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_ACCOUNTNAME_NAME, APPCONFIG_ACTIVECAMPAIGN_ACCOUNTNAME_DESCRIPTION, aci.AccountName, APPCONFIG_ACTIVECAMPAIGN_ACCOUNTNAME_TYPE, "", APPCONFIG_GROUPNAME, false, storeId);
			AddOrUpdateAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_API_NAME, APPCONFIG_ACTIVECAMPAIGN_API_DESCRIPTION, aci.ApiKey, APPCONFIG_ACTIVECAMPAIGN_API_TYPE, "", APPCONFIG_GROUPNAME, false, storeId);
			AddOrUpdateAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_DEFAULTLISTID_NAME, APPCONFIG_ACTIVECAMPAIGN_DEFAULTLISTID_DESCRIPTION, aci.DefaultListID, APPCONFIG_ACTIVECAMPAIGN_DEFAULTLISTID_TYPE, "", APPCONFIG_GROUPNAME, false, storeId);
			AddOrUpdateAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_URL_VERSION3_NAME, APPCONFIG_ACTIVECAMPAIGN_URL_VERSION3_DESCRIPTION, aci.UrlVersion3, APPCONFIG_ACTIVECAMPAIGN_URL_VERSION3_TYPE, "", APPCONFIG_GROUPNAME, false, storeId);
			AddOrUpdateAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_URL_VERSION2_NAME, APPCONFIG_ACTIVECAMPAIGN_URL_VERSION2_DESCRIPTION, aci.UrlVersion2, APPCONFIG_ACTIVECAMPAIGN_URL_VERSION2_TYPE, "", APPCONFIG_GROUPNAME, false, storeId);
			AddOrUpdateAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_CONNECTIONID_NAME, APPCONFIG_ACTIVECAMPAIGN_CONNECTIONID_DESCRIPTION, aci.ConnectionId.ToString(), APPCONFIG_ACTIVECAMPAIGN_CONNECTIONID_TYPE, "", APPCONFIG_GROUPNAME, false, storeId);
			AddOrUpdateAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_ENABLE_NAME, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_ENABLE_DESCRIPTION, aci.SiteTrackingEnable ? "true" : "false", APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_ENABLE_TYPE, "", APPCONFIG_GROUPNAME, false, storeId);
		}

		protected void EnableDisableStoreBaseOnAccountName(AppConfigProvider appConfigProvider, ActiveCampaignInfo aci, List<Store> stores)
		{
			Store store = null;
			int tempId = 0;

			//for (int i = 0; i < chkEnableStores.Items.Count; i++)
			//{
			//	if (!IsNullOrWhiteSpace(chkEnableStores.Items[i].Value) && int.TryParse(chkEnableStores.Items[i].Value, out tempId))
			//	{
			//		if (0 == chkEnableStores.Items[i].Attributes.Count)
			//		{
			//			chkEnableStores.Items[i].Attributes.Add("class", "store_enable");
			//		}

			//		store = Store.GetStoreById(tempId);
			//		if (null != store)
			//		{
			//			if (chkEnableStores.Items[i].Selected)
			//			{
			//				AddOrUpdateAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_ACCOUNTNAME_NAME, APPCONFIG_ACTIVECAMPAIGN_ACCOUNTNAME_DESCRIPTION, aci.AccountName, APPCONFIG_ACTIVECAMPAIGN_ACCOUNTNAME_TYPE, "", APPCONFIG_GROUPNAME, false, store.StoreID);
			//			}
			//			else
			//			{
			//				AddOrUpdateAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_ACCOUNTNAME_NAME, APPCONFIG_ACTIVECAMPAIGN_ACCOUNTNAME_DESCRIPTION, "", APPCONFIG_ACTIVECAMPAIGN_ACCOUNTNAME_TYPE, "", APPCONFIG_GROUPNAME, false, store.StoreID);
			//			}
			//		}
			//	}
			//}
		}

		protected void CallEvent(ILog log, string runtimeParams, int storeId, AspdnsfEventHandler aspdnsfEvent)
		{
			if (null != aspdnsfEvent)
			{
				try
				{
					aspdnsfEvent.CallEvent(runtimeParams);


#if DEBUG
					StringBuilder sb = new StringBuilder();
					sb.Append("CALL EVENT");
					sb.Append("\r\nEventName: " + aspdnsfEvent.EventName);
					sb.Append("\r\nCalloutURL: " + aspdnsfEvent.CalloutURL);
					sb.Append("\r\nRuntimeParams: " + runtimeParams);

					log.Log(LogLevel.Debug, () => sb.ToString(), null);

#endif

				}
				catch (Exception ex)
				{
					string methodName = "CallEvent";
					Exception myEx = CreateException(ex, methodName);
					checkAndAddExceptionData(myEx, methodName + "_EventName", aspdnsfEvent.EventName);
					checkAndAddExceptionData(myEx, methodName + "_runtimeParams", runtimeParams);
					checkAndAddExceptionData(myEx, methodName + "_CalloutURL", aspdnsfEvent.CalloutURL);

					LogException(log, ex);
				}
			}
		}

		protected ActiveCampaignInfo CreateActiveCampaignInfo(ILog log, AppConfigProvider appConfigProvider, int storeId, bool throwException = true)
		{
			ActiveCampaignInfo returnValue = null;

			try
			{
				returnValue = new ActiveCampaignInfo()
				{
					ApiKey = AppConfigValueString(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_API_NAME, storeId).Trim(),
					AccountName = AppConfigValueString(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_ACCOUNTNAME_NAME, storeId).Trim(),
					DefaultListID = AppConfigValueString(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_DEFAULTLISTID_NAME, storeId).Trim(),
					UrlVersion2 = AppConfigValueString(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_URL_VERSION2_NAME, storeId),
					UrlVersion3 = AppConfigValueString(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_URL_VERSION3_NAME, storeId),
					ConnectionId = 0,
					SiteTrackingEnable = new List<string>() { "true", "TRUE", "yes", "YES", "1" }.Contains(AppConfigValueString(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_ENABLE_NAME, storeId))
				};

				returnValue.ConnectionId = CreateConnectionId(appConfigProvider, storeId, returnValue);
			}
			catch (Exception ex)
			{
				string methodName = "CreateActiveCampaignInfo";
				Exception myEx = CreateException(ex, methodName);
				checkAndAddExceptionData(myEx, methodName + "_storeId", storeId);
				if (null != returnValue)
				{
					checkAndAddExceptionData(myEx, methodName + "_AccountName", returnValue.AccountName);
					checkAndAddExceptionData(myEx, methodName + "_ApiKey", returnValue.ApiKey);
					checkAndAddExceptionData(myEx, methodName + "_DefaultListID", returnValue.DefaultListID);
					checkAndAddExceptionData(myEx, methodName + "_UrlVersion3", returnValue.UrlVersion3);
					checkAndAddExceptionData(myEx, methodName + "_UrlVersion2", returnValue.UrlVersion2);
					checkAndAddExceptionData(myEx, methodName + "_ConnectionId", returnValue.ConnectionId);
					checkAndAddExceptionData(myEx, methodName + "_SiteTrackingEnable", returnValue.SiteTrackingEnable);
				}

				if (!throwException)
				{
					LogException(log, myEx);
				}
				else
				{
					if (ex == myEx)
					{
						throw;
					}
					else
					{
						throw myEx;
					}
				}
			}

			return returnValue;
		}

		protected bool ValidActiveCampaignInfo(ActiveCampaignInfo info, bool checkDefaultList = true)
		{
			return !IsNullOrWhiteSpace(info.AccountName)
						&& !IsNullOrWhiteSpace(info.ApiKey)
						&& !IsNullOrWhiteSpace(info.DefaultListID)
						&& !IsNullOrWhiteSpace(info.UrlVersion2)
						&& !IsNullOrWhiteSpace(info.UrlVersion3);
		}

		protected string XmlSerializeXmlPackageInfo(int storeId, AcCustomer customer, List<BasicCartItem> cartItems, int? orderId, string methodName)
		{
			string returnValue = "";

			XmlPackageInfo info = new XmlPackageInfo()
			{
				IsOrder = orderId.HasValue,
				OrderId = orderId ?? 0,
				StoreId = storeId,
				MethodName = string.IsNullOrWhiteSpace(methodName) ? "Unknown" : methodName,
				CartType = CartTypeEnum.ShoppingCart,
				Customer = new XmlPackageCustomer()
				{
					CustomerID = customer.CustomerID,
					CustomerLevelName = customer.CustomerLevelName,
					EMail = customer.EMail,
					FirstName = customer.FirstName,
					IsAdminSuperUser = customer.IsAdminSuperUser,
					IsAdminUser = customer.IsAdminUser,
					UseStoreFront = customer.UseStoreFront,
					IsRegistered = customer.IsRegistered,
					LastName = customer.LastName,
					LocaleSetting = customer.LocaleSetting,
					OKToEMail = customer.OKToEMail,
					Phone = customer.Phone,
					PrimaryBillingAddress = customer.PrimaryBillingAddress,
					SkinID = customer.SkinID,
				},
				CartItems = new List<XmlPackageCartItem>(),
			};

			foreach (var eachItem in cartItems)
			{
				if (eachItem is FullCartItem)
				{
					info.CartItems.Add(new XmlPackageCartItem()
					{
						ChosenColor = eachItem.ChosenColor,
						ChosenColorSKUModifier = eachItem.ChosenColorSKUModifier,
						ChosenSize = eachItem.ChosenSize,
						ChosenSizeSKUModifier = eachItem.ChosenSizeSKUModifier,
						CustomerEnteredPrice = eachItem.CustomerEnteredPrice,
						KitCartItems = eachItem.KitCartItems,
						ProductID = eachItem.ProductID,
						Quantity = eachItem.Quantity,
						ShoppingCartRecId = eachItem.ShoppingCartRecId,
						TextOption = eachItem.TextOption,
						VariantID = eachItem.VariantID,
						CreatedOn = ((FullCartItem)eachItem).CreatedOn,
						IsAKit = ((FullCartItem)eachItem).IsAKit,
						ProductName = ((FullCartItem)eachItem).ProductName,
						ProductPrice = ((FullCartItem)eachItem).ProductPrice,
						SEName = ((FullCartItem)eachItem).SEName,
						SKU = ((FullCartItem)eachItem).SKU,
						TaxRate = ((FullCartItem)eachItem).TaxRate,
						VariantName = ((FullCartItem)eachItem).VariantName,
					});
				}
				else
				{
					info.CartItems.Add(new XmlPackageCartItem()
					{
						ChosenColor = eachItem.ChosenColor,
						ChosenColorSKUModifier = eachItem.ChosenColorSKUModifier,
						ChosenSize = eachItem.ChosenSize,
						ChosenSizeSKUModifier = eachItem.ChosenSizeSKUModifier,
						CustomerEnteredPrice = eachItem.CustomerEnteredPrice,
						KitCartItems = eachItem.KitCartItems,
						ProductID = eachItem.ProductID,
						Quantity = eachItem.Quantity,
						ShoppingCartRecId = eachItem.ShoppingCartRecId,
						TextOption = eachItem.TextOption,
						VariantID = eachItem.VariantID,
						CreatedOn = DateTime.MinValue,
						IsAKit = false,
						ProductName = string.Empty,
						ProductPrice = 0,
						SEName = string.Empty,
						SKU = string.Empty,
						TaxRate = 0,
						VariantName = string.Empty,
					});
				}
			}

			returnValue = XmlSerialize<XmlPackageInfo>(info).Replace("<?xml version=\"1.0\" encoding=\"utf-16\"?>", "");
			returnValue = returnValue.Replace("\r\n<XmlPackageInfo xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\">", "<XmlPackageInfo>");
			returnValue = returnValue.Replace("<OrderId xsi:nil=\"true\" />", "");

			return returnValue;
		}

		#region EVENTS API VERSION 2

		protected NameValueCollection CreateFieldContentV2(ILog log, ActiveCampaignInfo info, string title, string personalTag)
		{
			//https://www.activecampaign.com/api/example.php?call=list_field_add 

			NameValueCollection returnValue = new NameValueCollection
					{
						{ "api_key", info.ApiKey },
						{ "api_action", "list_field_add" },
						{ "type", "1" },
						{ "title", title },
						{ "api_output", "json" },
						{ "req", "0" },
						{ "perstag", personalTag },
						{ string.Format("p[{0}]", info.DefaultListID), info.DefaultListID }
					};

			return returnValue;
		}

		protected void UpdatedContactContentV2(ILog log, AppConfigProvider appConfigProvider, ActiveCampaignInfo info, int storeId, SourceType source, AcCustomer customer, List<BasicCartItem> cartItems, int? orderId, NameValueCollection nvc, string methodName)
		{

			bool ran = false;
			if (SourceType.RealTime == source && AppConfigValueBool(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_XMLPACKGE_USECUSTOMER_NAME, storeId, null, false))
			{

				try
				{

					string xmlInfo = "XmlPackageInfo=" + HtmlEncode(XmlSerializeXmlPackageInfo(storeId, customer, cartItems, orderId, methodName)) + "&MethodName=" + methodName;
					Customer myCustomer = null;
#if (VERSION_SF_09_51)
					using (XmlPackage2 p = new XmlPackage2(XML_PACKAGE_CUSTOMER, myCustomer, customer.SkinID, "", xmlInfo, "", true))
#else
					XmlPackage p = new XmlPackage(XML_PACKAGE_CUSTOMER, myCustomer, customer.SkinID, "", xmlInfo, "", true);
					if (null != p)
#endif
					{

						StringBuilder sb = new StringBuilder();
						XmlDocument xmlDoc = new XmlDocument();
						string xmlStuff = p.TransformString();
						xmlDoc.LoadXml(xmlStuff);

						foreach (XmlElement node in xmlDoc.SelectNodes("moco/tags/tag"))
						{
							if (!string.IsNullOrWhiteSpace(node.InnerText))
							{
								if (0 != sb.Length)
								{
									sb.Append(",");
								}
								sb.Append(node.InnerText);
							}
						}
						nvc["tags"] = sb.ToString();

						foreach (XmlElement node in xmlDoc.SelectNodes("moco/fields/field"))
						{
							nvc[string.Format("field[%{0}%,0]", node.Attributes["name"].InnerText)] = node.InnerText;
						}

						ran = true;
					}
				}
				catch (Exception ex)
				{
					log.Log(LogLevel.Error, () => ex.Message, ex);
				}
			}

			if (!ran)
			{
				//https://www.activecampaign.com/api/example.php?call=contact_sync
				BasicAddress address = customer.PrimaryBillingAddress;

				string commercial = !IsNullOrWhiteSpace(address.Company) || address.ResidenceType == ResidenceTypes.Commercial ? "Commercial" : "Private";
				IList<string> tags = new List<string> { commercial, customer.CustomerLevelName };
				string joinedTags = string.Join(",", tags);

				nvc["tags"] = joinedTags;

				if (!IsNullOrWhiteSpace(address.State))
				{
					nvc["field[%STATE%,0]"] = address.State.ToUpper().Trim();
				}
			}

		}

		protected NameValueCollection ContactContentV2WithCustomer(ILog log, ActiveCampaignInfo info, int storeId, AcCustomer customer)
		{
			//https://www.activecampaign.com/api/example.php?call=contact_sync
			BasicAddress address = customer.PrimaryBillingAddress;

			NameValueCollection returnValue = new NameValueCollection
					{
						{ "api_key", info.ApiKey },
						{ "api_action", "contact_sync" },
						{ "email", customer.EMail.Trim() },
						{ "orgname", address.Company.ToLower().Trim() },
						{ string.Format("status[{0}]", info.DefaultListID), customer.OKToEMail == true ? "1" : "2" },
						{ "api_output", "json" },
						{ "first_name", !IsNullOrWhiteSpace(customer.FirstName) ? customer.FirstName : address.FirstName },
						{ "last_name", !IsNullOrWhiteSpace(customer.LastName) ? customer.LastName : address.LastName },
                        { "phone", !IsNullOrWhiteSpace(customer.Phone) ? customer.Phone : address.Phone }
                    }; 

            if (!IsNullOrWhiteSpace(info.DefaultListID))
			{
				returnValue.Add(string.Format("p[]", info.DefaultListID), info.DefaultListID);
			}

			return returnValue;
		}

		protected NameValueCollection ContactContentV2WithEmail(ILog log, ActiveCampaignInfo info, int storeId, string email)
		{
			//https://www.activecampaign.com/api/example.php?call=contact_sync 

			NameValueCollection returnValue = new NameValueCollection
					{
						{ "api_key", info.ApiKey },
						{ "api_action", "contact_sync" },
						{ "email", email.Trim()  },
						{ "api_output", "json" },
					};

			return returnValue;
		}

		protected NameValueCollection ContactContentDeleteV2(ILog log, ActiveCampaignInfo info, int storeId, AcCustomer customer)
		{

			NameValueCollection returnValue = new NameValueCollection();

			//https://www.activecampaign.com/api/example.php?call=contact_delete
			BasicAddress address = customer.PrimaryBillingAddress;

			returnValue.Set("api_key", info.ApiKey);
			returnValue.Set("api_action", "contact_sync");
			returnValue.Set("email", customer.EMail.Trim());

			string commercial = !IsNullOrWhiteSpace(address.Company) || address.ResidenceType == ResidenceTypes.Commercial ? "Commercial" : "Private";
			IList<string> tags = new List<string> { };
			string joinedTags = string.Join(",", tags);
			returnValue.Set("tags", joinedTags);
			returnValue.Set("orgname", address.Company.ToLower().Trim());
			returnValue.Set(string.Format("status[{0}]", info.DefaultListID), customer.OKToEMail == true ? "1" : "2");
			returnValue.Set("api_output", "json");

			if (!IsNullOrWhiteSpace(info.DefaultListID))
			{
				returnValue.Add(string.Format("p[]", info.DefaultListID), info.DefaultListID);
			}

			returnValue.Set("first_name", !IsNullOrWhiteSpace(customer.FirstName) ? customer.FirstName : address.FirstName);
			returnValue.Set("last_name", !IsNullOrWhiteSpace(customer.LastName) ? customer.LastName : address.LastName);
			returnValue.Set("phone", !IsNullOrWhiteSpace(customer.Phone) ? customer.Phone : address.Phone);

			return returnValue;
		}

		protected NameValueCollection ContactContentGetV2(ILog log, ActiveCampaignInfo info, int storeId, AcCustomer customer)
		{

			NameValueCollection returnValue = new NameValueCollection();

			//https://www.activecampaign.com/api/example.php?call=contact_view_email

			returnValue.Set("api_key", info.ApiKey);
			returnValue.Set("api_action", "contact_sync");
			returnValue.Set("email", customer.EMail.Trim());
			returnValue.Set("api_output", "json");

			return returnValue;
		}

        protected void ToggleContactAbandonedCartTag(ILog log, ActiveCampaignInfo info, AcCustomer c, bool addOrRemoveContactTage, int storeId)
        {
            string apiAction = addOrRemoveContactTage ? "contact_tag_add" : "contact_tag_remove";
            NameValueCollection postData = new NameValueCollection
                    {
                        { "api_key", info.ApiKey },
                        { "api_action", apiAction },
                        { "email", c.EMail },
                        { "tags", ABANDONED_CART_START_TRIGGER },
                        { "api_output", "json" }
                    };

            string contentData = ContentFromNameValueCollection("&", postData);
            ContactSyncV2(info.UrlVersion2, contentData, c.CustomerID, "ToggleContactAbandonedCartTag");

            apiAction = "contact_sync";
            postData = new NameValueCollection
                    {
                        { "api_key", info.ApiKey },
                        { "api_action", apiAction },
                        { "email", c.EMail },
                        { string.Format("field[%{0}%,0]", "LAST_STORE_ID_VISITED"), 0 == storeId ? CurrentStoreID().ToString(): storeId.ToString() },
                        { "api_output", "json" }
                    };

            if (!IsNullOrWhiteSpace(info.DefaultListID))
            {
                postData.Add(string.Format("p[]", info.DefaultListID), info.DefaultListID);
            }

            contentData = ContentFromNameValueCollection("&", postData);
            ContactSyncV2(info.UrlVersion2, contentData, c.CustomerID, "ToggleContactAbandonedCartTag");

        }

		protected void AdditionalFieldSyncV2(string activeCampaignUrl, string contentData)
		{

			try
			{

				var request = (HttpWebRequest)WebRequest.Create(activeCampaignUrl);

				request.Method = "POST";
				request.ContentType = "application/x-www-form-urlencoded";

				if (!string.IsNullOrEmpty(contentData))
				{
					using (var streamWriter = new StreamWriter(request.GetRequestStream()))
					{
						streamWriter.Write(contentData);
						streamWriter.Close();
					}
				}

				var httpResponse = (HttpWebResponse)request.GetResponse();
				string resultContent = "";
				using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
				{
					resultContent = streamReader.ReadToEnd();
				}

				if (!string.IsNullOrWhiteSpace(resultContent) && resultContent.Contains("<error>"))
				{
					throw new Exception("ActiveCampain Problem");
				}
			}
			catch (Exception ex)
			{
				ILog log = CreateLog();
				Dictionary<string, string> pairs = new Dictionary<string, string> {
					{ "activeCampaignUrl", activeCampaignUrl },
					{ "contentData", contentData }
				};

				log.Log(LogLevel.Error, () => ex.Message, ex, pairs);
			}

		}

		protected void ContactSyncV2(string activeCampaignUrl, string contentData, int customerId, string methodName)
		{

			try
			{

				var request = (HttpWebRequest)WebRequest.Create(activeCampaignUrl);

				request.Method = "POST";
				request.ContentType = "application/x-www-form-urlencoded";

				if (!string.IsNullOrEmpty(contentData))
				{
					using (var streamWriter = new StreamWriter(request.GetRequestStream()))
					{
						streamWriter.Write(contentData);
						streamWriter.Close();
					}
				}

				var httpResponse = (HttpWebResponse)request.GetResponse();
				string resultContent = "";
				using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
				{
					resultContent = streamReader.ReadToEnd();
				}

				if (!string.IsNullOrWhiteSpace(resultContent) && resultContent.Contains("<error>"))
				{
					throw new Exception("ActiveCampain Problem");
				}
				else
				{
					////subscriber_id
					//System.Data.SqlClient.SqlParameter[] sqlParameters = new System.Data.SqlClient.SqlParameter[2] {
					//	new System.Data.SqlClient.SqlParameter("@customerNumber", customerId),
					//	new System.Data.SqlClient.SqlParameter("@customerNotes", "ACTIVE_CAMPAIGN_" + 0000.ToString("0") + "_ID")
					//};

					//DB.ExecuteSQL("UPDATE Customer SET ExtensionData= CASE WHEN LEN(ISNULL(ExtensionData, '')) > 0 THEN ExtensionData + CHAR(13) + @customerNotes ELSE @customerNotes END WHERE CustomerID=@customerNumber", sqlParameters);
				}
			}
			catch (Exception ex)
			{
				ILog log = CreateLog();
				Dictionary<string, string> pairs = new Dictionary<string, string> {
					{ "activeCampaignUrl", activeCampaignUrl },
					{ "contentData", contentData },
					{ "methodName", methodName },
					{ "customerId", customerId.ToString() }
				};

				log.Log(LogLevel.Error, () => ex.Message, ex, pairs);
			}

		}

		protected string JsonValue(string value, string defaultValue = "")
		{
			string returnValue = defaultValue;

			if (!string.IsNullOrEmpty(value))
			{
				returnValue = value;
			}

			returnValue = System.Web.HttpUtility.JavaScriptStringEncode(returnValue);

			return returnValue;
		}

		protected string CountryIso(BasicAddress address)
		{
			string returnValue = "US";

			using (System.Data.SqlClient.SqlConnection con = new System.Data.SqlClient.SqlConnection(ConectionString()))
			{
				con.Open();
				using (System.Data.IDataReader rs = CreateDataReader("select NumericISOCode from Country where CountryID=" + address.CountryID, con))
				{
					if (rs.Read())
					{
						returnValue = rs["NumericISOCode"].ToString();
					}
				}
			}

			return returnValue;
		}

		#endregion

		#region EVENTS API VERSION 3

		//https://developers.activecampaign.com/v3/reference

		protected Dictionary<string, string> GetLists(ILog log, string urlVersion3, string apiKey, string name)
		{
			Dictionary<string, string> returnValue = new Dictionary<string, string>();

			HttpWebResponse message = null;
			string data = string.Empty;
			AcitiveCampaignLists myLists = null;

			try
			{
				WebRequest request = WebRequest.Create(urlVersion3.TrimEnd('/') + "/lists?api_key=" + apiKey);
				request.Method = "Get";
				request.ContentType = "application/json";
				message = (HttpWebResponse)request.GetResponse();
				Stream dataStream = message.GetResponseStream();
				if (null != dataStream)
				{
					StreamReader reader = new StreamReader(dataStream);
					data = reader.ReadToEnd();
					reader.Close();
					dataStream.Close();
				}
				myLists = JsonConvert.DeserializeObject<AcitiveCampaignLists>(data);
				if (null != myLists && null != myLists.Lists)
				{
					returnValue = myLists.Lists.OrderByDescending(x => name == x.Name).ToDictionary(w => w.Id, t => t.Name);
				}
			}
			catch (Exception ex)
			{
				log.Log(LogLevel.Error, () => "GetListId problem", ex);
			}

			return returnValue;
		}

		protected string GetListId(ILog log, string urlVersion3, string apiKey, string name)
		{
			string returnValue = "";

			Dictionary<string, string> dic = GetLists(log, urlVersion3, apiKey, name);

			if (dic.Values.Contains(name))
			{
				foreach (var eachKey in dic.Keys)
				{
					if (name == dic[eachKey])
					{
						returnValue = eachKey;
					}
				}
			}

			return returnValue;
		}

		protected int CreateConnectionId(AppConfigProvider appConfigProvider, int storeId, ActiveCampaignInfo info)
		{
			int returnValue = 0;
			string storeName = "";
			string steps = "APPCONFIG";
			string tempApiKey = "";
			string tempAccountName = "";

			try
			{

				returnValue = AppConfigValueInt(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_CONNECTIONID_NAME, storeId, true);
				tempApiKey = AppConfigValueString(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_API_NAME, storeId, true).Trim();
				tempAccountName = AppConfigValueString(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_ACCOUNTNAME_NAME, storeId, true).Trim();

				if (0 == returnValue || !(info.ApiKey == tempApiKey && !IsNullOrWhiteSpace(tempApiKey) && info.AccountName == tempAccountName && !IsNullOrWhiteSpace(tempAccountName)))
				{

					returnValue = 0;

					if (ValidActiveCampaignInfo(info, false))
					{
						steps = "GETSTORES";
						int myStoreId = storeId;

						if (AppConfigValueBool(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_CONNECTIONONLYONE_NAME, DefaultStoreAppConfigId(), true, false))
						{
							myStoreId = DefaultStoreID();
						}

						Store store = StoreFromStoreId(myStoreId);
						storeName = store.Name;
						Connection connection = CreateConnectionFromStore(appConfigProvider, store);

						ConnectionService connectionService = CreateConnectionService(info);
						var connections = connectionService.GetConnectionByServiceName(connection.Service);
						if (null != connections)
						{
							var myConnections = connections.ToArray();
							for (var y = 0; 0 == returnValue && y < myConnections.Length; y++)
							{
								if (null != myConnections[y])
								{
									returnValue = myConnections[y].Id;
								}
							}
						}

						if (0 == returnValue)
						{
							steps = "CREATESTORES";
							var newConnection = connectionService.Create(connection);
							returnValue = newConnection.Id;
						}

						AddOrUpdateAppConfig(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_CONNECTIONID_NAME, APPCONFIG_ACTIVECAMPAIGN_CONNECTIONID_DESCRIPTION, returnValue.ToString(), APPCONFIG_ACTIVECAMPAIGN_CONNECTIONID_TYPE, "", APPCONFIG_GROUPNAME, false, myStoreId);
					}
				}
			}
			catch (Exception ex)
			{
				string methodName = "CreateConnectionId";
				Exception myEx = CreateException(ex, methodName);
				checkAndAddExceptionData(myEx, methodName + "_tempApiKey", tempApiKey);
				checkAndAddExceptionData(myEx, methodName + "_tempAccountName", tempAccountName);
				checkAndAddExceptionData(myEx, methodName + "_steps", steps);
				checkAndAddExceptionData(myEx, methodName + "_storeId", storeId);
				checkAndAddExceptionData(myEx, methodName + "_storeName", storeName);
				if (null != info)
				{
					checkAndAddExceptionData(myEx, methodName + "_info_AccountName", info.AccountName);
					checkAndAddExceptionData(myEx, methodName + "_info_ApiKey", info.ApiKey);
				}
				checkAndAddExceptionData(myEx, methodName + "_returnValue", returnValue);

				if (ex == myEx)
				{
					throw;
				}
				else
				{
					throw myEx;
				}
			}

			return returnValue;
		}

		protected bool OnStage(AppConfigProvider appConfigProvider, Store store)
		{
			bool returnValue = false;

			string currentDomain = Context.Request.Url.Host;
			int myStoreId = CurrentStoreID();

			if (myStoreId == store.StoreID)
			{
				returnValue = (StringComparer.OrdinalIgnoreCase.Equals(store.StagingURI, currentDomain)) || (StringComparer.OrdinalIgnoreCase.Equals(store.DevelopmentURI, currentDomain));
			}
			else
			{
				var stores = GetStoreList().Where(x => x.Published && !x.Deleted).ToList();

				for (int z = 0; !returnValue && z < stores.Count; z++)
				{
					if (myStoreId == stores[z].StoreID)
					{
						returnValue = (StringComparer.OrdinalIgnoreCase.Equals(stores[z].StagingURI, currentDomain)) || (StringComparer.OrdinalIgnoreCase.Equals(stores[z].DevelopmentURI, currentDomain));
					}
				}
			}

			return returnValue;
		}

		protected Connection CreateConnectionFromStore(AppConfigProvider appConfigProvider, Store store)
		{
			Connection returnValue = null;

			string linkUrl = AppConfigValueString(appConfigProvider, "LiveServer", store.StoreID, true);
			string service = "(" + store.StoreID + ") " + store.Name;

			if (CurrentStoreID() == store.StoreID)
			{
				linkUrl = StoreLiveUrl();
			}

			if (OnStage(appConfigProvider, store))
			{
				service = "(" + store.StoreID + ") [STAGE]" + store.Name;
			}

			if (service.Length > 40)
			{
				service = service.Replace(" ", "");

				if (service.Length > 40)
				{
					service = service.Substring(0, 40);
				}
			}

			returnValue = new Connection
			{
				Name = "Moco Aspdnsf: " + store.Name,
				Service = service,
				LinkUrl = linkUrl,
				ExternalId = "Aspdnsf: " + store.Name,
				LogoUrl = "https://aspdnsf.morrisonconsulting.com/images/connectionLogo.jpg"
			};

			return returnValue;
		}

		protected Connection CreateConnectionFromAffiliate(AppConfigProvider appConfigProvider, int storeId, int affiliateId, string affiliateName)
		{
			Connection returnValue = null;

			string linkUrl = AdminUrl() + "/affiliate.aspx?affiliateId=" + affiliateId;
			string service = "[" + affiliateId + "] " + affiliateName;


			if (OnStage(appConfigProvider, StoreFromStoreId(storeId)))
			{
				service = "[" + affiliateId + "] [STAGE]" + affiliateName;
			}

			if (service.Length > 40)
			{
				service = service.Replace(" ", "");

				if (service.Length > 40)
				{
					service = service.Substring(0, 40);
				}
			}

			returnValue = new Connection
			{
				Name = "Moco AFF: " + affiliateName,
				Service = service,
				LinkUrl = linkUrl,
				ExternalId = "AFF: " + affiliateName,
				LogoUrl = "https://aspdnsf.morrisonconsulting.com/images/connectionLogo.jpg"
			};

			return returnValue;
		}

		protected string CreateLogMessage(EcomOrderWrapper wrapper, string start, string seperator)
		{
			StringBuilder returnValue = new StringBuilder();

			if (null != wrapper.EcomOrder)
			{
				returnValue.Append(start + "--Order--");
				returnValue.Append(CreateLogMessage(wrapper.EcomOrder, start, seperator));
				returnValue.Append(start + "--Products--");
				returnValue.Append(CreateLogMessage(wrapper.EcomOrderProducts, start, seperator));
			}

			return returnValue.ToString();
		}

		protected string CreateLogMessage(IEnumerable<EcomOrderProduct> orderProducts, string start, string seperator)
		{
			StringBuilder returnValue = new StringBuilder();

			if (null != orderProducts)
			{

			}

			return returnValue.ToString();
		}

		protected string CreateLogMessage(EcomOrder order, string start, string seperator)
		{
			StringBuilder returnValue = new StringBuilder();

			if (null != order)
			{
				returnValue.Append(start + "order_" + "Id" + seperator + order.Id);
				returnValue.Append(start + "order_" + "AbandonedDate" + seperator + NullableDateTimeToString(order.AbandonedDate, "HH:mm:ss", ""));
				returnValue.Append(start + "order_" + "ExternalUpdatedDate" + seperator + NullableDateTimeToString(order.ExternalUpdatedDate, "HH:mm:ss", ""));
				returnValue.Append(start + "order_" + "ConnectionId" + seperator + order.ConnectionId);
				returnValue.Append(start + "order_" + "CustomerId" + seperator + order.CustomerId);
				returnValue.Append(start + "order_" + "Email" + seperator + order.Email);
				returnValue.Append(start + "order_" + "ExternalCheckoutId" + seperator + order.ExternalCheckoutId);
				returnValue.Append(start + "order_" + "ExternalId" + seperator + order.ExternalId);
				returnValue.Append(start + "order_" + "ShippingMethod" + seperator + order.ShippingMethod);
				returnValue.Append(start + "order_" + "TotalPrice" + seperator + order.TotalPrice);
				returnValue.Append(start + "order_" + "TotalProducts" + seperator + order.TotalProducts);
				returnValue.Append(start + "order_" + "Source" + seperator + order.Source);
			}

			return returnValue.ToString();
		}

		protected string NullableDateTimeToString(DateTime? value, string dateTimeFormat, string defaultValue)
		{
			string returnValue = defaultValue;

			if (value.HasValue)
			{
				returnValue = value.Value.ToString(dateTimeFormat);
			}

			return returnValue;
		}

		protected decimal CartItemCost(FullCartItem item)
		{
			return (item.ProductPrice * item.Quantity);
		}

		protected decimal CartItemCost(CartItem item)
		{
			return item.Price * item.Quantity;
		}

		protected EcomOrderWrapper CreateEcomOrderWrapper(ILog log, AppConfigProvider appConfigProvider, ActiveCampaignInfo info, SourceType source, AcCustomer customer, AcOrder order)
		{
			return new EcomOrderWrapper
			{
				EcomOrder = CreateEcomOrder(log, appConfigProvider, info, source, customer, order)
			};
		}

		protected EcomOrderProduct CreateEcomOrderProduct(AcCustomer customer, AcUrlHelper url, CartItem item)
		{
			EcomOrderProduct returnValue = new EcomOrderProduct();
			string stepA = "A";
			string stepB = "A";

			try
			{
				item.ImageFileNameOverride = IsNullOrWhiteSpace(item.ImageFileNameOverride) ? "" : item.ImageFileNameOverride;

				string pictureUrl;

				pictureUrl = ProductPicture(customer, item, ProductImageSize.medium.ToString(), out stepA);
				if (string.IsNullOrEmpty(pictureUrl) || pictureUrl.Contains("nopicture"))
				{
					stepB = "C";
					pictureUrl = ProductPicture(customer, item, ProductImageSize.icon.ToString(), out stepA);
				}

				if (string.IsNullOrEmpty(pictureUrl) || pictureUrl.Contains("nopicture"))
				{
					stepB = "D";
					pictureUrl = ProductPicture(customer, item, ProductImageSize.micro.ToString(), out stepA);
				}

				if (string.IsNullOrEmpty(pictureUrl) || pictureUrl.Contains("nopicture"))
				{
					stepB = "E";
					pictureUrl = ProductPicture(customer, item, ProductImageSize.large.ToString(), out stepA);
				}

				var listOfCats = EntityHelper.GetProductEntityList(item.ProductID, "Category");

				returnValue.Name = IsNullOrWhiteSpace(item.ProductName) ? "[EMPTY]" : item.ProductName;
                returnValue.Price = FormatCurrencyForActiveCampaign(item.Price).ToNativeInt();
                returnValue.Quantity = item.Quantity;
				returnValue.ExternalId = item.ProductID.ToString();
				returnValue.Category = 0 != listOfCats.Count ? listOfCats[0].ToString() : "";
				returnValue.ImageUrl = StoreLiveUrl(pictureUrl);
				returnValue.ProductUrl = StoreLiveUrl(url.BuildProductLink(
							id: item.ProductID,
							seName: item.SEName));

				returnValue.Description = ProductDescription(item.ProductID);
			}
			catch (Exception ex)
			{
				string methodName = "CreateEcomOrderProduct";
				Exception myEx = CreateException(ex, methodName);
				if (null != item)
				{
					checkAndAddExceptionData(myEx, methodName + "_item.ImageFileNameOverride", item.ImageFileNameOverride);
					checkAndAddExceptionData(myEx, methodName + "_item.SKU", item.SKU);
					checkAndAddExceptionData(myEx, methodName + "_item.ProductName", item.ProductName);
					checkAndAddExceptionData(myEx, methodName + "_item.ProductID", item.ProductID);
				}
				else
				{
					checkAndAddExceptionData(myEx, methodName + "_item", "[NULL]");
				}
				checkAndAddExceptionData(myEx, methodName + "_returnValue.ImageUrl", returnValue.ImageUrl);
				checkAndAddExceptionData(myEx, methodName + "_returnValue.ProductUrl", returnValue.ProductUrl);
				checkAndAddExceptionData(myEx, methodName + "_returnValue.Name", returnValue.Name);
				checkAndAddExceptionData(myEx, methodName + "_returnValue.ExternalId", returnValue.ExternalId);
				checkAndAddExceptionData(myEx, methodName + "_returnValue.Price", returnValue.Price);
				checkAndAddExceptionData(myEx, methodName + "_returnValue.Quantity", returnValue.Quantity);
				checkAndAddExceptionData(myEx, methodName + "_stepA", stepA);
				checkAndAddExceptionData(myEx, methodName + "_stepB", stepB);

				if (ex == myEx)
				{
					throw;
				}
				else
				{
					throw myEx;
				}

			}

			return returnValue;
		}

		protected EcomOrderProduct CreateEcomOrderProduct(AcCustomer customer, AcUrlHelper url, FullCartItem item)
		{
			EcomOrderProduct returnValue = new EcomOrderProduct();
			string stepA = "A";
			string stepB = "A";

			try
			{
				item.ImageFileNameOverride = IsNullOrWhiteSpace(item.ImageFileNameOverride) ? "" : item.ImageFileNameOverride;

				string pictureUrl;

				pictureUrl = ProductPicture(customer, item, ProductImageSize.medium.ToString(), out stepA);
				if (string.IsNullOrEmpty(pictureUrl) || pictureUrl.Contains("nopicture"))
				{
					stepB = "C";
					pictureUrl = ProductPicture(customer, item, ProductImageSize.icon.ToString(), out stepA);
				}

				if (string.IsNullOrEmpty(pictureUrl) || pictureUrl.Contains("nopicture"))
				{
					stepB = "D";
					pictureUrl = ProductPicture(customer, item, ProductImageSize.micro.ToString(), out stepA);
				}

				if (string.IsNullOrEmpty(pictureUrl) || pictureUrl.Contains("nopicture"))
				{
					stepB = "E";
					pictureUrl = ProductPicture(customer, item, ProductImageSize.large.ToString(), out stepA);
				}

				var listOfCats = EntityHelper.GetProductEntityList(item.ProductID, "Category");

				returnValue.Name = IsNullOrWhiteSpace(item.ProductName) ? "[EMPTY]" : item.ProductName;
				returnValue.Price = FormatCurrencyForActiveCampaign(item.ProductPrice).ToNativeInt();
				returnValue.Quantity = item.Quantity;
				returnValue.ExternalId = item.ProductID.ToString();
				returnValue.Category = 0 != listOfCats.Count ? listOfCats[0].ToString() : "";
				returnValue.ImageUrl = StoreLiveUrl(pictureUrl);
				returnValue.ProductUrl = StoreLiveUrl(url.BuildProductLink(
							id: item.ProductID,
							seName: item.SEName));

				returnValue.Description = ProductDescription(item.ProductID);
			}
			catch (Exception ex)
			{
				string methodName = "CreateEcomOrderProduct";
				Exception myEx = CreateException(ex, methodName);
				if (null != item)
				{
					checkAndAddExceptionData(myEx, methodName + "_item.ImageFileNameOverride", item.ImageFileNameOverride);
					checkAndAddExceptionData(myEx, methodName + "_item.SKU", item.SKU);
					checkAndAddExceptionData(myEx, methodName + "_item.ProductName", item.ProductName);
					checkAndAddExceptionData(myEx, methodName + "_item.ProductID", item.ProductID);
				}
				else
				{
					checkAndAddExceptionData(myEx, methodName + "_item", "[NULL]");
				}
				checkAndAddExceptionData(myEx, methodName + "_returnValue.ImageUrl", returnValue.ImageUrl);
				checkAndAddExceptionData(myEx, methodName + "_returnValue.ProductUrl", returnValue.ProductUrl);
				checkAndAddExceptionData(myEx, methodName + "_returnValue.Name", returnValue.Name);
				checkAndAddExceptionData(myEx, methodName + "_returnValue.ExternalId", returnValue.ExternalId);
				checkAndAddExceptionData(myEx, methodName + "_returnValue.Price", returnValue.Price);
				checkAndAddExceptionData(myEx, methodName + "_returnValue.Quantity", returnValue.Quantity);
				checkAndAddExceptionData(myEx, methodName + "_stepA", stepA);
				checkAndAddExceptionData(myEx, methodName + "_stepB", stepB);

				if (ex == myEx)
				{
					throw;
				}
				else
				{
					throw myEx;
				}

			}

			return returnValue;
		}

		protected string ProductPicture(AcCustomer customer, CartItem item, string imageSize, out string step)
		{
			string returnValue = LookupImage("Variant", item.VariantID, imageSize, customer.SkinID, customer.LocaleSetting);
			step = "B";

			if (string.IsNullOrEmpty(returnValue) || returnValue.Contains("nopicture"))
			{
				if (!string.IsNullOrEmpty(item.ChosenColor))
				{
					//Try to get the color-specific image
					returnValue = LookupProductImageByNumberAndColor(item.ProductID,
						customer.SkinID,
						item.ImageFileNameOverride,
						item.SKU,
						customer.LocaleSetting,
						1,
						 RemoveAttributePriceModifier(item.ChosenColor),
						imageSize);
					step = "C";
				}
				else
				{
					//If we still have nothing, fall back to the default product image
					returnValue = LookupImage("Product",
						item.ProductID,
						imageSize,
						customer.SkinID,
						customer.LocaleSetting);

					step = "D";
				}
			}

			return returnValue;
		}

		protected string ProductPicture(AcCustomer customer, FullCartItem item, string imageSize, out string step)
		{
			string returnValue = LookupImage("Variant", item.VariantID, imageSize, customer.SkinID, customer.LocaleSetting);
			step = "B";

			if (string.IsNullOrEmpty(returnValue) || returnValue.Contains("nopicture"))
			{
				if (!string.IsNullOrEmpty(item.ChosenColor))
				{
					//Try to get the color-specific image
					returnValue = LookupProductImageByNumberAndColor(item.ProductID,
						customer.SkinID,
						item.ImageFileNameOverride,
						item.SKU,
						customer.LocaleSetting,
						1,
						 RemoveAttributePriceModifier(item.ChosenColor),
						imageSize);
					step = "C";
				}
				else
				{
					//If we still have nothing, fall back to the default product image
					returnValue = LookupImage("Product",
						item.ProductID,
						imageSize,
						customer.SkinID,
						customer.LocaleSetting);

					step = "D";
				}
			}

			return returnValue;
		}

		protected int ConnectionIdFromOrder(ILog log, AppConfigProvider appConfigProvider, ActiveCampaignInfo info, SourceType source, AcCustomer customer, AcOrder order)
		{
			int returnValue = info.ConnectionId;

			if (AppConfigValueBool(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_ECONORDER_AFFILIATE_CONNECTION_NAME, order.StoreId, null, false))
			{
				string name = "";
				try
				{
					using (var conn = CreateDbConnection())
					{
						conn.Open();

						using (var reader = CreateDataReader("SELECT TOP (1) Name FROM dbo.Affiliate WHERE AffiliateID = @affiliate_id", conn, new SqlParameter[1]{
							 new SqlParameter("@affiliate_id", order.AffiliateID)
						}))
						{
							while (reader.Read())
							{
								name = RSField(reader, "Name");

							}
						}

					}

					if (!string.IsNullOrWhiteSpace(name))
					{

						Connection connection = CreateConnectionFromAffiliate(appConfigProvider, order.StoreId, order.AffiliateID, name);

						ConnectionService connectionService = CreateConnectionService(info);
						var connections = connectionService.GetConnectionByServiceName(connection.Service);
						if (null != connections)
						{
							var myConnections = connections.ToArray();
							for (var y = 0; 0 == returnValue && y < myConnections.Length; y++)
							{
								if (null != myConnections[y])
								{
									returnValue = myConnections[y].Id;
								}
							}
						}

						if (0 == returnValue)
						{
							var newConnection = connectionService.Create(connection);
							returnValue = newConnection.Id;
						}
					}
				}
				catch (Exception ex)
				{
					string methodName = "ConnectionIdFromOrder";
					Exception myEx = CreateException(ex, methodName);

					checkAndAddExceptionData(myEx, methodName + "_order.OrderNumber", order.OrderNumber);
					checkAndAddExceptionData(myEx, methodName + "_order.AffiliateID", order.AffiliateID);

					log.Log(LogLevel.Error, () => ex.Message, ex, null);
				}
			}

			return returnValue;
		}

		protected EcomOrder CreateEcomOrder(ILog log, AppConfigProvider appConfigProvider, ActiveCampaignInfo info, SourceType source, AcCustomer customer, AcOrder order)
		{
			EcomOrder returnValue = new EcomOrder
			{
				ExternalId = order.OrderNumber.ToString(),
				Source = (int)source,
				Email = order.EMail,
				TotalPrice = FormatCurrencyForActiveCampaign(order.Total()),
				Currency = GetCurrencyInfoForStore(order.LocaleSetting),
				ConnectionId = ConnectionIdFromOrder(log, appConfigProvider, info, source, customer, order),
				CustomerId = GetEconCustomerIdFromCustomer(info, customer),
				OrderDate = order.OrderDate,
				ShippingMethod = order.ShippingMethod,
				ExternalCreatedDate = UtcNow(),
				ExternalUpdatedDate = UtcNow(),
				OrderNumber = order.OrderNumber.ToString(),
				OrderUrl = AdminUrl() + "/order.aspx?ordernumber=" + order.OrderNumber.ToString(),
			};

			var urlHelper = CreateUrlHelper();

			if (order.UseStoreFront)
			{
				foreach (var eachCartItem in order.CartItems)
				{
					if (eachCartItem.Quantity > 0)
					{
						returnValue.OrderProductsRequest.Add(CreateEcomOrderProduct(customer, urlHelper, eachCartItem));
					}
				}

			}
			else
			{
				foreach (var eachCartItem in order.ShoppingCart.CartItems)
				{
					if (eachCartItem.Quantity > 0)
					{
						returnValue.OrderProductsRequest.Add(CreateEcomOrderProduct(customer, urlHelper, ((FullCartItem)eachCartItem)));
					}
				}
			}

			return returnValue;
		}

		protected bool AreDifferentGetOrderProducts(ILog log, AppConfigProvider appConfigProvider, int storeId, EcomOrder existingOrder, List<EcomOrderProduct> productsFromStoreFront, bool? addProduct, int productId = 0, int variantId = 0)
		{
			bool returnValue = true;

			try
			{
				//IF CART IS OLDER THAN X days THEN CLEAR IT OUT
				if (existingOrder.ExternalUpdatedDate.HasValue && UtcNow() > existingOrder.ExternalUpdatedDate.Value.AddDays(AppConfigValueDouble(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_ECONORDER_CLEARAFTER_DAYS_NAME, storeId, null, 1)))
				{
					returnValue = true;
				}
				else
				{

					//	List<int> productIdsFromStoreFront = (from tableA in productsFromStoreFront
					//										  where !IsNullOrWhiteSpace(tableA.ExternalId)
					//										  select int.Parse(tableA.ExternalId)).ToList();

					//	List<int> productIdsFromActivate = (from tableB in existingOrder.OrderProductsRequest
					//										where !IsNullOrWhiteSpace(tableB.ExternalId)
					//										select int.Parse(tableB.ExternalId)).ToList();

					//	if (addProduct.HasValue)
					//	{
					//		productIdsFromStoreFront.RemoveAll(x => x == productId);
					//		productIdsFromActivate.RemoveAll(x => x == productId);
					//	}

					//	//TRUE IF THERE ARE NOT THE SAME
					//	returnValue = !IsListsSame(productIdsFromStoreFront, productIdsFromActivate);
				}

			}
			catch (Exception ex)
			{
				log.Error(ex.Message, ex);
			}

			return returnValue;
		}

		protected void DeleteOrder(ILog log, AppConfigProvider appConfigProvider, ActiveCampaignInfo info, int storeId, AcCustomer customer, EcomOrderService service, EcomOrder existingOrder)
		{
			string externalCheckoutId = "";
			if (null == existingOrder)
			{
				EcomOrderWrapper existingCart = FindExistingAbandonedCart(log, appConfigProvider, info, storeId, service, customer, out externalCheckoutId);
				if (null != existingCart)
				{
					existingOrder = existingCart.EcomOrders.FirstOrDefault();
				}
			}

			if (null != existingOrder)
			{
				try
				{
					service.Delete(existingOrder.Id);
				}
				catch (Exception ex)
				{
					if (ex is ActiveCampaignApiRequestException)
					{
						if (((ActiveCampaignApiRequestException)ex).EcomOrderNotFound)
						{
							return;
						}
					}
					string methodName = "DeleteOrder";
					Exception myEx = CreateException(ex, methodName);
					checkAndAddExceptionData(myEx, methodName + "_existingOrder.Id", existingOrder.Id);

					if (ex == myEx)
					{
						throw;
					}
					else
					{
						throw myEx;
					}
				}
			}
		}

		protected void UpdateEconShoppingCart(ILog log, AppConfigProvider appConfigProvider, ActiveCampaignInfo info, int storeId, SourceType source, AcCustomer customer, FullShoppingCart sc, bool? addProduct = null, int productId = 0, int variantId = 0)
		{

			string cacheValue = GenerateCacheCustomerCart(sc.CartItems);
			string currentValue = CacheCustomerCartByKey(customer.CustomerID);
			if (cacheValue != currentValue)
			{

				CacheCustomerCartUpdate(customer.CustomerID, cacheValue);

				EcomOrderService service = CreateEcomOrderService(info);

				if (sc.CartItems.Count > 0)
				{
					bool found = false;
					string externalCheckoutId = "";
					//first check if we have an abandoned cart already
					//EcomOrderWrapper existingCart = null;
					EcomOrderWrapper existingCart = FindExistingAbandonedCart(log, appConfigProvider, info, storeId, service, customer, out externalCheckoutId);

					if (null != existingCart)
					{
						EcomOrder existingOrder = existingCart.EcomOrders.FirstOrDefault();
						if (null != existingOrder)
						{
							found = true;
							List<EcomOrderProduct> productsFromStoreFront = GetOrderProducts(customer, sc.CartItems);

                            existingOrder.TotalPrice = FormatCurrencyForActiveCampaign(sc.CartItems.Sum(x => CartItemCost((FullCartItem)x)));
							existingOrder.OrderProductsRequest = productsFromStoreFront;
							existingOrder.ConnectionId = info.ConnectionId;
							existingOrder.ExternalCheckoutId = externalCheckoutId;
							existingOrder.ExternalCreatedDate = UtcNow();
							existingOrder.ExternalUpdatedDate = UtcNow();
							existingOrder.OrderUrl = OrderUrlForEcomOrder(true, sc);
							existingOrder.AbandonedDate = AbandonedDate();
							existingCart.EcomOrder = existingOrder;
							existingCart.EcomOrderProducts = null;
							existingCart.EcomOrders = null;

							EcomOrderWrapper responseData = service.Update(existingOrder.Id, existingCart);
							ToggleContactAbandonedCartTag(log, info, customer, true, storeId);
							DebugLog(log, "UpdateEconShoppingCart_existingCart", existingCart, responseData);
						}
					}

					if (!found)
					{
						CreateEcomAbandonedCartAndTagCustomer(log, info, service, sc, source, true, externalCheckoutId);
					}
				}
				else
				{
					ClearAbondonCart(log, appConfigProvider, info, storeId, source, customer, service);
				}
			}

		}

		protected List<int> AbandonedCartAutomationIds(ILog log, AppConfigProvider appConfigProvider, ActiveCampaignInfo info, int storeId)
		{
			List<int> returnValue = new List<int>();

			string abandonedCartAutomationIds = AppConfigValueString(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_AUTOMATION_ABANDONCART_NAME, storeId);
			if (!string.IsNullOrWhiteSpace(abandonedCartAutomationIds))
			{
				string[] ids = abandonedCartAutomationIds.Split(',');
				int tempId = 0;
				foreach (var eachId in ids)
				{
					if (int.TryParse(eachId, out tempId))
					{
						returnValue.Add(tempId);
					}
				}
			}

			return returnValue;
		}

		private void ClearAbondonCart(ILog log, AppConfigProvider appConfigProvider, ActiveCampaignInfo info, int storeId, SourceType source, AcCustomer customer, EcomOrderService service)
		{
			string steps = "A";

			try
			{
				DeleteOrder(log, appConfigProvider, info, storeId, customer, service, null);
				steps = "B";

				List<int> abandonedCartAutomationIds = AbandonedCartAutomationIds(log, appConfigProvider, info, storeId);
				steps = "C";

				if (0 != abandonedCartAutomationIds.Count)
				{
					ContactService services = null;
					ContactBasic contact = null;
					List<ContactAutomation> automations = null;

					try
					{
						services = new ContactService(info.ApiKey, info.UrlVersion3);
						contact = services.GetContactByEmail(customer.EMail);
						automations = services.GetAllContactAutomations(contact);

						foreach (var eachAutomation in automations)
						{
							if (100 > eachAutomation.CompleteValue && abandonedCartAutomationIds.Contains(eachAutomation.AutomationId))
							{
								services.DeleteContactAutomation(eachAutomation);
							}
						}
					}
					catch (Exception ex)
					{
						log.Log(LogLevel.Error, () => ex.Message, ex, null);
					}
				}

				steps = "D";
				ToggleContactAbandonedCartTag(log, info, customer, false, storeId);

				steps = "E";
				CacheCustomerCartUpdate(customer.CustomerID, "");
			}
			catch (Exception ex)
			{

				string methodName = "ClearAbondonCart";
				checkAndAddExceptionData(ex, methodName + "_steps", steps);
				log.Log(LogLevel.Error, () => ex.Message, ex, null);
			}

		}

		protected bool ValidAcCustomer(AcCustomer customer)
		{
			return null != customer && !IsNullOrWhiteSpace(customer.EMail);
		}

		protected string OrderUrlForEcomOrder(bool includeStoreLiveUrl, string token)
		{
			string returnValue = "";

			returnValue = (includeStoreLiveUrl ? StoreLiveUrl() : "") + RELATIVE_FILE_PATH + "?Activate=addtocart&Token=" + token;

			return returnValue;
		}

		protected string OrderUrlForEcomOrder(bool includeStoreLiveUrl, FullShoppingCart cart)
		{
			string returnValue = "";

			returnValue = OrderUrlForEcomOrder(includeStoreLiveUrl, TokenFromShoppingCart(cart));
			//returnValue = (includeStoreLiveUrl ? StoreLiveUrl() : "") + "/Checkout";

			return returnValue;
		}

		protected DateTime AbandonedDate()
		{
			return UtcNow();
		}

		protected void CreateEcomAbandonedCartAndTagCustomer(ILog log, ActiveCampaignInfo info, EcomOrderService service, FullShoppingCart cart, SourceType source, bool addOrRemoveContactTage, string externalCheckoutId)
		{

			try
			{
				List<EcomOrderProduct> products = GetOrderProducts(cart.Customer, cart.CartItems);

				EcomOrder ecomOrder = new EcomOrder
				{
					Source = (int)source,
					Email = cart.Customer.EMail,
					TotalPrice = FormatCurrencyForActiveCampaign(cart.CartItems.Sum(x => CartItemCost((FullCartItem)x))),
					Currency = GetCurrencyInfoForStore(cart.Customer.LocaleSetting),
					ConnectionId = info.ConnectionId,
					CustomerId = GetEconCustomerIdFromCustomer(info, cart.Customer),
					AbandonedDate = AbandonedDate(),
					ExternalCheckoutId = externalCheckoutId,
					ExternalCreatedDate = UtcNow(),
					ExternalUpdatedDate = UtcNow(),
					OrderProductsRequest = products,
					OrderUrl = OrderUrlForEcomOrder(true, cart),
				};

				EcomOrderWrapper requestData = new EcomOrderWrapper()
				{
					EcomOrder = ecomOrder
				};

				EcomOrderWrapper responseData = service.Create(requestData);
				DebugLog(log, "UpdateEconShoppingCart_existingCart", requestData, responseData);

				ToggleContactAbandonedCartTag(log, info, cart.Customer, addOrRemoveContactTage, cart.StoreId);
			}
			catch (Exception ex)
			{
				string methodName = "CreateEcomAbandonedCartAndTagCustomer";
				Exception myEx = CreateException(ex, methodName);
				checkAndAddExceptionData(myEx, methodName + "_shoppingCartRecordIds", "[" + string.Join(",", (from tableA in cart.CartItems
																											  where tableA.ShoppingCartRecId.HasValue
																											  select tableA.ShoppingCartRecId.Value)) + "]");

				if (ex == myEx)
				{
					throw;
				}
				else
				{
					throw myEx;
				}
			}
		}

		protected List<EcomOrderProduct> GetOrderProducts(AcCustomer customer, CartItemCollection cartItems)
		{
			List<EcomOrderProduct> returnValue = new List<EcomOrderProduct>();

			AcUrlHelper urlHelper = null;

			urlHelper = CreateUrlHelper();

			foreach (CartItem item in cartItems)
			{
				returnValue.Add(CreateEcomOrderProduct(customer, urlHelper, item));
			}

			return returnValue;
		}

		protected List<EcomOrderProduct> GetOrderProducts(AcCustomer customer, List<BasicCartItem> cartItems)
		{
			List<EcomOrderProduct> returnValue = new List<EcomOrderProduct>();

			AcUrlHelper urlHelper = null;

			urlHelper = CreateUrlHelper();

			foreach (BasicCartItem item in cartItems)
			{
				if (item is FullCartItem)
				{
					returnValue.Add(CreateEcomOrderProduct(customer, urlHelper, (FullCartItem)item));
				}
			}

			return returnValue;
		}

		protected EcomOrderWrapper FindExistingAbandonedCart(ILog log, AppConfigProvider appConfigProvider, ActiveCampaignInfo info, int storeId, EcomOrderService service, AcCustomer customer, out string externalCheckoutId)
		{
			EcomOrderWrapper returnValue = null;

			DateTime now = UtcNow();
			externalCheckoutId = customer.CustomerID.ToString();
			var existingOrders = FilterEcomOrderWrappers(service.GetEcomOrderByExternalCheckoutId(externalCheckoutId));
			List<int> abandonedCartAutomationIds = AbandonedCartAutomationIds(log, appConfigProvider, info, storeId);

			if (0 == abandonedCartAutomationIds.Count)
			{
				string externalAltCheckoutId = customer.CustomerID.ToString("0a");
				var existingAltOrders = FilterEcomOrderWrappers(service.GetEcomOrderByExternalCheckoutId(externalAltCheckoutId));

				if (DoesOrderExist(existingOrders)
					&& DoesOrderExist(existingAltOrders))
				{
					if ((existingOrders.EcomOrders.FirstOrDefault().AbandonedDate ?? now) >= (existingAltOrders.EcomOrders.FirstOrDefault().AbandonedDate ?? now))
					{
						returnValue = existingOrders;
						DeleteOrder(log, appConfigProvider, info, storeId, customer, service, existingAltOrders.EcomOrders.FirstOrDefault());

					}
					else
					{
						returnValue = existingAltOrders;
						externalCheckoutId = externalAltCheckoutId;
						DeleteOrder(log, appConfigProvider, info, storeId, customer, service, existingOrders.EcomOrders.FirstOrDefault());

					}
				}
				else if (!DoesOrderExist(existingOrders)
					&& DoesOrderExist(existingAltOrders))
				{
					if (GetDateOnly(now) < GetDateOnly(existingAltOrders.EcomOrders.FirstOrDefault().AbandonedDate ?? now).AddDays(AppConfigValueDouble(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_ECONORDER_CLEARAFTER_DAYS_NAME, storeId, true, 1)))
					{
						//ALT ABANDONED DATE WAS TODAY
						returnValue = existingAltOrders;
						externalCheckoutId = externalAltCheckoutId;
					}
					else
					{
						returnValue = existingOrders;
						DeleteOrder(log, appConfigProvider, info, storeId, customer, service, existingAltOrders.EcomOrders.FirstOrDefault());
					}
				}
				else if (!DoesOrderExist(existingAltOrders)
					&& DoesOrderExist(existingOrders))
				{
					if (GetDateOnly(now) < GetDateOnly(existingOrders.EcomOrders.FirstOrDefault().AbandonedDate ?? now).AddDays(AppConfigValueDouble(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_ECONORDER_CLEARAFTER_DAYS_NAME, storeId, true, 1)))
					{
						//MAIN ABANDONED DATE WAS TODAY
						returnValue = existingOrders;
					}
					else
					{
						returnValue = null;
						externalCheckoutId = externalAltCheckoutId;
						DeleteOrder(log, appConfigProvider, info, storeId, customer, service, existingOrders.EcomOrders.FirstOrDefault());

					}
				}
			}
			else
			{

				if (DoesOrderExist(existingOrders))
				{
					returnValue = existingOrders;
				}
			}

			return returnValue;
		}

		private static bool DoesOrderExist(EcomOrderWrapper order)
		{
			return null != order && order.EcomOrders.Count() > 0;
		}

		protected DateTime GetDateOnly(DateTime time)
		{
			return new DateTime(time.Year, time.Month, time.Day);
		}

		protected EcomOrderWrapper FilterEcomOrderWrappers(IEnumerable<EcomOrderWrapper> existingOrders)
		{
			EcomOrderWrapper returnValue = existingOrders.FirstOrDefault();
			if (!(null != returnValue && returnValue.EcomOrders.Any()))
			{
				returnValue = null;
			}

			return returnValue;
		}

		protected EcomOrderService CreateEcomOrderService(ActiveCampaignInfo info)
		{
			return new EcomOrderService(info.ApiKey, info.UrlVersion3);
		}

		protected EcomCustomerService CreateEcomCustomerService(ActiveCampaignInfo info)
		{
			return new EcomCustomerService(info.ApiKey, info.UrlVersion3);
		}

		protected ConnectionService CreateConnectionService(ActiveCampaignInfo info)
		{
			return new ConnectionService(info.ApiKey, info.UrlVersion3);
		}

		protected Moco.ActiveCampaign.ApiWrapper.Services.Users.UserService CreateUserService(ActiveCampaignInfo info)
		{
			return new Moco.ActiveCampaign.ApiWrapper.Services.Users.UserService(info.ApiKey, info.UrlVersion3);
		}

		protected string GetCurrencyInfoForStore(string orderLocalSetting)
		{
			var storeDefaultCultureInfo = CultureInfo.GetCultureInfo(orderLocalSetting);
			var schemaRegionInfo = new RegionInfo(storeDefaultCultureInfo.Name);
			return schemaRegionInfo.ISOCurrencySymbol;
		}

		protected string FormatCurrencyForActiveCampaign(decimal currency)
		{
			string returnValue = "001";

			if (0 < currency)
			{
				returnValue = currency.ToString("0.00").Replace(".", "");
			}

			return returnValue;
		}

		protected EcomCustomer CreateEcomCustomer(EcomCustomerService service, ActiveCampaignInfo info, AcCustomer customer)
		{
			EcomCustomer returnValue = null;


			EcomCustomer ecomCustomer = new EcomCustomer
			{
				ConnectionId = info.ConnectionId,
				ExternalId = customer.CustomerID.ToString(),
				Email = customer.EMail
			};

			returnValue = service.Create(ecomCustomer);

			return returnValue;
		}

		protected int GetEconCustomerIdFromCreatingEconCustomer(ActiveCampaignInfo info, AcCustomer customer, EcomCustomerService service)
		{
			int returnValue = 0;

			var newCustomer = CreateEcomCustomer(service, info, customer);
			returnValue = newCustomer.Id;

			return returnValue;
		}

		protected int GetEconCustomerIdFromCustomer(ActiveCampaignInfo info, AcCustomer customer)
		{
			int returnValue = 0;

			bool found = false;
			IEnumerable<EcomCustomer> list = null;

			try
			{
				EcomCustomerService service = CreateEcomCustomerService(info);

				list = service.GetEcomCustomerByEmail(customer.EMail);
				returnValue = GetEconCustomerIdFromListOfEcomCustomer(info, customer, list, out found);

				if (!found)
				{

					list = service.GetEcomCustomerByExternalId(customer.CustomerID.ToString());
					returnValue = GetEconCustomerIdFromListOfEcomCustomer(info, customer, list, out found);

					if (!found)
					{
						returnValue = GetEconCustomerIdFromCreatingEconCustomer(info, customer, service);
					}
				}

			}
			catch (Exception ex)
			{
				string methodName = "GetEconCustomerIdFromCustomer";
				Exception myEx = CreateException(ex, methodName);

				checkAndAddExceptionData(myEx, methodName + "_CustomerID", customer.CustomerID);
				checkAndAddExceptionData(myEx, methodName + "_EMail", customer.EMail);
				checkAndAddExceptionData(myEx, methodName + "_FoundCustomer", found);

				if (ex == myEx)
				{
					throw;
				}
				else
				{
					throw myEx;
				}
			}

			return returnValue;
		}

		protected EcomCustomer GetEconCustomerFromListOfEcomCustomer(ActiveCampaignInfo info, AcCustomer customer, IEnumerable<EcomCustomer> list)
		{
			return list.Where(m => m.ConnectionId == info.ConnectionId).FirstOrDefault();
		}

		protected int GetEconCustomerIdFromListOfEcomCustomer(ActiveCampaignInfo info, AcCustomer customer, IEnumerable<EcomCustomer> list, out bool found)
		{
			int returnValue = 0;

			found = false;

			if (null != list && 0 != list.Count())
			{
				EcomCustomer c = GetEconCustomerFromListOfEcomCustomer(info, customer, list);

				if (null != c)
				{
					returnValue = c.Id;//let this blow up if the ecomcustomer isn't found in active campaign
					found = true;
				}
			}

			return returnValue;
		}

		#endregion

		#region URL STUFF

		public string GetTrackingScript(ILog log, AppConfigProvider appConfigProvider, int customerId)
		{
			string returnValue = "";

			int storeId = CurrentStoreID();
			int storeIdForAppConfig = DefaultStoreAppConfigId();
			ActiveCampaignInfo info = null;
			AcCustomer customer = null;
			string replaceText = "";
			string replaceWith = "";
			string replaceEmail = "";
			string replaceEnable = "";

			try
			{
				info = CreateActiveCampaignInfo(log, appConfigProvider, storeId, false);
				customer = CreateAcCustomerFromCustomer(appConfigProvider, storeIdForAppConfig, CreateCustomer(customerId));

				if (ValidActiveCampaignInfo(info, false))
				{
					if (!AppConfigValueBool(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_DISABLE_SITETRACKING_NAME, storeId, null, false))
					{
						returnValue = TopicContents(APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_SCRIPT_NAME);

						if (!string.IsNullOrWhiteSpace(returnValue) && ValidAcCustomer(customer))
						{

							replaceText = AppConfigValueStringWithDefault(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_FIND_NAME, storeId, null, string.Empty);
							replaceWith = AppConfigValueStringWithDefault(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_SCRIPT_NAME, storeId, null, string.Empty);
							replaceEmail = AppConfigValueStringWithDefault(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_CUSTOMER_NAME, storeId, null, string.Empty);
							replaceEnable = AppConfigValueStringWithDefault(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_ENABLE_NAME, storeId, null, string.Empty);

							bool enable = AppConfigValueBool(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_ENABLE_NAME, storeId, null, false);
							replaceWith = replaceWith.Replace(replaceEnable, enable.ToString().ToLower());

							if (customer.OKToEMail)
							{
								replaceWith = replaceWith.Replace(replaceEmail, customer.EMail);
							}
							else
							{
								replaceWith = replaceWith.Replace(replaceEmail, "");
							}

							returnValue = returnValue.Replace(replaceText, replaceWith);
						}
					}
				}
			}
			catch (Exception ex)
			{
				string methodName = "GetTrackingScript";
				Exception myEx = CreateException(ex, methodName); ;

				checkAndAddExceptionData(myEx, methodName + "_returnValue", returnValue);
				checkAndAddExceptionData(myEx, methodName + "_replaceText", replaceText);
				checkAndAddExceptionData(myEx, methodName + "_replaceWith", replaceWith);
				checkAndAddExceptionData(myEx, methodName + "_replaceEmail", replaceEmail);
				checkAndAddExceptionData(myEx, methodName + "_replaceEnable", replaceEnable);

				LogExceptionWithExceptionData(log, appConfigProvider, storeIdForAppConfig, info, methodName, myEx);

				if (ex == myEx)
				{
					throw;
				}
				else
				{
					throw myEx;
				}
			}

			return returnValue;
		}

		protected AcUrlHelper CreateUrlHelper()
		{
			AcUrlHelper returnValue = null;

			try
			{

#if (!VERSION_SF_09_51)
				returnValue = new AcUrlHelper(DependencyResolver.Current.GetService<UrlHelper>());
#endif
			}
			catch (Exception ex)
			{
				//BATCH HAS ISSUES
			}

			if (null == returnValue)
			{
				returnValue = new AcUrlHelper();
			}

			return returnValue;
		}

		protected string AdminUrl()
		{
			string returnValue = "";

			string folderPath = System.Web.HttpRuntime.AppDomainAppPath.Replace("/", "\\").TrimEnd('\\');
			string urlPath = StoreLiveUrl();
			string adminFolderName = AdminDir();

			if (!string.IsNullOrEmpty(adminFolderName))
			{

				if (!System.IO.File.Exists(folderPath + "\\" + adminFolderName + "\\" + WEB_FILE_NAME_ADMIN))
				{
					adminFolderName = "";
				}
			}

			if (string.IsNullOrEmpty(adminFolderName))
			{
				System.IO.DirectoryInfo di = new System.IO.DirectoryInfo(folderPath);
				System.IO.DirectoryInfo[] dis = di.GetDirectories("*", System.IO.SearchOption.TopDirectoryOnly);
				for (int g = 0; string.IsNullOrEmpty(adminFolderName) && g < dis.Length; g++)
				{
					if (System.IO.File.Exists(dis[g].FullName.TrimEnd('\\') + "\\" + WEB_FILE_NAME_ADMIN))
					{
						adminFolderName = dis[g].Name;
					}
				}
			}

			returnValue = urlPath + '/' + adminFolderName;

			return returnValue;
		}

		protected string GetEncodedAuthString(AppConfigProvider appConfigProvider)
		{
			//Using basic auth instead of OAuth to limit the number of calls needed.
			//pattern taken from here: https://stackoverflow.com/questions/4334521/httpwebrequest-using-basic-authentication
			//Encoding information here https://stackoverflow.com/questions/7242316/what-encoding-should-i-use-for-http-basic-authentication

			String username = "anystring";
			String password = AppConfigValueString(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_API_NAME, CurrentStoreID()).Trim();

			return System.Convert.ToBase64String(System.Text.Encoding.GetEncoding("ISO-8859-1").GetBytes(username + ":" + password));
		}

		protected HttpStatusCode RequestHelper(ILog log, AppConfigProvider appConfigProvider, string json, string method, string url)
		{
			HttpStatusCode result = new HttpStatusCode();
			string errorOut = String.Empty;
			HttpWebRequest request = System.Net.WebRequest.Create(url) as System.Net.HttpWebRequest;
			if (request != null)
			{
				request.Headers.Add("Authorization", "Basic " + GetEncodedAuthString(appConfigProvider));
				request.Timeout = DEFAULT_NEW_EVENT_TIMEOUT_IN_MILLISECONDS; //TODO This is in ms, INW Set this to 5 seconds for testing purposes, we'll need to figure out exactly where this should be.
				request.Method = method;
				request.ContentType = "application/json";
				if (!String.Equals(method, "GET"))
				{
					byte[] byteArray = System.Text.Encoding.UTF8.GetBytes(json);
					using (Stream writer = request.GetRequestStream())
					{
						writer.Write(byteArray, 0, byteArray.Length);
					}
				}

				try
				{
					using (HttpWebResponse response = request.GetResponse() as System.Net.HttpWebResponse)
					{

						if (response != null)
						{
							using (StreamReader reader = new System.IO.StreamReader(response.GetResponseStream()))
							{
								result = response.StatusCode;
							}
						}
					}
				}
				catch (Exception ex)
				{
					string methodName = "RequestHelper";
					Exception myEx = CreateException(ex, methodName);
					checkAndAddExceptionData(myEx, methodName + "_json", json);
					checkAndAddExceptionData(myEx, methodName + "_method", method);
					checkAndAddExceptionData(myEx, methodName + "_customerId", url);

					if (ex == myEx)
					{
						throw;
					}
					else
					{
						throw myEx;
					}
				}
			}

			return result;
		}

		protected void UpdateOrInsertNameValueCollection(ILog log, NameValueCollection nvc, string key, string value)
		{
			if (null == nvc.Get(key))
			{
				nvc.Set(key, value);
			}
			else
			{
				nvc[key] = value;
			}
		}

		protected string ContentFromNameValueCollection(string joinString, NameValueCollection nvc)
		{
			string returnValue = "";

			returnValue = string.Join(joinString, (from key in nvc.AllKeys
												   from value in nvc.GetValues(key)
												   select string.Format("{0}={1}", key, HttpUtility.UrlEncode(value))).ToArray()); 

			return returnValue;
		}

		#endregion

		#region LOG

		protected ILog CreateLog()
		{
			ILog returnValue = null;

			try
			{
				returnValue = new Log4NetLogger();
				if (!returnValue.IsLoggerAvailable())
				{
					returnValue = new AspdnsfLog();
				}
			}
			catch (Exception)
			{
				returnValue = new AspdnsfLog();
			}

			try
			{
				AppConfigProvider appConfigProvider = CreateAppConfigProvider();
				int storeId = DefaultStoreID();

				ILog grayLog = CreateGrayLog(appConfigProvider);
				if (null != grayLog)
				{
					returnValue.AppendLog(grayLog);
				}

			}
			catch (Exception ex)
			{
				StoreFrontLogException(ex, MessageTypeEnum.Unknown, MessageSeverityEnum.Error);
			}

			return returnValue;
		}

		protected Dictionary<string, string> LogPairs(AppConfigProvider appConfigProvider, int storeId)
		{
			Dictionary<string, string> returnValue = null;

			int defaultStoreId = DefaultStoreID();
			int myStoreId = CurrentStoreID();

			returnValue = new Dictionary<string, string>
							{
								{"eventName", "RunEnable" },
								{ "default_liveServer", AppConfigValueString(appConfigProvider, "LiveServer", storeId) },
								{"default_storeName", AppConfigValueString(appConfigProvider, "StoreName", storeId) },
								{"UrlVersion2", AppConfigValueString( appConfigProvider,APPCONFIG_ACTIVECAMPAIGN_URL_VERSION2_NAME, storeId) },
								{ "UrlVersion3", AppConfigValueString( appConfigProvider,APPCONFIG_ACTIVECAMPAIGN_URL_VERSION3_NAME, storeId) },
								{"DefaultListID", AppConfigValueString( appConfigProvider,APPCONFIG_ACTIVECAMPAIGN_DEFAULTLISTID_NAME, storeId) },
								{ "SiteTrackingEnable", AppConfigValueBool(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_ENABLE_NAME, storeId).ToString() },
								{ "AccountName", AppConfigValueString( appConfigProvider,APPCONFIG_ACTIVECAMPAIGN_ACCOUNTNAME_NAME, storeId) },
								{ "ConnectionId", AppConfigValueString( appConfigProvider,APPCONFIG_ACTIVECAMPAIGN_CONNECTIONID_NAME, storeId) },
								{ "CURRENT_VERSION", CURRENT_VERSION.ToString() },
								{ "storeFrontVersion", StoreFrontVersion() }
							};

			var store = StoreFromStoreId(myStoreId);
			if (null != store)
			{
				returnValue.Add("store.StoreID", store.StoreID.ToString());
				returnValue.Add("store.ProductionURI", store.ProductionURI);
				returnValue.Add("store.Name", store.Name);

			}
			else
			{
				returnValue.Add("store", null);
			}

			return returnValue;
		}

		protected ILog CreateGrayLog(AppConfigProvider appConfigProvider)
		{
			ILog returnValue = null;
			int storeId = DefaultStoreAppConfigId();

			if (!AppConfigValueBool(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_DISABLE_GRAYLOG_NAME, storeId, null, true))
			{
				string liveServer = AppConfigValueString(appConfigProvider, "LiveServer", storeId);
				string storeName = AppConfigValueString(appConfigProvider, "StoreName", storeId);

				if (DoesAppconfigExistAndNotEmpty(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_LOG_GRAY_FACILITY_NAME, storeId, null)
					&& DoesAppconfigExistAndNotEmpty(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_LOG_GRAY_URL_NAME, storeId, null))
				{
					string facility = AppConfigValueString(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_LOG_GRAY_FACILITY_NAME, storeId);
					string url = AppConfigValueString(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_LOG_GRAY_URL_NAME, storeId);
					string accountName = AppConfigValueString(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_ACCOUNTNAME_NAME, storeId);

					if (!string.IsNullOrWhiteSpace(liveServer)
						&& !string.IsNullOrWhiteSpace(storeName))
					{
						returnValue = new GrayfLog(accountName, facility, url, liveServer, storeName);

					}
				}
			}

			return returnValue;
		}

		protected bool LogException(ILog log, Exception ex)
		{
			bool returnValue = false;

			try
			{
				returnValue = log.Log(LogLevel.Error, () => "ActiveCampain: " + ex.Message, ex);
			}
			catch (Exception ex2)
			{
				StoreFrontLogException(ex2, MessageTypeEnum.Unknown, MessageSeverityEnum.Alert);
				StoreFrontLogException(ex, MessageTypeEnum.Unknown, MessageSeverityEnum.Error);
			}

			return returnValue;
		}

		protected bool LogException(ILog log, NameValueCollection queries, Exception ex, string methodName)
		{
			bool returnValue = false;

			try
			{
				Exception myEx = new Exception(ex.Message, ex);
				string addonName = "";
				checkAndAddExceptionData(myEx, methodName + "_" + "REQUEST_IP_ADDRESS", GetIPAddress());
				foreach (var eachKey in queries.AllKeys)
				{
					addonName = methodName + "_" + eachKey.ToString();
					if (!myEx.Data.Contains(addonName))
					{
						checkAndAddExceptionData(myEx, addonName, queries[eachKey]);
					}
				}

				returnValue = log.Log(LogLevel.Error, () => "ActiveCampain: " + ex.Message, ex);
			}
			catch (Exception ex2)
			{
				StoreFrontLogException(ex2, MessageTypeEnum.Unknown, MessageSeverityEnum.Alert);
				StoreFrontLogException(ex, MessageTypeEnum.Unknown, MessageSeverityEnum.Error);
			}

			return returnValue;
		}

		protected string GetIPAddress()
		{
			string returnValue = "0.0.0.0";

			try
			{
				System.Web.HttpContext context = System.Web.HttpContext.Current;
				string ipAddress = context.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];

				if (!string.IsNullOrEmpty(ipAddress))
				{
					string[] addresses = ipAddress.Split(',');
					if (addresses.Length != 0)
					{
						return addresses[0];
					}
				}

				returnValue = context.Request.ServerVariables["REMOTE_ADDR"];
			}
			catch (Exception ex)
			{
				//SOME THING WENT WRONG
			}

			return returnValue;
		}

		#endregion

		#region DEBUG

		protected void EventLog(ILog log, string header)
		{

			StringBuilder sb = new StringBuilder();
			log.Log(LogLevel.Debug, () => "ActiveCampaign: " + header, null);


		}

		protected void DebugLog(ILog log, string header)
		{

#if DEBUG
			StringBuilder sb = new StringBuilder();
			log.Log(LogLevel.Debug, () => "ActiveCampaign: " + header, null);

#endif

		}

		protected void DebugLog(ILog log, string header, NameValueCollection contentValues)
		{

#if DEBUG
			StringBuilder sb = new StringBuilder();
			sb.Append(header);
			sb.Append("\r\n" + "IPADDRESS" + GetIPAddress());
			sb.Append("\r\n" + ContentFromNameValueCollection("\r\n\t", contentValues));
			log.Log(LogLevel.Debug, () => sb.ToString(), null);

#endif

		}

		protected void DebugLog(ILog log, string header, EcomOrderWrapper requestData, EcomOrderWrapper responseData)
		{

#if DEBUG
			StringBuilder sb = new StringBuilder();
			sb.Append(header);
			sb.Append("\r\n" + "requestData" + "\r\n");
			sb.Append(CreateLogMessage(requestData, "\r\n\t", ":"));
			sb.Append("\r\n" + "responseData" + "\r\n");
			sb.Append(CreateLogMessage(responseData, "\r\n\t", ":"));
			log.Log(LogLevel.Debug, () => sb.ToString(), null);

#endif

		}

		protected void DebugLog(ILog log, string header, EcomOrder ecomOrder, EcomOrderWrapper responseData)
		{

#if DEBUG
			StringBuilder sb = new StringBuilder();
			sb.Append(header);
			sb.Append("\r\n" + "ecomOrder" + "\r\n");
			sb.Append(CreateLogMessage(ecomOrder, "\r\n\t", ":"));
			sb.Append("\r\n" + "responseData" + "\r\n");
			sb.Append(CreateLogMessage(responseData, "\r\n\t", ":"));
			log.Log(LogLevel.Debug, () => sb.ToString(), null);

#endif

		}

		#endregion

		#region CACHE


		protected Dictionary<int, string> CacheCustomerCart()
		{
			Dictionary<int, string> returnValue = new Dictionary<int, string>();


			try
			{

				var cache = HttpContext.Current.Cache[CACHE_CUSTOMER_CART_KEY];

				if (null == cache)
				{
					HttpContext.Current.Cache.Insert(CACHE_CUSTOMER_CART_KEY, returnValue);
				}
				else
				{
					returnValue = (Dictionary<int, string>)cache;
				}
			}
			catch (Exception ex)
			{
				//I DONT CARE, BECAUSE OF BATCH DOESNT HAVE ACCESS
			}

			return returnValue;
		}

		protected Dictionary<int, string> CacheCustomerInfo()
		{
			Dictionary<int, string> returnValue = new Dictionary<int, string>();

			var cache = HttpContext.Current.Cache[CACHE_CUSTOMER_INFO_KEY];

			if (null == cache)
			{
				HttpContext.Current.Cache.Insert(CACHE_CUSTOMER_INFO_KEY, returnValue);
			}
			else
			{
				returnValue = (Dictionary<int, string>)cache;
			}

			return returnValue;
		}

		protected void CacheCustomerCartUpdate( int key, string value)
		{

			try
			{

				Dictionary<int, string> cache = CacheCustomerCart();

				if (!cache.ContainsKey(key))
				{
					cache.Add(key, value);
				}

				cache[key] = value;

				HttpContext.Current.Cache.Insert(CACHE_CUSTOMER_CART_KEY, cache);
			}
			catch (Exception ex)
			{
				//I DONT CARE, BECAUSE OF BATCH DOESNT HAVE ACCESS
			}

		}

		protected string GenerateStringFromByteArray(byte[] thatBytes)
		{
			StringBuilder returnValue = new StringBuilder();

			using (MD5 md5 = new MD5CryptoServiceProvider())
			{
				byte[] result = md5.ComputeHash(thatBytes);

				for (int i = 0; i < result.Length; i++)
				{
					returnValue.Append(result[i].ToString("X2"));
				}
			}

			return returnValue.ToString();
		}

		protected string GenerateCacheCustomerCart(List<BasicCartItem> cartItems)
		{
			string returnValue = "";

			try
			{
				List<BasicCartItem> myCartItems = new List<BasicCartItem>();

				foreach (var eachCartItem in cartItems)
				{
					myCartItems.Add(new BasicCartItem()
					{
						ChosenColor = eachCartItem.ChosenColor,
						ChosenColorSKUModifier = eachCartItem.ChosenColorSKUModifier,
						ChosenSize = eachCartItem.ChosenSize,
						ChosenSizeSKUModifier = eachCartItem.ChosenSizeSKUModifier,
						CustomerEnteredPrice = eachCartItem.CustomerEnteredPrice,
						KitCartItems = (from tableA in eachCartItem.KitCartItems
										select new BasicKitCartItem()
										{
											KitGroupId = tableA.KitGroupId,
											KitItemId = tableA.KitItemId
										}).ToList(),
						ProductID = eachCartItem.ProductID,
						Quantity = eachCartItem.Quantity,
						ShoppingCartRecId = eachCartItem.ShoppingCartRecId,
						TextOption = eachCartItem.TextOption,
						VariantID = eachCartItem.VariantID,
					});
				}

				byte[] littleBits = CompressByteArray(ObjectToByteArray(myCartItems));
				returnValue = GenerateStringFromByteArray(littleBits);

			}
			catch (Exception)
			{
				DateTime now = DateTime.Now;
				returnValue = new DateTime(now.Year, now.Month, now.Day, now.Hour, (now.Minute / 5) * 5, 0).ToString("yyyy-MM-dd-HH-mm");
			}

			return returnValue;
		}

		protected string GenerateCacheCustomerInfo(AcCustomer customer)
		{
			string returnValue = "";

			try
			{
				BasicAddress ba = null;

				if (null != customer.PrimaryBillingAddress)
				{
					ba = new BasicAddress()
					{
						Address1 = customer.PrimaryBillingAddress.Address1,
						AddressId = customer.PrimaryBillingAddress.AddressId,
						City = customer.PrimaryBillingAddress.City,
						Company = customer.PrimaryBillingAddress.Company,
						CountryID = customer.PrimaryBillingAddress.CountryID,
						FirstName = customer.PrimaryBillingAddress.FirstName,
						LastName = customer.PrimaryBillingAddress.LastName,
						Phone = customer.PrimaryBillingAddress.Phone,
						ResidenceType = customer.PrimaryBillingAddress.ResidenceType,
						State = customer.PrimaryBillingAddress.State,
						ZipCode = customer.PrimaryBillingAddress.ZipCode,
					};
				}

				BasicCustomer bc = new BasicCustomer()
				{
					CustomerID = customer.CustomerID,
					CustomerLevelName = customer.CustomerLevelName,
					EMail = customer.EMail,
					FirstName = customer.FirstName,
					LastName = customer.LastName,
					OKToEMail = customer.OKToEMail,
					Phone = customer.Phone,
					PrimaryBillingAddress = ba,
				};

				byte[] littleBits = CompressByteArray(ObjectToByteArray(bc));
				returnValue = GenerateStringFromByteArray(littleBits);

			}
			catch (Exception)
			{
				returnValue = DateTime.Now.ToString("yyyy-MM-dd-HH");
			}

			return returnValue;
		}

		protected void CacheCustomerInfoUpdate(int key, string value)
		{

			Dictionary<int, string> cache = CacheCustomerInfo();

			if (!cache.ContainsKey(key))
			{
				cache.Add(key, value);
			}

			cache[key] = value;

			HttpContext.Current.Cache.Insert(CACHE_CUSTOMER_INFO_KEY, cache);

		}

		protected string CacheCustomerCartByKey(int key)
		{
			string returnValue = null;

			Dictionary<int, string> cache = CacheCustomerCart();

			if (cache.ContainsKey(key))
			{
				returnValue = cache[key];
			}

			return returnValue;
		}

		protected string CacheCustomerInfoByKey(int key)
		{
			string returnValue = null;

			Dictionary<int, string> cache = CacheCustomerInfo();

			if (cache.ContainsKey(key))
			{
				returnValue = cache[key];
			}

			return returnValue;
		}

		protected void ResetCache()
		{

			foreach (System.Collections.DictionaryEntry dEntry in System.Web.HttpContext.Current.Cache)
			{
				System.Web.HttpContext.Current.Cache.Remove(dEntry.Key.ToString());
			}

			AppLogic.m_RestartApp();

		}

		#endregion

		#region CUSTOM SHOPPING CART

		protected Dictionary<int, List<int>> OrdersByStores(AppConfigProvider appConfigProvider, DateTime startTime, DateTime endTime, int? sampleRate)
		{
			Dictionary<int, List<int>> returnValue = new Dictionary<int, List<int>>();

			try
			{
				int tempStoreId = 0;
				using (var conn = CreateDbConnection())
				{
					conn.Open();

					SqlParameter[] sqlParameters = new SqlParameter[2]
					{
						new SqlParameter("startTime", startTime),
						new SqlParameter("endTime", endTime),
					};

					string sqlQuery = "SELECT OrderNumber, StoreID FROM dbo.Orders WHERE OrderDate >= @startTime AND OrderDate <= @endTime ORDER BY OrderNumber desc";
					if (sampleRate.HasValue)
					{
						sqlQuery = string.Format("SELECT top ({0}) OrderNumber, StoreID FROM dbo.Orders WHERE OrderDate >= @startTime AND OrderDate <= @endTime  ORDER BY OrderNumber desc", sampleRate.Value);
					}

					using (var reader = CreateDataReader(sqlQuery, conn, sqlParameters))
					{
						while (reader.Read())
						{

							tempStoreId = RSFieldInt(reader, "StoreID");
							if (!returnValue.ContainsKey(tempStoreId))
							{
								returnValue.Add(tempStoreId, new List<int>());
							}
							returnValue[tempStoreId].Add(RSFieldInt(reader, "OrderNumber"));

						}
					}
				}
			}
			catch (Exception ex)
			{
				string methodName = "OrdersByStores";
				Exception myEx = CreateException(ex, methodName);

				checkAndAddExceptionData(myEx, methodName + "_startTime", startTime.ToString());
				checkAndAddExceptionData(myEx, methodName + "_endTime", endTime.ToString());

				if (ex == myEx)
				{
					throw;
				}
				else
				{
					throw myEx;
				}
			}
			return returnValue;
		}

		protected AcOrder CreateAcOrder(ILog log, AppConfigProvider appConfigProvider, int storeIdForAppConfig, int orderNumber)
		{
			AcOrder returnValue = null; 
			try
			{
				Dictionary<int, AcOrder> orders =  CreateAcOrderDic(log, appConfigProvider, storeIdForAppConfig, string.Format("OrderNumber = {0}", orderNumber), CartTypeEnum.ShoppingCart);
				if (orders.ContainsKey(orderNumber))
				{
					returnValue = orders[orderNumber];
				}
			}
			catch (Exception ex)
			{
				string methodName = "CreateAcOrder";
				Exception myEx = CreateException(ex, methodName);

				checkAndAddExceptionData(myEx, methodName + "_orderNumber", orderNumber); 

				if (ex == myEx)
				{
					throw;
				}
				else
				{
					throw myEx;
				}
			} 

			return returnValue;
		}

		protected string GetAcOrderSql(ILog log, AppConfigProvider appConfigProvider, int storeIdForAppConfig, string sqlWhereOrders, CartTypeEnum cartType)
		{
			return string.Format("SELECT OrderNumber, ISNULL(AffiliateID,0) AS AffiliateID, ShippingMethod, RelatedOrderNumber, CartType, StoreID, ParentOrderNumber, CustomerID, Email, OrderSubtotal, OrderTax, OrderShippingCosts, OrderTotal, OrderDate, LocaleSetting, CartType, CreatedOn FROM dbo.Orders WHERE ({0})", sqlWhereOrders);
		}

		protected int CountAcOrder(ILog log, AppConfigProvider appConfigProvider, int storeIdForAppConfig, string sqlWhereOrders, CartTypeEnum cartType)
		{
			int returnValue = 0;

			string sql = string.Format("SELECT COUNT(*) as my_count FROM ({0}) AS fool" ,GetAcOrderSql(log, appConfigProvider, storeIdForAppConfig, sqlWhereOrders, cartType));

			try
			{ 

				using (var conn = CreateDbConnection())
				{
					conn.Open();

					using (var reader = CreateDataReader(sql, conn, new SqlParameter[0]))
					{
						while (reader.Read())
						{
							returnValue = RSFieldInt(reader, "my_count"); 

						}
					} 

				}
			}
			catch (Exception ex)
			{
				string methodName = "CountAcOrder";
				Exception myEx = CreateException(ex, methodName);

				checkAndAddExceptionData(myEx, methodName + "_sqlWhereOrders", sqlWhereOrders); 
				checkAndAddExceptionData(myEx, methodName + "_sql", sql); 

				if (ex == myEx)
				{
					throw;
				}
				else
				{
					throw myEx;
				}
			}

			return returnValue;
		}

		protected Dictionary<int, AcOrder> CreateAcOrderDic(ILog log, AppConfigProvider appConfigProvider, int storeIdForAppConfig, string sqlWhereOrders, CartTypeEnum cartType)
		{
			Dictionary<int, AcOrder> returnValue = new Dictionary<int, AcOrder>();

			Dictionary<int, AcCustomer> myCustomers = new Dictionary<int, AcCustomer>();
			bool useStoreFront = AppConfigValueBool(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_USE_STOREFRONT_ORDERS_NAME, storeIdForAppConfig, null, true);
			string sql = GetAcOrderSql(log, appConfigProvider, storeIdForAppConfig, sqlWhereOrders, cartType);
			string locale = "";
			int orderId = 0;
			AcOrder myOrder = null;

			try
			{

				myCustomers = CreateAcCustomerDic(log, appConfigProvider, storeIdForAppConfig, string.Format("c.CustomerID IN (SELECT CustomerID FROM dbo.Orders WHERE ({0}))", sqlWhereOrders));

				using (var conn = CreateDbConnection())
				{
					conn.Open();

					using (var reader = CreateDataReader(sql, conn, new SqlParameter[0]))
					{
						while (reader.Read())
						{
							orderId = RSFieldInt(reader, "OrderNumber");

							if (!returnValue.ContainsKey(orderId))
							{
								locale = RSField(reader, "LocaleSetting");
								cartType = (CartTypeEnum)RSFieldTinyInt(reader, "CartType");

								myOrder = new AcOrder()
								{
									AffiliateID = RSFieldInt(reader, "AffiliateID"),
									OrderTotal = RSFieldDecimal(reader, "OrderTotal"),
									OrderSubTotal = RSFieldDecimal(reader, "OrderSubtotal"),
									OrderTaxTotal = RSFieldDecimal(reader, "OrderTax"),
									OrderShippingTotal = RSFieldDecimal(reader, "OrderShippingCosts"),
									OrderDate = RSFieldDateTime(reader, "OrderDate"),
									CustomerID = RSFieldInt(reader, "CustomerID"),
									EMail = RSField(reader, "EMail"),
									ParentOrderNumber = null,
									RelatedOrderNumber = RSFieldInt(reader, "RelatedOrderNumber"),
									ShippingMethod = RSFieldByLocale(reader, "ShippingMethod", locale),
									OrderNumber = orderId,
									ShoppingCart = null,
									LocaleSetting = locale,
									StoreId = RSFieldInt(reader, "StoreID"),
								};

								if (!reader.IsDBNull(reader.GetOrdinal("ParentOrderNumber")))
								{
									myOrder.ParentOrderNumber = RSFieldInt(reader, "ParentOrderNumber");
								}

								returnValue.Add(orderId, myOrder);
							}

						}
					}

					sql = "SELECT sc.ProductID, sc.VariantID, ChosenColor, ChosenColorSKUModifier, ChosenSize, ChosenSizeSKUModifier , CASE WHEN ISNULL(pv.ImageFilenameOverride, '') = '' THEN p.ImageFilenameOverride ELSE pv.ImageFilenameOverride END AS ImageFileNameOverride, (CASE WHEN 0 = ISNULL(pv.SalePrice,0) THEN pv.Price ELSE pv.SalePrice END ) AS ProductPrice, p.Name AS ProductName, sc.OrderedProductSKU AS ProductSKU, Quantity, TextOption, p.SEName, ShoppingCartRecID, pv.Name AS VariantName, sc.CreatedOn, sc.TaxRate, 0 AS Deleted, 0 AS IsAKit FROM dbo.Orders_ShoppingCart AS sc JOIN dbo.Product AS p ON p.ProductID = sc.ProductID JOIN dbo.ProductVariant AS pv ON pv.VariantID = sc.VariantID WHERE OrderNumber = @orderNumber ";

					foreach (int eachOrderId in returnValue.Keys)
					{
						returnValue[eachOrderId].ShoppingCart = CreateFullShoppingCart(conn, myCustomers.ContainsKey(returnValue[eachOrderId].CustomerID) ? myCustomers[returnValue[eachOrderId].CustomerID] : null, cartType, eachOrderId, new List<SqlParameter>() { new SqlParameter("orderNumber", eachOrderId) }, sql);
					}

				}
			}
			catch (Exception ex)
			{
				string methodName = "CreateAcOrderDic";
				Exception myEx = CreateException(ex, methodName);

				checkAndAddExceptionData(myEx, methodName + "_sqlWhereOrders", sqlWhereOrders);
				checkAndAddExceptionData(myEx, methodName + "_useStoreFront", useStoreFront);
				checkAndAddExceptionData(myEx, methodName + "_sql", sql);
				checkAndAddExceptionData(myEx, methodName + "_locale", locale);

				if (ex == myEx)
				{
					throw;
				}
				else
				{
					throw myEx;
				}
			}

			return returnValue;
		}

		protected FullShoppingCart CreateFullShoppingCart(AcCustomer customer, CartTypeEnum cartType, int? originalRecurringOrderNumber = null, bool onlyLoadRecurringItemsThatAreDue = false, int? storeId = null)
		{
			FullShoppingCart returnValue = null;

			string sql = "";
			try
			{

				using (var conn = CreateDbConnection())
				{
					List<System.Data.SqlClient.SqlParameter> sqlParameters = new List<SqlParameter>() {
						new SqlParameter("cartType", (int)cartType),
						new SqlParameter("customerId", customer.CustomerID),
						new SqlParameter("originalRecurringOrderNumber", originalRecurringOrderNumber ?? 0),
						new SqlParameter("onlyLoadRecurringItemsThatAreDue", onlyLoadRecurringItemsThatAreDue),
						new SqlParameter("storeId", storeId),
					};

					conn.Open();

					sql = "EXEC dbo.aspdnsf_GetShoppingCart @cartType, @customerId, @originalRecurringOrderNumber, @onlyLoadRecurringItemsThatAreDue, @storeId";
					returnValue = CreateFullShoppingCart(conn, customer, cartType, originalRecurringOrderNumber, sqlParameters, sql);
				}
			}
			catch (Exception ex)
			{
				string methodName = "CreateFullShoppingCart";
				Exception myEx = CreateException(ex, methodName);

				checkAndAddExceptionData(myEx, methodName + "_customer.CustomerID", customer.CustomerID);
				checkAndAddExceptionData(myEx, methodName + "_cartType", cartType);
				checkAndAddExceptionData(myEx, methodName + "_sql", sql);

				if (ex == myEx)
				{
					throw;
				}
				else
				{
					throw myEx;
				}
			}

			return returnValue;
		}

		protected FullShoppingCart CreateFullShoppingCart(IDbConnection conn, AcCustomer customer, CartTypeEnum cartType, int? originalRecurringOrderNumber, List<SqlParameter> sqlParameters, string sql)
		{
			FullShoppingCart returnValue = new FullShoppingCart()
			{
				CartItems = new List<BasicCartItem>(),
				CartType = cartType,
				OrderId = originalRecurringOrderNumber,
				Parent = null,
				Customer = customer,
				CustomerId = customer.CustomerID,
			};

			using (var reader = CreateDataReader(sql, conn, sqlParameters.ToArray()))
			{
				while (reader.Read())
				{

					returnValue.CartItems.Add(new FullCartItem()
					{
						ProductID = RSFieldInt(reader, "ProductID"),
						VariantID = RSFieldInt(reader, "VariantID"),
						ChosenColor = RSFieldByLocale(reader, "ChosenColor", customer.LocaleSetting),
						ChosenColorSKUModifier = RSField(reader, "ChosenColorSKUModifier"),
						ChosenSize = RSFieldByLocale(reader, "ChosenSize", customer.LocaleSetting),
						ChosenSizeSKUModifier = RSField(reader, "ChosenSizeSKUModifier"),
						CustomerEnteredPrice = 0,
						ImageFileNameOverride = !string.IsNullOrWhiteSpace(RSField(reader, "ImageFileNameOverride")) ? RSField(reader, "ImageFileNameOverride") : "",
						KitCartItems = new List<BasicKitCartItem>(),
						Parent = returnValue,
						TaxRate = RSFieldDecimal(reader, "TaxRate"),
						ProductPrice = RSFieldDecimal(reader, "ProductPrice"),
						ProductName = RSFieldByLocale(reader, "ProductName", customer.LocaleSetting),
						SKU = RSField(reader, "ProductSKU"),
						Quantity = RSFieldInt(reader, "Quantity"),
						TextOption = RSField(reader, "TextOption"),
						SEName = RSField(reader, "SEName"),
						ShoppingCartRecId = RSFieldInt(reader, "ShoppingCartRecID"),
						VariantName = RSFieldByLocale(reader, "VariantName", customer.LocaleSetting),
						CreatedOn = RSFieldDateTime(reader, "CreatedOn"),
						Deleted = 1 == RSFieldTinyInt(reader, "Deleted"),
						IsAKit = 1 == RSFieldTinyInt(reader, "IsAKit")

					});

				}
			}

			foreach (var eachCart in returnValue.CartItems)
			{
				eachCart.KitCartItems.AddRange(CreateFullKitCartItem(conn, customer.CustomerID, (FullCartItem)eachCart));
			}

			return returnValue;
		}

		protected int RSFieldTinyInt(IDataReader rs, string fieldname)
		{
			int returnValue = 0;

			try
			{
				returnValue = DB.RSFieldTinyInt(rs, fieldname);
			}
			catch (Exception ex)
			{
				string methodName = "RSFieldTinyInt";
				Exception myEx = CreateException(ex, methodName);

				checkAndAddExceptionData(myEx, methodName + "_fieldname", fieldname);

				if (ex == myEx)
				{
					throw;
				}
				else
				{
					throw myEx;
				}
			}

			return returnValue;
		}

		protected DateTime RSFieldDateTime(IDataReader rs, string fieldname)
		{
			DateTime returnValue = DateTime.MinValue;

			try
			{
				returnValue = DB.RSFieldDateTime(rs, fieldname);
			}
			catch (Exception ex)
			{
				string methodName = "RSFieldDateTime";
				Exception myEx = CreateException(ex, methodName);

				checkAndAddExceptionData(myEx, methodName + "_fieldname", fieldname);

				if (ex == myEx)
				{
					throw;
				}
				else
				{
					throw myEx;
				}
			}

			return returnValue;
		}

		protected string RSFieldByLocale(IDataReader rs, string fieldname, string localeSetting)
		{
			string returnValue = "";

			try
			{
				returnValue = DB.RSFieldByLocale(rs, fieldname, localeSetting);
			}
			catch (Exception ex)
			{
				string methodName = "RSFieldByLocale";
				Exception myEx = CreateException(ex, methodName);

				checkAndAddExceptionData(myEx, methodName + "_fieldname", fieldname);
				checkAndAddExceptionData(myEx, methodName + "_LocaleSetting", localeSetting);

				if (ex == myEx)
				{
					throw;
				}
				else
				{
					throw myEx;
				}
			}

			return returnValue;
		}

		protected decimal RSFieldDecimal(IDataReader rs, string fieldname)
		{
			decimal returnValue = 0;

			try
			{
				returnValue = DB.RSFieldDecimal(rs, fieldname);
			}
			catch (Exception ex)
			{
				string methodName = "RSFieldDecimal";
				Exception myEx = CreateException(ex, methodName);

				checkAndAddExceptionData(myEx, methodName + "_fieldname", fieldname);

				if (ex == myEx)
				{
					throw;
				}
				else
				{
					throw myEx;
				}
			}

			return returnValue;
		}

		protected string RSField(IDataReader rs, string fieldname)
		{
			string returnValue = "";

			try
			{
				returnValue = DB.RSField(rs, fieldname);
			}
			catch (Exception ex)
			{
				string methodName = "RSField";
				Exception myEx = CreateException(ex, methodName);

				checkAndAddExceptionData(myEx, methodName + "_fieldname", fieldname);

				if (ex == myEx)
				{
					throw;
				}
				else
				{
					throw myEx;
				}
			}

			return returnValue;
		}

		protected int RSFieldInt(IDataReader rs, string fieldname)
		{
			int returnValue = 0;

			try
			{
				returnValue = DB.RSFieldInt(rs, fieldname);
			}
			catch (Exception ex)
			{
				string methodName = "RSFieldInt";
				Exception myEx = CreateException(ex, methodName);

				checkAndAddExceptionData(myEx, methodName + "_fieldname", fieldname);

				if (ex == myEx)
				{
					throw;
				}
				else
				{
					throw myEx;
				}
			}

			return returnValue;
        }

		protected bool RSFieldBool(IDataReader rs, string fieldname)
        {
            bool returnValue = false;

            try
            {
                returnValue = DB.RSFieldBool(rs, fieldname);
            }
            catch (Exception ex)
            {
                string methodName = "RSFieldInt";
                Exception myEx = CreateException(ex, methodName);

                checkAndAddExceptionData(myEx, methodName + "_fieldname", fieldname);

                if (ex == myEx)
                {
                    throw;
                }
                else
                {
                    throw myEx;
                }
            }

            return returnValue;
        }

		protected List<FullKitCartItem> CreateFullKitCartItem(IDbConnection conn, int customerId, FullCartItem cartItem)
		{
			List<FullKitCartItem> returnValue = new List<FullKitCartItem>();

			List<System.Data.SqlClient.SqlParameter> sqlParameters = new List<SqlParameter>() {
				new SqlParameter("shoppingCartRecId", cartItem.ShoppingCartRecId.Value),
				new SqlParameter("customerId", customerId)
			};

			using (var reader = CreateDataReader(@"SELECT KitGroupID, KitItemID, KitGroupTypeID FROM KitCart WITH (NOLOCK) WHERE CustomerID = @customerId  AND ShoppingCartRecID = @shoppingCartRecId", conn, sqlParameters.ToArray()))
			{
				while (reader.Read())
				{
					returnValue.Add(new FullKitCartItem()
					{
						Parent = cartItem,
						KitGroupId = RSFieldInt(reader, "KitGroupID"),
						KitItemId = RSFieldInt(reader, "KitItemID"),
						KitGroupTypeId = RSFieldInt(reader, "KitGroupTypeID"),
					});
				}
			}

			return returnValue;
		}

		#endregion

		#endregion

		#endregion

		#region STORE FRONT

		protected string StringResourceUrl(string name)
		{
			return AdminUrl() + "/stringresource.aspx?stringid=" + StringResourceId(name);
		}

		protected string StringResourceValue(string name)
		{
			return AppLogic.GetStringForDefaultLocale(name);
		}

		protected StringResource StringResourceByName(string name)
		{
			StringResource returnValue = null;

			var currentStoreId = CurrentStoreID();

			returnValue = StringResourceManager.GetStringResource(currentStoreId, DEFAULT_LOCALE, name);

			return returnValue;
		}

		protected int StringResourceId(string name)
		{
			int returnValue = 0;

			StringResource item = StringResourceByName(name);
			if (null != item)
			{
				returnValue = item.StringResourceID;
			}

			return returnValue;
		}

		protected void AddStringResource(string name, string value)
		{
			if (null == StringResourceByName(name))
			{
				StringResource.Create(CurrentStoreID(), name, DEFAULT_LOCALE, value);
			}
		}

		protected string StoreFrontVersion()
		{
			return CommonLogic.GetVersion(false);
		}

		protected Order CreateOrder(int orderNumber)
		{
			return new Order(orderNumber);
		}

		protected string AdminDir()
		{
			return AppLogic.AdminDir();
		}

		protected string RemoveAttributePriceModifier(string value)
		{
			return AppLogic.RemoveAttributePriceModifier(value);
		}

		protected string LookupProductImageByNumberAndColor(int productID, int skinID, string imageFileNameOverride, string sku, string localeSetting, int imageNumber, string color, string imgSize)
		{
			return AppLogic.LookupProductImageByNumberAndColor(productID, skinID, imageFileNameOverride, sku, localeSetting, imageNumber, color, imgSize);
		}

		protected string LookupImage(string entityOrObjectName, int id, string imgSize, int skinID, string localeSetting)
		{
			string returnValue = "";
			try
			{
				returnValue = AppLogic.LookupImage(entityOrObjectName, id, imgSize, skinID, localeSetting);
			}
			catch (Exception ex)
			{
				//BATCH IS HAVING ISSUES
			}
			return returnValue;
		}

		protected int DefaultStoreID()
		{
			return AppLogic.DefaultStoreID();
		}

		protected int DefaultStoreAppConfigId()
		{
			return 0;
		}

		protected string GetStoreHTTPLocation(bool useSsl, bool includeScriptLocation = true, bool noVirtualNoSlash = false)
		{
#if (!VERSION_SF_09_51)
			return AppLogic.GetStoreHTTPLocation(useSsl, includeScriptLocation, noVirtualNoSlash);
#else
			return AppLogic.GetStoreHTTPLocation(useSsl, includeScriptLocation);
#endif
		}

		protected string LiveServer()
		{
			return AppLogic.LiveServer();
		}

		protected void StoreFrontLogException(string message, object details, MessageTypeEnum messageType = MessageTypeEnum.GeneralException, MessageSeverityEnum messageSeverity = MessageSeverityEnum.Error, Exception ex = null)
		{

#if (VERSION_SF_09_51 || VERSION_SF_10_00 || VERSION_SF_10_01 || VERSION_SF_10_02 || VERSION_SF_10_03 || VERSION_SF_10_04 || VERSION_SF_10_05 || VERSION_SF_10_06 || VERSION_SF_10_07 || VERSION_SF_10_08 || VERSION_SF_10_09 || VERSION_SF_10_10 || VERSION_SF_10_11 || VERSION_SF_10_12 || VERSION_SF_10_13 || VERSION_SF_10_14 || VERSION_SF_10_15 || VERSION_SF_10_16 || VERSION_SF_10_17 || VERSION_SF_10_18 || VERSION_SF_10_19)
            Exception test = ex;
			if (null == test)
			{
				test = new Exception(message);
			}
			if (null != details)
			{
				test.Source += "\r\n\r\n" + message + "\r\n\r\n" + details;
			}
			SysLog.LogException(test, messageType, messageSeverity); 
#else
			SysLog.Log(message, details, messageType, messageSeverity, ex);
#endif
		}

		protected void StoreFrontLogException(Exception ex, MessageTypeEnum messageType = MessageTypeEnum.GeneralException, MessageSeverityEnum messageSeverity = MessageSeverityEnum.Error)
		{

#if (VERSION_SF_09_51 || VERSION_SF_10_00 || VERSION_SF_10_01 || VERSION_SF_10_02 || VERSION_SF_10_03 || VERSION_SF_10_04 || VERSION_SF_10_05 || VERSION_SF_10_06 || VERSION_SF_10_07 || VERSION_SF_10_08 || VERSION_SF_10_09 || VERSION_SF_10_10 || VERSION_SF_10_11 || VERSION_SF_10_12 || VERSION_SF_10_13 || VERSION_SF_10_14 || VERSION_SF_10_15 || VERSION_SF_10_16 || VERSION_SF_10_17 || VERSION_SF_10_18 || VERSION_SF_10_19)
			SysLog.LogException(ex, messageType, messageSeverity);
#else
			SysLog.Log(ex, messageType, messageSeverity);
#endif

		}

		protected int CurrentStoreID()
		{
			return AppLogic.StoreID();
		}

		protected IDbConnection CreateDbConnection()
		{
			return DB.dbConn();
		}

		protected string ConectionString()
		{
			return DB.GetDBConn();
		}

		protected IDataReader CreateDataReader(string sql, IDbConnection conn, params SqlParameter[] parameters)
		{
			return DB.GetRS(sql, parameters, (SqlConnection)conn);
		}

		protected ShoppingCart CreateShoppingCart(int skinId, AcCustomer customer, CartTypeEnum cartType, int originalRecurringOrderNumber, bool onlyLoadRecurringItemsThatAreDue, int? storeId = null)
		{
#if (VERSION_SF_09_51)
			return new ShoppingCart(skinId, CreateCustomer(customer), cartType, originalRecurringOrderNumber, onlyLoadRecurringItemsThatAreDue);
#else
			return new ShoppingCart(skinId, CreateCustomer(customer), cartType, originalRecurringOrderNumber, onlyLoadRecurringItemsThatAreDue, 0, (int)(storeId == null ? 1 : storeId));
#endif
		}

		protected Customer CreateCustomer(int customerId)
		{
			return new Customer(customerId);
		}

		protected Customer CreateCustomer(string emailAddress)
		{
			return new Customer(emailAddress);
		}

		protected Customer CreateCustomer(HttpContext context)
		{
#if (VERSION_SF_09_51)
			return ((AspDotNetStorefrontPrincipal)context.User).ThisCustomer;
#else
			return context.GetCustomer();
#endif
		}

		protected Customer CreateCustomer(AcCustomer customer)
		{
			return customer.UseStoreFront ? customer.Customer : CreateCustomer(customer.CustomerID);
		}

		protected string UpdateCustomer(AcCustomer customer, int? storeId = null, int? customerLevelId = null, string email = null, string saltedAndHashedPassword = null, int? saltKey = null, string gender = null, string firstName = null, string lastName = null, string notes = null, int? skinId = null, string phone = null, int? affiliateId = null, string referrer = null, string couponCode = null, bool? okToEmail = null, int? isAdmin = null, bool? billingEqualsShipping = null, string lastIpAddress = null, string orderNotes = null, string rtShipRequest = null, string rtShipResponse = null, string orderOptions = null, string localeSetting = null, decimal? microPayBalance = null, int? recurringShippingMethodId = null, string recurringShippingMethod = null, int? billingAddressId = null, int? shippingAddressId = null, string extensionData = null, string finalizationData = null, bool? deleted = null, bool? over13Checked = null, string currencySetting = null, int? vatSetting = null, string vatRegistrationId = null, bool? storeCreditCardInDb = null, bool? isRegistered = null, DateTime? lockedUntil = null, bool? adminCanViewCreditCard = null, int? badLogin = null, bool? active = null, bool? passwordChangeRequired = null, string registerDate = null, string requestedPaymentMethod = null, bool clearSavedCCNumbers = false)
		{
			string returnValue = "";

			Customer myCustomer = CreateCustomer(customer);

#if (!VERSION_SF_09_51)
			returnValue = myCustomer.UpdateCustomer(
				storeId: storeId,
				customerLevelId: customerLevelId,
				email: email,
				saltedAndHashedPassword: saltedAndHashedPassword,
				saltKey: saltKey,
				gender: gender,
				firstName: firstName,
				lastName: lastName,
				notes: notes,
				skinId: skinId,
				phone: phone,
				affiliateId: affiliateId,
				referrer: referrer,
				couponCode: couponCode,
				okToEmail: okToEmail,
				isAdmin: isAdmin,
				billingEqualsShipping: billingEqualsShipping,
				lastIpAddress: lastIpAddress,
				orderNotes: orderNotes,
				rtShipRequest: rtShipRequest,
				rtShipResponse: rtShipResponse,
				orderOptions: orderOptions,
				localeSetting: localeSetting,
				microPayBalance: microPayBalance,
				recurringShippingMethodId: recurringShippingMethodId,
				recurringShippingMethod: recurringShippingMethod,
				billingAddressId: billingAddressId,
				shippingAddressId: shippingAddressId,
				extensionData: extensionData,
				finalizationData: finalizationData,
				deleted: deleted,
				over13Checked: over13Checked,
				currencySetting: currencySetting,
				vatSetting: vatSetting,
				vatRegistrationId: vatRegistrationId,
				storeCreditCardInDb: storeCreditCardInDb,
				isRegistered: isRegistered,
				lockedUntil: lockedUntil,
				adminCanViewCreditCard: adminCanViewCreditCard,
				badLogin: badLogin,
				active: active,
				passwordChangeRequired: passwordChangeRequired,
				registerDate: registerDate,
				requestedPaymentMethod: requestedPaymentMethod,
				clearSavedCCNumbers: clearSavedCCNumbers
			);

#else
			returnValue = myCustomer.UpdateCustomer(
				storeId: storeId,
				customerLevelId: customerLevelId,
				email: email,
				saltedAndHashedPassword: saltedAndHashedPassword,
				saltKey: saltKey,
				gender: gender,
				firstName: firstName,
				lastName: lastName,
				notes: notes,
				skinId: skinId,
				phone: phone,
				affiliateId: affiliateId,
				referrer: referrer,
				couponCode: couponCode,
				okToEmail: okToEmail,
				isAdmin: isAdmin,
				billingEqualsShipping: billingEqualsShipping,
				lastIpAddress: lastIpAddress,
				orderNotes: orderNotes,
				rtShipRequest: rtShipRequest,
				rtShipResponse: rtShipResponse,
				orderOptions: orderOptions,
				localeSetting: localeSetting,
				microPayBalance: microPayBalance,
				recurringShippingMethodId: recurringShippingMethodId,
				recurringShippingMethod: recurringShippingMethod,
				billingAddressId: billingAddressId,
				shippingAddressId: shippingAddressId,
				extensionData: extensionData,
				finalizationData: finalizationData,
				deleted: deleted,
				over13Checked: over13Checked,
				currencySetting: currencySetting,
				vatSetting: vatSetting,
				vatRegistrationId: vatRegistrationId,
				storeCreditCardInDb: storeCreditCardInDb,
				isRegistered: isRegistered,
				lockedUntil: lockedUntil,
				adminCanViewCreditCard: adminCanViewCreditCard,
				badLogin: badLogin,
				active: active,
				passwordChangeRequired: passwordChangeRequired,
				registerDate: registerDate
			);

#endif

			return returnValue;
		}

		protected string UpdateCustomer(AcCustomer customer, object CustomerLevelID, string EMail, string SaltedAndHashedPassword, object SaltKey, string Gender, string FirstName, string LastName, string Notes, object SkinID, string Phone, object AffiliateID, string Referrer, string CouponCode, object OkToEmail, object IsAdmin, object BillingEqualsShipping, string LastIPAddress, string OrderNotes, string RTShipRequest, string RTShipResponse, string OrderOptions, string LocaleSetting, object MicroPayBalance, object RecurringShippingMethodID, string RecurringShippingMethod, object BillingAddressID, object ShippingAddressID, string ExtensionData, string FinalizationData, object Deleted, object Over13Checked, string CurrencySetting, object VATSetting, string VATRegistrationID, object StoreCCInDB, object IsRegistered, object LockedUntil, object AdminCanViewCC, object BadLogin, object Active, object PwdChangeRequired, object RegisterDate, object StoreId, string RequestedPaymentMethod = null, bool ClearSavedCCNumbers = false)
		{
			string returnValue = "";

			Customer myCustomer = CreateCustomer(customer);

#if (!VERSION_SF_09_51)
			returnValue = myCustomer.UpdateCustomer(
				CustomerLevelID: CustomerLevelID,
				EMail: EMail,
				SaltedAndHashedPassword: SaltedAndHashedPassword,
				SaltKey: SaltKey,
				Gender: Gender,
				FirstName: FirstName,
				LastName: LastName,
				Notes: Notes,
				SkinID: SkinID,
				Phone: Phone,
				AffiliateID: AffiliateID,
				Referrer: Referrer,
				CouponCode: CouponCode,
				OkToEmail: OkToEmail,
				IsAdmin: IsAdmin,
				BillingEqualsShipping: BillingEqualsShipping,
				LastIPAddress: LastIPAddress,
				OrderNotes: OrderNotes,
				RTShipRequest: RTShipRequest,
				RTShipResponse: RTShipResponse,
				OrderOptions: OrderOptions,
				LocaleSetting: LocaleSetting,
				MicroPayBalance: MicroPayBalance,
				RecurringShippingMethodID: RecurringShippingMethodID,
				RecurringShippingMethod: RecurringShippingMethod,
				BillingAddressID: BillingAddressID,
				ShippingAddressID: ShippingAddressID,
				ExtensionData: ExtensionData,
				FinalizationData: FinalizationData,
				Deleted: Deleted,
				Over13Checked: Over13Checked,
				CurrencySetting: CurrencySetting,
				VATSetting: VATSetting,
				VATRegistrationID: VATRegistrationID,
				StoreCCInDB: StoreCCInDB,
				IsRegistered: IsRegistered,
				LockedUntil: LockedUntil,
				AdminCanViewCC: AdminCanViewCC,
				BadLogin: BadLogin,
				Active: Active,
				PwdChangeRequired: PwdChangeRequired,
				RegisterDate: RegisterDate,
				StoreId: StoreId,
				RequestedPaymentMethod: RequestedPaymentMethod,
				ClearSavedCCNumbers: ClearSavedCCNumbers
			);

#else
			returnValue = myCustomer.UpdateCustomer(
				CustomerLevelID: CustomerLevelID,
				EMail: EMail,
				SaltedAndHashedPassword: SaltedAndHashedPassword,
				SaltKey: SaltKey,
				Gender: Gender,
				FirstName: FirstName,
				LastName: LastName,
				Notes: Notes,
				SkinID: SkinID,
				Phone: Phone,
				AffiliateID: AffiliateID,
				Referrer: Referrer,
				CouponCode: CouponCode,
				OkToEmail: OkToEmail,
				IsAdmin: IsAdmin,
				BillingEqualsShipping: BillingEqualsShipping,
				LastIPAddress: LastIPAddress,
				OrderNotes: OrderNotes,
				RTShipRequest: RTShipRequest,
				RTShipResponse: RTShipResponse,
				OrderOptions: OrderOptions,
				LocaleSetting: LocaleSetting,
				MicroPayBalance: MicroPayBalance,
				RecurringShippingMethodID: RecurringShippingMethodID,
				RecurringShippingMethod: RecurringShippingMethod,
				BillingAddressID: BillingAddressID,
				ShippingAddressID: ShippingAddressID,
				ExtensionData: ExtensionData,
				FinalizationData: FinalizationData,
				Deleted: Deleted,
				Over13Checked: Over13Checked,
				CurrencySetting: CurrencySetting,
				VATSetting: VATSetting,
				VATRegistrationID: VATRegistrationID,
				StoreCCInDB: StoreCCInDB,
				IsRegistered: IsRegistered,
				LockedUntil: LockedUntil,
				AdminCanViewCC: AdminCanViewCC,
				BadLogin: BadLogin,
				Active: Active,
				PwdChangeRequired: PwdChangeRequired,
				RegisterDate: RegisterDate,
				StoreId: StoreId,
				DateOfBirth: null,
				CODCompanyCheckAllowed: null,
				CODNet30Allowed: null
			);

#endif

			return returnValue;
		}

		protected Product CreateProduct(int productId)
		{
			return new Product(productId);
		}

		protected string ProductDescription(int productId, string defaultValue = "")
		{
			string returnValue = defaultValue;

			Product product = CreateProduct(productId);

			if (null != product)
			{
				returnValue = product.Description;
			}

			return returnValue;
		}

		protected void SendEmail(AppConfigProvider appConfigProvider, string emailAddress, string message, string body)
		{
			foreach (string eachEmailAddress in emailAddress.Split(','))
			{

#if (VERSION_SF_09_51)
				AppLogic.SendMail(message, body, false, AppConfigValueString(appConfigProvider, "MailMe_FromAddress", DefaultStoreAppConfigId()), AppConfigValueString(appConfigProvider, "MailMe_FromName", DefaultStoreAppConfigId()), eachEmailAddress, eachEmailAddress, string.Empty, string.Empty, AppLogic.MailServer());
#else
				AppLogic.SendMail(message, body, false, null, null, eachEmailAddress, eachEmailAddress, null, null, null);
#endif
			}
		}

		protected Store StoreFromStoreId(int storeId)
		{
			return Store.GetStoreById(storeId) ?? Store.GetDefaultStore();
		}

		protected List<Store> GetStoreList()
		{
			return Store.GetStoreList();
		}

		protected string SiteTrackingCode(AppConfigProvider appConfigProvider, ILog log)
		{
			string returnValue = "";

			int storeId = DefaultStoreAppConfigId();
			string url = AppConfigValueString(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_URL_VERSION3_NAME, storeId).TrimEnd('/') + "/siteTracking/code?api_key=" + AppConfigValueString(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_API_NAME, storeId);

			try
			{
				using (WebClient wc = new WebClient())
				{
					returnValue = wc.DownloadString(url);
				}
			}
			catch (Exception ex)
			{ 
				log.Error(ex.Message, ex, new Dictionary<string, string>() { { "URL", url } });
			}

			return returnValue;
		}

		protected void SetupSiteTrackingCode(AppConfigProvider appConfigProvider, int storeId, ILog log, AcCustomer customer)
		{
			string scripts = SiteTrackingCode(appConfigProvider, log);

			string replaceText = AppConfigValueStringWithDefault(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_FIND_NAME, storeId, null, string.Empty);
			string replaceWith = AppConfigValueStringWithDefault(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_SCRIPT_NAME, storeId, null, string.Empty);
			string replaceEmail = AppConfigValueStringWithDefault(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_CUSTOMER_NAME, storeId, null, string.Empty);
			string replaceEnable = AppConfigValueStringWithDefault(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_REPLACE_ENABLE_NAME, storeId, null, string.Empty);

			bool enable = AppConfigValueBool(appConfigProvider, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_ENABLE_NAME, storeId, null, false);

			if (!IsNullOrWhiteSpace(replaceEnable)){
				if (!IsNullOrWhiteSpace(replaceEnable)){
					replaceWith = replaceWith.Replace(replaceEnable, enable.ToString().ToLower());
				}

				scripts = scripts.Replace(replaceText, replaceWith);
			}

			AddOrUpdateTopic(APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_SCRIPT_NAME, APPCONFIG_ACTIVECAMPAIGN_SITETRACKING_SCRIPT_DESCRIPTION, DefaultStoreAppConfigId(), scripts, customer);
			
		}

		#region TOPICS

		protected string TopicUrl(int topicId)
		{
			return AdminUrl() + "/topic.aspx?topicId=" + topicId;
		}


		protected string TopicUrl(string name)
		{
			return TopicUrl(new Topic(name).TopicID);
		}

		protected bool DoesTopicExistAndNotEmpty( string name)
		{
			bool returnValue = false;

			Topic topic = new Topic(name);

			returnValue = 0!= topic.TopicID && !IsNullOrWhiteSpace(topic.ContentsRAW);

			return returnValue;
		}

		protected void AddOrUpdateTopic(string name, string title,  int storeId, string configValue, AcCustomer customer)
		{ 
			 
			Topic topic = new Topic(name);

			if (0 == topic.TopicID)
			{
				CreateTopic(name, 1, true, title, true, configValue, null, false, false, null, null, null, storeId);
			}
			else
			{
				UpdateTopic(topic.TopicID, storeId, topic.TopicName, topic.DisplayOrder, true, topic.SectionTitle, true, configValue, null, false, false, topic.SETitle, topic.SEKeywords, topic.SEDescription, CreateCustomer(customer));
			}
		}

		protected bool DoesAppconfigExist(string name)
		{ 
			return 0 != new Topic(name).TopicID;
		}

		protected string TopicContents(string name)
		{
			string returnValue = "";
			
			Topic topic = new Topic(name);

			if (0 != topic.TopicID) 
			{
				returnValue = topic.ContentsRAW;
			}

			return returnValue;
		}

		protected int CreateTopic(string name, int displayOrder, bool published, string title, bool isFrequent, string description, string password, bool requiresDisclaimer, bool showInSiteMap, string seTitle, string seKeywords, string seDescription, int storeId)
		{
			var parameters = TopicBuildQueryParameters(
				name: name,
				displayOrder: displayOrder,
				published: published,
				title: title,
				isFrequent: isFrequent,
				description: description, 
				requiresDisclaimer: requiresDisclaimer,
				showInSiteMap: showInSiteMap, 
				storeId: storeId);

			var sql = @"insert into Topic(TopicGUID, Name, DisplayOrder, Published, Title, IsFrequent, Description, Password, HTMLOk, RequiresDisclaimer, ShowInSiteMap, SEKeywords, SEDescription, SETitle, StoreID) 
						values(newid(), @name, @displayOrder, @published, @title, @isFrequent, @description, null, 1, @requiresDisclaimer, @showInSiteMap, null, null, null, @storeId)

						select convert(int, scope_identity())";

			using (var connection = new SqlConnection(DB.GetDBConn()))
			using (var command = new SqlCommand(sql, connection))
			{
				command.Parameters.AddRange(parameters.ToArray());
				connection.Open();

				return (int)command.ExecuteScalar();
			}
		}

		protected void UpdateTopic(int topicId, int storeId, string name = null, int? displayOrder = null, bool? published = null, string title = null, bool? isFrequent = null, string description = null, string password = null, bool? requiresDisclaimer = null, bool? showInSiteMap = null, string seTitle = null, string seKeywords = null, string seDescription = null, Customer customer = null)
		{
			
#if (VERSION_SF_09_51 || VERSION_SF_10_00 || VERSION_SF_10_01 || VERSION_SF_10_02 || VERSION_SF_10_03 || VERSION_SF_10_04 || VERSION_SF_10_05 || VERSION_SF_10_06 || VERSION_SF_10_07 || VERSION_SF_10_08 || VERSION_SF_10_09 || VERSION_SF_10_10 || VERSION_SF_10_11 || VERSION_SF_10_12 || VERSION_SF_10_13 || VERSION_SF_10_14 || VERSION_SF_10_15 || VERSION_SF_10_16 || VERSION_SF_10_17 || VERSION_SF_10_18 || VERSION_SF_10_19)
#else
			// If we are changing the description, save a versioned copy of the existing description
			if (description != null)
			{
				var existingDescription = DB.GetSqlS("select [Description] as S from [Topic] where TopicID = @TopicID", new SqlParameter("@TopicID", topicId));

				// Make sure there are changes to persist in our versioning system
				if (existingDescription != description)
				{
					var contentVersioningProvider = DependencyResolver.Current.GetService<IContentVersioningProvider>();

					var latestContentVersion = contentVersioningProvider
						.GetContentVersions(name, storeId, ContentVersionType.TopicDescription, resultLimit: 1)
						.FirstOrDefault();

					// Make sure the existing topic description has changed since the last saved version
					if (latestContentVersion == null || latestContentVersion.Content != existingDescription)
					{
						var contentVersionToSave = new ContentVersion(null, name, storeId, ContentVersionType.TopicDescription, existingDescription, customer.CustomerID);
						contentVersioningProvider.SaveContentVersion(contentVersionToSave);
					}
				}
			}
#endif

			// Now update the Topic record
			var parameters = TopicBuildQueryParameters(
					name: name,
					displayOrder: displayOrder,
					published: published,
					title: title,
					isFrequent: isFrequent,
					description: description, 
					requiresDisclaimer: requiresDisclaimer,
					showInSiteMap: showInSiteMap, 
					storeId: storeId)
				.Concat(new[]
					{
						new SqlParameter("topicId", (object)topicId)
					});

			var sql = @"update
							Topic 
						set 
							Published = isnull(@published, Published),
							Name = isnull(@name, Name),
							DisplayOrder = isnull(@displayOrder, DisplayOrder),
							Title = isnull(@title, Title),
							IsFrequent = isnull(@isFrequent, IsFrequent),
							Description = isnull(@description, Description), 
							HTMLOk = 1,
							RequiresDisclaimer = isnull(@requiresDisclaimer, RequiresDisclaimer),
							ShowInSiteMap = isnull(@showInSiteMap, ShowInSiteMap), 
							StoreID = isnull(@StoreId, StoreID)
						where 
							TopicID = @topicId";

			DB.ExecuteSQL(sql, parameters.ToArray());
		}

		protected IEnumerable<SqlParameter> TopicBuildQueryParameters(string name = null, int? displayOrder = null, bool? published = null, string title = null, bool? isFrequent = null, string description = null, string password = null, bool? requiresDisclaimer = null, bool? showInSiteMap = null, string seTitle = null, string seKeywords = null, string seDescription = null, int? storeId = null)
		{
			return new[]
				{
					new SqlParameter("@name", (object)name),
					new SqlParameter("@displayOrder", (object)displayOrder),
					new SqlParameter("@published", (object)published),
					new SqlParameter("@title", (object)title),
					new SqlParameter("@isFrequent", (object)isFrequent),
					new SqlParameter("@description", (object)description), 
					new SqlParameter("@requiresDisclaimer", (object)requiresDisclaimer),
					new SqlParameter("@showInSiteMap", (object)showInSiteMap), 
					new SqlParameter("@storeId", (object)storeId),
				};
		}

		#endregion

		#region APPCONFIG

		protected string AppConfigUrl(int appconfigId)
		{
			return AdminUrl() + "/config.aspx?mode=appconfig&id=" + appconfigId;
		}

		protected string AppConfigUrl(AppConfigProvider appConfigProvider, string name, int storeId, bool? cascadeToDefaultStore = null)
		{
			return AppConfigUrl(AppConfigId(appConfigProvider, name, storeId, cascadeToDefaultStore.HasValue ? cascadeToDefaultStore.Value : true));
		}

		protected AppConfigProvider CreateAppConfigProvider()
		{
			AppConfigProvider returnValue = null;

#if (VERSION_SF_09_51)
			returnValue = new AppConfigProvider();
#else
			returnValue = DependencyResolver.Current.GetService<AppConfigProvider>();
#endif

#if !(VERSION_SF_09_51 || VERSION_SF_10_00 || VERSION_SF_10_01 || VERSION_SF_10_02 || VERSION_SF_10_03 || VERSION_SF_10_04 || VERSION_SF_10_05 || VERSION_SF_10_06 || VERSION_SF_10_07 || VERSION_SF_10_08 || VERSION_SF_10_09 || VERSION_SF_10_10 || VERSION_SF_10_11 || VERSION_SF_10_12 || VERSION_SF_10_13 || VERSION_SF_10_14 || VERSION_SF_10_15 || VERSION_SF_10_16 || VERSION_SF_10_17)
			if (null == returnValue)
			{
				IAppConfigProvider temp = DependencyResolver.Current.GetService<IAppConfigProvider>();

				if (temp is AppConfigProvider)
				{
					returnValue = ((AppConfigProvider)temp);
				}
			}
#endif

			if (null == returnValue)
			{
				throw new ArgumentNullException("appConfigProvider");
			}

			return returnValue;
		}

		protected void AddAppConfig(AppConfigProvider appConfigProvider, string name, string description, string configValue, string valueType, string allowableValues, string groupName, bool superOnly, int storeId, bool setDefaultValueForDefaultStoreToEmpty = true)
		{

			int defaultAppConfigGrouping = DefaultStoreAppConfigId();

			if (!DoesAppconfigExist(appConfigProvider, name, defaultAppConfigGrouping, false))
			{
				appConfigProvider.AddAppConfig(name, description, setDefaultValueForDefaultStoreToEmpty ? "" : configValue, valueType, allowableValues, groupName, superOnly, defaultAppConfigGrouping);
			}

			if (!DoesAppconfigExist(appConfigProvider, name, storeId, false))
			{
				appConfigProvider.AddAppConfig(name, description, configValue, valueType, allowableValues, groupName, superOnly, storeId);
			}

		}

		protected void AddOrUpdateAppConfig(AppConfigProvider appConfigProvider, string name, string description, string configValue, string valueType, string allowableValues, string groupName, bool superOnly, int storeId)
		{

			int defaultAppConfigGrouping = DefaultStoreAppConfigId();

			if (!DoesAppconfigExist(appConfigProvider, name, defaultAppConfigGrouping, false))
			{
				appConfigProvider.AddAppConfig(name, description, configValue, valueType, allowableValues, groupName, superOnly, defaultAppConfigGrouping);
			}
			else
			{
				appConfigProvider.SetAppConfigValue(name, configValue, defaultAppConfigGrouping);
			}

			if (!DoesAppconfigExist(appConfigProvider, name, storeId, false))
			{
				appConfigProvider.AddAppConfig(name, description, configValue, valueType, allowableValues, groupName, superOnly, storeId);
			}
			else
			{
				appConfigProvider.SetAppConfigValue(name, configValue, storeId);
			}

		}

		protected AppConfig Appconfig(AppConfigProvider appConfigProvider, string name, int? storeId = null, bool? cascadeToDefaultStore = null)
		{

#if (VERSION_SF_09_51 || VERSION_SF_10_00)
			return appConfigProvider.GetAppConfig(name, storeId, cascadeToDefaultStore.HasValue ? cascadeToDefaultStore.Value : true);
#elif (VERSION_SF_10_01 || VERSION_SF_10_02 || VERSION_SF_10_03 || VERSION_SF_10_04 || VERSION_SF_10_05 || VERSION_SF_10_06 || VERSION_SF_10_07 || VERSION_SF_10_08 || VERSION_SF_10_09 || VERSION_SF_10_10 || VERSION_SF_10_11 || VERSION_SF_10_12 || VERSION_SF_10_13 || VERSION_SF_10_14 || VERSION_SF_10_15 || VERSION_SF_10_16 || VERSION_SF_10_17)
            return appConfigProvider.GetAppConfigContextless(name, storeId, cascadeToDefaultStore.HasValue ? cascadeToDefaultStore.Value : true);
#else
            return appConfigProvider.GetAppConfig(name, storeId, cascadeToDefaultStore);
#endif
		}

		protected bool DoesAppconfigExist(AppConfig appConfig)
		{
			return null != appConfig;
		}

		protected bool DoesAppconfigExist(AppConfigProvider appConfigProvider, string name, int? storeId = null, bool? cascadeToDefaultStore = null)
		{
			return DoesAppconfigExist(Appconfig(appConfigProvider, name, storeId, cascadeToDefaultStore.HasValue ? cascadeToDefaultStore.Value : true));
		}

		protected bool DoesAppconfigExistAndNotEmpty(AppConfigProvider appConfigProvider, string name, int? storeId = null, bool? cascadeToDefaultStore = null)
		{

			bool returnValue = false;

			AppConfig appConfig = Appconfig(appConfigProvider, name, storeId, cascadeToDefaultStore.HasValue ? cascadeToDefaultStore.Value : true);

			returnValue = DoesAppconfigExist(appConfig) && null != appConfig && !IsNullOrWhiteSpace(appConfig.ConfigValue);

			return returnValue;
		}

		protected void UpdateAppConfig(AppConfigProvider appConfigProvider, string name, string configValue, int storeId)
		{
			appConfigProvider.SetAppConfigValue(name, configValue, storeId);

		}

		protected int AppConfigNameCount(AppConfigProvider appConfigProvider, string name)
		{
			int returnValue = 0;

			using (var conn = DB.dbConn())
			{
				conn.Open();
#if (!VERSION_SF_09_51)
				returnValue = DB.GetSqlN(string.Format("SELECT COUNT(name) AS N FROM dbo.AppConfig WHERE name = '{0}' GROUP BY name", name), conn, new SqlParameter[0]);
#else
				returnValue = DB.GetSqlN(string.Format("SELECT COUNT(name) AS N FROM dbo.AppConfig WHERE name = '{0}' GROUP BY name", name), new SqlParameter[0], conn);
#endif
			}

			return returnValue;
		}

		protected string AppConfigValueString(AppConfigProvider appConfigProvider, string name, int storeId, bool? cascadeToDefaultStore = null)
		{
			return appConfigProvider.GetAppConfigValue(name, storeId, cascadeToDefaultStore.HasValue? cascadeToDefaultStore.Value: true);
		}

		protected string AppConfigValueStringWithDefault(AppConfigProvider appConfigProvider, string name, int storeId, bool? cascadeToDefaultStore = null, string defaultValue = null)
		{
			string returnValue = AppConfigValueString(appConfigProvider, name, storeId, cascadeToDefaultStore);

			if (string.IsNullOrWhiteSpace(returnValue))
			{
				returnValue = defaultValue;
			}

			return returnValue;
		}

		protected bool AppConfigValueBool(AppConfigProvider appConfigProvider, string name, int storeId, bool? cascadeToDefaultStore = null, bool defaultValue = false)
		{
			bool returnValue = defaultValue;

			string value = AppConfigValueString(appConfigProvider, name, storeId, cascadeToDefaultStore);
			if (!IsNullOrWhiteSpace(value))
			{
				returnValue = new List<string>() { "true", "TRUE", "1", "yes", "YES" }.Contains(value);
			}

			return returnValue;
		}

		protected int AppConfigValueInt(AppConfigProvider appConfigProvider, string name, int storeId, bool? cascadeToDefaultStore = null, int defaultValue = 0)
		{
			int returnValue = defaultValue;

			string value = AppConfigValueString(appConfigProvider, name, storeId, cascadeToDefaultStore);
			if (!IsNullOrWhiteSpace(value))
			{
				int.TryParse(value, out returnValue);
			}

			return returnValue;
		}

		protected double AppConfigValueDouble(AppConfigProvider appConfigProvider, string name, int storeId, bool? cascadeToDefaultStore = null, double defaultValue = 0)
		{
			double returnValue = defaultValue;

			string value = AppConfigValueString(appConfigProvider, name, storeId, cascadeToDefaultStore);
			if (!IsNullOrWhiteSpace(value))
			{
				double.TryParse(value, out returnValue);
			}

			return returnValue;
		}

		protected int AppConfigId(AppConfigProvider appConfigProvider, string name, int storeId, bool? cascadeToDefaultStore = null)
		{
			int returnValue = 0;

			var appConfig = Appconfig(appConfigProvider, name, storeId, cascadeToDefaultStore.HasValue ? cascadeToDefaultStore.Value : true);

			if (null != appConfig)
			{
#if (VERSION_SF_09_51)
				returnValue = appConfig.AppConfigID;
#else
				returnValue = appConfig.AppConfigId;
#endif
			}

			return returnValue;
		}

		#endregion

#if (VERSION_SF_09_51)

		public class HttpStatusCodeResult
		{
			private HttpStatusCode _statusCode = HttpStatusCode.Accepted;

			public HttpStatusCodeResult(HttpStatusCode statusCode)
			{
				_statusCode = statusCode;
			}

			public int StatusCode
			{
				get
				{
					return (int)_statusCode;
				}
			}

			public string StatusDescription
			{
				get
				{
					return "";
				}
			}
		}

#endif

#if (VERSION_SF_09_51)

		public class AppConfigProvider
		{
			public bool AddAppConfig(string name, string description, string configValue, string valueType, string allowableValues, string groupName, bool superOnly, int storeId)
			{
				AppConfig returnValue = null;

				returnValue = AppConfigManager.CreateDBAndCacheAppConfig(name, description, configValue, valueType, allowableValues, groupName, superOnly, storeId);

				foreach (System.Collections.DictionaryEntry dEntry in System.Web.HttpContext.Current.Cache)
				{
					System.Web.HttpContext.Current.Cache.Remove(dEntry.Key.ToString());
				}

				AppLogic.m_RestartApp();

				return null != returnValue;
			}

			public AppConfig GetAppConfig(string name, int? storeId, bool? cascadeToDefaultStore)
			{
				AppConfig returnValue = null;

				int storeIdCurrent = AppLogic.DefaultStoreID();
				int storeIdAppconfig = 0;

				bool myCascade = cascadeToDefaultStore.HasValue ? cascadeToDefaultStore.Value : true;

				if (storeId.HasValue)
				{
					returnValue = AppConfigManager.GetAppConfig(storeId.Value, name);

					if (null == returnValue && myCascade)
					{
						returnValue = AppConfigManager.GetAppConfig(storeIdAppconfig, name);
					}
				}
				else
				{
					if (AppConfigManager.AppConfigExists(storeIdCurrent, name))
					{
						returnValue = AppConfigManager.GetAppConfig(storeIdCurrent, name);
						if (null == returnValue && myCascade)
						{
							returnValue = AppConfigManager.GetAppConfig(storeIdAppconfig, name);
						}
					}
					else if (myCascade)
					{
						returnValue = AppConfigManager.GetAppConfig(storeIdAppconfig, name);
					}
				}

				return returnValue;
			}

			public string GetAppConfigValue(string name, int? storeId = null, bool? cascadeToDefault = null)
			{
				string returnValue = "";

				int storeIdCurrent = AppLogic.DefaultStoreID();
				int storeIdAppconfig = 0;

				bool myCascade = cascadeToDefault.HasValue ? cascadeToDefault.Value : true;

				if (storeId.HasValue)
				{
					returnValue = AppConfigManager.AppConfig(storeId.Value, name, myCascade);
				}
				else
				{
					if (AppConfigManager.AppConfigExists(storeIdCurrent, name))
					{
						returnValue = AppConfigManager.AppConfig(storeIdCurrent, name, myCascade);
					}
					else if (myCascade)
					{
						returnValue = AppConfigManager.AppConfig(storeIdAppconfig, name, myCascade);
					}
				}

				return returnValue;
			}

			public bool SetAppConfigValue(string name, string configValue, int storeId)
			{
				return AppConfigManager.SetAppConfigDBAndCache(storeId, name, configValue);
			}
		}

		public class UrlHelper
		{
			public string BuildProductLink(int id, string seName)
			{
				return string.Format("/p-{0}.aspx", id);
			}
		}

#endif

		public class AcUrlHelper
		{

			protected UrlHelper _urlHelper = null;

			public AcUrlHelper(UrlHelper urlHelper)
			{
				_urlHelper = urlHelper;
			}

			public AcUrlHelper()
			{
				_urlHelper = null;
			}

			public string BuildProductLink(int id, string seName)
			{
				string returnValue = "";

				if (null != _urlHelper)
				{
					returnValue = _urlHelper.BuildProductLink(id, seName);
				}
				else
				{
					returnValue = string.Format("/p-{0}.aspx", id);
				}

				return returnValue;
			}
		}

		#endregion

		#endregion
	}

	[Serializable]
	public class FullCartItem : BasicCartItem
	{

		public string ImageFileNameOverride { get; set; }

		public decimal TaxRate { get; set; }

		public string ProductName { get; set; }

		public string VariantName { get; set; }

		public string SKU { get; set; }

		public string SEName { get; set; }

		public FullShoppingCart Parent { get; set; }

		public DateTime CreatedOn { get; set; }

		public bool Deleted { get; set; }

		public bool IsAKit { get; set; }

		public decimal ProductPrice { get; set; }
	}

	[Serializable]
	public class FullKitCartItem : BasicKitCartItem
	{
		public BasicCartItem Parent { get; set; }

		public int KitGroupTypeId { get; set; }

	}

	[Serializable]
	public class FullShoppingCart : BasicShoppingCart
	{

		public FullAbandonedCart Parent { get; set; }

		public AcCustomer Customer { get; set; }

	}

	[Serializable]
	public class FullAbandonedCart : BasicAbandonedCart
	{

	}

	public class AcCustomer : BasicCustomer
	{
		public Customer Customer { get; set; }

		public bool IsAdminSuperUser { get; set; }

		public bool IsRegistered { get; set; }

		public bool IsAdminUser { get; set; }

		public string LocaleSetting { get; set; }

		public int SkinID { get; set; }

		public bool UseStoreFront
		{
			get
			{
				return null != Customer;
			}
		}

		public int StoreID { get; set; }
	}

	[Serializable]
	public class BasicAddress
	{

		public string FirstName { get; set; }

		public string LastName { get; set; }

		public string Phone { get; set; }

		public string Company { get; set; }

		public int? AddressId { get; set; }

		public string State { get; set; }

		public ResidenceTypes ResidenceType { get; set; }

		public string ZipCode { get; set; }

		public string City { get; set; }

		public string Address1 { get; set; }

		public string CountryID { get; set; }

	}

	[Serializable]
	public class BasicCustomer
	{

		public bool OKToEMail { get; set; }

		public int CustomerID { get; set; }

		public BasicAddress PrimaryBillingAddress { get; set; }

		public string FirstName { get; set; }

		public string LastName { get; set; }

		public string Phone { get; set; }

		public string EMail { get; set; }

		public string CustomerLevelName { get; set; }

	}

	public class AcOrder : FullOrder
	{
		private int? _storeId = null;

		public int StoreId
		{
			get
			{
				if (!_storeId.HasValue)
				{
					if (UseStoreFront)
					{
						_storeId = Order.GetOrderStoreID(OrderNumber);
					}
					else
					{
						_storeId = 0;
					}
				}

				return _storeId.Value;
			}
			set
			{
				_storeId = value;
			}
		}

		public Order Order { get; set; }

		public bool UseStoreFront
		{
			get
			{
				return null != Order;
			}
		}

		public CartItemCollection CartItems
		{
			get
			{
				CartItemCollection returnValue = null;

				if (UseStoreFront)
				{
					returnValue = Order.CartItems;
				}
				return returnValue;
			}
		}

		public new decimal ShippingTotal()
		{
			decimal returnValue = base.OrderShippingTotal;

			if (UseStoreFront)
			{
#if (!VERSION_SF_09_51)
				returnValue = Order.ShippingTotal();
#else
				returnValue = Order.ShippingTotal(true);
#endif
			}

			return returnValue;
		}

		public new decimal SubTotal()
		{
			decimal returnValue = base.OrderSubTotal;

			if (UseStoreFront)
			{
#if (!VERSION_SF_09_51)
				returnValue = Order.SubTotal();
#else
				returnValue = Order.SubTotal(true);
#endif
			}

			return returnValue;
		}

		public new decimal TaxTotal()
		{
			decimal returnValue = base.OrderTaxTotal;

			if (UseStoreFront)
			{
#if (!VERSION_SF_09_51)
				returnValue = Order.TaxTotal();
#else
				returnValue = Order.TaxTotal(true);

#endif
			}

			return returnValue;
		}

		public decimal Total()
		{
			decimal returnValue = base.OrderTotal;

			if (UseStoreFront)
			{

#if (VERSION_SF_09_51)
				returnValue = Order.Total(true);
#else
				returnValue = Order.Total();
#endif
			}

			return returnValue;
		}

	}

	[Serializable]
	public class FullOrder : BasicOrder
	{

		public string EMail { get; set; }

		public string LocaleSetting { get; set; }

		public string ShippingMethod { get; set; }

		public DateTime OrderDate { get; set; }

		public decimal OrderTotal { get; set; }

		public decimal OrderSubTotal { get; set; }

		public decimal OrderTaxTotal { get; set; }

		public decimal OrderShippingTotal { get; set; }

		public int CustomerID { get; set; }

		public int? ParentOrderNumber { get; set; }

		public int RelatedOrderNumber { get; set; }

		public int AffiliateID { get; set; }

	}

	[Serializable]
	public class BasicCartItem
	{
		public int? ShoppingCartRecId { get; set; }

		public int Quantity { get; set; }

		public int ProductID { get; set; }

		public int VariantID { get; set; }

		public decimal CustomerEnteredPrice { get; set; }

		public string ChosenColor { get; set; }

		public string ChosenColorSKUModifier { get; set; }

		public string ChosenSize { get; set; }

		public string ChosenSizeSKUModifier { get; set; }

		public string TextOption { get; set; }

		public List<BasicKitCartItem> KitCartItems { get; set; }
	}

	[Serializable]
	public class BasicKitCartItem
	{

		public int KitGroupId { get; set; }

		public int KitItemId { get; set; }

	}

	[Serializable]
	public class BasicShoppingCart
	{

		public int CustomerId { get; set; }

		public CartTypeEnum CartType { get; set; }

		public int? OrderId { get; set; }

		public int StoreId { get; set; }

		public List<BasicCartItem> CartItems { get; set; }

	}

	[Serializable]
	public class BasicAbandonedCart
	{

		public List<int> CustomerIds { get; set; }

		public List<int> PromoIds { get; set; }

		public long? DateStart { get; set; }

		public long? DateEnd { get; set; }

		public CartTypeEnum CartType { get; set; }

		public int? MaxUsageCount { get; set; }

		public BasicShoppingCart ShoppingCart { get; set; }

	}

	[Serializable]
	public class BasicOrder
	{

		public int OrderNumber { get; set; }

		public BasicShoppingCart ShoppingCart { get; set; }

	}

	[Serializable]
	public class OldAbandonedCart
	{
		public int CustomerId { get; set; }

		public List<int> ShoppingCartRecordIDs { get; set; }
	}

	[Serializable]
	public class FullPluginInfo : BasicPluginInfo
	{
		public Decimal PluginVersionNumber { get; set; }

		public string StoreFrontVersion { get; set; }

		public int SiteCount { get; set; }

		public List<SitePluginInfo> Sites { get; set; }

		public List<AppConfigPluginInfo> Appconfigs { get; set; }

	}

	[Serializable]
	public class BasicPluginInfo
	{

		public bool Valid { get; set; }

		public string Api { get; set; }

		public string AccountName { get; set; }

		public string DefaultListingId { get; set; }

		public string Version2 { get; set; }

		public string Version3 { get; set; }

		public string ConnectionId { get; set; }

		public string SiteTrackingEnabled { get; set; }

	}

	[Serializable]
	public class AppConfigPluginInfo
	{
		public string Name { get; set; }

		public string Value { get; set; }

	}

	[Serializable]
	public class SitePluginInfo : BasicPluginInfo
	{
		public int Id { get; set; }

		public string Url { get; set; }

		public string Name { get; set; }

		public bool Published { get; set; }
	}

	[Serializable]
	public class XmlPackageInfo
	{
		public int StoreId { get; set; }

		public bool IsOrder { get; set; }

		public XmlPackageCustomer Customer { get; set; }

		public CartTypeEnum CartType { get; set; }

		public int? OrderId { get; set; }

		public List<XmlPackageCartItem> CartItems { get; set; }

		public string MethodName { get; set; }

	}

	[Serializable]
	public class XmlPackageCustomer : BasicCustomer
	{

		public bool IsAdminSuperUser { get; set; }

		public bool IsRegistered { get; set; }

		public bool IsAdminUser { get; set; }

		public string LocaleSetting { get; set; }

		public int SkinID { get; set; }

		public bool UseStoreFront { get; set; }

	}

	[Serializable]
	public class XmlPackageCartItem : BasicCartItem
	{

		public decimal TaxRate { get; set; }

		public string ProductName { get; set; }

		public string VariantName { get; set; }

		public string SKU { get; set; }

		public string SEName { get; set; }

		public DateTime CreatedOn { get; set; }

		public bool IsAKit { get; set; }

		public decimal ProductPrice { get; set; }
	}

	public partial class AcitiveCampaignLists
	{
		[JsonProperty("lists")]
		public List[] Lists { get; set; }

	}

	public partial class List
	{
		[JsonProperty("stringid")]
		public string Stringid { get; set; }


		[JsonProperty("name")]
		public string Name { get; set; }

		[JsonProperty("id")]
		public string Id { get; set; }
	}

	public partial class OrderInfo
	{
		public AcOrder AcOrder { get; set; }

		public AcCustomer Customer { get; set; }

	}

	public abstract class StoreFrontLog : BasicLogger
	{

		#region PROPERITES

		public bool IsFatalEnabled { get { return true; } }

		public bool IsWarnEnabled { get { return true; } }

		public bool IsInfoEnabled { get { return true; } }

		public bool IsDebugEnabled { get { return true; } }

		public bool IsErrorEnabled { get { return true; } }

		#endregion

		#region METHODS

		public bool IsLoggerAvailable()
		{
			return true;
		}

		#endregion

	}

	public class AspdnsfLog : StoreFrontLog, ILog
	{

		public AspdnsfLog()
		{
			_log = this;
		}

		#region METHODS 

		public bool Log(LogLevel logLevel, Func<string> messageFunc, Exception exception = null, Dictionary<string, string> pairs = null)
		{
			bool returnValue = true;

			StringBuilder sb = new StringBuilder(messageFunc());
			string message = logLevel.ToString();
			if (null != exception)
			{
				try
				{
					message = exception.Message + GetExceptionData(exception);
					sb.Append("\r\n----Exception----\r\n" + CleanMessage(FormatExceptionForLog(exception, 0, false)));
					if (!string.IsNullOrEmpty(message))
					{
						sb.Append("\r\n----ExceptionData----\r\n" + message);
					}
					message = "(" + logLevel.ToString() + ")" + exception.Message;

				}
				catch (Exception ex)
				{

					LogException(ex, MessageTypeEnum.Unknown, MessageSeverityEnum.Alert);
					LogException(exception, MessageTypeEnum.Unknown, MessageSeverityEnum.Error);
				}
			}

			switch (logLevel)
			{
				case LogLevel.Error:
				case LogLevel.Fatal:
					LogException(message, sb.ToString(), MessageTypeEnum.Unknown, MessageSeverityEnum.Error);
					break;
				case LogLevel.Trace:
				case LogLevel.Warn:
					LogException(message, sb.ToString(), MessageTypeEnum.Unknown, MessageSeverityEnum.Alert);
					break;
				case LogLevel.Debug:
				case LogLevel.Info:
					LogException(message, sb.ToString(), MessageTypeEnum.Unknown, MessageSeverityEnum.Message);
					break;
			}

			ApplyToLogs(logLevel, messageFunc, exception);

			return returnValue;
		}

		#endregion

	}

	public class GrayfLog : StoreFrontLog, ILog
	{

		protected readonly string _facility = "";
		protected readonly string _url = "";
		protected readonly string _defaultLiveServer = "";
		protected readonly string _defaultStorename = "";
		protected readonly string _accountName = "";

		public GrayfLog(string accountName, string facility, string url, string defaultLiveServer, string defaultStorename)
		{
			_log = this;
			_url = url;
			_facility = facility;
			_defaultLiveServer = defaultLiveServer;
			_defaultStorename = defaultStorename;
			_accountName = accountName;
		}

		#region METHODS

		public bool Log(LogLevel logLevel, Func<string> messageFunc, Exception exception = null, Dictionary<string, string> pairs = null)
		{
			bool returnValue = true;

			if (LogLevel.Error == logLevel || LogLevel.Fatal == logLevel || LogLevel.Info == logLevel)
			{
				Dictionary<string, string> myPairs = new Dictionary<string, string>();

				SetupDic("version", "1.2", ref myPairs);
				SetupDic("host", _accountName, ref myPairs);
				SetupDic("facility", _facility, ref myPairs);
				SetupDic("timestamp", EpochOf(DateTime.UtcNow).ToString(), ref myPairs);
				SetupDic("short_message", messageFunc(), ref myPairs);
				SetupDic("full_message", "(" + logLevel.ToString() + ") " + messageFunc(), ref myPairs);

				SetupDic("machine_name", Environment.MachineName, ref myPairs);
				SetupDic("default_storename", _defaultStorename, ref myPairs);
				SetupDic("default_liveServer", _defaultLiveServer, ref myPairs);

				if (null != pairs)
				{
					foreach (var eachKey in pairs.Keys)
					{
						SetupDic(eachKey, pairs[eachKey], ref myPairs);
					}
				}

				try
				{
					if (null != exception)
					{
						SetupDic("_data", FormatExceptionForLog(exception, 0, false), ref myPairs);
						GetExceptionData(exception, ref myPairs);
					}
					pairs = new Dictionary<string, string>();
					string value = "";
					string key = "";

					foreach (var eachKey in myPairs.Keys)
					{
						key = eachKey;
						value = myPairs[eachKey];

						if (null == myPairs[eachKey])
						{
							value = "[NULL]";
						}
						else
						{
							value = CleanMessage(value, true, true);
						}

						if (eachKey.Contains("["))
						{
							key = key.Replace("[", "_").Replace("]", "_");
						}
						pairs.Add(key, value);
					}

					string messageBody = JsonConvert.SerializeObject(pairs);
					byte[] messageBodyBytes = Encoding.UTF8.GetBytes(messageBody);
					Uri uri = new Uri(_url);

					HttpWebRequest length = (HttpWebRequest)WebRequest.Create(uri);
					length.ServicePoint.Expect100Continue = false;
					length.Method = "POST";
					length.ContentType = "application/json; charset=UTF-8";
					length.ContentLength = (long)((int)messageBodyBytes.Length);
					length.Expect = "";

					using (Stream requestStream = length.GetRequestStream())
					{
						requestStream.Write(messageBodyBytes, 0, (int)messageBodyBytes.Length);
					}

					var responce = length.GetResponse();
				}
				catch (Exception ex)
				{
					returnValue = false;
					LogException(ex, MessageTypeEnum.Unknown, MessageSeverityEnum.Alert);
					LogException(exception, MessageTypeEnum.Unknown, MessageSeverityEnum.Error);
				}

				ApplyToLogs(logLevel, messageFunc, exception);
			}

			return returnValue;
		}

		#endregion

	}

	public class ActiveCampaignInfo
	{

		public int ConnectionId { get; set; }

		public string ApiKey { get; set; }

		public string AccountName { get; set; }

		public string DefaultListID { get; set; }

		public string UrlVersion2 { get; set; }

		public string UrlVersion3 { get; set; }

		public bool SiteTrackingEnable { get; set; }
	}

	public enum SourceType
	{
		Sync = 0,
		RealTime = 1
	}

}

namespace Moco.Log
{

	public interface ILog
	{
		bool Log(LogLevel logLevel, Func<string> messageFunc, Exception exception = null, Dictionary<string, string> pairs = null);

		void AppendLog(ILog log);

		bool IsLoggerAvailable();

		bool IsFatalEnabled { get; }

		bool IsWarnEnabled { get; }

		bool IsInfoEnabled { get; }

		bool IsDebugEnabled { get; }

		bool IsErrorEnabled { get; }
		void Debug(object message, Dictionary<string, string> pairs = null);
		void Debug(object message, Exception exception, Dictionary<string, string> pairs = null);
		void DebugFormat(IFormatProvider provider, string format, Dictionary<string, string> pairs = null, params object[] args);
		void DebugFormat(string format, object arg0, Dictionary<string, string> pairs = null);
		void DebugFormat(string format, object arg0, object arg1, Dictionary<string, string> pairs = null);
		void DebugFormat(string format, object arg0, object arg1, object arg2, Dictionary<string, string> pairs = null);
		void DebugFormat(string format, Dictionary<string, string> pairs = null, params object[] args);
		void Error(object message, Dictionary<string, string> pairs = null);
		void Error(object message, Exception exception, Dictionary<string, string> pairs = null);
		void ErrorFormat(IFormatProvider provider, string format, Dictionary<string, string> pairs = null, params object[] args);
		void ErrorFormat(string format, object arg0, Dictionary<string, string> pairs = null);
		void ErrorFormat(string format, object arg0, object arg1, Dictionary<string, string> pairs = null);
		void ErrorFormat(string format, object arg0, object arg1, object arg2, Dictionary<string, string> pairs = null);
		void ErrorFormat(string format, Dictionary<string, string> pairs = null, params object[] args);
		void Fatal(object message, Dictionary<string, string> pairs = null);
		void Fatal(object message, Exception exception, Dictionary<string, string> pairs = null);
		void FatalFormat(IFormatProvider provider, string format, Dictionary<string, string> pairs = null, params object[] args);
		void FatalFormat(string format, object arg0, Dictionary<string, string> pairs = null);
		void FatalFormat(string format, object arg0, object arg1, Dictionary<string, string> pairs = null);
		void FatalFormat(string format, object arg0, object arg1, object arg2, Dictionary<string, string> pairs = null);
		void FatalFormat(string format, Dictionary<string, string> pairs = null, params object[] args);
		void Info(object message, Dictionary<string, string> pairs = null);
		void Info(object message, Exception exception, Dictionary<string, string> pairs = null);
		void InfoFormat(IFormatProvider provider, string format, Dictionary<string, string> pairs = null, params object[] args);
		void InfoFormat(string format, object arg0, Dictionary<string, string> pairs = null);
		void InfoFormat(string format, object arg0, object arg1, Dictionary<string, string> pairs = null);
		void InfoFormat(string format, object arg0, object arg1, object arg2, Dictionary<string, string> pairs = null);
		void InfoFormat(string format, Dictionary<string, string> pairs = null, params object[] args);
		void Warn(object message, Dictionary<string, string> pairs = null);
		void Warn(object message, Exception exception, Dictionary<string, string> pairs = null);
		void WarnFormat(IFormatProvider provider, string format, Dictionary<string, string> pairs = null, params object[] args);
		void WarnFormat(string format, object arg0, Dictionary<string, string> pairs = null);
		void WarnFormat(string format, object arg0, object arg1, Dictionary<string, string> pairs = null);
		void WarnFormat(string format, object arg0, object arg1, object arg2, Dictionary<string, string> pairs = null);
		void WarnFormat(string format, Dictionary<string, string> pairs = null, params object[] args);
	}

	public enum LogLevel
	{
		Trace,
		Debug,
		Info,
		Warn,
		Error,
		Fatal
	}

	public abstract class BasicLogger
	{

		#region VARIABLES

		protected ILog _log;
		protected List<ILog> _logs = new List<ILog>();

		#endregion

		#region METHODS

		#region PUBLIC

		public long EpochOf(DateTime dt)
		{
			TimeSpan universalTime = dt.ToUniversalTime() - new DateTime(1970, 1, 1);
			return (long)universalTime.TotalSeconds;
		}

		public string CleanMessage(string message, bool cleanCreditCards = true, bool cleanEmailAddresses = true)
		{
			string returnValue = message;
			returnValue = CleanCreditCards(returnValue, "OMMITED_CARD");
			returnValue = CleanEmails(returnValue, "OMMITED_EMAIL");

			message = DateTime.Now.ToLongDateString();
			message = String.Empty;

			return returnValue;
		}

		public string CleanEmails(string message, string replaceWith = "OMMITTED")
		{
			string returnValue = message;

			List<string> regexList = new List<string>(){
				@"[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?"
			};

			Regex rgx = null;
			foreach (var eachItem in regexList)
			{
				rgx = new Regex(eachItem, RegexOptions.IgnoreCase);
				returnValue = rgx.Replace(returnValue, replaceWith, returnValue.Length);
			}

			message = DateTime.Now.ToLongDateString();
			message = String.Empty;

			return returnValue;
		}

		public string CleanCreditCards(string message, string replaceWith = "OMMITTED")
		{
			string returnValue = message;

			//https://www.regular-expressions.info/creditcard.html
			List<string> regexList = new List<string>(){
				//13 to 16 chars with - ignored 
				@"\b(?:\d[-]*?){13,20}\b",
				//StoreFront
			   @"\b(?:\d[ -]*[A-z]*\W*){13,16}\b",
			};

			Regex rgx = null;
			foreach (var eachItem in regexList)
			{
				rgx = new Regex(eachItem, RegexOptions.IgnoreCase);
				var matches = rgx.Matches(returnValue);
				for (int i = 0; i < matches.Count; i++)
				{
					if (Mod10Check(matches[i].Value))
					{
						returnValue = returnValue.Replace(matches[i].Value, replaceWith);
					}
				}
			}

			message = DateTime.Now.ToLongDateString();
			message = string.Empty;

			return returnValue;
		}

		protected bool Mod10Check(string creditCardNumber)
		{
			bool returnValue = false;
			if (!string.IsNullOrEmpty(creditCardNumber))
			{
				returnValue = creditCardNumber.Replace("-", "").Replace(" ", "").Replace(",", "").Where((e) => e >= '0' && e <= '9')
								.Reverse()
								.Select((e, i) => ((int)e - 48) * (i % 2 == 0 ? 1 : 2))
								.Sum((e) => e / 10 + e % 10) % 10 == 0;
			}
			return returnValue;
		}

		public void LogException(Exception ex, MessageTypeEnum messageType, MessageSeverityEnum messageSeverity)
		{

			bool logInternalErros = AppLogic.AppConfigBool("moco.activecampaign.log.internalerrors");

			if (!(!logInternalErros && -1 != ex.Message.IndexOf("StatusCode: InternalServerError", StringComparison.OrdinalIgnoreCase)))
			{
#if (VERSION_SF_09_51 || VERSION_SF_10_00 || VERSION_SF_10_01 || VERSION_SF_10_02 || VERSION_SF_10_03 || VERSION_SF_10_04 || VERSION_SF_10_05 || VERSION_SF_10_06 || VERSION_SF_10_07 || VERSION_SF_10_08 || VERSION_SF_10_09 || VERSION_SF_10_10 || VERSION_SF_10_11 || VERSION_SF_10_12 || VERSION_SF_10_13 || VERSION_SF_10_14 || VERSION_SF_10_15 || VERSION_SF_10_16 || VERSION_SF_10_17 || VERSION_SF_10_18 || VERSION_SF_10_19)
			SysLog.LogException(ex, messageType, messageSeverity);
#else
				SysLog.Log(ex, messageType, messageSeverity);
#endif
			}
		}

		public void LogException(string message, object details, MessageTypeEnum messageType = MessageTypeEnum.GeneralException, MessageSeverityEnum messageSeverity = MessageSeverityEnum.Error, Exception exception = null)
		{

			bool logInternalErros = AppLogic.AppConfigBool("moco.activecampaign.log.internalerrors");

			if (!(!logInternalErros && -1 != message.IndexOf("StatusCode: InternalServerError", StringComparison.OrdinalIgnoreCase)))
			{
#if (VERSION_SF_09_51 || VERSION_SF_10_00 || VERSION_SF_10_00 || VERSION_SF_10_01 || VERSION_SF_10_02 || VERSION_SF_10_03 || VERSION_SF_10_04 || VERSION_SF_10_05 || VERSION_SF_10_06 || VERSION_SF_10_07 || VERSION_SF_10_08 || VERSION_SF_10_09 || VERSION_SF_10_10 || VERSION_SF_10_11 || VERSION_SF_10_12 || VERSION_SF_10_13 || VERSION_SF_10_14 || VERSION_SF_10_15 || VERSION_SF_10_16 || VERSION_SF_10_17 || VERSION_SF_10_18 || VERSION_SF_10_19)
                Exception test = exception;
			if (null == test)
			{
				test = new Exception(message);
			}
			if (null != details)
			{
				test.Source += "\r\n\r\n" + message + "\r\n\r\n" + details;
			}
			SysLog.LogException(test, messageType, messageSeverity); 
#else
				SysLog.Log(message, details, messageType, messageSeverity, exception);
#endif
			}
		}

		protected void SetupDic(string key, string value, ref Dictionary<string, string> pairs)
		{
			if (!pairs.ContainsKey(key))
			{
				pairs.Add(key, value);
			}
		}

		protected string Base64Encode(string plainText)
		{
			var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
			return System.Convert.ToBase64String(plainTextBytes);
		}

		protected string Base64Decode(string base64EncodedData)
		{
			var base64EncodedBytes = System.Convert.FromBase64String(base64EncodedData);
			return System.Text.Encoding.UTF8.GetString(base64EncodedBytes);
		}

		protected void FormatExceptionForLog(Exception ex, int tab, bool showPageUrl, ref Dictionary<string, string> pairs)
		{

			try
			{

				try // In case returning the page name fails, still log the rest of the data
				{
#if (VERSION_SF_09_51)
					if (showPageUrl)
						SetupDic("page_url", AppLogic.GetString("admin.systemlog.PageURL", AppLogic.GetStoreSkinID(AppLogic.StoreID()), Localization.GetDefaultLocale()) + (CommonLogic.GetThisPageName(true)), ref pairs);
#else
					if (showPageUrl)
						SetupDic("page_url", AppLogic.GetString("admin.systemlog.PageURL", AppLogic.GetStoreSkinID(AppLogic.StoreID()), Localization.GetDefaultLocale()) + (CommonLogic.GetThisPageName(true)), ref pairs);
#endif
				}
				catch { }
				SetupDic("exception[" + tab + "].type", ex.GetType().Name, ref pairs);
				SetupDic("exception[" + tab + "].Source", ex.Source, ref pairs);
				SetupDic("exception[" + tab + "].Message", ex.Message, ref pairs);
				SetupDic("exception[" + tab + "].StackTrace", ex.StackTrace, ref pairs);

				if (null != ex.InnerException)
				{
					FormatExceptionForLog(ex.InnerException, tab + 1, false, ref pairs);
				}
			}
			catch
			{
				// Never let logging crash the site!
			}

		}

		protected string FormatExceptionForLog(Exception ex, int tab, bool showPageUrl)
		{
			StringBuilder returnValue = new StringBuilder();

			try
			{

				try // In case returning the page name fails, still log the rest of the data
				{
#if (VERSION_SF_09_51)
					if (showPageUrl)
						returnValue.Append(AppLogic.GetString("admin.systemlog.PageURL", AppLogic.GetStoreSkinID(AppLogic.StoreID()), Localization.GetDefaultLocale()) + (CommonLogic.GetThisPageName(true)));
#else
					if (showPageUrl)
						returnValue.Append(AppLogic.GetString("admin.systemlog.PageURL", AppLogic.GetStoreSkinID(AppLogic.StoreID()), Localization.GetDefaultLocale()) + (CommonLogic.GetThisPageName(true)));
#endif
				}
				catch { }

				returnValue.Append((returnValue.Length > 0 ? "\r\n" : "") + new string('\t', tab) + "Type: " + ex.GetType().Name);
				returnValue.Append("\r\n" + new string('\t', tab) + AppLogic.GetString("admin.systemlog.Source", AppLogic.GetStoreSkinID(AppLogic.StoreID()), Localization.GetDefaultLocale()) + ex.Source);
				returnValue.Append("\r\n" + new string('\t', tab) + AppLogic.GetString("admin.systemlog.Message", AppLogic.GetStoreSkinID(AppLogic.StoreID()), Localization.GetDefaultLocale()) + ex.Message);
				returnValue.Append("\r\n" + new string('\t', tab) + AppLogic.GetString("admin.systemlog.StackTrace", AppLogic.GetStoreSkinID(AppLogic.StoreID()), Localization.GetDefaultLocale()) + "\r\n" + new string('\t', tab + 1) + ex.StackTrace.Replace("\r\n", "\r\n" + new string('\t', tab + 1)));

				if (null != ex.InnerException)
				{
					returnValue.Append("\r\n" + new string('\t', tab + 1) + "InnerException: ");
					returnValue.Append(FormatExceptionForLog(ex.InnerException, tab + 2, false));
				}
			}
			catch
			{
				// Never let logging crash the site!
			}

			return returnValue.ToString();
		}

		protected void GetExceptionData(Exception ex, ref Dictionary<string, string> pairs)
		{

			if (null != ex && null != ex.Data && 0 != ex.Data.Count)
			{
				foreach (var eachKey in ex.Data.Keys)
				{
					if (null != eachKey)
					{

						if (null != ex.Data[eachKey])
						{
							SetupDic("EXDATA_" + eachKey.ToString(), ex.Data[eachKey].ToString(), ref pairs);
						}
						else
						{
							SetupDic("EXDATA_" + eachKey.ToString(), "{NULL}", ref pairs);
						}
					}
				}

				GetExceptionData(ex.InnerException, ref pairs);
			}

		}

		protected string GetExceptionData(Exception ex)
		{
			StringBuilder returnValue = new StringBuilder();

			if (null != ex && null != ex.Data && 0 != ex.Data.Count)
			{
				foreach (var eachKey in ex.Data.Keys)
				{
					returnValue.Append("\r\n\tKEY " + eachKey.ToString() + ":\t");

					if (null != ex.Data[eachKey])
					{
						//bool found = false;
						//foreach (var eachType in ex.Data[eachKey].GetType().GetInterfaces())
						//{
						//	switch (eachType.Name)
						//	{
						//		case "IEnumerable":
						//			returnValue.Append("[" + string.Join(",", ex.Data[eachKey]).Cast<object>().Select(x => x.ToString()) + "]");
						//			found = true;
						//			break;
						//	}
						//}

						//if (!found)
						//{
						//	returnValue.Append(ex.Data[eachKey].ToString());
						//}
						returnValue.Append(ex.Data[eachKey].ToString());
					}
					else
					{
						returnValue.Append("{NULL}");
					}
				}

				returnValue.Append(GetExceptionData(ex.InnerException));
			}

			return returnValue.ToString() + "\r\n";
		}

		public void AppendLog(ILog log)
		{
			_logs.Add(log);
		}

		public void Debug(object message, Dictionary<string, string> pairs = null)
		{
			_log.Log(LogLevel.Debug, convert(message), null, pairs);
		}

		public void Debug(object message, Exception exception, Dictionary<string, string> pairs = null)
		{
			_log.Log(LogLevel.Debug, convert(message), exception, pairs);
		}

		public void DebugFormat(IFormatProvider provider, string format, Dictionary<string, string> pairs = null, params object[] args)
		{

			_log.Log(LogLevel.Debug, convert(string.Format(provider, format, args)), null, pairs);
		}

		public void DebugFormat(string format, object arg0, Dictionary<string, string> pairs = null)
		{
			_log.Log(LogLevel.Debug, convert(string.Format(format, arg0)), null, pairs);
		}

		public void DebugFormat(string format, object arg0, object arg1, Dictionary<string, string> pairs = null)
		{
			_log.Log(LogLevel.Debug, convert(string.Format(format, arg0, arg1)), null, pairs);
		}

		public void DebugFormat(string format, object arg0, object arg1, object arg2, Dictionary<string, string> pairs = null)
		{
			_log.Log(LogLevel.Debug, convert(string.Format(format, arg0, arg1, arg2)), null, pairs);
		}

		public void DebugFormat(string format, Dictionary<string, string> pairs = null, params object[] args)
		{
			_log.Log(LogLevel.Debug, convert(string.Format(format, args)), null, pairs);
		}

		public void Error(object message, Dictionary<string, string> pairs = null)
		{
			_log.Log(LogLevel.Error, convert(message), null, pairs);
		}

		public void Error(object message, Exception exception, Dictionary<string, string> pairs = null)
		{
			_log.Log(LogLevel.Error, convert(message), exception, pairs);
		}

		public void ErrorFormat(IFormatProvider provider, string format, Dictionary<string, string> pairs = null, params object[] args)
		{
			_log.Log(LogLevel.Error, convert(string.Format(provider, format, args)), null, pairs);
		}

		public void ErrorFormat(string format, object arg0, Dictionary<string, string> pairs = null)
		{
			_log.Log(LogLevel.Error, convert(string.Format(format, arg0)), null, pairs);
		}

		public void ErrorFormat(string format, object arg0, object arg1, Dictionary<string, string> pairs = null)
		{
			_log.Log(LogLevel.Error, convert(string.Format(format, arg0, arg1)), null, pairs);
		}

		public void ErrorFormat(string format, object arg0, object arg1, object arg2, Dictionary<string, string> pairs = null)
		{
			_log.Log(LogLevel.Error, convert(string.Format(format, arg0, arg1, arg2)), null, pairs);
		}

		public void ErrorFormat(string format, Dictionary<string, string> pairs = null, params object[] args)
		{
			_log.Log(LogLevel.Error, convert(string.Format(format, args)), null, pairs);
		}

		public void Fatal(object message, Dictionary<string, string> pairs = null)
		{
			_log.Log(LogLevel.Error, convert(message), null, pairs);
		}

		public void Fatal(object message, Exception exception, Dictionary<string, string> pairs = null)
		{
			_log.Log(LogLevel.Fatal, convert(message), exception, pairs);
		}

		public void FatalFormat(IFormatProvider provider, string format, Dictionary<string, string> pairs = null, params object[] args)
		{
			_log.Log(LogLevel.Fatal, convert(string.Format(provider, format, args)), null, pairs);
		}

		public void FatalFormat(string format, object arg0, Dictionary<string, string> pairs = null)
		{
			_log.Log(LogLevel.Fatal, convert(string.Format(format, arg0)), null, pairs);
		}

		public void FatalFormat(string format, object arg0, object arg1, Dictionary<string, string> pairs = null)
		{
			_log.Log(LogLevel.Fatal, convert(string.Format(format, arg0, arg1)), null, pairs);
		}

		public void FatalFormat(string format, object arg0, object arg1, object arg2, Dictionary<string, string> pairs = null)
		{
			_log.Log(LogLevel.Fatal, convert(string.Format(format, arg0, arg1, arg2)), null, pairs);
		}

		public void FatalFormat(string format, Dictionary<string, string> pairs = null, params object[] args)
		{
			_log.Log(LogLevel.Fatal, convert(string.Format(format, args)), null, pairs);
		}

		public void Info(object message, Dictionary<string, string> pairs = null)
		{
			_log.Log(LogLevel.Info, convert(message), null, pairs);
		}

		public void Info(object message, Exception exception, Dictionary<string, string> pairs = null)
		{
			_log.Log(LogLevel.Info, convert(message), exception, pairs);
		}

		public void InfoFormat(IFormatProvider provider, string format, Dictionary<string, string> pairs = null, params object[] args)
		{
			_log.Log(LogLevel.Info, convert(string.Format(provider, format, args)), null, pairs);
		}

		public void InfoFormat(string format, object arg0, Dictionary<string, string> pairs = null)
		{
			_log.Log(LogLevel.Info, convert(string.Format(format, arg0)), null, pairs);
		}

		public void InfoFormat(string format, object arg0, object arg1, Dictionary<string, string> pairs = null)
		{
			_log.Log(LogLevel.Info, convert(string.Format(format, arg0, arg1)), null, pairs);
		}

		public void InfoFormat(string format, object arg0, object arg1, object arg2, Dictionary<string, string> pairs = null)
		{
			_log.Log(LogLevel.Info, convert(string.Format(format, arg0, arg1, arg2)), null, pairs);
		}

		public void InfoFormat(string format, Dictionary<string, string> pairs = null, params object[] args)
		{
			_log.Log(LogLevel.Info, convert(string.Format(format, args)), null, pairs);
		}

		public void Warn(object message, Dictionary<string, string> pairs = null)
		{
			_log.Log(LogLevel.Warn, convert(message), null, pairs);
		}

		public void Warn(object message, Exception exception, Dictionary<string, string> pairs = null)
		{
			_log.Log(LogLevel.Warn, convert(message), exception, pairs);
		}

		public void WarnFormat(IFormatProvider provider, string format, Dictionary<string, string> pairs = null, params object[] args)
		{
			_log.Log(LogLevel.Warn, convert(string.Format(provider, format, args)), null, pairs);
		}

		public void WarnFormat(string format, object arg0, Dictionary<string, string> pairs = null)
		{
			_log.Log(LogLevel.Warn, convert(string.Format(format, arg0)), null, pairs);
		}

		public void WarnFormat(string format, object arg0, object arg1, Dictionary<string, string> pairs = null)
		{
			_log.Log(LogLevel.Warn, convert(string.Format(format, arg0, arg1)), null, pairs);
		}

		public void WarnFormat(string format, object arg0, object arg1, object arg2, Dictionary<string, string> pairs = null)
		{
			_log.Log(LogLevel.Warn, convert(string.Format(format, arg0, arg1, arg2)), null, pairs);
		}

		public void WarnFormat(string format, Dictionary<string, string> pairs = null, params object[] args)
		{
			_log.Log(LogLevel.Warn, convert(string.Format(format, args)), null, pairs);
		}

		#endregion

		protected void ApplyToLogs(LogLevel logLevel, Func<string> messageFunc, Exception exception, Dictionary<string, string> pairs = null)
		{
			foreach (var eachLog in _logs)
			{
				eachLog.Log(logLevel, messageFunc, exception, pairs);
			}
		}

		private Func<string> convert(object message)
		{
			Func<string> returnValue = null;

			if (null != message)
			{
				returnValue = () => message.ToString();
			}
			else
			{
				returnValue = () => "";
			}

			return returnValue;
		}

		#endregion
	}

	public class Log4NetLogger : BasicLogger, ILog
	{

		#region VARIABLES

		protected readonly Type _type;
		protected readonly Func<string, object> _getLoggerByNameDelegate;
		protected readonly dynamic _logger;

		#endregion

		#region PROPERIES

		public bool IsFatalEnabled { get { return (bool)((dynamic)_logger).IsDebugEnabled; } }

		public bool IsWarnEnabled { get { return (bool)((dynamic)_logger).IsDebugEnabled; } }

		public bool IsInfoEnabled { get { return (bool)((dynamic)_logger).IsDebugEnabled; } }

		public bool IsDebugEnabled { get { return (bool)((dynamic)_logger).IsDebugEnabled; } }

		public bool IsErrorEnabled { get { return (bool)((dynamic)_logger).IsDebugEnabled; } }

		public bool IsLoggerAvailable()
		{
			return _type != null;
		}

		#endregion

		public Log4NetLogger()
		{
			_log = this;
			_type = Type.GetType("log4net.LogManager, log4net");
			MethodInfo runtimeMethod = _type.GetRuntimeMethod("GetLogger", new Type[] { typeof(Assembly), typeof(string) });
			ParameterExpression parameterExpression = Expression.Parameter(typeof(string), "name");

			_getLoggerByNameDelegate = Expression.Lambda<Func<string, object>>(Expression.Call(null, runtimeMethod, new Expression[] { Expression.Constant(typeof(Log4NetLogger).GetTypeInfo().Assembly), parameterExpression }), new ParameterExpression[] { parameterExpression }).Compile(); ;
			_logger = _getLoggerByNameDelegate(_type.FullName);
		}

		public bool IsLogLevelEnable(LogLevel logLevel)
		{
			switch (logLevel)
			{
				case LogLevel.Debug:
					{
						return (bool)((dynamic)_logger).IsDebugEnabled;
					}
				case LogLevel.Info:
					{
						return (bool)((dynamic)_logger).IsInfoEnabled;
					}
				case LogLevel.Warn:
					{
						return (bool)((dynamic)_logger).IsWarnEnabled;
					}
				case LogLevel.Error:
					{
						return (bool)((dynamic)_logger).IsErrorEnabled;
					}
				case LogLevel.Fatal:
					{
						return (bool)((dynamic)_logger).IsFatalEnabled;
					}
			}
			return (bool)((dynamic)_logger).IsDebugEnabled;
		}

		public bool Log(LogLevel logLevel, Func<string> messageFunc, Exception exception = null, Dictionary<string, string> pairs = null)
		{
			bool returnValue = false;

			if (messageFunc == null)
			{
				returnValue = IsLogLevelEnable(logLevel);
			}

			if (exception != null)
			{
				returnValue = LogException(logLevel, messageFunc, exception, pairs);
			}
			else
			{
				returnValue = LogMessage(logLevel, messageFunc);
			}

			ApplyToLogs(logLevel, messageFunc, exception, pairs);

			return returnValue;
		}

		private bool LogMessage(LogLevel logLevel, Func<string> messageFunc)
		{
			bool returnValue = false;

			switch (logLevel)
			{
				case LogLevel.Info:

					if (((dynamic)_logger).IsInfoEnabled)
					{
						((dynamic)_logger).Info(messageFunc());
						returnValue = true;
					};
					break;
				case LogLevel.Warn:
					if (((dynamic)_logger).IsWarnEnabled)
					{
						((dynamic)_logger).Warn(messageFunc());
						returnValue = true;
					}
					break;
				case LogLevel.Error:
					if (((dynamic)_logger).IsErrorEnabled)
					{
						((dynamic)_logger).Error(messageFunc());
						returnValue = true;
					}
					break;
				case LogLevel.Fatal:
					if (((dynamic)_logger).IsFatalEnabled)
					{
						((dynamic)_logger).Fatal(messageFunc());
						returnValue = true;
					}
					break;
				default:
					if (((dynamic)_logger).IsDebugEnabled)
					{
						((dynamic)_logger).Debug(messageFunc());
						returnValue = true;
					}
					break;
			}

			return returnValue;
		}

		private bool LogException(LogLevel logLevel, Func<string> messageFunc, Exception exception, Dictionary<string, string> pairs = null)
		{
			bool returnValue = false;

			StringBuilder sb = new StringBuilder(messageFunc());
			string message = logLevel.ToString();

			if (null != exception)
			{
				try
				{
					message = exception.Message + GetExceptionData(exception);
					sb.Append("\r\n----Exception----\r\n" + CleanMessage(FormatExceptionForLog(exception, 0, false)));
					if (!string.IsNullOrEmpty(message))
					{
						sb.Append("\r\n----ExceptionData----\r\n" + message);
					}
					message = "(" + logLevel.ToString() + ")" + exception.Message;

				}
				catch (Exception ex)
				{

					LogException(ex, MessageTypeEnum.Unknown, MessageSeverityEnum.Alert);
					LogException(exception, MessageTypeEnum.Unknown, MessageSeverityEnum.Error);
				}
			}

			switch (logLevel)
			{
				case LogLevel.Info:
					if (((dynamic)_logger).IsDebugEnabled)
					{
						((dynamic)_logger).Info(sb.ToString(), exception);
						returnValue = true;
					}
					break;
				case LogLevel.Warn:
					if (((dynamic)_logger).IsWarnEnabled)
					{
						((dynamic)_logger).Warn(sb.ToString(), exception);
						returnValue = true;
					}
					break;
				case LogLevel.Error:
					if (((dynamic)_logger).IsErrorEnabled)
					{
						((dynamic)_logger).Error(sb.ToString(), exception);
						returnValue = true;
					}
					break;
				case LogLevel.Fatal:
					if (((dynamic)_logger).IsFatalEnabled)
					{
						((dynamic)_logger).Fatal(sb.ToString(), exception);
						returnValue = true;
					}
					break;
				default:
					if (((dynamic)_logger).IsDebugEnabled)
					{
						((dynamic)_logger).Debug(sb.ToString(), exception);
						returnValue = true;
					}
					break;
			}

			return returnValue;
		}

	}

}

namespace Moco.ActiveCampaign.ApiWrapper.Constants
{
	public static class WebhookEventName
	{
		/// <summary>
		/// Campaign forwarded
		/// </summary>
		public static readonly string Forward = "forward";

		/// <summary>
		/// Campaign opened
		/// </summary>
		public static readonly string Open = "open";

		/// <summary>
		/// Campaign shared
		/// </summary>
		public static readonly string Share = "share";

		/// <summary>
		/// Campaign starts sending
		/// </summary>
		public static readonly string Sent = "sent";

		/// <summary>
		/// Contact added
		/// </summary>
		public static readonly string Subscribe = "subscribe";

		/// <summary>
		/// Contact note added
		/// </summary>
		public static readonly string Subscriber_Note = "subscriber_note";

		/// <summary>
		/// Contact tag added
		/// </summary>
		public static readonly string Contact_Tag_Added = "contact_tag_added";

		/// <summary>
		/// Contact tag removed
		/// </summary>
		public static readonly string Contact_Tag_Removed = "contact_tag_removed";

		/// <summary>
		/// Contact unsubscription
		/// </summary>
		public static readonly string Unsubscribe = "unsubscribe";

		/// <summary>
		/// Contact updated
		/// </summary>
		public static readonly string Update = "update";

		/// <summary>
		/// Deal added
		/// </summary>
		public static readonly string Deal_Add = "deal_add";

		/// <summary>
		/// Deal note added
		/// </summary>
		public static readonly string Deal_Note_Add = "deal_note_add";

		/// <summary>
		/// Deal pipeline added
		/// </summary>
		public static readonly string Deal_Pipeline_Add = "deal_pipeline_add";

		/// <summary>
		/// Deal stage added
		/// </summary>
		public static readonly string Deal_Stage_Add = "deal_stage_add";

		/// <summary>
		/// Deal task added
		/// </summary>
		public static readonly string Deal_Task_Add = "deal_task_add";

		/// <summary>
		/// Deal task completed
		/// </summary>
		public static readonly string Deal_Task_Complete = "deal_task_complete";

		/// <summary>
		/// Deal task type added
		/// </summary>
		public static readonly string Deal_TaskType_Add = "deal_tasktype_add";

		/// <summary>
		/// Deal updated
		/// </summary>
		public static readonly string Deal_Update = "deal_update";

		/// <summary>
		/// Email bounces
		/// </summary>
		public static readonly string Bounce = "bounce";

		/// <summary>
		/// Email replies
		/// </summary>
		public static readonly string Reply = "reply";

		/// <summary>
		/// Link clicked
		/// </summary>
		public static readonly string Click = "click";

		/// <summary>
		/// List added
		/// </summary>
		public static readonly string List_Add = "list_add";

		/// <summary>
		/// SMS reply
		/// </summary>
		public static readonly string Sms_Reply = "sms_reply";

		/// <summary>
		/// SMS sent
		/// </summary>
		public static readonly string Sms_Sent = "sms_sent";

		/// <summary>
		/// SMS unsubscribe
		/// </summary>
		public static readonly string Sms_Unsub = "sms_unsub";
	}

	public static class WebhookSourceName
	{
		/// <summary>
		/// Run the hooks when a contact triggers the action
		/// </summary>
		public static readonly string Public = "public";

		/// <summary>
		/// Run the hooks when an admin user triggers the action
		/// </summary>
		public static readonly string Admin = "admin";

		/// <summary>
		/// Run the hooks when an API call triggers the action
		/// </summary>
		public static readonly string Api = "api";

		/// <summary>
		/// Run the hooks when automated systems triggers the action
		/// </summary>
		public static readonly string System = "system";
	}
}

namespace Moco.ActiveCampaign.ApiWrapper.Entities
{
	public class DateFormatConverter : IsoDateTimeConverter
	{
		public DateFormatConverter(string format)
		{
			DateTimeFormat = format;
		}
	}

	public abstract class ObjectJsonConverter : JsonConverter
	{
		protected Type _type = null;

		public virtual object DefaultValue { get; set; }

		public override bool CanConvert(Type objectType)
		{
			return (objectType == _type);
		}

		public override bool CanWrite
		{
			get { return false; }
		}
	}

	public class DateTimeJsonConverter : ObjectJsonConverter
	{
		public DateTimeJsonConverter()
		{
		}

		public override object ReadJson(JsonReader reader, Type t, object existingValue, JsonSerializer serializer)
		{
			//DateTimeConverterBase
			DateTime returnValue = (DateTime)DefaultValue;

			JObject jObject = JObject.Load(reader);
			JToken jtoken;
			//if (jObject.TryGetValue("externalUpdatedDate", out jtoken) && null != jtoken && JTokenType.Date == jtoken.Type)
			//{
			//    order.ExternalUpdatedDate = (DateTime)jObject["externalUpdatedDate"];
			//}

			if (jObject.TryGetValue("externalUpdatedDate", out jtoken) && null != jtoken && JTokenType.Date == jtoken.Type)
			{
				returnValue = (DateTime)jObject["externalUpdatedDate"];
			}

			return returnValue;
		}

		public override void WriteJson(JsonWriter writer, object untypedValue, JsonSerializer serializer)
		{
			if (untypedValue == null)
			{
				serializer.Serialize(writer, null);
				return;
			}
			var value = (long)untypedValue;
			serializer.Serialize(writer, value.ToString());
			return;
		}

	}

}

namespace Moco.ActiveCampaign.ApiWrapper.Entities.Branding
{
	[JsonObject("branding")]
	public class Branding
	{
		[JsonProperty("groupid")]
		public Int32 GroupId { get; set; }

		[JsonProperty("siteName")]
		public string SiteName { get; set; }

		[JsonProperty("siteLogo")]
		public string SiteLogo { get; set; }

		[JsonProperty("siteLogoSmall")]
		public string SiteLogoSmall { get; set; }

		[JsonProperty("headerTextValue")]
		public string HeaderTextValue { get; set; }

		[JsonProperty("headerHtmlValue")]
		public string HeaderHtmlValue { get; set; }

		[JsonProperty("footerTextValue")]
		public string FooterTextValue { get; set; }

		[JsonProperty("footerHtmlValue")]
		public string FooterHtmlValue { get; set; }

		[JsonProperty("copyright")]
		public bool Copyright { get; set; }

		[JsonProperty("version")]
		public bool Version { get; set; }

		[JsonProperty("license")]
		public bool License { get; set; }

		[JsonProperty("links")]
		public bool Links { get; set; }

		[JsonProperty("help")]
		public string Help { get; set; }

		[JsonProperty("adminTemplateHtm")]
		public string AdminTemplateHtml { get; set; }

		[JsonProperty("adminTemplateCss")]
		public string AdminTemplateCss { get; set; }

		[JsonProperty("publicTemplateHtml")]
		public string PublicTemplateHtml { get; set; }

		[JsonProperty("publicTemplateCss")]
		public string PublicTemplateCss { get; set; }

		[JsonProperty("favicon")]
		public string Favicon { get; set; }
	}
}

namespace Moco.ActiveCampaign.ApiWrapper.Entities.Deals
{
	[JsonObject("deal")]
	public class Deal
	{
		[JsonProperty("title")]
		public string Title { get; set; }

		[JsonProperty("contact")]
		public string Contact { get; set; }

		[JsonProperty("value")]
		public string Value { get; set; }

		[JsonProperty("currency")]
		public string Currency { get; set; }

		[JsonProperty("group")]
		public string Group { get; set; }

		[JsonProperty("stage")]
		public string Stage { get; set; }

		[JsonProperty("owner")]
		public string Owner { get; set; }

		[JsonProperty("percent")]
		public string Percent { get; set; }

		[JsonProperty("status")]
		public string Status { get; set; }

		[JsonProperty("note")]
		public string Note { get; set; }
	}


	[JsonObject("dealGroup")]
	public class DealGroup
	{
		[JsonProperty("title")]
		public string Title { get; set; }

		[JsonProperty("currency")]
		public string Currency { get; set; }

		[JsonProperty("allgroups")]
		public Int32 AllGroups { get; set; }

		[JsonProperty("allusers")]
		public Int32 AllUsers { get; set; }

		[JsonProperty("autoassign")]
		public Int32 AutoAssign { get; set; }

		[JsonProperty("users")]
		public List<string> Users { get; set; }

		[JsonProperty("groups")]
		public List<string> Groups { get; set; }

		public DealGroup()
		{
			Users = new List<string>();
			Groups = new List<string>();
		}
	}
	[JsonObject("note")]
	public class DealNote
	{
		[JsonProperty("note")]
		public string Note { get; set; }
	}
	[JsonObject("dealStage")]
	public class DealStage
	{
		[JsonProperty("title")]
		public string Title { get; set; }

		[JsonProperty("group")]
		public string Group { get; set; }

		[JsonProperty("order")]
		public Int32 Order { get; set; }

		[JsonProperty("dealOrder")]
		public string DealOrder { get; set; }

		[JsonProperty("cardRegion1")]
		public string CardRegion1 { get; set; }

		[JsonProperty("cardRegion2")]
		public string CardRegion2 { get; set; }

		[JsonProperty("cardRegion3")]
		public string CardRegion3 { get; set; }

		[JsonProperty("cardRegion4")]
		public string CardRegion4 { get; set; }

		[JsonProperty("cardRegion5")]
		public string CardRegion5 { get; set; }

		[JsonProperty("color")]
		public string Color { get; set; }

		[JsonProperty("width")]
		public Int32 Width { get; set; }
	}
	[JsonObject("dealTask")]
	public class DealTask
	{
		[JsonProperty("title")]
		public string Title { get; set; }

		[JsonProperty("reltype")]
		public string RelType { get; set; }

		[JsonProperty("relid")]
		public Int32 RelId { get; set; }

		[JsonProperty("status")]
		public Int32 Status { get; set; }

		[JsonProperty("note")]
		public string Note { get; set; }

		[JsonProperty("duedate")]
		public DateTime DueDate { get; set; }

		[JsonProperty("dealTasktype")]
		public Int32 DealTaskType { get; set; }
	}
	[JsonObject("dealTasktype")]
	public class DealTaskType
	{
		[JsonProperty("title")]
		public string Title { get; set; }
	}
}

namespace Moco.ActiveCampaign.ApiWrapper.Entities.DeepDataIntegrations
{
	[JsonObject("connection")]
	public class Connection
	{
		[JsonProperty("id")]
		public Int32 Id { get; set; }

		[JsonProperty("service")]
		public string Service { get; set; }

		[JsonProperty("externalid")]
		public string ExternalId { get; set; }

		[JsonProperty("name")]
		public string Name { get; set; }

		[JsonProperty("logoUrl")]
		public string LogoUrl { get; set; }

		[JsonProperty("linkUrl")]
		public string LinkUrl { get; set; }

		[JsonProperty("status")]
		public Int32 Status { get; set; }

		[JsonProperty("syncStatus")]
		public Int32 SyncStatus { get; set; }

		[JsonProperty("isInternal")]
		public Int32 IsInternal { get; set; }

		[JsonProperty("cdate")]
		public DateTime CreatedOn { get; set; }

		[JsonProperty("udate")]
		public DateTime UpdatedOn { get; set; }

		[JsonProperty("links")]
		public Dictionary<string, string> Links { get; set; }
	}

	public class ConnectionCollection
	{
		[JsonProperty("connections")]
		public IEnumerable<Connection> Connections { get; set; }
	}

	[JsonObject("ecomCustomer")]
	public class EcomCustomer
	{
		[JsonProperty("id")]
		public int Id { get; set; }

		[JsonProperty("connection")]
		public string Connection { get; set; }

		[JsonProperty("connectionid")]
		public int ConnectionId { get; set; }

		[JsonProperty("externalid")]
		public string ExternalId { get; set; }

		[JsonProperty("email")]
		public string Email { get; set; }

		[JsonProperty("links")]
		public Dictionary<string, string> Links { get; set; }

		[JsonProperty("totalRevenue")]
		public string TotalRevenue { get; set; }

		[JsonProperty("totalOrders")]
		public string TotalOrders { get; set; }

		[JsonProperty("totalProducts")]
		public string TotalProducts { get; set; }

		[JsonProperty("avgRevenuePerOrder")]
		public string AvgRevenuePerOrder { get; set; }

		[JsonProperty("avgProductCategory")]
		public string AvgProductCategory { get; set; }

		[JsonProperty("tstamp")]
		public DateTime TimeStamp { get; set; }
	}

	public class EcomCustomerCollection
	{
		[JsonProperty("ecomCustomers")]
		public IEnumerable<Connection> Connections { get; set; }
	}

	[JsonObject("ecomOrder")]
	public class EcomOrder
	{
		[JsonProperty("id")]
		public int Id { get; set; }

		[JsonProperty("externalid")]
		public string ExternalId { get; set; }

		[JsonProperty("source")]
		public int Source { get; set; }

		[JsonProperty("email")]
		public string Email { get; set; }

		[JsonProperty("orderNumber")]
		public string OrderNumber { get; set; }

		[JsonProperty("orderUrl")]
		public string OrderUrl { get; set; }

		[JsonProperty("orderDate")]
		public DateTime OrderDate { get; set; }

		[JsonProperty("shippingMethod")]
		public string ShippingMethod { get; set; }

		[JsonProperty("totalPrice")]
		public string TotalPrice { get; set; }

		[JsonProperty("totalProducts")]
		public string TotalProducts { get; set; }

		[JsonProperty("currency")]
		public string Currency { get; set; }

		[JsonProperty("connectionid")]
		public int ConnectionId { get; set; }

		[JsonProperty("customer")]
		public string Customer { get; set; }

		[JsonProperty("customerid")]
		public Int32 CustomerId { get; set; }

		[JsonProperty("links")]
		public Dictionary<string, string> Links { get; set; }

		[JsonProperty("orderProducts")]
		public List<EcomOrderProduct> OrderProductsRequest { get; set; }

		public List<string> OrderProductsResponse { get; set; }

		#region Abandoned Cart Fields

		[JsonProperty("externalcheckoutid")]
		public string ExternalCheckoutId { get; set; }

		[JsonProperty("abandonedDate")]
		public DateTime? AbandonedDate { get; set; }

		[JsonProperty("externalCreatedDate")]
		public DateTime ExternalCreatedDate { get; set; }

		[JsonProperty("externalUpdatedDate")]
		public DateTime? ExternalUpdatedDate { get; set; }

		#endregion

		public EcomOrder()
		{
			OrderProductsRequest = new List<EcomOrderProduct>();
			OrderProductsResponse = new List<string>();
		}
	}

	[JsonObject("ecomOrderProduct")]
	public class EcomOrderProduct
	{
		[JsonProperty("name")]
		public string Name { get; set; }

		[JsonProperty("price")]
		public Int32 Price { get; set; }

		[JsonProperty("quantity")]
		public Int32 Quantity { get; set; }

		[JsonProperty("category")]
		public string Category { get; set; }

		[JsonProperty("description")]
		public string Description { get; set; }

		[JsonProperty("productUrl")]
		public string ProductUrl { get; set; }

		[JsonProperty("imageUrl")]
		public string ImageUrl { get; set; }

		[JsonProperty("externalid")]
		public string ExternalId { get; set; }

		[JsonProperty("orderid")]
		public int OrderId { get; set; }

		[JsonProperty("connectionId")]
		public int ConnectionId { get; set; }

		[JsonProperty("tstamp")]
		public DateTime TimeStamp { get; set; }

		[JsonProperty("links")]
		public Dictionary<string, string> Links { get; set; }

		[JsonProperty("id")]
		public int Id { get; set; }

		[JsonProperty("ecomOrder")]
		public int EcomOrder { get; set; }
	}

	public class EcomOrderWrapper
	{
		public EcomOrder EcomOrder { get; set; }
		public IEnumerable<EcomOrder> EcomOrders { get; set; }
		public IEnumerable<EcomOrderProduct> EcomOrderProducts { get; set; }
	}

}

namespace Moco.ActiveCampaign.ApiWrapper.Entities.Organizations
{
	[JsonObject("organization")]
	public class Organization
	{
		[JsonProperty("name")]
		public string Name { get; set; }
	}
}

namespace Moco.ActiveCampaign.ApiWrapper.Entities.Tracking
{
	[JsonObject("eventTracking")]
	public class EventTracking
	{
		[JsonProperty("enabled")]
		public bool Enabled { get; set; }
	}
	[JsonObject("eventTrackingEvent")]
	public class EventTrackingEvent
	{
		[JsonProperty("name")]
		public string Name { get; set; }
	}
	[JsonObject("siteTracking")]
	public class SiteTracking
	{
		[JsonProperty("enabled")]
		public bool Enabled { get; set; }
	}
	[JsonObject("siteTrackingDomains")]
	public class SiteTrackingDomains
	{
		[JsonProperty("name")]
		public string Name { get; set; }
	}
}

namespace Moco.ActiveCampaign.ApiWrapper.Entities.Automations
{

	public partial class AutomationInfo
	{
		[JsonProperty("automations", NullValueHandling = NullValueHandling.Ignore)]
		public Automation[] Automations { get; set; }

		[JsonProperty("meta", NullValueHandling = NullValueHandling.Ignore)]
		public AutomationMeta Meta { get; set; }
	}

	[JsonObject("automation")]
	public partial class Automation
	{
		[JsonProperty("name", NullValueHandling = NullValueHandling.Ignore)]
		public string Name { get; set; }

		[JsonProperty("cdate", NullValueHandling = NullValueHandling.Ignore)]
		public DateTimeOffset? Cdate { get; set; }

		[JsonProperty("mdate", NullValueHandling = NullValueHandling.Ignore)]
		public DateTimeOffset? Mdate { get; set; }

		[JsonProperty("userid", NullValueHandling = NullValueHandling.Ignore)]
		public int Userid { get; set; }

		[JsonProperty("status", NullValueHandling = NullValueHandling.Ignore)]
		public int Status { get; set; }

		[JsonProperty("entered", NullValueHandling = NullValueHandling.Ignore)]
		public int Entered { get; set; }

		[JsonProperty("exited", NullValueHandling = NullValueHandling.Ignore)]
		public int Exited { get; set; }

		[JsonProperty("hidden", NullValueHandling = NullValueHandling.Ignore)]
		public int Hidden { get; set; }

		[JsonProperty("defaultscreenshot", NullValueHandling = NullValueHandling.Ignore)]
		public string Defaultscreenshot { get; set; }

		[JsonProperty("screenshot", NullValueHandling = NullValueHandling.Ignore)]
		public string Screenshot { get; set; }

		[JsonProperty("links", NullValueHandling = NullValueHandling.Ignore)]
		public AutomationLinks Links { get; set; }

		[JsonProperty("id", NullValueHandling = NullValueHandling.Ignore)]
		public int Id { get; set; }
	}

	[JsonObject("links")]
	public partial class AutomationLinks
	{
		[JsonProperty("campaigns", NullValueHandling = NullValueHandling.Ignore)]
		public string Campaigns { get; set; }

		[JsonProperty("contactGoals", NullValueHandling = NullValueHandling.Ignore)]
		public string ContactGoals { get; set; }

		[JsonProperty("contactAutomations", NullValueHandling = NullValueHandling.Ignore)]
		public string ContactAutomations { get; set; }

		[JsonProperty("blocks", NullValueHandling = NullValueHandling.Ignore)]
		public string Blocks { get; set; }

		[JsonProperty("goals", NullValueHandling = NullValueHandling.Ignore)]
		public string Goals { get; set; }

		[JsonProperty("sms", NullValueHandling = NullValueHandling.Ignore)]
		public string Sms { get; set; }

		[JsonProperty("sitemessages", NullValueHandling = NullValueHandling.Ignore)]
		public string Sitemessages { get; set; }
	}

	[JsonObject("meta")]
	public partial class AutomationMeta
	{
		[JsonProperty("total", NullValueHandling = NullValueHandling.Ignore)]
		public int Total { get; set; }

		[JsonProperty("starts", NullValueHandling = NullValueHandling.Ignore)]
		public AutomationStart[] Starts { get; set; }

		[JsonProperty("filtered", NullValueHandling = NullValueHandling.Ignore)]
		public bool Filtered { get; set; }

		[JsonProperty("smsLogs", NullValueHandling = NullValueHandling.Ignore)]
		public string[] SmsLogs { get; set; }
	}

	public partial class AutomationStart
	{
		[JsonProperty("id", NullValueHandling = NullValueHandling.Ignore)]
		public int Id { get; set; }

		[JsonProperty("series", NullValueHandling = NullValueHandling.Ignore)]
		public int Series { get; set; }

		[JsonProperty("type", NullValueHandling = NullValueHandling.Ignore)]
		public string Type { get; set; }
	}

	[JsonObject("meta")]
	public partial class Meta
	{
		[JsonProperty("total", NullValueHandling = NullValueHandling.Ignore)]
		public long Total { get; set; }

		[JsonProperty("page_input", NullValueHandling = NullValueHandling.Ignore)]
		public PageInput PageInput { get; set; }
	}

	[JsonObject("page_input")]
	public partial class PageInput
	{
		[JsonProperty("segmentid", NullValueHandling = NullValueHandling.Ignore)]
		public long Segmentid { get; set; }

		[JsonProperty("formid", NullValueHandling = NullValueHandling.Ignore)]
		public long Formid { get; set; }

		[JsonProperty("listid", NullValueHandling = NullValueHandling.Ignore)]
		public long Listid { get; set; }

		[JsonProperty("tagid", NullValueHandling = NullValueHandling.Ignore)]
		public long Tagid { get; set; }

		[JsonProperty("limit", NullValueHandling = NullValueHandling.Ignore)]
		public long Limit { get; set; }

		[JsonProperty("offset", NullValueHandling = NullValueHandling.Ignore)]
		public long Offset { get; set; }

		[JsonProperty("search", NullValueHandling = NullValueHandling.Ignore)]
		public string Search { get; set; }

		[JsonProperty("sort", NullValueHandling = NullValueHandling.Ignore)]
		public string Sort { get; set; }

		[JsonProperty("seriesid", NullValueHandling = NullValueHandling.Ignore)]
		public long Seriesid { get; set; }

		[JsonProperty("waitid", NullValueHandling = NullValueHandling.Ignore)]
		public long Waitid { get; set; }

		[JsonProperty("status", NullValueHandling = NullValueHandling.Ignore)]
		public long Status { get; set; }

		[JsonProperty("forceQuery", NullValueHandling = NullValueHandling.Ignore)]
		public long ForceQuery { get; set; }

		[JsonProperty("cacheid", NullValueHandling = NullValueHandling.Ignore)]
		public string Cacheid { get; set; }
	}

}

namespace Moco.ActiveCampaign.ApiWrapper.Entities.Contacts
{
	[JsonObject("contact")]
	public partial class ContactBasic
	{

		[JsonProperty("email", NullValueHandling = NullValueHandling.Ignore)]
		public string Email { get; set; }

		[JsonProperty("phone", NullValueHandling = NullValueHandling.Ignore)]
		public string Phone { get; set; }

		[JsonProperty("firstName", NullValueHandling = NullValueHandling.Ignore)]
		public string FirstName { get; set; }

		[JsonProperty("lastName", NullValueHandling = NullValueHandling.Ignore)]
		public string LastName { get; set; }

		[JsonProperty("orgid", NullValueHandling = NullValueHandling.Ignore)]
		public int Id { get; set; }
	}

	[JsonObject("contact")]
	public partial class ContactFull : ContactBasic
	{
		[JsonProperty("cdate", NullValueHandling = NullValueHandling.Ignore)]
		public DateTimeOffset Cdate { get; set; }

		[JsonProperty("segmentio_id", NullValueHandling = NullValueHandling.Ignore)]
		public string SegmentioId { get; set; }

		[JsonProperty("bounced_hard", NullValueHandling = NullValueHandling.Ignore)]
		public int BouncedHard { get; set; }

		[JsonProperty("bounced_soft", NullValueHandling = NullValueHandling.Ignore)]
		public int BouncedSoft { get; set; }

		[JsonProperty("bounced_date", NullValueHandling = NullValueHandling.Ignore)]
		public DateTime? BouncedDate { get; set; }

		[JsonProperty("ip", NullValueHandling = NullValueHandling.Ignore)]
		public long Ip { get; set; }

		[JsonProperty("ua", NullValueHandling = NullValueHandling.Ignore)]
		public string Ua { get; set; }

		[JsonProperty("hash", NullValueHandling = NullValueHandling.Ignore)]
		public string Hash { get; set; }

		[JsonProperty("socialdata_lastcheck", NullValueHandling = NullValueHandling.Ignore)]
		public DateTime? SocialdataLastcheck { get; set; }

		[JsonProperty("email_local", NullValueHandling = NullValueHandling.Ignore)]
		public string EmailLocal { get; set; }

		[JsonProperty("email_domain", NullValueHandling = NullValueHandling.Ignore)]
		public string EmailDomain { get; set; }

		[JsonProperty("sentcnt", NullValueHandling = NullValueHandling.Ignore)]
		public int Sentcnt { get; set; }

		[JsonProperty("rating_tstamp", NullValueHandling = NullValueHandling.Ignore)]
		public DateTime? RatingTstamp { get; set; }

		[JsonProperty("gravatar", NullValueHandling = NullValueHandling.Ignore)]
		public int Gravatar { get; set; }

		[JsonProperty("deleted", NullValueHandling = NullValueHandling.Ignore)]
		public int Deleted { get; set; }

		[JsonProperty("anonymized", NullValueHandling = NullValueHandling.Ignore)]
		public int Anonymized { get; set; }

		[JsonProperty("udate", NullValueHandling = NullValueHandling.Ignore)]
		public DateTimeOffset Udate { get; set; }

		[JsonProperty("deleted_at", NullValueHandling = NullValueHandling.Ignore)]
		public DateTime? DeletedAt { get; set; }

		[JsonProperty("created_utc_timestamp", NullValueHandling = NullValueHandling.Ignore)]
		public DateTimeOffset? CreatedUtcTimestamp { get; set; }

		[JsonProperty("updated_utc_timestamp", NullValueHandling = NullValueHandling.Ignore)]
		public DateTimeOffset? UpdatedUtcTimestamp { get; set; }

		[JsonProperty("links", NullValueHandling = NullValueHandling.Ignore)]
		public ContactLinks Links { get; set; }

		[JsonProperty("organization")]
		public string Organization { get; set; }
	}

	[JsonObject("links")]
	public partial class ContactLinks
	{
		[JsonProperty("bounceLogs", NullValueHandling = NullValueHandling.Ignore)]
		public string BounceLogs { get; set; }

		[JsonProperty("contactAutomations", NullValueHandling = NullValueHandling.Ignore)]
		public string ContactAutomations { get; set; }

		[JsonProperty("contactData", NullValueHandling = NullValueHandling.Ignore)]
		public string ContactData { get; set; }

		[JsonProperty("contactGoals", NullValueHandling = NullValueHandling.Ignore)]
		public string ContactGoals { get; set; }

		[JsonProperty("contactLists", NullValueHandling = NullValueHandling.Ignore)]
		public string ContactLists { get; set; }

		[JsonProperty("contactLogs", NullValueHandling = NullValueHandling.Ignore)]
		public string ContactLogs { get; set; }

		[JsonProperty("contactTags", NullValueHandling = NullValueHandling.Ignore)]
		public string ContactTags { get; set; }

		[JsonProperty("contactDeals", NullValueHandling = NullValueHandling.Ignore)]
		public string ContactDeals { get; set; }

		[JsonProperty("deals", NullValueHandling = NullValueHandling.Ignore)]
		public string Deals { get; set; }

		[JsonProperty("fieldValues", NullValueHandling = NullValueHandling.Ignore)]
		public string FieldValues { get; set; }

		[JsonProperty("geoIps", NullValueHandling = NullValueHandling.Ignore)]
		public string GeoIps { get; set; }

		[JsonProperty("notes", NullValueHandling = NullValueHandling.Ignore)]
		public string Notes { get; set; }

		[JsonProperty("organization", NullValueHandling = NullValueHandling.Ignore)]
		public string Organization { get; set; }

		[JsonProperty("plusAppend", NullValueHandling = NullValueHandling.Ignore)]
		public string PlusAppend { get; set; }

		[JsonProperty("trackingLogs", NullValueHandling = NullValueHandling.Ignore)]
		public string TrackingLogs { get; set; }

		[JsonProperty("scoreValues", NullValueHandling = NullValueHandling.Ignore)]
		public string ScoreValues { get; set; }
	}

	public partial class ContactCollection
	{
		[JsonProperty("scoreValues", NullValueHandling = NullValueHandling.Ignore)]
		public object[] ScoreValues { get; set; }

		[JsonProperty("contacts", NullValueHandling = NullValueHandling.Ignore)]
		public ContactFull[] Contacts { get; set; }

		[JsonProperty("meta", NullValueHandling = NullValueHandling.Ignore)]
		public Meta Meta { get; set; }
	}

	public partial class ContactAutomation
	{
		[JsonProperty("contact", NullValueHandling = NullValueHandling.Ignore)]
		public int Contact { get; set; }

		[JsonProperty("seriesid", NullValueHandling = NullValueHandling.Ignore)]
		public int Seriesid { get; set; }

		[JsonProperty("startid", NullValueHandling = NullValueHandling.Ignore)]
		public int Startid { get; set; }

		[JsonProperty("status", NullValueHandling = NullValueHandling.Ignore)]
		public int Status { get; set; }

		[JsonProperty("batchid")]
		public string Batchid { get; set; }

		[JsonProperty("adddate", NullValueHandling = NullValueHandling.Ignore)]
		public DateTimeOffset Adddate { get; set; }

		[JsonProperty("remdate")]
		public string Remdate { get; set; }

		[JsonProperty("timespan")]
		public string Timespan { get; set; }

		[JsonProperty("lastblock", NullValueHandling = NullValueHandling.Ignore)]
		public int Lastblock { get; set; }

		[JsonProperty("lastlogid", NullValueHandling = NullValueHandling.Ignore)]
		public int Lastlogid { get; set; }

		[JsonProperty("lastdate", NullValueHandling = NullValueHandling.Ignore)]
		public DateTimeOffset Lastdate { get; set; }

		[JsonProperty("completedElements", NullValueHandling = NullValueHandling.Ignore)]
		public int CompletedElements { get; set; }

		[JsonProperty("totalElements", NullValueHandling = NullValueHandling.Ignore)]
		public int TotalElements { get; set; }

		[JsonProperty("completed", NullValueHandling = NullValueHandling.Ignore)]
		public int Completed { get; set; }

		[JsonProperty("completeValue", NullValueHandling = NullValueHandling.Ignore)]
		public int CompleteValue { get; set; }

		[JsonProperty("links", NullValueHandling = NullValueHandling.Ignore)]
		public ContactAutomationLinks Links { get; set; }

		[JsonProperty("id", NullValueHandling = NullValueHandling.Ignore)]
		public int Id { get; set; }

		[JsonProperty("automation", NullValueHandling = NullValueHandling.Ignore)]
		public int AutomationId { get; set; }
	}

	public partial class ContactAutomationLinks
	{
		[JsonProperty("automation", NullValueHandling = NullValueHandling.Ignore)]
		public string Automation { get; set; }

		[JsonProperty("contact", NullValueHandling = NullValueHandling.Ignore)]
		public string Contact { get; set; }

		[JsonProperty("contactGoals", NullValueHandling = NullValueHandling.Ignore)]
		public string ContactGoals { get; set; }
	}

	[JsonObject("meta")]
	public partial class Meta
	{
		[JsonProperty("total", NullValueHandling = NullValueHandling.Ignore)]
		public long Total { get; set; }

		[JsonProperty("page_input", NullValueHandling = NullValueHandling.Ignore)]
		public PageInput PageInput { get; set; }
	}

	[JsonObject("page_input")]
	public partial class PageInput
	{
		[JsonProperty("segmentid", NullValueHandling = NullValueHandling.Ignore)]
		public long Segmentid { get; set; }

		[JsonProperty("formid", NullValueHandling = NullValueHandling.Ignore)]
		public long Formid { get; set; }

		[JsonProperty("listid", NullValueHandling = NullValueHandling.Ignore)]
		public long Listid { get; set; }

		[JsonProperty("tagid", NullValueHandling = NullValueHandling.Ignore)]
		public long Tagid { get; set; }

		[JsonProperty("limit", NullValueHandling = NullValueHandling.Ignore)]
		public long Limit { get; set; }

		[JsonProperty("offset", NullValueHandling = NullValueHandling.Ignore)]
		public long Offset { get; set; }

		[JsonProperty("search", NullValueHandling = NullValueHandling.Ignore)]
		public string Search { get; set; }

		[JsonProperty("sort", NullValueHandling = NullValueHandling.Ignore)]
		public string Sort { get; set; }

		[JsonProperty("seriesid", NullValueHandling = NullValueHandling.Ignore)]
		public long Seriesid { get; set; }

		[JsonProperty("waitid", NullValueHandling = NullValueHandling.Ignore)]
		public long Waitid { get; set; }

		[JsonProperty("status", NullValueHandling = NullValueHandling.Ignore)]
		public long Status { get; set; }

		[JsonProperty("forceQuery", NullValueHandling = NullValueHandling.Ignore)]
		public long ForceQuery { get; set; }

		[JsonProperty("cacheid", NullValueHandling = NullValueHandling.Ignore)]
		public string Cacheid { get; set; }
	}

}

namespace Moco.ActiveCampaign.ApiWrapper.Entities.Users
{
	[JsonObject("user")]
	public class User
	{
		[JsonProperty("username")]
		public string UserName { get; set; }

		[JsonProperty("email")]
		public string Email { get; set; }

		[JsonProperty("firstName")]
		public string FirstName { get; set; }

		[JsonProperty("lastName")]
		public string LastName { get; set; }

		[JsonProperty("group")]
		public string Group { get; set; }

		[JsonProperty("password")]
		public string Password { get; set; }
	}
}

namespace Moco.ActiveCampaign.ApiWrapper.Entities.Webhooks
{
	[JsonObject("webhook")]
	public class Webhook
	{
		[JsonProperty("name")]
		public string Name { get; set; }

		[JsonProperty("url")]
		public string Url { get; set; }

		[JsonProperty("events")]
		public List<string> Events { get; set; }

		[JsonProperty("sources")]
		public List<string> Sources { get; set; }

		[JsonProperty("listid")]
		public Int32 ListId { get; set; }

		public Webhook()
		{
			Events = new List<string>();
			Sources = new List<string>();
		}
	}
}

namespace Moco.ActiveCampaign.ApiWrapper.Entities
{

	public abstract class PlusJsonConverter : JsonConverter
	{

		public override bool CanWrite
		{
			get { return false; }
		}

		#region METHODS

		public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
		{
			throw new NotImplementedException();
		}

		#region PROTECTED

		protected bool JsonBool(JObject jObject, JToken jtoken, string propertyName, bool defaultValue = false)
		{
			bool returnValue = defaultValue;

			if (jObject.TryGetValue(propertyName, out jtoken) && null != jtoken && JTokenType.Boolean == jtoken.Type)
			{
				switch (jtoken.Type)
				{
					case JTokenType.Boolean:
						returnValue = (bool)jObject[propertyName];
						break;
					case JTokenType.Integer:
					case JTokenType.Bytes:
					case JTokenType.String:
						bool.TryParse(jObject[propertyName].ToString(), out returnValue);
						break;
				}
			}

			return returnValue;
		}

		protected long JsonLong(JObject jObject, JToken jtoken, string propertyName, long defaultValue = 0)
		{
			long returnValue = defaultValue;

			if (jObject.TryGetValue(propertyName, out jtoken) && null != jtoken)
			{
				switch (jtoken.Type)
				{
					case JTokenType.Float:
						returnValue = (long)jObject[propertyName];
						break;
					case JTokenType.Boolean:
					case JTokenType.Integer:
					case JTokenType.String:
						long.TryParse(jObject[propertyName].ToString(), out returnValue);
						break;
				}
			}

			return returnValue;
		}

		protected int JsonInt(JObject jObject, JToken jtoken, string propertyName, int defaultValue = 0)
		{
			int returnValue = defaultValue;

			if (jObject.TryGetValue(propertyName, out jtoken) && null != jtoken)
			{
				switch (jtoken.Type)
				{
					case JTokenType.Integer:
						returnValue = (int)jObject[propertyName];
						break;
					case JTokenType.Boolean:
					case JTokenType.Float:
					case JTokenType.String:
						int.TryParse(jObject[propertyName].ToString(), out returnValue);
						break;
				}
			}

			return returnValue;
		}

		protected string[] JsonStringArray(JObject jObject, JToken jtoken, string propertyName, string[] defaultValue)
		{
			string[] returnValue = defaultValue;

			if (jObject.TryGetValue(propertyName, out jtoken) && null != jtoken && JTokenType.Array == jtoken.Type)
			{
				List<string> items = new List<string>();
				var myItems = (JArray)jObject[propertyName];
				foreach (var eachItem in myItems.Children())
				{
					items.Add(JsonString(JObject.Parse(eachItem.ToString()), jtoken, propertyName, ""));
				}

				returnValue = items.ToArray();
			}

			return returnValue;
		}

		protected string JsonString(JObject jObject, JToken jtoken, string propertyName, string defaultValue = "")
		{
			string returnValue = defaultValue;

			if (jObject.TryGetValue(propertyName, out jtoken) && null != jtoken && JTokenType.String == jtoken.Type)
			{
				returnValue = (string)jObject[propertyName];
			}

			return returnValue;
		}

		protected DateTimeOffset? JsonDateTimeOffsetNullable(JObject jObject, JToken jtoken, string propertyName, DateTimeOffset? defaultValue = null)
		{
			DateTimeOffset? returnValue = defaultValue;

			if (jObject.TryGetValue(propertyName, out jtoken) && null != jtoken && JTokenType.Date == jtoken.Type)
			{
				returnValue = (DateTimeOffset)jObject[propertyName];
			}

			return returnValue;
		}

		protected DateTimeOffset JsonDateTimeOffset(JObject jObject, JToken jtoken, string propertyName, DateTimeOffset defaultValue)
		{
			DateTimeOffset returnValue = defaultValue;

			if (jObject.TryGetValue(propertyName, out jtoken) && null != jtoken && JTokenType.Date == jtoken.Type)
			{
				returnValue = (DateTimeOffset)jObject[propertyName];
			}

			return returnValue;
		}

		protected DateTime? JsonDateTimeNullable(JObject jObject, JToken jtoken, string propertyName, DateTime? defaultValue = null)
		{
			DateTime? returnValue = defaultValue;

			if (jObject.TryGetValue(propertyName, out jtoken) && null != jtoken && JTokenType.Date == jtoken.Type)
			{
				returnValue = (DateTime)jObject[propertyName];
			}

			return returnValue;
		}


		protected DateTime JsonDateTime(JObject jObject, JToken jtoken, string propertyName, DateTime defaultValue)
		{
			DateTime returnValue = defaultValue;

			if (jObject.TryGetValue(propertyName, out jtoken) && null != jtoken && JTokenType.Date == jtoken.Type)
			{
				returnValue = (DateTime)jObject[propertyName];
			}

			return returnValue;
		}

		protected Dictionary<string, string> JsonDictionaryOfStringAndString(JObject jObject, JToken jtoken, string propertyName, Dictionary<string, string> defaultValue)
		{
			Dictionary<string, string> returnValue = defaultValue;

			if (jObject.TryGetValue(propertyName, out jtoken) && jtoken.HasValues)
			{
				returnValue = jObject[propertyName].ToObject<Dictionary<string, string>>();
			}

			return returnValue;
		}

		protected List<string> JsonListOfStrings(JObject jObject, JToken jtoken, string propertyName, List<string> defaultValue)
		{
			List<string> returnValue = defaultValue;

			if (jObject.TryGetValue(propertyName, out jtoken) && jtoken.HasValues)
			{
				returnValue = jObject[propertyName].ToObject<List<string>>();
			}

			return returnValue;
		}

		#endregion

		#endregion

	}

	public class ActiveCampaignApiRequestErrorList
	{
		[JsonProperty("errors")]
		public IEnumerable<ActiveCampaignApiRequestError> Errors { get; set; }

		[JsonProperty("statusCode")]
		public HttpStatusCode StatusCode { get; set; }

		[JsonProperty("message")]
		public string Message { get; set; }

		public string RawJsnResult { get; set; }

		public List<string> Urls { get; set; }

		public List<string> Data { get; set; }
	}

	public class ActiveCampaignApiRequestError
	{
		[JsonProperty("title")]
		public string Title { get; set; }

		[JsonProperty("source")]
		public ActiveCampaignApiRequestErrorSource Source { get; set; }

		[JsonProperty("code")]
		public string Code { get; set; }

		[JsonProperty("detail")]
		public string Detail { get; set; }
	}

	public class ActiveCampaignApiRequestErrorSource
	{
		[JsonProperty("pointer")]
		public string Pointer { get; set; }
	}
	public class ActiveCampaignApiRequestException : Exception
	{
		public HttpStatusCode StatusCode { get; set; }

		public bool Duplicate { get; set; }

		public bool EcomOrderNotFound { get; set; }
		public ActiveCampaignApiRequestException()
		{

		}

		public ActiveCampaignApiRequestException(string message) : base(message)
		{

		}

		public ActiveCampaignApiRequestException(string message, Exception innerException) : base(message, innerException)
		{

		}
	}

	public class ActiveCampaignApiResponse
	{
		public bool IsSuccessfulResponseCode { get; set; }
		public string JsonResponse { get; set; }
		public HttpStatusCode StatusCode { get; set; }
	}
}

namespace Moco.ActiveCampaign.ApiWrapper.Interfaces
{
	public interface IGenericActiveCampaignService<T> where T : class
	{
		T Get(int id);

		T Create(T data);

		T Update(int id, T data);

		bool Delete(int id);
	}

	public interface IGenericResponse<T>
	{
		T Data { get; set; }
	}
}

namespace Moco.ActiveCampaign.ApiWrapper.Services.Automations
{
	public class AutomationService : ActiveCampaignServiceBase<AutomationInfo>
	{

		public AutomationService(string apiKey, string url, bool fullUrl) : base(apiKey, url, (fullUrl ? "" : "automations"))
		{

		}

		protected override AutomationInfo DeserializeObject(string jsonResponse)
		{
			var settings = new JsonSerializerSettings();
			settings.Converters.Add(new AutomationInfoConverter());
			AutomationInfo response = JsonConvert.DeserializeObject<AutomationInfo>(jsonResponse, settings);

			return response;
		}

		protected override IEnumerable<AutomationInfo> DeserializeObjectCollection(string jsonResponse)
		{
			var settings = new JsonSerializerSettings();
			settings.Converters.Add(new AutomationInfoConverter());
			Response<AutomationInfo> response = JsonConvert.DeserializeObject<Response<AutomationInfo>>(jsonResponse, settings);

			return response.Collection;
		}

		protected override string SerializeObject(AutomationInfo data)
		{
			Response<AutomationInfo> response = new Response<AutomationInfo>();
			response.Data = data;
			return JsonConvert.SerializeObject(response, new JsonSerializerSettings { DefaultValueHandling = DefaultValueHandling.Ignore });
		}

		public AutomationInfo GetAll()
		{
			return Get();
		}

		protected class Response<AutomationInfo> : IGenericResponse<AutomationInfo>
		{
			[JsonProperty("automation")]
			public AutomationInfo Data { get; set; }

			[JsonProperty("automations")]
			public IEnumerable<AutomationInfo> Collection { get; set; }
		}
	}

	public class AutomationInfoConverter : PlusJsonConverter
	{
		public override bool CanConvert(Type objectType)
		{
			return (objectType == typeof(AutomationInfo));
		}

		public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
		{
			AutomationInfo returnValue = null;


			JObject jObject = JObject.Load(reader);
			JToken jtoken = null;

			returnValue = JsonAutomationInfo(true, jObject, jtoken, "");

			return returnValue;
		}

		public AutomationInfo JsonAutomationInfo(bool root, JObject jObject, JToken jtoken, string propertyName)
		{
			AutomationInfo returnValue = null;

			if (root || (jObject.TryGetValue(propertyName, out jtoken) && null != jtoken && JTokenType.Object == jtoken.Type))
			{
				JObject jObjectNew = null;
				if (root)
				{
					jObjectNew = jObject;
				}
				else
				{
					jObjectNew = JObject.Parse(jtoken.ToString());
				}

				returnValue = new AutomationInfo()
				{
					Automations = JsonAutomationArray(jObjectNew, jtoken, "automations"),
					Meta = JsonMeta(false, jObjectNew, jtoken, "meta"),
				};
			}

			return returnValue;
		}

		protected AutomationMeta JsonMeta(bool root, JObject jObject, JToken jtoken, string propertyName)
		{
			AutomationMeta returnValue = null;

			if (root || (jObject.TryGetValue(propertyName, out jtoken) && null != jtoken && JTokenType.Object == jtoken.Type))
			{
				JObject jObjectNew = null;
				if (root)
				{
					jObjectNew = jObject;
				}
				else
				{
					jObjectNew = JObject.Parse(jtoken.ToString());
				}

				returnValue = new AutomationMeta()
				{
					Total = JsonInt(jObjectNew, jtoken, "total"),
					Filtered = JsonBool(jObjectNew, jtoken, "filtered"),
					SmsLogs = JsonStringArray(jObjectNew, jtoken, "smsLogs", new string[0]),
					Starts = JsonAutomationStartArray(jObjectNew, jtoken, "starts")
				};
			}

			return returnValue;
		}

		protected AutomationStart JsonAutomationStart(bool root, JObject jObject, JToken jtoken, string propertyName)
		{
			AutomationStart returnValue = null;

			if (jObject.TryGetValue(propertyName, out jtoken) && null != jtoken && JTokenType.Object == jtoken.Type)
			{
				JObject jObjectNew = null;
				if (root)
				{
					jObjectNew = jObject;
				}
				else
				{
					jObjectNew = JObject.Parse(jtoken.ToString());
				}

				returnValue = new AutomationStart()
				{
					Id = JsonInt(jObjectNew, jtoken, "id"),
					Series = JsonInt(jObjectNew, jtoken, "series"),
					Type = JsonString(jObjectNew, jtoken, "type", ""),
				};
			}

			return returnValue;
		}

		protected AutomationStart[] JsonAutomationStartArray(JObject jObject, JToken jtoken, string propertyName)
		{
			AutomationStart[] returnValue = null;

			if (jObject.TryGetValue(propertyName, out jtoken) && null != jtoken && JTokenType.Array == jtoken.Type)
			{
				List<AutomationStart> items = new List<AutomationStart>();
				var myItems = (JArray)jObject[propertyName];
				foreach (var eachItem in myItems.Children())
				{
					items.Add(JsonAutomationStart(false, JObject.Parse(eachItem.ToString()), jtoken, propertyName));
				}

				returnValue = items.ToArray();
			}

			return returnValue;
		}

		protected Automation[] JsonAutomationArray(JObject jObject, JToken jtoken, string propertyName)
		{
			Automation[] returnValue = null;

			if (jObject.TryGetValue(propertyName, out jtoken) && null != jtoken && JTokenType.Array == jtoken.Type)
			{
				List<Automation> items = new List<Automation>();
				var myItems = (JArray)jObject[propertyName];
				foreach (var eachItem in myItems.Children())
				{
					items.Add(JsonAutomation(true, JObject.Parse(eachItem.ToString()), jtoken, ""));
				}

				returnValue = items.ToArray();
			}

			return returnValue;
		}

		protected Automation JsonAutomation(bool root, JObject jObject, JToken jtoken, string propertyName)
		{
			Automation returnValue = null;

			if ((string.IsNullOrWhiteSpace(propertyName) || jObject.TryGetValue(propertyName, out jtoken) && null != jtoken) && JTokenType.Array == jtoken.Type)
			{
				JObject jObjectNew = null;
				if (root)
				{
					jObjectNew = jObject;
				}
				else
				{
					jObjectNew = JObject.Parse(jtoken.ToString());
				}

				returnValue = new Automation()
				{
					Id = JsonInt(jObjectNew, jtoken, "id"),
					Name = JsonString(jObjectNew, jtoken, "name"),
					Cdate = JsonDateTimeOffsetNullable(jObjectNew, jtoken, "cdate"),
					Mdate = JsonDateTimeOffsetNullable(jObjectNew, jtoken, "mdate"),
					Userid = JsonInt(jObjectNew, jtoken, "userid"),
					Status = JsonInt(jObjectNew, jtoken, "status"),
					Entered = JsonInt(jObjectNew, jtoken, "entered"),
					Exited = JsonInt(jObjectNew, jtoken, "exited"),
					Hidden = JsonInt(jObjectNew, jtoken, "hidden"),
					Defaultscreenshot = JsonString(jObjectNew, jtoken, "defaultscreenshot"),
					Screenshot = JsonString(jObjectNew, jtoken, "screenshot"),
					Links = JsonAutomationLinks(false, jObjectNew, jtoken, "links"),
				};

			}

			return returnValue;
		}

		protected AutomationLinks JsonAutomationLinks(bool root, JObject jObject, JToken jtoken, string propertyName)
		{
			AutomationLinks returnValue = null;

			if (jObject.TryGetValue(propertyName, out jtoken) && null != jtoken && JTokenType.Array == jtoken.Type)
			{
				JObject jObjectNew = null;
				if (root)
				{
					jObjectNew = jObject;
				}
				else
				{
					jObjectNew = JObject.Parse(jtoken.ToString());
				}

				returnValue = new AutomationLinks()
				{
					Sitemessages = JsonString(jObjectNew, jtoken, "sitemessages"),
					Sms = JsonString(jObjectNew, jtoken, "sms"),
					Goals = JsonString(jObjectNew, jtoken, "goals"),
					Blocks = JsonString(jObjectNew, jtoken, "blocks"),
					ContactAutomations = JsonString(jObjectNew, jtoken, "contactAutomations"),
					ContactGoals = JsonString(jObjectNew, jtoken, "contactGoals"),
					Campaigns = JsonString(jObjectNew, jtoken, "campaigns"),
				};

			}

			return returnValue;
		}

	}

}

namespace Moco.ActiveCampaign.ApiWrapper.Services.Contacts
{
	public class ContactService : ActiveCampaignServiceBase<ContactBasic>
	{

		public ContactService(string apiKey, string url) : base(apiKey, url, "contacts")
		{

		}

		protected override ContactBasic DeserializeObject(string jsonResponse)
		{
			return JsonConvert.DeserializeObject<Response<ContactFull>>(jsonResponse).Data;
		}

		protected override IEnumerable<ContactBasic> DeserializeObjectCollection(string jsonResponse)
		{
			var settings = new JsonSerializerSettings();
			settings.Converters.Add(new ContactFullConverter());
			Response<ContactFull> response = JsonConvert.DeserializeObject<Response<ContactFull>>(jsonResponse, settings);

			return response.Collection;
		}

		protected override string SerializeObject(ContactBasic data)
		{
			Response<ContactBasic> response = new Response<ContactBasic>();
			response.Data = data;
			return JsonConvert.SerializeObject(response, new JsonSerializerSettings { DefaultValueHandling = DefaultValueHandling.Ignore });
		}

		public IEnumerable<ContactBasic> GetAllContacts(int limit = 0, int offset = 0)
		{
			return GetAll(null, limit, offset);
		}

		public ContactBasic GetContact(int id)
		{
			return Get(id);
		}

		public ContactFull GetContactByEmail(string emailAddress)
		{
			ContactFull returnValue = null;

			List<ContactBasic> contacts = GetAll(new KeyValuePair<string, string>("email", emailAddress)).ToList();

			if (null != contacts && 0 != contacts.Count)
			{
				for (int i = 0; null == returnValue && i < contacts.Count; i++)
				{
					if (null != contacts[i] && contacts[i] is ContactFull)
					{
						returnValue = (ContactFull)contacts[i];
					}

				}
			}

			return returnValue;
		}

		public List<ContactAutomation> GetAllContactAutomations(ContactBasic contact, int limit = 0, int offset = 0)
		{
			List<ContactAutomation> returnValue = new List<ContactAutomation>();

			if (contact is ContactFull && null != ((ContactFull)contact).Links && !string.IsNullOrWhiteSpace(((ContactFull)contact).Links.ContactAutomations))
			{
				ContactAutomationService service = new ContactAutomationService(this._orignalApiKey, ((ContactFull)contact).Links.ContactAutomations, true);
				var items = service.GetAllContactAutomations(limit, offset);
				if (null != items)
				{
					returnValue = items.ToList();
				}
			}

			return returnValue;
		}

		public bool DeleteContactAutomation(ContactAutomation contactAutomation)
		{
			bool returnValue = false;

			ContactAutomationService service = new ContactAutomationService(this._orignalApiKey, this._orignalUrl, false);
			returnValue = service.Delete(contactAutomation.Id);

			return returnValue;
		}

		public List<ContactFull> GetContactsByEmailLike(string emailAddress)
		{
			List<ContactFull> returnValue = new List<ContactFull>();

			List<ContactBasic> contacts = GetAll(new KeyValuePair<string, string>("email_like", emailAddress)).ToList();

			if (null != contacts && 0 != contacts.Count)
			{
				for (int i = 0; i < contacts.Count; i++)
				{
					if (null != contacts[i] && contacts[i] is ContactFull)
					{
						returnValue.Add((ContactFull)contacts[i]);
					}

				}
			}

			return returnValue;
		}

		protected class Response<TF> : IGenericResponse<TF>
		{
			[JsonProperty("contact")]
			public TF Data { get; set; }

			[JsonProperty("contacts")]
			public IEnumerable<ContactFull> Collection { get; set; }
		}
	}

	public class ContactAutomationService : ActiveCampaignServiceBase<ContactAutomation>
	{

		public ContactAutomationService(string apiKey, string url, bool fullUrl) : base(apiKey, url, (fullUrl ? "" : "contactAutomations"))
		{

		}

		protected override ContactAutomation DeserializeObject(string jsonResponse)
		{
			return JsonConvert.DeserializeObject<Response<ContactAutomation>>(jsonResponse).Data;
		}

		protected override IEnumerable<ContactAutomation> DeserializeObjectCollection(string jsonResponse)
		{
			var settings = new JsonSerializerSettings();
			settings.Converters.Add(new ContactFullConverter());
			Response<ContactAutomation> response = JsonConvert.DeserializeObject<Response<ContactAutomation>>(jsonResponse, settings);

			return response.Collection;
		}

		protected override string SerializeObject(ContactAutomation data)
		{
			Response<ContactAutomation> response = new Response<ContactAutomation>();
			response.Data = data;
			return JsonConvert.SerializeObject(response, new JsonSerializerSettings { DefaultValueHandling = DefaultValueHandling.Ignore });
		}

		public IEnumerable<ContactAutomation> GetAllContactAutomations(int limit = 0, int offset = 0)
		{
			return GetAll(null, limit, offset);
		}

		protected class Response<TF> : IGenericResponse<TF>
		{
			[JsonProperty("contactAutomation")]
			public TF Data { get; set; }

			[JsonProperty("contactAutomations")]
			public IEnumerable<ContactAutomation> Collection { get; set; }
		}
	}

	public class ContactAutomationFullConverter : PlusJsonConverter
	{
		public override bool CanConvert(Type objectType)
		{
			return (objectType == typeof(ContactAutomation));
		}

		public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
		{
			ContactAutomation returnValue = null;


			JObject jObject = JObject.Load(reader);
			JToken jtoken = null;

			returnValue = JsonContactAutomation(true, jObject, jtoken, "");

			return returnValue;
		}

		public ContactAutomation JsonContactAutomation(bool root, JObject jObject, JToken jtoken, string propertyName)
		{
			ContactAutomation returnValue = null;

			if (root || (jObject.TryGetValue(propertyName, out jtoken) && null != jtoken && JTokenType.Object == jtoken.Type))
			{
				JObject jObjectNew = null;
				if (root)
				{
					jObjectNew = jObject;
				}
				else
				{
					jObjectNew = JObject.Parse(jtoken.ToString());
				}

				returnValue = new ContactAutomation()
				{
					Contact = JsonInt(jObjectNew, jtoken, "contact"),
					Seriesid = JsonInt(jObjectNew, jtoken, "seriesid"),
					Startid = JsonInt(jObjectNew, jtoken, "startid"),
					Status = JsonInt(jObjectNew, jtoken, "status"),
					Batchid = JsonString(jObjectNew, jtoken, "batchid"),
					Adddate = JsonDateTimeOffset(jObjectNew, jtoken, "adddate", DateTimeOffset.MinValue),
					Remdate = JsonString(jObjectNew, jtoken, "adddate"),
					Lastblock = JsonInt(jObjectNew, jtoken, "lastblock"),
					Lastlogid = JsonInt(jObjectNew, jtoken, "lastlogid"),
					CompletedElements = JsonInt(jObjectNew, jtoken, "completedElements"),
					TotalElements = JsonInt(jObjectNew, jtoken, "totalElements"),
					Completed = JsonInt(jObjectNew, jtoken, "completed"),
					CompleteValue = JsonInt(jObjectNew, jtoken, "completeValue"),
					Id = JsonInt(jObjectNew, jtoken, "id"),
					AutomationId = JsonInt(jObjectNew, jtoken, "automation"),
					Lastdate = JsonDateTimeOffset(jObjectNew, jtoken, "lastdate", DateTimeOffset.MinValue),
					Links = JsonContactLinks(false, jObjectNew, jtoken, "links"),
				};
			}


			return returnValue;
		}

		public ContactAutomationLinks JsonContactLinks(bool root, JObject jObject, JToken jtoken, string propertyName)
		{
			ContactAutomationLinks returnValue = null;

			if (root || (jObject.TryGetValue(propertyName, out jtoken) && null != jtoken && JTokenType.Object == jtoken.Type))
			{
				JObject jObjectNew = null;
				if (root)
				{
					jObjectNew = jObject;
				}
				else
				{
					jObjectNew = JObject.Parse(jtoken.ToString());
				}

				returnValue = new ContactAutomationLinks()
				{
					Automation = JsonString(jObjectNew, jtoken, "automation"),
					Contact = JsonString(jObjectNew, jtoken, "contact"),
					ContactGoals = JsonString(jObjectNew, jtoken, "contactGoals"),
				};
			}

			return returnValue;
		}

	}

	public class ContactFullConverter : PlusJsonConverter
	{
		public override bool CanConvert(Type objectType)
		{
			return (objectType == typeof(ContactFull));
		}

		public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
		{
			ContactFull returnValue = null;


			JObject jObject = JObject.Load(reader);
			JToken jtoken = null;

			returnValue = JsonContactFull(true, jObject, jtoken, "");

			return returnValue;
		}

		public ContactFull JsonContactFull(bool root, JObject jObject, JToken jtoken, string propertyName)
		{
			ContactFull returnValue = null;

			if (root || (jObject.TryGetValue(propertyName, out jtoken) && null != jtoken && JTokenType.Object == jtoken.Type))
			{
				JObject jObjectNew = null;
				if (root)
				{
					jObjectNew = jObject;
				}
				else
				{
					jObjectNew = JObject.Parse(jtoken.ToString());
				}

				returnValue = new ContactFull()
				{
					Email = JsonString(jObjectNew, jtoken, "email"),
					Phone = JsonString(jObjectNew, jtoken, "phone"),
					FirstName = JsonString(jObjectNew, jtoken, "firstName"),
					LastName = JsonString(jObjectNew, jtoken, "lastName"),
					Id = JsonInt(jObjectNew, jtoken, "orgid"),


					Cdate = JsonDateTimeOffset(jObjectNew, jtoken, "cdate", DateTimeOffset.MinValue),
					SegmentioId = JsonString(jObjectNew, jtoken, "segmentio_id"),
					BouncedHard = JsonInt(jObjectNew, jtoken, "bounced_hard"),
					BouncedSoft = JsonInt(jObjectNew, jtoken, "bounced_soft"),
					BouncedDate = JsonDateTimeNullable(jObjectNew, jtoken, "bounced_date"),
					Ip = JsonLong(jObjectNew, jtoken, "ip"),
					Ua = JsonString(jObjectNew, jtoken, "ua"),
					Hash = JsonString(jObjectNew, jtoken, "hash"),
					SocialdataLastcheck = JsonDateTimeNullable(jObjectNew, jtoken, "socialdata_lastcheck"),
					EmailLocal = JsonString(jObjectNew, jtoken, "email_local"),
					EmailDomain = JsonString(jObjectNew, jtoken, "email_domain"),
					Sentcnt = JsonInt(jObjectNew, jtoken, "sentcnt"),
					RatingTstamp = JsonDateTimeNullable(jObjectNew, jtoken, "rating_tstamp"),
					Gravatar = JsonInt(jObjectNew, jtoken, "gravatar"),
					Deleted = JsonInt(jObjectNew, jtoken, "deleted"),
					Anonymized = JsonInt(jObjectNew, jtoken, "anonymized"),
					Udate = JsonDateTimeOffset(jObjectNew, jtoken, "udate", DateTimeOffset.MinValue),
					DeletedAt = JsonDateTimeNullable(jObjectNew, jtoken, "deleted_at"),
					CreatedUtcTimestamp = JsonDateTimeOffsetNullable(jObjectNew, jtoken, "created_utc_timestamp"),
					UpdatedUtcTimestamp = JsonDateTimeOffsetNullable(jObjectNew, jtoken, "updated_utc_timestamp"),
					Links = JsonContactLinks(false, jObjectNew, jtoken, "links"),
					Organization = JsonString(jObjectNew, jtoken, "organization"),
				};
			}

			return returnValue;
		}

		public ContactLinks JsonContactLinks(bool root, JObject jObject, JToken jtoken, string propertyName)
		{
			ContactLinks returnValue = null;

			if (root || (jObject.TryGetValue(propertyName, out jtoken) && null != jtoken && JTokenType.Object == jtoken.Type))
			{
				JObject jObjectNew = null;
				if (root)
				{
					jObjectNew = jObject;
				}
				else
				{
					jObjectNew = JObject.Parse(jtoken.ToString());
				}

				returnValue = new ContactLinks()
				{
					BounceLogs = JsonString(jObjectNew, jtoken, "bounceLogs"),
					ContactAutomations = JsonString(jObjectNew, jtoken, "contactAutomations"),
					ContactData = JsonString(jObjectNew, jtoken, "contactData"),
					ContactGoals = JsonString(jObjectNew, jtoken, "contactGoals"),
					ContactLists = JsonString(jObjectNew, jtoken, "contactLists"),
					ContactLogs = JsonString(jObjectNew, jtoken, "contactLogs"),
					ContactTags = JsonString(jObjectNew, jtoken, "contactTags"),
					ContactDeals = JsonString(jObjectNew, jtoken, "contactDeals"),
					Deals = JsonString(jObjectNew, jtoken, "deals"),
					FieldValues = JsonString(jObjectNew, jtoken, "fieldValues"),
					GeoIps = JsonString(jObjectNew, jtoken, "geoIps"),
					Notes = JsonString(jObjectNew, jtoken, "notes"),
					Organization = JsonString(jObjectNew, jtoken, "organization"),
					PlusAppend = JsonString(jObjectNew, jtoken, "plusAppend"),
					TrackingLogs = JsonString(jObjectNew, jtoken, "trackingLogs"),
					ScoreValues = JsonString(jObjectNew, jtoken, "scoreValues"),
				};
			}

			return returnValue;
		}

	}

}

namespace Moco.ActiveCampaign.ApiWrapper.Services.DeepDataIntegrations
{
	public class ConnectionService : ActiveCampaignServiceBase<Connection>
	{
		public ConnectionService(string apiKey, string url) : base(apiKey, url, "connections")
		{

		}

		protected override Connection DeserializeObject(string jsonResponse)
		{
			return JsonConvert.DeserializeObject<Response<Connection>>(jsonResponse).Data;
		}

		protected override IEnumerable<Connection> DeserializeObjectCollection(string jsonResponse)
		{
			return JsonConvert.DeserializeObject<Response<Connection>>(jsonResponse).Collection;
		}

		protected override string SerializeObject(Connection data)
		{
			Response<Connection> response = new Response<Connection>();
			response.Data = data;
			return JsonConvert.SerializeObject(response, new JsonSerializerSettings { DefaultValueHandling = DefaultValueHandling.Ignore });
		}

		public IEnumerable<Connection> GetAllConnections(int limit = 0, int offset = 0)
		{
			return GetAll(null, limit, offset);
		}

		public Connection GetConnection(int id)
		{
			return Get(id);
		}

		public IEnumerable<Connection> GetConnectionByServiceName(string serviceName)
		{
			return GetAll(new KeyValuePair<string, string>("service", serviceName));
		}

		public IEnumerable<Connection> GetConnectionByExternalId(string externalId)
		{
			return GetAll(new KeyValuePair<string, string>("externalid", externalId));
		}

		protected class Response<TF> : IGenericResponse<TF>
		{
			[JsonProperty("connection")]
			public TF Data { get; set; }

			[JsonProperty("connections")]
			public IEnumerable<TF> Collection { get; set; }
		}
	}
	public class EcomCustomerService : ActiveCampaignServiceBase<EcomCustomer>
	{
		public EcomCustomerService(string apiKey, string url) : base(apiKey, url, "ecomCustomers")
		{

		}

		protected override EcomCustomer DeserializeObject(string jsonResponse)
		{
			return JsonConvert.DeserializeObject<Response<EcomCustomer>>(jsonResponse).Data;
		}

		protected override IEnumerable<EcomCustomer> DeserializeObjectCollection(string jsonResponse)
		{
			return JsonConvert.DeserializeObject<Response<EcomCustomer>>(jsonResponse).Collection;
		}

		protected override string SerializeObject(EcomCustomer data)
		{
			Response<EcomCustomer> response = new Response<EcomCustomer>();
			response.Data = data;
			return JsonConvert.SerializeObject(response, new JsonSerializerSettings { DefaultValueHandling = DefaultValueHandling.Ignore });
		}

		public IEnumerable<EcomCustomer> GetAllEcomCustomers()
		{
			return GetAll();
		}

		public IEnumerable<EcomCustomer> GetEcomCustomerByConnectionId(string connectionId)
		{
			return GetAll(new KeyValuePair<string, string>("connectionid", connectionId));
		}

		public IEnumerable<EcomCustomer> GetEcomCustomerByExternalId(string externalId)
		{
			return GetAll(new KeyValuePair<string, string>("externalid", externalId));
		}

		public IEnumerable<EcomCustomer> GetEcomCustomerByEmail(string email)
		{
			return GetAll(new KeyValuePair<string, string>("email", email));
		}

		protected class Response<TF> : IGenericResponse<TF>
		{
			[JsonProperty("ecomCustomer")]
			public TF Data { get; set; }

			[JsonProperty("ecomCustomers")]
			public IEnumerable<TF> Collection { get; set; }
		}

	}
	public class EcomOrderService : ActiveCampaignServiceBase<EcomOrderWrapper>
	{
		public EcomOrderService(string apiKey, string url) : base(apiKey, url, "ecomOrders")
		{

		}

		public IEnumerable<EcomOrderWrapper> GetAllEcomOrders()
		{
			return GetAll();
		}

		public IEnumerable<EcomOrderWrapper> GetEcomOrderByExternalCheckoutId(string externalCheckoutId)
		{
			return GetAll(new KeyValuePair<string, string>("externalcheckoutid", externalCheckoutId));
		}

		public IEnumerable<EcomOrderWrapper> GetEcomOrderByOrderid(int orderId)
		{
			return GetAll(new KeyValuePair<string, string>("externalid", orderId.ToString()));
		}

		protected override EcomOrderWrapper DeserializeObject(string jsonResponse)
		{
			var settings = new JsonSerializerSettings();
			settings.Converters.Add(new EcomOrderConverter());
			Response response = JsonConvert.DeserializeObject<Response>(jsonResponse, settings);
			EcomOrderWrapper wrapper = new EcomOrderWrapper();
			wrapper.EcomOrder = response.EcomOrder;
			wrapper.EcomOrders = response.EcomOrders;
			wrapper.EcomOrderProducts = response.EcomOrderProducts;
			return wrapper;
		}

		protected override string SerializeObject(EcomOrderWrapper data)
		{
			Response response = new Response();
			response.EcomOrder = data.EcomOrder;
			response.EcomOrders = data.EcomOrders;
			response.EcomOrderProducts = data.EcomOrderProducts;
			return JsonConvert.SerializeObject(response, new JsonSerializerSettings { DefaultValueHandling = DefaultValueHandling.Ignore });
		}

		protected override IEnumerable<EcomOrderWrapper> DeserializeObjectCollection(string jsonResponse)
		{
			var settings = new JsonSerializerSettings();
			settings.Converters.Add(new EcomOrderConverter());
			Response response = JsonConvert.DeserializeObject<Response>(jsonResponse, settings);
			EcomOrderWrapper wrapper = new EcomOrderWrapper();
			wrapper.EcomOrder = response.EcomOrder;
			wrapper.EcomOrders = response.EcomOrders;
			wrapper.EcomOrderProducts = response.EcomOrderProducts;
			List<EcomOrderWrapper> wrapperList = new List<EcomOrderWrapper>();
			wrapperList.Add(wrapper);
			return wrapperList;
		}

		protected class Response
		{
			[JsonProperty("ecomOrder")]
			public EcomOrder EcomOrder { get; set; }

			[JsonProperty("ecomOrders")]
			public IEnumerable<EcomOrder> EcomOrders { get; set; }

			[JsonProperty("ecomOrderProducts")]
			public IEnumerable<EcomOrderProduct> EcomOrderProducts { get; set; }
		}

		protected class EcomOrderConverter : JsonConverter
		{
			public override bool CanConvert(Type objectType)
			{
				return (objectType == typeof(EcomOrder));
			}

			public override bool CanWrite
			{
				get { return false; }
			}

			public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
			{
				JObject jObject = JObject.Load(reader);
				JToken jtoken;
				EcomOrder order = new EcomOrder();

				order.OrderDate = (DateTime)jObject["orderDate"];
				order.ExternalId = (string)jObject["externalid"];
				order.Email = (string)jObject["email"];
				order.Currency = (string)jObject["currency"];
				order.CustomerId = (int)jObject["customerid"];
				order.TotalPrice = (string)jObject["totalPrice"];
				order.TotalProducts = (string)jObject["totalProducts"];

				if (jObject.TryGetValue("orderProducts", out jtoken) && jtoken.HasValues)
				{
					order.OrderProductsResponse = jObject["orderProducts"].ToObject<List<string>>();
				}
				else
				{
					order.OrderProductsResponse = new List<string>();
				}

				order.Source = string.IsNullOrEmpty(jObject["source"].ToString()) ? 0 : (int)jObject["source"];
				order.Customer = (string)jObject["customer"];
				order.Id = (int)jObject["id"];

				if (jObject.TryGetValue("links", out jtoken) && jtoken.HasValues)
				{
					order.Links = jObject["links"].ToObject<Dictionary<string, string>>();
				}
				else
				{
					order.Links = new Dictionary<string, string>();
				}
				order.ConnectionId = (int)jObject["connectionid"];
				order.OrderNumber = (string)jObject["orderNumber"];
				order.OrderUrl = (string)jObject["orderUrl"];
				order.ShippingMethod = (string)jObject["shippingMethod"];
				order.ExternalCheckoutId = (string)jObject["externalcheckoutid"];
				order.ExternalCreatedDate = (DateTime)jObject["externalCreatedDate"];

				if (jObject.TryGetValue("externalUpdatedDate", out jtoken) && null != jtoken && JTokenType.Date == jtoken.Type)
				{
					order.ExternalUpdatedDate = (DateTime)jObject["externalUpdatedDate"];
				}

				if (jObject.TryGetValue("abandonedDate", out jtoken) && null != jtoken && JTokenType.Date == jtoken.Type)
				{
					order.AbandonedDate = (DateTime)jObject["abandonedDate"];
				}

				return order;
			}

			public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
			{
				throw new NotImplementedException();
			}
		}
	}
}

namespace Moco.ActiveCampaign.ApiWrapper.Services.Users
{
	public class UserService : ActiveCampaignServiceBase<User>
	{
		public UserService(string apiKey, string url) : base(apiKey, url, "users")
		{

		}

		protected override User DeserializeObject(string jsonResponse)
		{
			throw new NotImplementedException();
		}

		protected override IEnumerable<User> DeserializeObjectCollection(string jsonResponse)
		{
			throw new NotImplementedException();
		}

		protected override string SerializeObject(User data)
		{
			throw new NotImplementedException();
		}
	}
}

namespace Moco.ActiveCampaign.ApiWrapper.Services
{

	/// <summary>
	/// Base class for other services to inherit from. 
	/// This class handles the building of the url, the call to api, and validating the response is successful.
	/// </summary>
	public abstract class ActiveCampaignServiceBase<F> : IGenericActiveCampaignService<F> where F : class
	{
		protected List<string> _urls = new List<string>();
		protected List<string> _data = new List<string>();
		protected UriBuilder _uriBuilder;
		protected string _url;
		protected readonly string _orignalApiKey;
		protected readonly string _orignalUrl;
		protected readonly string _orignalApiUrlResourceEndpoint;

		public ActiveCampaignServiceBase(string apiKey, string url, string apiUrlResourceEndpoint = "")
		{
			_orignalUrl = url;
			_orignalApiKey = apiKey;
			_orignalApiUrlResourceEndpoint = apiUrlResourceEndpoint;
			_url = string.Format("{0}{1}?api_key={2}", url.TrimEnd('/') + "/", apiUrlResourceEndpoint, apiKey);
			_uriBuilder = new UriBuilder(_url);
		}

		/// <summary>
		/// [Overridable] - Entry point for calling the Active Campaign api
		/// </summary>
		/// <param name="httpMethod">GET,POST,PUT,DELETE</param>
		/// <param name="pathData">The id of the resource if needed </param>        /// 
		/// <param name="postPutData">Any class that implments the ISerializeSelf interface.</param>
		/// <returns>ActiveCampaignApiResponse object which contains the response information</returns>
		/// <exception>Throws ActiveCampaignApiRequestException when the response status code is not in the range 200-299</exception>
		protected virtual ActiveCampaignApiResponse CallApi(string httpMethod, int pathData = 0, F postPutData = null, string query = null)
		{
			_uriBuilder = new UriBuilder(_url);
			if (pathData > 0)
			{
				_uriBuilder.Path += "/" + pathData;
			}
			if (!string.IsNullOrWhiteSpace(query))
			{
				_uriBuilder.Query = query;
			}
			HttpWebResponse httpResponseMessage = GetResult(_uriBuilder.Uri, httpMethod, postPutData);
			ActiveCampaignApiResponse response = ConvertHttpResponseToApiResponse(httpResponseMessage);
			ValidateResponse(response);
			return response;
		}

		protected abstract string SerializeObject(F data);
		protected abstract F DeserializeObject(string jsonResponse);
		protected abstract IEnumerable<F> DeserializeObjectCollection(string jsonResponse);

		public F Get()
		{
			return DeserializeObject(CallApi("get").JsonResponse);
		}

		public F Get(int id)
		{
			if (id <= 0) return default(F);

			ActiveCampaignApiResponse response = CallApi("get", id);
			return DeserializeObject(response.JsonResponse);
		}

		protected IEnumerable<F> GetAll(KeyValuePair<string, string>? filter = null, int limit = 0, int offset = 0)
		{
			string query = null;
			_uriBuilder = new UriBuilder(_url);
			NameValueCollection queryString = System.Web.HttpUtility.ParseQueryString(_uriBuilder.Query);
			if (filter.HasValue)
			{
				queryString[string.Format("filters[{0}]", filter.Value.Key)] = filter.Value.Value;
			}

			if (0 < limit)
			{
				if (limit > 100)
				{
					limit = 100;
				}
				queryString["limit"] = limit.ToString();
			}

			if (0 < offset)
			{
				queryString["offset"] = offset.ToString();
			}
			query = queryString.ToString();

			ActiveCampaignApiResponse response = CallApi("get", 0, null, query);
			return DeserializeObjectCollection(response.JsonResponse);
		}

		public F Create(F data)
		{
			ActiveCampaignApiResponse response = CallApi("post", postPutData: data);
			return DeserializeObject(response.JsonResponse);
		}

		public F Update(int id, F data)
		{
			if (id <= 0) return default(F);

			ActiveCampaignApiResponse response = CallApi("put", id, data);
			return DeserializeObject(response.JsonResponse);
		}

		/// <summary>
		/// Delete an existing Active Campaign connection
		/// </summary>
		/// <param name="id">The Active Campaign id of the connection</param>
		/// <returns>false if id &lte 0 else true if api call is successful</returns>
		/// <exception>Throws ActiveCampaignApiRequestException when the response status code is not in the range 200-299</exception>
		public virtual bool Delete(int id)
		{
			if (id <= 0) return false;

			ActiveCampaignApiResponse response = CallApi("DELETE", id);
			return response.IsSuccessfulResponseCode;
		}

		/// <summary>
		/// Make the call to the api and return the reponse.
		/// </summary>
		/// <param name="apiUrl">Uri object containing the full api url</param>
		/// <param name="httpMethod">GET,POST,PUT,DELETE</param>
		/// <param name="data">Any class that implments the ISerializeSelf interface.</param>
		/// <returns>HttpResponseMessage containing the response data</returns>
		private HttpWebResponse GetResult(Uri apiUrl, string httpMethod, F data = null)
		{
			HttpWebResponse message = null;
			_urls.Add("[" + httpMethod + "]" + apiUrl.AbsoluteUri);
			_data.Add("[NOTHING]");
			WebRequest request = WebRequest.Create(apiUrl.AbsoluteUri);
			request.Method = httpMethod;
			request.ContentType = "application/json";

			try
			{
				if (httpMethod.Equals("post", StringComparison.InvariantCultureIgnoreCase) ||
					httpMethod.Equals("put", StringComparison.InvariantCultureIgnoreCase))
				{
					string serializedData = SerializeObject(data);
					_data[_data.Count - 1] = serializedData;
					byte[] byteArray = Encoding.UTF8.GetBytes(serializedData);
					request.ContentLength = byteArray.Length;
					Stream stream = request.GetRequestStream();
					stream.Write(byteArray, 0, byteArray.Length);
					stream.Close();
					message = (HttpWebResponse)request.GetResponse();
				}
				else if (httpMethod.Equals("get", StringComparison.InvariantCultureIgnoreCase) ||
						 httpMethod.Equals("delete", StringComparison.InvariantCultureIgnoreCase))
				{
					message = (HttpWebResponse)request.GetResponse();
				}
				else
				{
					throw new WebException(
						String.Format("HttpMethod: [{0}] is not allowed! Choose from GET,POST,PUT,DELETE",
							httpMethod));
				}
			}
			catch (WebException e)
			{
				message = (HttpWebResponse)e.Response;
			}

			return message;
		}

		/// <summary>
		/// Converts the HttpResponseMessage to an ActiveCampaignApiResponse object
		/// </summary>
		/// <param name="httpResponse">HttpResponseMessage object</param>
		/// <returns>ActiveCampaignApiResponse object</returns>
		private ActiveCampaignApiResponse ConvertHttpResponseToApiResponse(HttpWebResponse httpResponse)
		{
			ActiveCampaignApiResponse apiResponse = new ActiveCampaignApiResponse();
			apiResponse.IsSuccessfulResponseCode = httpResponse.StatusCode == HttpStatusCode.OK ||
												   httpResponse.StatusCode == HttpStatusCode.Created;

			apiResponse.JsonResponse = GetResponseData(httpResponse);
			apiResponse.StatusCode = httpResponse.StatusCode;
			return apiResponse;
		}

		private string GetResponseData(HttpWebResponse response)
		{
			string returnValue = string.Empty;

			Dictionary<string, string> keyValues = new Dictionary<string, string>
			{
				{ "placement", "A" }
			};
			try
			{
				using (Stream dataStream = response.GetResponseStream())
				{
					keyValues["placement"] = "B";
					if (null != dataStream)
					{
						using (StreamReader reader = new StreamReader(dataStream))
						{
							keyValues["placement"] = "C";
							returnValue = reader.ReadToEnd();
							keyValues["placement"] = "D";
							reader.Close();
						}
						keyValues["placement"] = "E";
						dataStream.Close();
						keyValues["placement"] = "F";
					}
				}
			}
			catch (Exception ex)
			{

				throw SetupException(ex, ex.Message, "GetResponseData", null, null, keyValues);
			}

			return returnValue;
		}

		/// <summary>
		/// Validates the reponse has a successful status code.
		/// Otherwise throws a new ActiveCampaignApiRequestException with the exception data
		/// </summary>
		/// <param name="response">ActiveCampaignApiResponse object</param>
		private void ValidateResponse(ActiveCampaignApiResponse response)
		{
			Dictionary<string, string> keyValues = new Dictionary<string, string>
			{
				{ "placement", "A" }
			};
			Exception myException = null;
			string methodName = "ValidateResponse";

			try
			{
				if (response.IsSuccessfulResponseCode) return;
				keyValues["placement"] = "B";

				if (string.IsNullOrEmpty(response.JsonResponse))
				{
					myException = SetupException(null, "Active Campaign StatusCode: " + response.StatusCode, methodName, response, null, keyValues);
				}
				else
				{
					keyValues["placement"] = "C";

					ActiveCampaignApiRequestErrorList error = JsonConvert.DeserializeObject<ActiveCampaignApiRequestErrorList>(response.JsonResponse);
					keyValues["placement"] = "D";
					myException = SetupException(null, error.Message, methodName, response, error, keyValues);
				}
			}
			catch (JsonReaderException ex)
			{
				myException = SetupException(ex, ex.Message, methodName, response, null, keyValues);
			}
			catch (Exception ex)
			{
				myException = SetupException(ex, ex.Message, methodName, response, null, keyValues);
			}

			if (null != myException)
			{
				throw myException;
			}
		}

		private Exception SetupException(Exception ex, string message, string methodName, ActiveCampaignApiResponse response, ActiveCampaignApiRequestErrorList errorList, Dictionary<string, string> keyValues)
		{
			ActiveCampaignApiRequestException returnValue = null;

			if (null == ex)
			{
				returnValue = new ActiveCampaignApiRequestException(message);
			}
			else
			{
				returnValue = new ActiveCampaignApiRequestException(message, ex);
				if (ex is JsonReaderException)
				{
					returnValue.Data.Add(methodName + "_JsonReaderException.LineNumber", ((JsonReaderException)ex).LineNumber);
					returnValue.Data.Add(methodName + "_JsonReaderException.Path", ((JsonReaderException)ex).Path);
					returnValue.Data.Add(methodName + "_JsonReaderException.LinePosition", ((JsonReaderException)ex).LinePosition);
				}
			}
			returnValue.EcomOrderNotFound = (!string.IsNullOrWhiteSpace(message) && message.ContainsIgnoreCase("No Result found for EcomOrder"));

			for (int i = 0; i < _urls.Count; i++)
			{
				returnValue.Data.Add(methodName + "[" + i + "]._urls", _urls[i]);
			}

			for (int i = 0; i < _data.Count; i++)
			{
				returnValue.Data.Add(methodName + "[" + i + "]._data", _data[i]);
			}

			if (null != response)
			{
				returnValue.Data.Add(methodName + ".response.StatusCode", response.StatusCode);
				returnValue.Data.Add(methodName + ".response.JsonResponse", response.JsonResponse);
				returnValue.Data.Add(methodName + ".response.IsSuccessfulResponseCode", response.IsSuccessfulResponseCode);
			}

			if (null != keyValues)
			{
				foreach (var eachKey in keyValues.Keys)
				{
					returnValue.Data.Add(methodName + "_" + eachKey, keyValues[eachKey]);
				}
			}

			if (null != errorList)
			{
				returnValue.StatusCode = errorList.StatusCode;

				returnValue.Data.Add(methodName + ".errorList.StatusCode", errorList.StatusCode);
				returnValue.Data.Add(methodName + ".errorList.RawJsnResult", errorList.RawJsnResult);
				returnValue.Data.Add(methodName + ".errorList.Message", errorList.Message);

				if (null != errorList.Errors)
				{
					var myErrors = errorList.Errors.ToList();
					for (int i = 0; i < myErrors.Count; i++)
					{
						if (null != myErrors[i])
						{
							returnValue.Duplicate = returnValue.Duplicate || (!string.IsNullOrWhiteSpace(myErrors[i].Code) && myErrors[i].Code.ContainsIgnoreCase("duplicate"));
							returnValue.Data.Add(methodName + ".errorList.Errors[" + i + "].Code", myErrors[i].Code);
							returnValue.Data.Add(methodName + ".errorList.Errors[" + i + "].Detail", myErrors[i].Detail);
							returnValue.Data.Add(methodName + ".errorList.Errors[" + i + "].Title", myErrors[i].Title);
							if (null != myErrors[i].Source)
							{
								returnValue.Data.Add(methodName + ".errorList.Errors[" + i + "].Source.Pointer", myErrors[i].Source.Pointer);
							}
						}
						returnValue.Data.Add(methodName + ".errorList.Errors", errorList.Errors);
					}
				}
			}

			return returnValue;
		}
	}
}
