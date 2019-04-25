using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AspDotNetStorefrontCore;

namespace AspDotNetStorefront.vetadm
{
    public partial class orderreceivedfaxes : AspDotNetStorefront.Admin.AdminPageBase
    {
        protected void Page_Init(object sender, EventArgs e)
        {
            Page.Title = "View Faxes";
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            loadGrids();
        }

        protected void loadGrids()
        {
            var data = PrescriptionToFax.GetUnopenedReceivedFaxOrders();

            grdOrdersReceivedUnopenedFaxes.DataSource = data;
            grdOrdersReceivedUnopenedFaxes.DataBind();
        }
    }
}
