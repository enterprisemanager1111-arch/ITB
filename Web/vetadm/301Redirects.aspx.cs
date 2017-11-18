/****************************************************************************
 * 
 *  Permission to use, copy, modify, distribute and sell this software (or 
 *  code file) and its documentation for any purpose is STRICTLY PROHIBITED. 
 *  This file is provided "as is" without expressed or implied warranty.
 *  
 * **************************************************************************
 *
 *  Copyright(c) 2009 Compunix, LLC. 
 *  Please visit http://www.compunix.us for licensing information.
 *   
 *  THE ABOVE NOTICE MUST REMAIN INTACT.
 * 
 * **************************************************************************/

using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using AspDotNetStorefrontCore;
using System.Data.SqlClient;


namespace AspDotNetStorefrontAdmin
{
    public partial class Redirect : AspDotNetStorefront.Admin.AdminPageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string requestedURL = HttpContext.Current.Request.Url.ToString().ToLowerInvariant();

                if (requestedURL.Contains("301redirects.aspx") && !requestedURL.Contains("aspxerrorpath") && !requestedURL.Contains("?404;"))
                {
                    this.ValidateUser();
                    this.LoadExistingMappings();
                }
                else
                {
                    this.DoRedirect();
                }
            }

            this.Page.Title = "301 Redirect";
        }
        private void LoadExistingMappings()
        {
            //create table if not there
            DB.ExecuteSQL(@"                
                if not exists (select * From sysobjects where id = object_id('Redirects301') and type = 'u') 
                begin	
	                CREATE TABLE [Redirects301](
	                    [Iden] [int] IDENTITY(1,1) NOT NULL,
	                    [RequestedURL] [nvarchar](250) NOT NULL,
	                    [ResolvedURL] [nvarchar](250) NOT NULL,
                     CONSTRAINT [PK_Redirects301] PRIMARY KEY CLUSTERED 
                    (
	                    [Iden] ASC
                    )WITH (PAD_INDEX  = OFF, IGNORE_DUP_KEY = OFF) ON [PRIMARY]
                    ) ON [PRIMARY]
                end
                ");

            using (SqlConnection con = new SqlConnection(DB.GetDBConn()))
            {
                con.Open();
                using (System.Data.IDataReader rs = DB.GetRS("SELECT * FROM Redirects301 WITH (NOLOCK)", con))
                {
                    while (rs.Read())
                    {
                        this.gvMain.DataSource = rs;
                        this.gvMain.DataBind();
                    }
                }
            }
        }

        private void DoRedirect()
        {
            string resolvedTo = "default.aspx";
            string requestedURL = HttpContext.Current.Request.Url.ToString().ToLowerInvariant().Replace(":80", "").Replace(":443", "");
            string thisSite = requestedURL.Substring(0, requestedURL.ToLowerInvariant().IndexOf("301redirect.aspx"));

            if (requestedURL.Substring(requestedURL.LastIndexOf("/")).Trim('/').Contains("."))
            {
                requestedURL = requestedURL.Substring(requestedURL.LastIndexOf("/")).Trim('/');
            }
            else
            {
                requestedURL = requestedURL.Substring(requestedURL.LastIndexOf(thisSite) + thisSite.Length).Trim('/');
            }

            //IDataReader dr = DB.GetRS("SELECT ResolvedURL FROM Redirects301 WITH (NOLOCK) WHERE RequestedURL=" + DB.SQuote(requestedURL));

            using (SqlConnection con = new SqlConnection(DB.GetDBConn()))
            {
                con.Open();
                using (System.Data.IDataReader rs = DB.GetRS("SELECT ResolvedURL FROM Redirects301 WITH (NOLOCK) WHERE RequestedURL=" + DB.SQuote(requestedURL) + "", con))
                {
                    while (rs.Read())
                    {
                        resolvedTo = DB.RSField(rs, "ResolvedURL");
                    }
                }
            }


            //if (dr.Read())
            //{
            //resolvedTo = DB.RSField(dr, "ResolvedURL");
            //}
            //dr.Close();
            //dr.Dispose();

            Response.Clear();
            HttpContext.Current.Response.Write("<html><head><title>Object Moved</title></head><body><b>Object moved to <a href=\"" + resolvedTo + "\">HERE</a></b></body></html>");
            Response.Status = "301 Moved Permanently";
            Response.AddHeader("Location", thisSite + resolvedTo);
            HttpContext.Current.Response.End();
        }

        protected void gvMain_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            this.ValidateUser();
            if (e.CommandName == "DeleteItem")
            {
                DB.ExecuteSQL("DELETE FROM Redirects301 WHERE Iden=" + e.CommandArgument.ToString());

                this.LoadExistingMappings();
            }
        }
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            this.ValidateUser();

            string from = txtRequestURL.Text; //txtRequestURL.Text.Trim();
            string to = txtResolveURL.Text.Trim().ToLowerInvariant();

            DB.ExecuteSQL("INSERT INTO Redirects301(RequestedURL,ResolvedURL) VALUES(" + DB.SQuote(from) + "," + DB.SQuote(to) + ")");

            this.LoadExistingMappings();
        }

        private void ValidateUser()
        {
            this.pnlMain.Visible = false;
            //Customer ThisCustomer = ((AspDotNetStorefrontPrincipal)Context.User).ThisCustomer;

            //if (ThisCustomer.IsAdminSuperUser || ThisCustomer.IsAdminUser)
            if (Customer.Current.IsAdminSuperUser || Customer.Current.IsAdminUser)
            {
                this.pnlMain.Visible = true;
            }
            else
            {
                Response.Clear();
                Response.Write("YOU MUST BE AN ADMIN TO VIEW THIS PAGE");
                Response.End();
            }
        }
    }
}