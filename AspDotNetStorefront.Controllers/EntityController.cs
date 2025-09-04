// --------------------------------------------------------------------------------
// Copyright AspDotNetStorefront.com. All Rights Reserved.
// http://www.aspdotnetstorefront.com
// For details on this license please visit the product homepage at the URL above.
// THE ABOVE NOTICE MUST REMAIN INTACT. 
// --------------------------------------------------------------------------------
using System;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using AspDotNetStorefront.Filters;
using AspDotNetStorefront.Models;
using AspDotNetStorefrontCore;
using AspDotNetStorefront.Routing;
using System.Text;
using System.Data;

namespace AspDotNetStorefront.Controllers
{
	public class EntityController : Controller
	{
		[EntityPageTypeFilter]
		public ActionResult Detail(int id, string entityType, string searchEngineName, int? productTypeFilterId)
		{
			var normalizedEntityType = AppLogic.ro_SupportedEntities
				.Intersect(new[] { entityType }, StringComparer.OrdinalIgnoreCase)
				.FirstOrDefault();

			if(normalizedEntityType == null)
				throw new HttpException(404, string.Format("Unsupported entity type: {0}", entityType));

			var entity = new Entity(id, normalizedEntityType);
			var customer = ControllerContext.HttpContext.GetCustomer();

			//Make sure we've got a valid entity
			if(entity == null 
				|| entity.ID == 0
				|| entity.Published == false
				|| entity.Deleted == true)
				throw new HttpException(404, null);

			//Make sure that this entity is mapped to this store
			var store = new CachelessStore();
			store.StoreID = AppLogic.StoreID();
			var storeMapping = store.GetMapping(entity.EntityType, entity.ID);
			if(AppLogic.GlobalConfigBool("AllowEntityFiltering") == true && !storeMapping.IsMapped)
				throw new HttpException(404, null);

			//301 Redirect to the correct search engine name in the url if it is wrong
			if(!StringComparer.OrdinalIgnoreCase.Equals(searchEngineName, entity.SEName))
			{
				var entityLink = Url.BuildEntityLink(normalizedEntityType, id, entity.SEName);

				var querystring = Request.QueryString.AllKeys
					.Where(k => k != null && !k.EqualsIgnoreCase("searchEngineName"))
					.Select(k => $"{HttpUtility.UrlEncode(k)}={HttpUtility.UrlEncode(Request.QueryString[k])}");

				var query = string.Join("&", querystring);

				// Add ? or & depending on whether productLink already has a query
				var separator = entityLink.Contains("?") ? "&" : "?";

				return RedirectPermanent(string.IsNullOrEmpty(query)
					? entityLink
					: $"{entityLink}{separator}{query}");				
			}

			//Set last seen values on the profile
			HttpContext.Profile.SetPropertyValue("LastViewedEntityName", entity.EntityType);
			HttpContext.Profile.SetPropertyValue("LastViewedEntityInstanceID", entity.ID.ToString());
			HttpContext.Profile.SetPropertyValue("LastViewedEntityInstanceName", XmlCommon.GetLocaleEntry(entity.Name, customer.LocaleSetting, true));

			//Build up the runtime parameters for the xmlpackage
			var runtimeParameters = string.Format("EntityName={0}&EntityID={1}&ProductTypeFilterID={2}", 
				entity.EntityType, 
				entity.ID,
				productTypeFilterId ?? 0);

			var entityTypeSpecificRuntimeParamName = "CatID";
			if(entity.EntityType.Equals("manufacturer", StringComparison.InvariantCultureIgnoreCase))
				entityTypeSpecificRuntimeParamName = "ManID";
			else if(entity.EntityType.Equals("section", StringComparison.InvariantCultureIgnoreCase))
				entityTypeSpecificRuntimeParamName = "SecID";
			else if(entity.EntityType.Equals("distributor", StringComparison.InvariantCultureIgnoreCase))
				entityTypeSpecificRuntimeParamName = "DistID";
			else if(entity.EntityType.Equals("genre", StringComparison.InvariantCultureIgnoreCase))
				entityTypeSpecificRuntimeParamName = "GenreID";
			else if(entity.EntityType.Equals("vector", StringComparison.InvariantCultureIgnoreCase))
				entityTypeSpecificRuntimeParamName = "VectorID";
			else if(entity.EntityType.Equals("section", StringComparison.InvariantCultureIgnoreCase))
				entityTypeSpecificRuntimeParamName = "DistID";

			runtimeParameters += string.Format("&{0}={1}", entityTypeSpecificRuntimeParamName, entity.ID);

			//Get a default xmlpackage if we don't have one specified in the database
			var xmlPackageName = string.IsNullOrEmpty(entity.XmlPackage)
				? AppLogic.ro_DefaultEntityXmlPackage
				: entity.XmlPackage;

			//Setup Meta tags
			var metaTitle = XmlCommon.GetLocaleEntry(entity.SETitle, customer.LocaleSetting, true);
			if(string.IsNullOrEmpty(metaTitle))
				metaTitle = Security.HtmlEncode(string.Format("{0} - {1}", AppLogic.AppConfig("StoreName"), entity.LocaleName));

			var metaDescription = XmlCommon.GetLocaleEntry(entity.SEDescription, customer.LocaleSetting, true);
			if(string.IsNullOrEmpty(metaDescription))
				metaDescription = Security.HtmlEncode(entity.LocaleName);

			var metaKeywords = XmlCommon.GetLocaleEntry(entity.SEKeywords, customer.LocaleSetting, true);
			if(string.IsNullOrEmpty(metaKeywords))
				metaKeywords = Security.HtmlEncode(entity.LocaleName);

			//Setup the breadcrumb
			var pageTitle = Breadcrumb.GetEntityBreadcrumb(entity.ID, entity.LocaleName, entity.EntityType, customer);

			//Get the page content from the xmlpackage
			var pageContent = string.Empty;
			var xmlPackage = new XmlPackage(
				packageName: xmlPackageName,
				customer: customer,
				additionalRuntimeParms: runtimeParameters,
				htmlHelper: ControllerContext.GetHtmlHelper());

			var parser = new Parser();
			pageContent = AppLogic.RunXmlPackage(xmlPackage, parser, customer, customer.SkinID, true, true);
			//override the meta tags from the xmlpackage
			if(xmlPackage.SETitle != string.Empty)
				metaTitle = xmlPackage.SETitle;
			if(xmlPackage.SEDescription != string.Empty)
				metaDescription = xmlPackage.SEDescription;
			if(xmlPackage.SEKeywords != string.Empty)
				metaKeywords = xmlPackage.SEKeywords;
			if(xmlPackage.SectionTitle != string.Empty)
				pageTitle = xmlPackage.SectionTitle;

			var payPalAd = new PayPalAd(PayPalAd.TargetPage.Entity);
            var leftmenu=GetLeftMenu(id);
			//Build the view model
            var entityViewModel = new EntityViewModel
            {
                Name = XmlCommon.GetLocaleEntry(entity.Name, customer.LocaleSetting, true),
                MetaTitle = metaTitle,
                MetaDescription = metaDescription,
                MetaKeywords = metaKeywords,
                PageTitle = pageTitle,
                PageContent = pageContent,
                PayPalAd = payPalAd.Show ? payPalAd.ImageScript : string.Empty,
                XmlPackageName = xmlPackageName,
                leftmenu = leftmenu,
                CategoryId = entityType[0].ToString() + id.ToString()
            };

			AppLogic.eventHandler("ViewEntityPage").CallEvent("&ViewEntityPage=true");


			//Override the layout
			var layoutName = string.Empty;
			if(AppLogic.AppConfigBool("TemplateSwitching.Enabled"))
				layoutName = AppLogic.GetCurrentEntityTemplateName(entity.EntityType, entity.ID);

			if(!string.IsNullOrEmpty(layoutName))
				return View(ActionNames.Detail, layoutName, entityViewModel);
			else
				return View(entityViewModel);
		}

