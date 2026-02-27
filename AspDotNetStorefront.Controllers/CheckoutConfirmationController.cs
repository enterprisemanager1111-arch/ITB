// --------------------------------------------------------------------------------
// Copyright AspDotNetStorefront.com. All Rights Reserved.
// http://www.aspdotnetstorefront.com
// For details on this license please visit the product homepage at the URL above.
// THE ABOVE NOTICE MUST REMAIN INTACT. 
// --------------------------------------------------------------------------------
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using AspDotNetStorefront.Auth;
using AspDotNetStorefront.Checkout;
using AspDotNetStorefront.Filters;
using AspDotNetStorefront.Models;
using AspDotNetStorefront.Routing;
using AspDotNetStorefrontCore;
using AspDotNetStorefrontCore.Klaviyo;
using AspDotNetStorefrontGateways;
using Compunix.Integrations;
using Hvrx.DataAccess;

namespace AspDotNetStorefront.Controllers
{
    [Authorize]
    [SecureAccessFilter(forceHttps: true)]
    public class CheckoutConfirmationController : Controller
    {
        readonly ICheckoutAccountStatusProvider CheckoutAccountStatusProvider;
        readonly NoticeProvider NoticeProvider;
        readonly IPersistedCheckoutContextProvider PersistedCheckoutContextProvider;

        public CheckoutConfirmationController(
            ICheckoutAccountStatusProvider checkoutAccountStatusProvider,
            NoticeProvider noticeProvider,
            IPersistedCheckoutContextProvider persistedCheckoutContextProvider)
        {
            CheckoutAccountStatusProvider = checkoutAccountStatusProvider;
            NoticeProvider = noticeProvider;
            PersistedCheckoutContextProvider = persistedCheckoutContextProvider;
        }

