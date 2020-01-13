using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using AspDotNetStorefrontControls;
using AspDotNetStorefrontCore;

namespace AspDotNetStorefront.vetadm
{
    public partial class Interval : AspDotNetStorefront.Admin.AdminPageBase
    {
        int IntervalId = 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            IntervalId = CommonLogic.QueryStringNativeInt("intervalid");

            if (IntervalId != 0)
            {
                Editing = true;
            }

            if (!Page.IsPostBack)
            {
                PopulateForm(Editing);
            }
        }

        protected override void OnPreRender(EventArgs e)
        {
            base.OnPreRender(e);

            btnClose.DataBind();
            btnCloseTop.DataBind();
        }

        private void PopulateForm(bool editing)
        {
            if (!editing)
            {
                litHeader.Text = "Create Interval";
            }
            else
            {
                litHeader.Text = "Edit Interval";

                string sql = "SELECT * FROM Intervals WITH (NOLOCK) WHERE IntervalID = @IntervalID";
                List<SqlParameter> sqlParams = new List<SqlParameter> { new SqlParameter("@IntervalID", IntervalId.ToString()) };

                using (SqlConnection dbconn = DB.dbConn())
                {
                    dbconn.Open();
                    using (IDataReader rs = DB.GetRS(sql, sqlParams.ToArray(), dbconn))
                    {
                        if (rs.Read())
                        {
                            litIntervalId.Text = DB.RSFieldInt(rs, "IntervalID").ToString();
                            txtIntervalName.Text = DB.RSField(rs, "Name");
                            txtDays.Text = DB.RSField(rs, "Days");
                            txtDisplayOrder.Text = DB.RSFieldInt(rs, "DisplayOrder").ToString();
                        }
                    }
                }
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (SaveType())
                Response.Redirect(String.Format("producttype.aspx?intervalid={0}", IntervalId));
        }

        protected void btnSaveAndClose_Click(object sender, EventArgs e)
        {
            if (SaveType())
                Response.Redirect(ReturnUrlTracker.GetReturnUrl());
        }

        private bool SaveType()
        {
            bool saved = true;
            string saveSql = String.Empty;
            string typeName = txtIntervalName.Text.Trim();
            string intervalDays = txtDays.Text.Trim();
            int displayOrder = 1;

            int.TryParse(txtDisplayOrder.Text.Trim(), out displayOrder);

            List<SqlParameter> saveParams = new List<SqlParameter> { new SqlParameter("@Name", typeName),
                                                                    new SqlParameter("@Days", intervalDays),
                                                                    new SqlParameter("@DisplayOrder", displayOrder) };

            if (Editing)
            {
                int typeId = int.Parse(litIntervalId.Text);

                saveParams.Add(new SqlParameter("@IntervalID", typeId));

                saveSql = "UPDATE ProductType SET Name = @Name, Days=@Days, DisplayOrder = @DisplayOrder WHERE IntervalID = @IntervalID";
            }
            else
            {
                saveSql = "INSERT INTO Intervals (Name, DisplayOrder) VALUES (@Name, @DisplayOrder)";
            }

            try
            {
                DB.ExecuteSQL(saveSql, saveParams.ToArray());
                ctlAlertMessage.PushAlertMessage("admin.editproducttype.UpdateSuccessful".StringResource(), AlertMessage.AlertType.Success);
            }
            catch (Exception ex)
            {
                ctlAlertMessage.PushAlertMessage(ex.Message, AlertMessage.AlertType.Error);
                saved = false;
            }

            if (!Editing)
            {
                //Added a new type - get the ID so we can reload the form
                IntervalId = DB.GetSqlN("SELECT TOP 1 IntervalID N FROM ProductType ORDER BY IntervalID DESC");
            }

            return saved;
        }
    }
}