		public ActionResult Index(string entityType)
		{
			var normalizedEntityType = AppLogic.ro_SupportedEntities
				.Intersect(new[] { entityType }, StringComparer.OrdinalIgnoreCase)
				.FirstOrDefault();

			if(normalizedEntityType == null)
				throw new HttpException(404, string.Format("Unsupported entity type: {0}", entityType));

			var customer = ControllerContext.HttpContext.GetCustomer();
			var runtimeParameters = string.Format("entity={0}", normalizedEntityType);
			var xmlpackage = new XmlPackage("entitygridpage.xml.config", customer, customer.SkinID, string.Empty, runtimeParameters, string.Empty, true);
			var packageOutput = AppLogic.RunXmlPackage(xmlpackage, null, customer, customer.SkinID, true, false);

			var pageTitle = AppLogic.GetString(string.Format("AppConfig.{0}PromptPlural", normalizedEntityType),
					customer.SkinID,
					customer.LocaleSetting);

			if(!string.IsNullOrEmpty(xmlpackage.SectionTitle))
				pageTitle = xmlpackage.SectionTitle;

			var simplePageViewModel = new SimplePageViewModel
			{
				MetaTitle = xmlpackage.SETitle,
				MetaDescription = xmlpackage.SEDescription,
				MetaKeywords = xmlpackage.SEKeywords,
				PageTitle = pageTitle,
				PageContent = packageOutput,
			};
			return View(ViewNames.SimplePage, simplePageViewModel);
		}