        [PageTypeFilter(PageTypes.OrderConfirmation)]
        public ActionResult Confirmation(int orderNumber)
        {
			try
			{
				var customer = HttpContext.GetCustomer();
				var checkoutContext = PersistedCheckoutContextProvider.LoadCheckoutContext(customer);
				var order = new Order(orderNumber, customer.LocaleSetting);

				//Missing info
				if(customer.CustomerID == 0 || orderNumber == 0)
				{
					NoticeProvider.PushNotice(AppLogic.GetString("orderconfirmation.Invalid"), NoticeType.Failure);
					return RedirectToAction(ActionNames.Index, ControllerNames.Checkout);
				}

				//No such order
				if(order.IsEmpty)
				{
					NoticeProvider.PushNotice(AppLogic.GetString("orderconfirmation.aspx.19"), NoticeType.Failure);
					return RedirectToAction(ActionNames.Index, ControllerNames.Checkout);
				}

				//Wrong customer
				if(customer.CustomerID != order.CustomerID)
				{
					return RedirectToAction(ActionNames.Detail, ControllerNames.Topic, new { @name = "ordernotfound" });
				}

				if(customer.ThisCustomerSession["3DSecure.LookupResult"].Length > 0)
				{
					var sqlParams = new SqlParameter[]
					{
					new SqlParameter("@LookupResult", customer.ThisCustomerSession["3DSecure.LookupResult"]),
					new SqlParameter("@OrderNumber", orderNumber)
					};

					DB.ExecuteSQL("UPDATE Orders SET CardinalLookupResult = @LookupResult WHERE OrderNumber = @OrderNumber", sqlParams);
				}

				//Order cleanup
				if(!order.AlreadyConfirmed)
				{
					ViewBag.OrderAlreadyConfirmed = false; // Adding a variable to the viewbag so that xmlpackages can tell the order has not yet been confirmed
					var paymentMethod = AppLogic.CleanPaymentMethod(order.PaymentMethod);

					DB.ExecuteSQL("update Customer set OrderOptions=NULL, OrderNotes=NULL, FinalizationData=NULL where CustomerID=" + customer.CustomerID.ToString());

					//New order notification
					AppLogic.SendOrderEMail(customer, orderNumber, false, paymentMethod, true);
					TrackPlacedOrder(customer, order);

					//MC 5/1/2017: send RX fax authorizations if they exist
					List<PrescriptionToFax> prescriptionToFaxList = PrescriptionToFax.GetPrescriptionsToFax(orderNumber.ToString());
					if(prescriptionToFaxList.Count == 0)
					{
						using(var db = new EntityDataContext())
						{
							foreach(var item in order.CartItems)
							{
								if(Prescription.PrescriptionRequired(item.VariantID))
								{
									//ItemPetVet ipv = db.ItemPetVets.Where(x => x.ShoppingCartID == item.ShoppingCartRecordID).First();
									foreach(ItemPetVet ipv in db.ItemPetVets.Where(x => x.ShoppingCartID == item.ShoppingCartRecordID))
									{
										if(ipv.ContactType == "I want Heartland to contact my vet" || ipv.ContactType == "I have refills on file")
										{
											Pet pet = db.Pets.Where(x => x.Id == ipv.PetID).First();
											Vet vet = db.Vets.Where(x => x.Id == ipv.VetID).First();
											string Name = item.ProductName + " - " + item.VariantName;
											string ShippingAddress = order.ShippingAddress.m_Address1 + " " + order.ShippingAddress.m_City + " " + order.ShippingAddress.m_State + " " + order.ShippingAddress.m_Zip;

											if(!string.IsNullOrEmpty(vet.Fax))
											{
												string confirmationId = SendRXRequestToVet(orderNumber.ToString(), vet.Phone, vet.Fax, vet.VeterinarianName, customer.FullName(), Name, item.Quantity.ToString(), pet.PetName, pet.Species, pet.Medications, pet.Conditions, pet.Allergies, ShippingAddress, String.Format("{0:MM/dd/yyyy}", order.OrderDate), String.Format("{0:MM/dd/yyyy}", pet.DOB), pet.Weight.ToString(), ipv.ContactType);

												if(confirmationId != string.Empty)
													DB.ExecuteSQL("UPDATE Orders_ShoppingCart SET IsGift = " + confirmationId + " WHERE ShoppingCartRecId = " + item.ShoppingCartRecordID);
											}
											try
											{
												PrescriptionToFax.Insert(orderNumber.ToString(), vet.Id, vet.Phone, vet.Fax, vet.VeterinarianName, customer.CustomerID, customer.FullName(), Name, item.Quantity.ToString(), pet.Id, pet.PetName, pet.Species, pet.Medications, pet.Conditions, pet.Allergies, ShippingAddress, String.Format("{0:MM/dd/yyyy}", order.OrderDate), String.Format("{0:MM/dd/yyyy}", pet.DOB), pet.Weight.ToString());
												if(ipv.ContactType == "I have refills on file")
												{
													DB.ExecuteSQL("update PrescriptionToFax set StopFax = 1 where PrescriptionToFax.OrderNumber = " + orderNumber);
												}
												//PrescriptionToFax.ToggleSendFaxes(prescriptionToFaxId, enableFaxes: false);
											}
											catch(Exception firstEx)
											{
												//Trying to log random prescription to fax errors
												try
												{
													new ErrorMessage($"OrderNumber: {orderNumber.ToString()} + Error: {firstEx?.Message ?? ""} + InnerException: {firstEx.InnerException?.Message ?? ""} + StackTrace: + {firstEx.StackTrace ?? ""}");
												}
												catch
												{

												}
											}

										}
									}
								}
							}
						}
					}

					//Low inventory notification
					if(AppLogic.AppConfigBool("SendLowStockWarnings") && order.TransactionIsCaptured()) //If delayed capture, we'll check this when the order is captured
					{
						List<int> purchasedVariants = new List<int>();
						foreach(CartItem ci in order.CartItems)
						{
							purchasedVariants.Add(ci.VariantID);
						}
						AppLogic.LowInventoryWarning(purchasedVariants);
					}

					//Handle impersonation
					var impersonationValue = customer.ThisCustomerSession[AppLogic.ImpersonationSessionKey];
					ViewBag.ImpersonationAdminId = impersonationValue;//for datalayer
					if(!string.IsNullOrEmpty(impersonationValue))
					{
						int impersonatorId = 0;

						if(int.TryParse(impersonationValue, out impersonatorId))
						{
							var impersonator = new Customer(impersonatorId);
							var impersonationSql = "UPDATE Orders SET Notes = Notes + @ImpersonationNote WHERE OrderNumber = @OrderNumber";
							var impersonationSqlParams = new SqlParameter[]
							{
							new SqlParameter("@OrderNumber", orderNumber),
							new SqlParameter("@ImpersonationNote", string.Format(AppLogic.GetString("admin.order.ImpersonationNote"), impersonator.EMail))
							};

							DB.ExecuteSQL(impersonationSql, impersonationSqlParams);
							//customer.ThisCustomerSession.ClearVal(AppLogic.ImpersonationSessionKey);
						}
					}

					//Braintree cleanup
					if(order.PaymentGateway == Gateway.ro_GWBRAINTREE)
					{
						//Clear out some session values we don't need anymore
						customer.ThisCustomerSession.ClearVal(AppLogic.Braintree3dSecureKey);
						customer.ThisCustomerSession.ClearVal(AppLogic.BraintreeNonceKey);
						customer.ThisCustomerSession.ClearVal(AppLogic.BraintreePaymentMethod);
					}

					//AcceptJs cleanup
					if(order.PaymentGateway == Gateway.ro_GWACCEPTJS)
					{
						string paymentProfileId = customer.ThisCustomerSession[AppLogic.ProfileChargedId];
						if(!string.IsNullOrWhiteSpace(paymentProfileId))
						{
							Order.SetConfirmationPaymentProfile(orderNumber, paymentProfileId);							
						}
						customer.ThisCustomerSession.ClearVal(AppLogic.ProfileChargedId);
					}

					//Compunix - TaxJar Integration
					if(AppLogic.AppConfigBool("Compunix.TaxJar.Orders.Enabled")
						&& order.EMail.EqualsIgnoreCase(AppLogic.AppConfig("Compunix.TaxJar.TestMode.Email")))
					{
						TaxJar taxJar = new TaxJar();
						taxJar.CreateTaxJarOrder(order);
					}
					//Compunix - TaxJar Integration		
							
					//Make sure we don't do this again
					DB.ExecuteSQL("UPDATE Orders SET AlreadyConfirmed = 1 WHERE OrderNumber = @OrderNumber", new SqlParameter[] { new SqlParameter("@OrderNumber", orderNumber) });

					SendDataToAwinServer(order);
				}

				//Build the return model
				var body = string.Empty;
				var googleTrackingCode = new Topic("GoogleTrackingCode").Contents;
				var generalTrackingCode = new Topic("ConfirmationTracking").Contents;
				var showGeneralTrackingCode = !string.IsNullOrEmpty(generalTrackingCode)
					&& !order.AlreadyConfirmed;
				var showGoogleTrackingCode = AppLogic.AppConfigBool("IncludeGoogleTrackingCode")
					&& !order.AlreadyConfirmed;
				var showGoogleTrustedStores = AppLogic.AppConfigBool("GoogleTrustedStoreEnabled")
					&& !string.IsNullOrEmpty(AppLogic.AppConfig("GoogleTrustedStoreID"))
					&& !order.AlreadyConfirmed;

				var xmlPackage = AppLogic.AppConfig("XmlPackage.OrderConfirmationPage");

				if(string.IsNullOrEmpty(xmlPackage))
					xmlPackage = "page.orderconfirmation.xml.config";

				body = AppLogic.RunXmlPackage(xmlPackage, new Parser(), customer, customer.SkinID, String.Empty, "OrderNumber=" + orderNumber.ToString(), true, true);

				if(showGoogleTrackingCode)
				{
					if(!string.IsNullOrEmpty(googleTrackingCode))
						googleTrackingCode = googleTrackingCode
							.Replace("(!ORDERTOTAL!)", Localization.CurrencyStringForGatewayWithoutExchangeRate(order.Total()))
							.Replace("(!ORDERNUMBER!)", orderNumber.ToString())
							.Replace("(!CUSTOMERID!)", customer.CustomerID.ToString());
				}

				if(showGeneralTrackingCode)
					generalTrackingCode = generalTrackingCode
						.Replace("(!ORDERTOTAL!)", Localization.CurrencyStringForGatewayWithoutExchangeRate(order.Total()))
						.Replace("(!ORDERNUMBER!)", orderNumber.ToString())
						.Replace("(!CUSTOMERID!)", customer.CustomerID.ToString());

				var model = new OrderConfirmationViewModel(
					orderNumber: orderNumber,
					body: body,
					googleTrackingCode: googleTrackingCode,
					generalTrackingCode: generalTrackingCode,
					showGoogleTrackingCode: showGoogleTrackingCode,
					showGeneralTrackingCode: showGeneralTrackingCode,
					showGoogleTrustedStores: showGoogleTrustedStores,
					addPayPalExpressCheckoutScript: order.PaymentMethod == AppLogic.ro_PMPayPalExpress
						&& !order.AlreadyConfirmed,
					addBuySafeScript: AppLogic.GlobalConfigBool("BuySafe.Enabled")
						&& !string.IsNullOrEmpty(AppLogic.GlobalConfig("BuySafe.Hash"))
						&& !order.AlreadyConfirmed);

				//Get rid of old data - do this at the very end so we have all the info we need for order processing and building the model above
				ClearSensitiveOrderData(customer);

				if(!customer.IsRegistered || AppLogic.AppConfigBool("ForceSignoutOnOrderCompletion"))
					ClearCustomerSession(customer);

				return View(model);
			}
			catch(Exception ex)
			{
				SysLog.LogException(ex, MessageTypeEnum.GeneralException, MessageSeverityEnum.Error);
				throw;
			}
        }

