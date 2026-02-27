// --------------------------------------------------------------------------------
// Copyright AspDotNetStorefront.com. All Rights Reserved.
// http://www.aspdotnetstorefront.com
// For details on this license please visit the product homepage at the URL above.
// THE ABOVE NOTICE MUST REMAIN INTACT. 
// --------------------------------------------------------------------------------
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using AspDotNetStorefront.Filters;
using AspDotNetStorefront.Models;
using AspDotNetStorefrontCore;
using AspDotNetStorefront.Routing;
using System.Linq;
using AspDotNetStorefrontCore.Klaviyo;

namespace AspDotNetStorefront.Controllers
{
	[CopyRouteDataValue("id", "ProductID")]     // Many legacy product XmlPackages expect the product ID to be in the "ProductID" request paramter
	public class ProductController : Controller
	{
		readonly NoticeProvider NoticeProvider;

		public ProductController(NoticeProvider noticeProvider)
		{
			NoticeProvider = noticeProvider;
		}

		[PageTypeFilter(PageTypes.Product)]
		public ActionResult Detail(int id, string searchEngineName, int? cartRecordId = null)
		{
			var product = new Product(id);
            
			// Make sure we should show the product
			if(product.ProductID == 0 
				|| !product.Published
				|| !product.IsMappedToStore())
				throw new HttpException(404, null);

			var outOfStockLevel = AppLogic.AppConfigNativeInt("HideProductsWithLessThanThisInventoryLevel");

			if(AppLogic.AppConfigBool("ProductPageOutOfStockRedirect")
				&& outOfStockLevel != -1)
			{
				if(AppLogic.DeterminePurchasableQuantity(product.ProductID,
					AppLogic.GetProductsDefaultVariantID(product.ProductID),
					AppLogic.ProductTracksInventoryBySizeAndColor(product.ProductID),
					"Product") < outOfStockLevel)
					throw new HttpException(404, null);
			}

			// 301 Redirect to the correct search engine name in the url if it is wrong
			if(!string.IsNullOrEmpty(product.SEName) 			
				&& !StringComparer.OrdinalIgnoreCase.Equals(searchEngineName, product.SEName))
			{
				var productLink = Url.BuildProductLink(id, product.SEName);

				var querystring = Request.QueryString.AllKeys
					.Where(k => k != null && !k.EqualsIgnoreCase("searchEngineName"))
					.Select(k => $"{HttpUtility.UrlEncode(k)}={HttpUtility.UrlEncode(Request.QueryString[k])}");

				var query = string.Join("&", querystring);

				// Add ? or & depending on whether productLink already has a query
				var separator = productLink.Contains("?") ? "&" : "?";

				return RedirectPermanent(string.IsNullOrEmpty(query)
					? productLink
					: $"{productLink}{separator}{query}");
			}

			// Set the xmlpackage
			var xmlpackageName = !string.IsNullOrEmpty(product.XmlPackage)
				? product.XmlPackage
				: AppLogic.ro_DefaultProductXmlPackage;

			// Kits always get the default kit xmlpackage
			if(product.IsAKit)
				xmlpackageName = "page.kitheader.xml.config";

			var customer = HttpContext.GetCustomer();

			// Get the context of where we've come from
			var sourceEntityInfo = GetSourceEntityInfo(product.ProductID, customer.LocaleSetting);

			// Save source entity info to the profile
			Profile["LastViewedEntityName"] = sourceEntityInfo.Type;
			Profile["LastViewedEntityInstanceID"] = sourceEntityInfo.Id.ToString();
			Profile["LastViewedEntityInstanceName"] = sourceEntityInfo.Name;

			if(!product.RequiresRegistration || customer.IsRegistered)
			{
				//Log views to generate dynamic related product results
				if(AppLogic.AppConfigBool("DynamicRelatedProducts.Enabled") && !AppLogic.UserAgentIsKnownBot())
					customer.LogProductView(product.ProductID);

				//Fire an event
				AppLogic.eventHandler("ViewProductPage").CallEvent("&ViewProductPage=true");

				// Fire Klaviyo "HVS – Viewed Product" with required properties: product_id, product_name, product_url, image_url, price, category, sku
				try
				{
					var variantId = AppLogic.GetDefaultProductVariant(product.ProductID);
					var variant = new ProductVariant(variantId);
					var categoryName = GetPrimaryCategoryName(product.ProductID);
					var currency = AppLogic.AppConfig("Localization.StoreCurrency");
					var productUrl = Request.Url != null ? Request.Url.GetLeftPart(UriPartial.Path) : string.Empty;
					var imageRelative = AppLogic.LookupProductImageByNumberAndColor(product.ProductID, customer.SkinID, customer.LocaleSetting, 1, "", "large");
					var imageUrl = !string.IsNullOrEmpty(imageRelative) && Request.Url != null
						? new Uri(Request.Url, imageRelative).AbsoluteUri
						: string.Empty;

					var item = new KlaviyoEventItem
					{
						ProductId = product.ProductID,
						VariantId = variant.VariantID,
						ProductName = XmlCommon.GetLocaleEntry(product.LocaleName, customer.LocaleSetting, true),
						Sku = product.SKU ?? string.Empty,
						Category = categoryName ?? string.Empty,
						UnitPrice = variant.SalePrice != 0 ? variant.SalePrice : variant.Price,
						Quantity = 1,
						LineTotal = variant.SalePrice != 0 ? variant.SalePrice : variant.Price
					};
					var normalizedProduct = KlaviyoPayloadNormalizer.NormalizeProduct(item, currency);

					var properties = new Dictionary<string, object>
					{
						{ "product", normalizedProduct },
						{ "products", new List<Dictionary<string, object>> { normalizedProduct } },
						{ "product_id", normalizedProduct["product_id"] },
						{ "variant_id", normalizedProduct["variant_id"] },
						{ "product_name", normalizedProduct["product_name"] },
						{ "sku", normalizedProduct["sku"] },
						{ "price", normalizedProduct["price"] },
						{ "category", normalizedProduct["category"] },
						{ "product_url", productUrl },
						{ "image_url", imageUrl }
					};

					var klaviyo = new KlaviyoService();
					klaviyo.TrackEvent(new TrackEventRequest
					{
						MetricName = "HVS – Viewed Product",
						Email = customer?.EMail,
						FirstName = customer?.FirstName,
						LastName = customer?.LastName,
						ExternalId = customer != null && customer.CustomerID > 0 ? customer.CustomerID.ToString() : null,
						AnonymousId = System.Web.HttpContext.Current?.Session?.SessionID,
						Time = DateTime.UtcNow,
						EmailMarketingConsent = customer?.OKToEMail,
						SmsMarketingConsent = null,
						ConsentTimestampUtc = DateTime.UtcNow,
						ConsentSource = "product_view",
						ProfileProperties = KlaviyoProfileHelper.BuildProfilePropertiesFromCustomer(customer),
						Properties = properties
					});
				}
				catch { /* never block the page on analytics */ }

				//Update Product looks(views count)
				DB.ExecuteSQL("update product set Looks=Looks+1 where ProductID = @ProductId", new SqlParameter[] { new SqlParameter("ProductId", product.ProductID) });
			}

			// Additional runtime parameters
			var runtimeParameters = string.Format("EntityName={0}&EntityID={1}", sourceEntityInfo.Type, sourceEntityInfo.Id);
			if(Request.Url.Query.Contains("cartrecid"))
				runtimeParameters += string.Format("&cartrecid={0}", CommonLogic.QueryStringUSInt("cartrecid"));

			// Add a showproduct runtime node
			runtimeParameters += "&showproduct=1";

			// Breadcrumb and meta tags
			var pageTitle = Breadcrumb.GetProductBreadcrumb(product.ProductID, product.LocaleName, sourceEntityInfo.Type, sourceEntityInfo.Id, customer);
			var pageContent = string.Empty;

			var metaTitle = XmlCommon.GetLocaleEntry(product.SETitle, customer.LocaleSetting, true);
			if(string.IsNullOrEmpty(metaTitle))
				metaTitle = Server.HtmlEncode(string.Format("{0} - {1}", AppLogic.AppConfig("StoreName"), product.LocaleName));

			var metaDescription = XmlCommon.GetLocaleEntry(product.SEDescription, customer.LocaleSetting, true);
			if(string.IsNullOrEmpty(metaDescription))
				metaDescription = Server.HtmlEncode(product.LocaleName);

			var metaKeywords = XmlCommon.GetLocaleEntry(product.SEKeywords, customer.LocaleSetting, true);
			if(string.IsNullOrEmpty(metaKeywords))
				metaKeywords = Server.HtmlEncode(product.LocaleName);

			var parser = new Parser();
           
                var xmlpackage = new XmlPackage(
                    packageName: xmlpackageName,
                    customer: customer,
                    additionalRuntimeParms: runtimeParameters,
                    htmlHelper: ControllerContext.GetHtmlHelper());

                pageContent = AppLogic.RunXmlPackage(xmlpackage, parser, customer, customer.SkinID, true, true);
           

            // Modified by JK / 8/10/2019 
            // Saving this code incase HVS wants button text enhancements when hidepriceuntilcart option is ON

            //If this is toggled on - modify the Add to Cart button text
            //if (product.HidePriceUntilCart)
            //{
            //    //var replStr = "Add to Cart for Price";
            //    var sr = StringResourceManager.GetStringResource(1, "en-US", "AppConfig.CartButtonPrompt");
            //    var findStr = sr.ConfigValue;
            //    sr = StringResourceManager.GetStringResource(1, "en-US", "AppConfig.CartButtonAddToCartForPricePrompt");
            //    var replStr = sr.ConfigValue;
            //    replStr = "Add to cart for MEMBER Pricing!";
            //    pageContent = pageContent.Replace(findStr, replStr);
            //}
            // Modified by JK / 8/10/2019 


            // Modified by JK / 8/10/2019 
            var pid = AppLogic.GetProductsDefaultVariantID(product.ProductID);
            var salesPrice = AppLogic.GetVariantSalePrice(pid);
            var memberPrice = AppLogic.GetMemberPrice(pid);
            if (salesPrice == 0 && memberPrice > 0)
            {
                var sr = StringResourceManager.GetStringResource(1, "en-US", "AppConfig.CartButtonPrompt");
                var findStr = sr.ConfigValue;

                
                sr = StringResourceManager.GetStringResource(1, "en-US", "AppConfig.CartButtonAddToCartForPricePrompt");
                var replStr = sr.ConfigValue;
                pageContent = pageContent.Replace(findStr, replStr);

                findStr = 
                    "<button type=\"submit\" class=\"btn btn-primary add-to-cart js-add-to-cart-button\">";
                replStr =
                    "<button type=\"submit\" class=\"btn btn-info add-to-cart js-add-to-cart-button\">";
                pageContent = pageContent.Replace(findStr, replStr);

                
            }
            // Modified by JK / 8/10/2019 


            if (!string.IsNullOrEmpty(xmlpackage.SectionTitle))
				pageTitle = xmlpackage.SectionTitle;

			if(!string.IsNullOrEmpty(xmlpackage.SETitle))
				metaTitle = xmlpackage.SETitle;

			if(!string.IsNullOrEmpty(xmlpackage.SEDescription))
				metaDescription = xmlpackage.SEDescription;

			if(xmlpackage.SEKeywords != string.Empty)
				metaKeywords = xmlpackage.SEKeywords;

			// Build the view model
			var productViewModel = new ProductViewModel
			{
				Id = product.ProductID,
				Name = XmlCommon.GetLocaleEntry(product.LocaleName, customer.LocaleSetting, true),
				MetaTitle = metaTitle,
				MetaDescription = metaDescription,
				MetaKeywords = metaKeywords,
				PageTitle = pageTitle,
				PageContent = pageContent,
				LoginRequired = product.RequiresRegistration && !customer.IsRegistered,
				IsAKit = product.IsAKit,
				XmlPackageName = xmlpackageName,
				CartRecordId = cartRecordId,
				SchemaProductUrl = string.Format("{0}://schema.org/Product", Request.Url.Scheme)
			};

			// Override the layout
			var layoutName = string.Empty;
			if(AppLogic.AppConfigBool("TemplateSwitching.Enabled"))
				layoutName = AppLogic.GetCurrentEntityTemplateName(sourceEntityInfo.Type, sourceEntityInfo.Id);

			// Kits use a separate view
			var viewName = product.IsAKit
				? ViewNames.KitDetail
				: ViewNames.Detail;

			return !string.IsNullOrEmpty(layoutName)
				? View(viewName, layoutName, productViewModel)
				: View(viewName, productViewModel);
		}