        //by citytech 25/10/2016
        public string GetLeftMenu(int CategoryId)
        {
            StringBuilder sb = new StringBuilder();

            string Sqlid = @"select ManufacturerID,Name from Manufacturer nolock  where deleted=0 and published=1 order by Name";
            DataTable dt = new DataTable();
            using (System.Data.SqlClient.SqlConnection conn = new System.Data.SqlClient.SqlConnection(DB.GetDBConn()))
            {
                conn.Open();
                dt.Load(DB.GetRS(Sqlid, conn));
                conn.Close();
            }
            sb.Append("<div class=\"navHeader\">Browse Brands</div>");
            sb.Append("<div class=\"leftNav\" id=\"brands\">");
            sb.Append("<select onchange=\"self.location='showManufacturer.aspx?Manufacturerid=' + document.getElementById('ManufacturerSelectList')[document.getElementById('ManufacturerSelectList').selectedIndex].value\" style=\"font-size: 9px;\" size=\"1\" name=\"ManufacturerSelectList\" id=\"ManufacturerSelectList\">");
            sb.Append("<option value='0'>Brands</option>");
            foreach (DataRow dr in dt.Rows)
                sb.Append("<option value='" + dr["ManufacturerID"] + "'>" + dr["Name"] + "</option>");
            sb.Append("</select></div>");
            
            sb.Append("<div class=\"navHeader\">Browse Departments</div>");
            sb.Append("<div class=\"leftNav\" id=\"categories\">");
            sb.Append("<ul class=\"tame\">");
            sb.Append("<li class=\"tame\"><a href=\"c-10-all-products-a-z.aspx\">All Products A-Z</a></li>");
            sb.Append("<li class=\"tame\"><a href=\"c-148-equipment-supplies.aspx\">Equipment &amp; Supplies</a></li>");
            sb.Append("<li class=\"tame\"><a href=\"c-9-pharmacy-quick-find-a-z.aspx\">Pharmacy Quick Find A-Z</a></li>");
            sb.Append("<li class=\"tame\"><a href=\"c-136-seasonal-specials.aspx\">Seasonal Specials</a></li>");
            sb.Append("<li class=\"tame\"><a href=\"c-126-weekly-specials.aspx\">Weekly Specials</a></li>");
            sb.Append("<li class=\"tame\"><a href=\"c-131-cattle.aspx\">Cattle</a></li>");
            if (CategoryId == 11)
            {
                sb.Append("<li class=\"tame\"><a href=\"c-11-horses.aspx\" style=\"font-weight:bold\">Horses</a>");
                sb.Append("<ul class=\"tame\">");
                sb.Append(getCategory(CategoryId));
                sb.Append("</ul></li>");

                sb.Append("<li class=\"tame\"><a href=\"c-42-dogs.aspx\">Dogs</a></li>");
                sb.Append("<li class=\"tame\"><a href=\"c-70-cats.aspx\">Cats</a></li>");
            }
            else if (CategoryId == 42)
            {
                sb.Append("<li class=\"tame\"><a href=\"c-11-horses.aspx\">Horses</a>");

                sb.Append("<li class=\"tame\"><a href=\"c-42-dogs.aspx\" style=\"font-weight:bold\">Dogs</a>");
                sb.Append("<ul class=\"tame\">");
                sb.Append(getCategory(CategoryId));
                sb.Append("</ul></li>");
                sb.Append("<li class=\"tame\"><a href=\"c-70-cats.aspx\">Cats</a></li>");
            }

            else if (CategoryId == 70)
            {
                sb.Append("<li class=\"tame\"><a href=\"c-11-horses.aspx\">Horses</a>");
                sb.Append("<li class=\"tame\"><a href=\"c-42-dogs.aspx\">Dogs</a></li>");

                sb.Append("<li class=\"tame\"><a href=\"c-70-cats.aspx\"  style=\"font-weight:bold\">Cats</a>");
                sb.Append("<ul class=\"tame\">");
                sb.Append(getCategory(CategoryId));
                sb.Append("</ul></li>");
            }

            sb.Append("<li class=\"tame\"><a href=\"c-98-fish.aspx\">Fish</a></li>");
            sb.Append("<li class=\"tame\"><a href=\"c-99-human.aspx\">Human</a></li>");
            sb.Append("</ul>");

            sb.Append("</div>");
            return sb.ToString();
        }

        public string getCategory(int categoryId)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("select categoryid,");
            //sb.Append("'<li class=\"tame\">&nbsp;&nbsp;<span class=\"catMark\">&gt;&gt;</span>&nbsp; <a href=\"c-'+cast(categoryid as varchar)+'-'+cast (sename as nvarchar)+'.aspx''\">'+Name+'</a></li>' as html");
            sb.Append("'<li class=\"tame\">&nbsp;&nbsp;<span class=\"catMark\">&gt;&gt;</span>&nbsp; <a href=\"c-'+cast(categoryid as varchar)+'-'+cast (sename as nvarchar)+'.aspx'+'\">'+Name+'");
            sb.Append("</a></li>' as html");
            sb.Append(", SEName from category nolock where parentcategoryid=" + categoryId + "");
            sb.Append("and deleted=0 and published=1");
            sb.Append("order by Name");
            DataTable dt = new DataTable();
            using (System.Data.SqlClient.SqlConnection conn = new System.Data.SqlClient.SqlConnection(DB.GetDBConn()))
            {
                string str = sb.ToString();
                conn.Open();
                dt.Load(DB.GetRS(str, conn));
                conn.Close();
            }
            sb.Clear();
            foreach (DataRow dr in dt.Rows)
                sb.Append(dr["html"]);
            return sb.ToString();
        }
       //by citytech 25/10/2016
       
    }
}