		[HttpPost]
		public ActionResult GAPurchaseEvent(string data, int orderNumber)
		{
			const string sql = @"
				INSERT INTO gaEventLog (EventName, EventPayload, CustomerID, OrderNumber)
				VALUES ('purchase', @data, @customerId, @orderNumber);
			";

			if(!AppLogic.AppConfigBool("moco.checkoutconfirmation.gaeventdebug.enabled"))
			{
				return Content(string.Empty);
			}

			try
			{
				var customer = HttpContext.GetCustomer();
				
				DB.ExecuteSQL(sql, new SqlParameter[]
				{
					new SqlParameter("@data", HttpUtility.UrlDecode(data)),
					new SqlParameter("@customerId", customer.CustomerID),
					new SqlParameter("@orderNumber", orderNumber)
				});
			}
			catch(Exception e)
			{
				SysLog.LogException(e, MessageTypeEnum.DatabaseException, MessageSeverityEnum.Error);
			}

			return Content(string.Empty);
		}

		[HttpPost]
		public JsonResult GAPurchaseEventUpdate(string ordernumber, string llid)
		{
			if(!AppLogic.AppConfigBool("moco.checkoutconfirmation.gaeventdebug.enabled"))
				return Json(null);

			if(string.IsNullOrWhiteSpace(ordernumber))
				return Json(null);			

			try
			{
				var customer = HttpContext.GetCustomer();
				const string sql = "UPDATE gaEventLog SET LLSessionId = @llid WHERE OrderNumber = @orderNumber";
				DB.ExecuteSQL(sql, new SqlParameter[]
				{
					new SqlParameter("@orderNumber", ordernumber),					
					new SqlParameter("@llid", llid)
				});

				return Json(null);
			}
			catch(Exception e)
			{
				SysLog.LogException(e, MessageTypeEnum.DatabaseException, MessageSeverityEnum.Error);				
			}

			return Json(null);
		}


