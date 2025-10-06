// --------------------------------------------------------------------------------
// Copyright AspDotNetStorefront.com. All Rights Reserved.
// http://www.aspdotnetstorefront.com
// For details on this license please visit the product homepage at the URL above.
// THE ABOVE NOTICE MUST REMAIN INTACT. 
// --------------------------------------------------------------------------------
using System;
using System.Linq;
using Newtonsoft.Json.Linq;
using AspDotNetStorefrontControls;
using AspDotNetStorefrontCore;

namespace AspDotNetStorefrontAdmin
{
	public partial class Hvrx_CreateOrder : AspDotNetStorefront.Admin.AdminPageBase
	{
		int? CustomerId;

		protected override void OnInit(EventArgs e)
		{
			CustomerId = CommonLogic.QueryStringNativeInt("customerid") == 0
				? (int?)null
				: CommonLogic.QueryStringNativeInt("customerid");

			if(!CustomerId.HasValue || CustomerId.Value <= 0)
			{
				Response.Redirect("customers.aspx");
				return;
			}

			ViewState["impersonationCustomerId"] = CustomerId.Value;

			base.OnInit(e);
		}

		protected void Page_Load(object sender, EventArgs e)
		{
			if(!IsPostBack)
			{
				string ddlJsonData = new Topic("hvrxcreateorder").ContentsRAW;
				JArray items = JArray.Parse(ddlJsonData);

				foreach(JObject item in items)
				{
					ddlReferral.Items.Add(new System.Web.UI.WebControls.ListItem(
						item["Name"].ToString(),
						item["Id"].ToString()
					));
				}

				var sorted = ddlReferral.Items.Cast<System.Web.UI.WebControls.ListItem>()
				.OrderBy(i => i.Text)
				.ToList();

				ddlReferral.Items.Clear();
				ddlReferral.Items.AddRange(sorted.ToArray());
			}
		}

		protected void btnStartImpersonation_Click(object sender, EventArgs e)
		{
			try
			{
				int customerId = Convert.ToInt32(ViewState["impersonationCustomerId"]);
				Response.Redirect(string.Format("impersonationhandler.axd?customerId={0}", customerId));
				return;
			}
			catch
			{
				AlertMessageDisplay.PushAlertMessage(AppLogic.GetString("admin.createorder.error"), AlertMessage.AlertType.Error);				
			}			

			Response.Redirect("customers.aspx");
		}

	}
}
