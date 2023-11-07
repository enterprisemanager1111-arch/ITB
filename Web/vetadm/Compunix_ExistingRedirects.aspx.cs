/****************************************************************************
 * 
 *  Permission to use, copy, modify, distribute and sell this software (or 
 *  code file) and its documentation for any purpose is STRICTLY PROHIBITED. 
 *  This file is provided "as is" without expressed or implied warranty.
 *  
 * **************************************************************************
 *
 *  Copyright(c) 2011 Compunix, LLC. 
 *  Please visit http://www.compunix.us for licensing information.
 *   
 *  THE ABOVE NOTICE MUST REMAIN INTACT.
 * 
 * **************************************************************************/

using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Text;
using AspDotNetStorefrontCore;
using System.Collections.Generic;
using AspDotNetStorefront.Admin;
using Compunix;

namespace AspDotNetStorefrontAdmin
{

    public partial class Compunix_ExistingRedirects : AdminPageBase
    {
        private ExistingRedirects existingRedirects = new ExistingRedirects();

        protected void Page_Load(object sender, EventArgs e)
        {
            Response.CacheControl = "private";
            Response.Expires = 0;
            Response.AddHeader("pragma", "no-cache");

            if (!IsPostBack)
            {
                BuildGridData();
            }
        }

        protected void BuildGridData()
        {
            using (DataTable dt = new DataTable())
            {
                using (SqlConnection dbconn = new SqlConnection(DB.GetDBConn()))
                {
                    dbconn.Open();
                    using (IDataReader rs = DB.GetRS("SELECT * FROM CompunixRedirects ORDER BY RedirectType,FromPage", dbconn))
                    {
                        dt.Load(rs);
                        gMain.DataSource = dt;
                        gMain.DataBind();

                        rs.Close();
                        rs.Dispose();
                    }
                }
                dt.Dispose();
            }
        }

        protected void resetError(string error, bool isError)
        {
            string str = "<font class=\"noticeMsg\">NOTICE:</font>&nbsp;&nbsp;&nbsp;";
            if (isError)
            {
                str = "<font class=\"errorMsg\">ERROR:</font>&nbsp;&nbsp;&nbsp;";
            }
            if (error.Length > 0)
            {
                str += error + "";
            }
            else
            {
                str = "";
            }

            //((Literal)Form.FindControl("ltError")).Text = str;
            ltError.Text = str;
        }

        protected void gMain_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Button ib = (Button)e.Row.FindControl("imgDelete");
                ib.Attributes.Add("onClick", "javascript: return confirm('Confirm Delete?')");
            }
            if ((e.Row.RowState & DataControlRowState.Edit) == DataControlRowState.Edit)
            {

            }
        }

        protected void gMain_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            resetError("", false);

            if (e.CommandName == "DeleteItem")
            {
                gMain.EditIndex = -1;
                DB.ExecuteSQL("DELETE FROM CompunixRedirects WHERE FromPage=" + DB.SQuote(e.CommandArgument.ToString()));
                resetError("Redirect for '" + e.CommandArgument.ToString() + "' was deleted.", false);

                BuildGridData();
            }
        }

        protected void btnInsert_Click(object sender, EventArgs e)
        {
            string fromPage = this.txtFromPage.Text.Trim();
            string toPage = this.txtToPage.Text.Trim();
            if (fromPage.Length > 1 && toPage.Length > 0 && (fromPage != toPage))
            {
                // see if this name is already there:
                if (DB.GetSqlN("SELECT COUNT(*) AS N FROM CompunixRedirects WHERE FromPage=" + DB.SQuote(fromPage)) > 0)
                {
                    resetError("There is already another redirect for that FROM page.", true);
                    return;
                }

                try
                {
                    existingRedirects.InsertRedirect(fromPage, toPage, this.ddRedirectType.SelectedValue);

                    resetError("Redirect added.", false);
                    BuildGridData();
                }
                catch (Exception ex)
                {
                    throw new Exception("Couldn't update database: " + ex.ToString());
                }
            }
            else
            {
                resetError("Please enter valid FROM and TO pages.", true);
            }
        }
    }
}