		private void SendDataToAwinServer(Order order)
        {
            try
            {
                // Check if _awin_awc cookie is present.
                var awCookie = Request.Cookies.Get("_awin_awc");

                decimal amount = Math.Round(order.Total(), 2);
                string currencyCode = AppLogic.AppConfig("Localization.StoreCurrency");
                int orderId = order.OrderNumber;
                string voucherCode = order?.GetCoupon()?.CouponCode ?? string.Empty;
                string awinId = AppLogic.AppConfig("hvrx.awin.merchantId");
                bool isTest = AppLogic.AppConfigBool("hvrx.awin.test.enabled");
                int isTestVal = isTest ? 1 : 0;
                string channel = null != awCookie ? "aw" : "na";
                string cksParam = null != awCookie ? awCookie.Value : string.Empty;

                //Build the s2s request URL.
                //If advertiser uses deduplication (last click), complete request generation must be embedded in If statement, if (awCookie) {var url .... response.Close();}
                var url = $"https://www.awin1.com/sread.php?tt=ss&tv=2&merchant={awinId}&amount={amount}&ch={channel}&cr={currencyCode}&ref={orderId}&parts=DEFAULT:{amount}&vc={voucherCode}&cks={cksParam}&testmode={isTestVal}";

                // Create a request for the URL.
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                // Add referer
                request.Referer = "https://www.heartlandvetsupply.com";
                // Get the response.
                WebResponse response = request.GetResponse();

                using (Stream dataStream = response.GetResponseStream())
                {
                    StreamReader reader = new StreamReader(dataStream);
                    string responseFromServer = reader.ReadToEnd();

                }
                response.Close();
            }
            catch(Exception e)
            {
                SysLog.LogException(e, MessageTypeEnum.GeneralException, MessageSeverityEnum.Error);
            }

        }