		[HttpGet]
		[ImportModelStateFromTempData]
		public ActionResult EmailProduct(int id)
		{
			var product = new Product(id);
			if(product.ProductID == 0 || !product.Published || product.Deleted)
				throw new HttpException(404, null);

			var customer = HttpContext.GetCustomer();

			if(product.RequiresRegistration && !customer.IsRegistered)
			{
				NoticeProvider.PushNotice(AppLogic.GetString("emailproduct.registrationrequired"), NoticeType.Warning);
				return RedirectToAction(ActionNames.SignIn, ControllerNames.Account);
			}

			var productImage = AppLogic.LookupImage(
				ID: product.ProductID,
				EntityOrObjectName: "Product",
				ImgSize: "medium",
				SkinID: customer.SkinID,
				LocaleSetting: customer.LocaleSetting);

			return View(new ProductEmailViewModel(productImage)
			{
				ProductId = product.ProductID
			});
		}

		[HttpPost]
		[ExportModelStateToTempData]
		public ActionResult EmailProduct(ProductEmailPostViewModel model)
		{
			var customer = HttpContext.GetCustomer();

			if(!ModelState.IsValid)
			{
				var productImage = AppLogic.LookupImage(
					ID: model.ProductId,
					EntityOrObjectName: "Product",
					ImgSize: "medium",
					SkinID: customer.SkinID,
					LocaleSetting: customer.LocaleSetting);

				return View(new ProductEmailViewModel(productImage)
				{
					ProductId = model.ProductId,
					To = model.To,
					From = model.From,
					Message = model.Message
				});
			}

			var product = new Product(model.ProductId);
			if(product.ProductID == 0 || !product.Published || product.Deleted)
				throw new HttpException(404, null);

			if(product.RequiresRegistration && !customer.IsRegistered)
			{
				NoticeProvider.PushNotice(AppLogic.GetString("emailproduct.registrationrequired"), NoticeType.Warning);
				return RedirectToAction(ActionNames.SignIn, ControllerNames.Account);
			}

			var from = AppLogic.AppConfig("ReceiptEMailFrom");
			var body = AppLogic.RunXmlPackage(
				XmlPackageName: "notification.emailproduct.xml.config",
				UseParser: null,
				ThisCustomer: customer,
				SkinID: customer.SkinID,
				RunTimeQuery: string.Empty,
				RunTimeParams: string.Format("message={0}&fromaddress={1}&ProductId={2}",
					Url.Encode(model.Message),
					Url.Encode(model.From),
					product.ProductID),
				ReplaceTokens: false,
				WriteExceptionMessage: false);

			AppLogic.SendMail(
				fromAddress: from,
				fromName: from,
				toAddress: model.To,
				toName: model.To,
				bccAddresses: string.Empty,
				replyToAddress: model.From,
				subject: string.Format("{0} - {1}", AppLogic.AppConfig("StoreName"), product.Name),
				useHtml: true,
				body: body,
				server: AppLogic.MailServer());

			NoticeProvider.PushNotice(AppLogic.GetString("emailproduct.success"), NoticeType.Success);

			return RedirectToAction(ActionNames.EmailProduct, new { id = product.ProductID });
		}


        
        //START -- JK Added 8/29/19 - ajax calls from Add To Cart Javascript in "product.TabbedUI.xml.config"
        public string VariantHasMemberPrice(string id)
        {
            var variantId = Convert.ToInt32(id);
            var memberPrice = AppLogic.GetMemberPrice(variantId);
            var res = memberPrice > 0 ? "T" : "F";
            var json = new JavaScriptSerializer().Serialize(res);
            return json;
        }
        public string GetAddToCartButtonPrompt(string hasMemberPrice)
        {
            var sr = StringResourceManager.GetStringResource(1, "en-US", hasMemberPrice == "F" ? "AppConfig.CartButtonPrompt" : "AppConfig.CartButtonAddToCartForPricePrompt");
            return new JavaScriptSerializer().Serialize(sr.ConfigValue);
        }
        //END -- JK Added 8/29/19 - ajax calls from Add To Cart Javascript in "product.TabbedUI.xml.config"