		void TrackPlacedOrder(Customer customer, Order order)
		{
			if(customer == null || order == null || order.OrderNumber <= 0)
				return;

			try
			{
				var categoryByProduct = GetPrimaryCategories(order.CartItems.Select(i => i.ProductID).Distinct());
				var currency = AppLogic.AppConfig("Localization.StoreCurrency") ?? string.Empty;
				var orderDateUtc = order.OrderDate.Kind == DateTimeKind.Utc
					? order.OrderDate
					: order.OrderDate.ToUniversalTime();
				var requestUrl = Request?.Url;
				var orderId = "ORD-" + order.OrderNumber;
				var orderNumber = order.OrderNumber;
				var orderTotal = order.Total();
				var subtotal = order.SubTotal();
				var tax = order.TaxTotal();
				var shipping = order.ShippingTotal();
				var paymentMethod = order.PaymentMethod ?? string.Empty;

				var lineItems = new List<Dictionary<string, object>>();
				foreach(var item in order.CartItems)
				{
					var productPath = requestUrl != null ? Url.Action(ActionNames.Detail, ControllerNames.Product, new { id = item.ProductID }) : null;
					var productUrl = requestUrl != null && !string.IsNullOrEmpty(productPath) ? new Uri(requestUrl, productPath).AbsoluteUri : string.Empty;
					var imageRelative = AppLogic.LookupProductImageByNumberAndColor(item.ProductID, order.SkinID, order.LocaleSetting, 1, "", "large");
					var imageUrl = requestUrl != null && !string.IsNullOrEmpty(imageRelative) ? new Uri(requestUrl, imageRelative).AbsoluteUri : string.Empty;
					lineItems.Add(new Dictionary<string, object>
					{
						{ "product_id", item.ProductID },
						{ "product_name", item.ProductName ?? string.Empty },
						{ "sku", item.SKU ?? string.Empty },
						{ "quantity", item.Quantity },
						{ "price", item.Price },
						{ "image_url", imageUrl },
						{ "product_url", productUrl }
					});
				}

				var items = order.CartItems
					.Select(item => new KlaviyoEventItem
					{
						ProductId = item.ProductID,
						VariantId = item.VariantID,
						ProductName = item.ProductName,
						Sku = item.SKU,
						Quantity = item.Quantity,
						UnitPrice = item.Price,
						LineTotal = item.Price * item.Quantity,
						Category = categoryByProduct.ContainsKey(item.ProductID)
							? categoryByProduct[item.ProductID]
							: string.Empty
					})
					.ToList();
				var normalizedProducts = KlaviyoPayloadNormalizer.NormalizeProducts(items, currency);
				var cartId = customer != null && customer.CustomerID > 0
					? string.Format("cust_{0}_{1}", customer.CustomerID, CartTypeEnum.ShoppingCart)
					: string.Format("order_{0}", order.OrderNumber);
				var billingAddress = BuildAddressPayload(order.BillingAddress);
				var shippingAddress = BuildAddressPayload(order.ShippingAddress);

				var klaviyo = new KlaviyoService();
				klaviyo.TrackEvent(new TrackEventRequest
				{
					MetricName = "HVS – Placed Order",
					Email = !string.IsNullOrWhiteSpace(order.EMail)
						? order.EMail
						: customer.EMail,
					FirstName = customer.FirstName,
					LastName = customer.LastName,
					ExternalId = customer.CustomerID > 0
						? customer.CustomerID.ToString()
						: null,
					PhoneNumber = customer.Phone,
					Time = orderDateUtc,
					Value = orderTotal,
					ValueCurrency = currency,
					UniqueId = "order_" + order.OrderNumber,
					EmailMarketingConsent = customer.OKToEMail,
					SmsMarketingConsent = null,
					ConsentTimestampUtc = orderDateUtc,
					ConsentSource = "checkout",
					ProfileProperties = KlaviyoProfileHelper.BuildProfilePropertiesFromCustomer(customer),
					Properties = new Dictionary<string, object>
					{
						{ "order_id", orderId },
						{ "order_number", orderNumber },
						{ "total", orderTotal },
						{ "subtotal", subtotal },
						{ "tax", tax },
						{ "shipping", shipping },
						{ "currency", currency },
						{ "payment_method", paymentMethod },
						{ "line_items", lineItems },
						{ "cart_id", cartId },
						{ "order_total", orderTotal },
						{ "order_date_utc", KlaviyoService.ToIso8601Utc(orderDateUtc) },
						{ "products", normalizedProducts },
						{ "items", normalizedProducts },
						{ "billing_address", billingAddress },
						{ "shipping_address", shippingAddress }
					}
				});

				try
				{
					klaviyo.IdentifyProfile(new IdentifyProfileRequest
					{
						Email = !string.IsNullOrWhiteSpace(order.EMail) ? order.EMail : customer.EMail,
						PhoneNumber = customer.Phone,
						ExternalId = customer.CustomerID > 0 ? customer.CustomerID.ToString() : null,
						FirstName = customer.FirstName,
						LastName = customer.LastName,
						Properties = KlaviyoProfileHelper.BuildProfilePropertiesFromCustomer(customer),
						EmailMarketingConsent = customer.OKToEMail,
						SmsMarketingConsent = null,
						ConsentTimestampUtc = orderDateUtc,
						ConsentSource = "checkout"
					});
				}
				catch
				{
					// Never block order confirmation due to analytics.
				}
			}
			catch
			{
				// Never block order confirmation due to analytics.
			}
		}

		Dictionary<int, string> GetPrimaryCategories(IEnumerable<int> productIds)
		{
			var ids = productIds
				.Where(id => id > 0)
				.Distinct()
				.ToList();

			var result = new Dictionary<int, string>();
			if(!ids.Any())
				return result;

			var parameters = ids
				.Select((id, index) => new SqlParameter("@p" + index, id))
				.ToArray();

			var inClause = string.Join(",", parameters.Select(p => p.ParameterName));
			var sql = @"
				;WITH categories AS (
					SELECT
						pc.ProductID,
						c.Name,
						ROW_NUMBER() OVER (PARTITION BY pc.ProductID ORDER BY c.ParentCategoryId DESC, c.CategoryID DESC) AS rn
					FROM ProductCategory pc
					JOIN Category c ON pc.CategoryID = c.CategoryID
					WHERE pc.ProductID IN (" + inClause + @")
						AND c.Published = 1
						AND c.Deleted = 0
				)
				SELECT ProductID, Name
				FROM categories
				WHERE rn = 1";

			using(var conn = new SqlConnection(DB.GetDBConn()))
			{
				conn.Open();
				using(var rs = DB.GetRS(sql, parameters, conn))
				{
					while(rs.Read())
					{
						var productId = DB.RSFieldInt(rs, "ProductID");
						var name = DB.RSField(rs, "Name");
						result[productId] = name;
					}
				}
			}

			return result;
		}