		EntityInfo GetSourceEntityInfo(int productId, string locale)
		{
			var sourceEntityType = Profile["LastViewedEntityName"] != null
				? Profile["LastViewedEntityName"].ToString()
				: string.Empty;

			var sourceEntityName = Profile["LastViewedEntityInstanceName"] != null
				? Profile["LastViewedEntityInstanceName"].ToString()
				: string.Empty;

			var sourceEntityIdString = Profile["LastViewedEntityInstanceID"] != null
				? Profile["LastViewedEntityInstanceID"].ToString()
				: string.Empty;

			int sourceEntityId;
			if(!int.TryParse(sourceEntityIdString, out sourceEntityId))
				sourceEntityId = 0;

			// validate that source entity id is actually valid for this product:
			if(sourceEntityId != 0)
			{
				var sqlParameters = new SqlParameter[] {
					new SqlParameter(
						"AllowEntityFiltering",
						AppLogic.GlobalConfigBool("AllowEntityFiltering")
							? 1
							: 0),
					new SqlParameter("StoreId", AppLogic.StoreID()),
					new SqlParameter("ProductId", productId),
					new SqlParameter("SourceEntityId", sourceEntityId),
					new SqlParameter("SourceEntityType", sourceEntityType)
				};

				var sql = @"select count(*) as N from productentity a with (nolock) 
					inner join (select distinct a.entityid, a.EntityType from productentity a with (nolock) 
						left join EntityStore b with (nolock) on a.EntityID = b.EntityID 
						where (@AllowEntityFiltering = 0 or StoreID = @StoreId)
					) b on a.EntityID = b.EntityID and a.EntityType=b.EntityType 
					where ProductID = @ProductId 
					and a.EntityID = @SourceEntityId 
					and a.EntityType = @SourceEntityType";

				if(DB.GetSqlN(sql, sqlParameters) == 0)
					sourceEntityId = 0;
			}

			if(sourceEntityId == 0)
			{
				//We had no entity context coming in, try to find an entity context for this product
				foreach(var entityType in new string[] { "Category", "Section", "Manufacturer" })
				{
					sourceEntityId = EntityHelper.GetProductsFirstEntity(productId, entityType);
					if(sourceEntityId > 0)
					{
						var entityHelper = AppLogic.LookupHelper(entityType, 0);
						var entityName = entityHelper.GetEntityName(sourceEntityId, locale);
						sourceEntityType = entityType;
						sourceEntityName = entityName;
						break;
					}
				}
			}

			return new EntityInfo(
				id: sourceEntityId,
				type: sourceEntityType,
				name: sourceEntityName);
		}

		class EntityInfo
		{
			public readonly int Id;
			public readonly string Type;
			public readonly string Name;

			public EntityInfo(int id, string type, string name)
			{
				Id = id;
				Type = type;
				Name = name;
			}
		}

		string GetPrimaryCategoryName(int productId)
		{
			string categoryName = null;
			using(var conn = new SqlConnection(DB.GetDBConn()))
			{
				conn.Open();
				using(var rs = DB.GetRS(
					"select top 1 c.Name " +
					"from ProductCategory pc " +
					"join Category c on pc.CategoryID = c.CategoryID " +
					"where pc.ProductID = @pid and c.Published = 1 and c.Deleted = 0 " +
					"order by c.ParentCategoryId desc, c.CategoryID desc",
					new SqlParameter[] { new SqlParameter("@pid", productId) },
					conn))
				{
					if(rs.Read())
						categoryName = DB.RSField(rs, "Name");
				}
			}
			return categoryName;
		}
	}
}