		static Dictionary<string, object> BuildAddressPayload(AddressInfo address)
		{
			return new Dictionary<string, object>
			{
				{ "first_name", address.m_FirstName ?? string.Empty },
				{ "last_name", address.m_LastName ?? string.Empty },
				{ "company", address.m_Company ?? string.Empty },
				{ "address1", address.m_Address1 ?? string.Empty },
				{ "address2", address.m_Address2 ?? string.Empty },
				{ "suite", address.m_Suite ?? string.Empty },
				{ "city", address.m_City ?? string.Empty },
				{ "state", address.m_State ?? string.Empty },
				{ "postal_code", address.m_Zip ?? string.Empty },
				{ "country", address.m_Country ?? string.Empty },
				{ "phone", address.m_Phone ?? string.Empty },
				{ "email", address.m_EMail ?? string.Empty }
			};
		}

        //This method is also in Gateway.cs file please update code there as well
        private string SendRXRequestToVet(string orderNumber, string phoneNumber, string faxNumber, string vetName, string ownerName, string rxName, string rxQuantity, string petName, string species, string otherRX, string conditions, string allergies, string ShippingAddress, string OrderDate, string DOB, string Weight, string fxType)
        {
            RxRequestFormApiData requestForm = AppLogic.CreateRXRequestFormApiData(vetName, orderNumber, phoneNumber, faxNumber, ownerName, rxName, rxQuantity, petName, species, otherRX, conditions, allergies, ShippingAddress, OrderDate, DOB, Weight);

            if (requestForm != null && !fxType.EqualsIgnoreCase("I have refills on file"))
            {
                return AppLogic.SrFax_Queue_Fax(requestForm);
            }

            return string.Empty;
        }

        //Citytech
        public void sendEmail(string FrmAddress, string Toaddres, string Mesage, string Custid, string Skinids, string ordernumber)
        {
            AppLogic.SendMail(subject: AppLogic.AppConfig("GotOrderEMailFrom"),
            body: Mesage,
            useHtml: true,
            fromAddress: FrmAddress,
            fromName: Customer.Current.Name,
            toAddress: Toaddres,
            toName: string.Empty,
            bccAddresses: string.Empty,
            server: AppLogic.MailServer());
        }

        public ActionResult GoogleTrustedStores(int orderNumber)
        {
            if (!AppLogic.AppConfigBool("GoogleTrustedStoreEnabled") || string.IsNullOrEmpty(AppLogic.AppConfig("GoogleTrustedStoreID")))
                return Content(string.Empty);

            var customer = HttpContext.GetCustomer();
            var order = new Order(orderNumber, customer.LocaleSetting);

            var productSearchStoreId = AppLogic.AppConfig("GoogleTrustedStoreProductSearchID");
            var country = AppLogic.AppConfig("GoogleTrustedStoreCountry");
            var language = AppLogic.AppConfig("GoogleTrustedStoreLanguage");

            var model = new GoogleTrustedStoresViewModel(
                orderNumber: orderNumber,
                domain: AppLogic.AppConfig("LiveServer"),
                email: !string.IsNullOrEmpty(customer.EMail)
                    ? customer.EMail
                    : "anonymous@anonymous.com",
                countryCode: AppLogic.GetCountryTwoLetterISOCode(order.ShippingAddress.m_Country),
                shipDate: (System.DateTime.Now.AddDays(AppLogic.AppConfigUSInt("GoogleTrustedStoreShippingLeadTime"))).ToString("yyyy-MM-dd"),
                deliveryDate: (System.DateTime.Now.AddDays(AppLogic.AppConfigUSInt("GoogleTrustedStoreDeliveryLeadTime"))).ToString("yyyy-MM-dd"),
                currency: AppLogic.AppConfig("Localization.StoreCurrency"),
                total: Math.Round(order.Total(), 2),
                discounts: Math.Round((order.SubTotal() - order.SubTotal()), 2),
                shippingTotal: Math.Round(order.ShippingTotal(), 2),
                taxTotal: Math.Round(order.TaxTotal(), 2),
                hasDigital: order.HasDownloadComponents(false)
                    ? "Y"
                    : "N",
                cartItems: order
                    .CartItems
                    .Select(ci => new GoogleTrustedStoresCartItemViewModel(productName: ci.ProductName,
                        productSearchId: string.Format("{0}-{1}-{2}-{3}", ci.ProductID, ci.VariantID, AppLogic.CleanSizeColorOption(ci.ChosenSize), AppLogic.CleanSizeColorOption(ci.ChosenColor)),
                        productSearchStoreId: productSearchStoreId,
                        country: country,
                        language: language,
                        price: Math.Round(ci.Price, 2),
                        quantity: ci.Quantity))
                    .ToList());

            return PartialView(ViewNames.GoogleTrustedStoresPartial, model);
        }

        public ActionResult BuySafeGuarantee(int orderNumber)
        {
            if (!AppLogic.GlobalConfigBool("BuySafe.Enabled") || string.IsNullOrEmpty(AppLogic.GlobalConfig("BuySafe.Hash")))
                return Content(string.Empty);


            var customer = HttpContext.GetCustomer();
            var order = new Order(orderNumber, customer.LocaleSetting);

            var model = new BuySafeGuaranteeViewModel(
                orderNumber: orderNumber,
                jsLocation: AppLogic.GlobalConfig("BuySafe.RollOverJSLocation"),
                hash: AppLogic.GlobalConfig("BuySafe.Hash"),
                email: order.EMail,
                total: order.Total());

            return PartialView(ViewNames.BuySafeGuaranteePartial, model);
        }

        void ClearSensitiveOrderData(Customer customer)
        {
            Address billingAddress = new Address();

            //Clear anything that should not be stored except for immediate usage:
            billingAddress.LoadByCustomer(customer.CustomerID, customer.PrimaryBillingAddressID, AddressTypes.Billing);
            billingAddress.PONumber = String.Empty;
            if (!customer.MasterShouldWeStoreCreditCardInfo)
            {
                billingAddress.ClearCCInfo();
            }
            billingAddress.UpdateDB();

            //Clear out the payment method so it isn't automatically set on the next checkout
            customer.UpdateCustomer(requestedPaymentMethod: string.Empty);

            //Clear session data
            PersistedCheckoutContextProvider.ClearCheckoutContext(customer);
            AppLogic.ClearCardExtraCodeInSession(customer);
        }

        void ClearCustomerSession(Customer customer)
        {
            if (AppLogic.AppConfigBool("SiteDisclaimerRequired"))
                HttpContext.Profile.SetPropertyValue("SiteDisclaimerAccepted", string.Empty);

            Session.Clear();
            Session.Abandon();

            Request
                .GetOwinContext()
                .Authentication
                .SignOut(AuthValues.CookiesAuthenticationType);

            customer.Logout();
        }

		public class GAPurchaseEventPayload
		{
			public string ordernumber { get; set; }
			public string llid { get; set; }
		}

	}
}
