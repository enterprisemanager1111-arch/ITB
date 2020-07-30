// --------------------------------------------------------------------------------
// Copyright AspDotNetStorefront.com. All Rights Reserved.
// http://www.aspdotnetstorefront.com
// For details on this license please visit the product homepage at the URL above.
// THE ABOVE NOTICE MUST REMAIN INTACT. 
// --------------------------------------------------------------------------------
using AspDotNetStorefrontCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;
using System.Xml.Xsl;

namespace AspDotNetStorefrontAdmin
{
	/// <summary>
	/// Summary description for importProductPricing
	/// </summary>
	public partial class importOTC : AspDotNetStorefront.Admin.AdminPageBase
	{
		private Customer cust;
		List<string> notaddedvalue = new List<string>();

		protected void Page_Load(object sender, System.EventArgs e)
		{
			Response.CacheControl = "private";
			Response.Expires = 0;
			Response.AddHeader("pragma", "no-cache");
			Server.ScriptTimeout = 1000000;

			cust = Context.GetCustomer();

			Page.Form.DefaultButton = btnUpload.UniqueID;
		}


		protected void btnUpload_Click(object sender, EventArgs e)
		{
			string errors = "";

			if (fuFile.HasFile)
			{
				HttpPostedFile PostedFile = fuFile.PostedFile;
				if (!PostedFile.FileName.EndsWith("xls", StringComparison.InvariantCultureIgnoreCase) && !PostedFile.FileName.EndsWith("xml", StringComparison.InvariantCultureIgnoreCase) && !PostedFile.FileName.EndsWith("csv", StringComparison.InvariantCultureIgnoreCase) && PostedFile.FileName.Trim() != "")
				{
					errors = String.Format(AppLogic.GetString("admin.importProductPricing.InvalidFileType", SkinID, LocaleSetting), CommonLogic.IIF(PostedFile.ContentLength == 0, AppLogic.GetString("admin.common.FileContentsWereEmpty", SkinID, LocaleSetting), AppLogic.GetString("admin.common.CommaDelimitedFilesPrompt", SkinID, LocaleSetting)));
				}
				else
				{
					string filename = System.Guid.NewGuid().ToString();
					string FullFilePath = CommonLogic.SafeMapPath("~/images") + "\\" + filename + PostedFile.FileName.ToLowerInvariant().Substring(PostedFile.FileName.LastIndexOf('.'));
					string xml = String.Empty;

					PostedFile.SaveAs(FullFilePath);
					StreamReader sr = new StreamReader(FullFilePath);
					string filecontent = sr.ReadToEnd();
					sr.Close();

					
					
					if (PostedFile.FileName.EndsWith("xls", StringComparison.InvariantCultureIgnoreCase))
                    {
                        xml = Import.ConvertPricingFileToXml(FullFilePath);
						XDocument doc = XDocument.Parse(xml);
						var d=doc.XPathSelectElements("excel/sheet/row");
						int count = 0;
						foreach (var item in d)
						{
							var Product = item.XPathSelectElement("col[@id = 'A']");
							var Variant = item.XPathSelectElement("col[@id = 'B']");
							string s = item.Value;
							if(count>0)
							{
								int _variantid = 0;
								bool isint = Int32.TryParse(Variant.Value.Trim(),out _variantid);
								if (isint)
								{
									AddIntervalData(_variantid);
								}
								else
								{
									notaddedvalue.Add(string.Format("productid : {0} Variant id : {1}", Product.Value,Variant.Value));
								}
							}
							count++;
						}
					}
                    else
                    {
                        xml = filecontent;
                    }
                    File.Delete(FullFilePath);
					//debug
					//AlertMessage.PushAlertMessage(xml.ToString(), AspDotNetStorefrontControls.AlertMessage.AlertType.Error);
					
				}
			}
			else
			{
				errors = (AppLogic.GetString("admin.importProductPricing.NothingToImport", SkinID, LocaleSetting));
			}

            if (errors.Length == 0)
            {
                AlertMessage.PushAlertMessage("OTC Imported OK", AspDotNetStorefrontControls.AlertMessage.AlertType.Success);
            }
            else
            {
                AlertMessage.PushAlertMessage(errors, AspDotNetStorefrontControls.AlertMessage.AlertType.Error);

            }
        }


		protected void AddIntervalData(int variantId)
		{

				bool hasRow = false;
				using (SqlConnection dbconn = new SqlConnection(DB.GetDBConn()))
				{
				try
				{
					string sql = String.Format("SELECT I.IntervalID, I.Name, IV.DiscountPercent from [Intervals] I left join Interval_Variant IV on IV.IntervalID=I.IntervalID Where IV.ProductVariantID={0}", variantId);

					dbconn.Open();
					using (IDataReader rs = DB.GetRS(sql, dbconn))
					{

						using (DataTable dt = new DataTable())
						{
							if (rs.Read())
							{
								hasRow = true;
							}
						}
					}
					if (!hasRow)
					{
						sql = String.Format("SELECT * from [Intervals]");
						List<SqlParameter> intervalRowinsParams = new List<SqlParameter>();
						decimal disocuntRS = 5;
						using (IDataReader rs = DB.GetRS(sql, dbconn))
						{
							while (rs.Read())
							{

								int IntervalId = DB.RSFieldInt(rs, "IntervalID");
								intervalRowinsParams.Clear();
								string inssql = "INSERT INTO Interval_Variant (IntervalID, ProductVariantID, DiscountPercent, UpdatedOn) VALUES (@IntervalID, @ProductVariantID, @DiscountPercent, getDate())";
								intervalRowinsParams.Add(new SqlParameter("@IntervalID", IntervalId));
								intervalRowinsParams.Add(new SqlParameter("@ProductVariantID", variantId));
								intervalRowinsParams.Add(new SqlParameter("@DiscountPercent", disocuntRS));
								DB.ExecuteSQL(inssql, intervalRowinsParams.ToArray());
							}
						}						
					}
                    else
                    {
                        try
                        {
                            sql = String.Format("update productvariant set IsRecurring=1,RecurringIntervalType=1 where VariantID={0}", variantId);
                            DB.ExecuteSQL(sql.ToString());
                        }
                        catch (Exception ex)
                        {

                        }
                    }
				}
				catch (Exception ex)
				{
					notaddedvalue.Add(string.Format("Variant id : {0}", variantId));

					//AlertMessage.PushAlertMessage("Variant id : " + variantId.ToString(), AspDotNetStorefrontControls.AlertMessage.AlertType.Error);
					SysLog.LogException(
				   ex,
				   MessageTypeEnum.GeneralException,
				   MessageSeverityEnum.Error);
				}
			}
		}


        protected void AddAllIntervalData()
        {
           // int variantId = 0;
            bool hasRow = false;
            List<int> lstvariants = new List<int>();
            using (SqlConnection dbconn = new SqlConnection(DB.GetDBConn()))
            {
                try
                {
                    string sqls = String.Format("SELECT VariantID from ProductVariant");

                    dbconn.Open();

                    using (IDataReader rsproduct = DB.GetRS(sqls, dbconn))
                    {
                       

                        using (DataTable dtproduct = new DataTable())
                        {
                            while (rsproduct.Read())
                            {
                                lstvariants.Add(DB.RSFieldInt(rsproduct, "VariantID"));


                            }
                        }
                    }

                    foreach (int variantId in lstvariants)
                    {
                        string sql = String.Format("SELECT I.IntervalID, I.Name, IV.DiscountPercent from [Intervals] I left join Interval_Variant IV on IV.IntervalID=I.IntervalID Where IV.ProductVariantID={0}", variantId);

                        //dbconn.Open();
                        using (IDataReader rs = DB.GetRS(sql, dbconn))
                        {

                            using (DataTable dt = new DataTable())
                            {
                                if (rs.Read())
                                {
                                    hasRow = true;
                                }
                            }
                        }
                        if (!hasRow)
                        {
                            sql = String.Format("SELECT * from [Intervals]");
                            List<SqlParameter> intervalRowinsParams = new List<SqlParameter>();
                            decimal disocuntRS = 5;
                            using (IDataReader rs = DB.GetRS(sql, dbconn))
                            {
                                while (rs.Read())
                                {

                                    int IntervalId = DB.RSFieldInt(rs, "IntervalID");
                                    intervalRowinsParams.Clear();
                                    string inssql = "INSERT INTO Interval_Variant (IntervalID, ProductVariantID, DiscountPercent, UpdatedOn) VALUES (@IntervalID, @ProductVariantID, @DiscountPercent, getDate())";
                                    intervalRowinsParams.Add(new SqlParameter("@IntervalID", IntervalId));
                                    intervalRowinsParams.Add(new SqlParameter("@ProductVariantID", variantId));
                                    intervalRowinsParams.Add(new SqlParameter("@DiscountPercent", disocuntRS));
                                    DB.ExecuteSQL(inssql, intervalRowinsParams.ToArray());
                                }
                            }
                            try
                            {
                                sql = String.Format("update productvariant set IsRecurring=1,RecurringIntervalType=1 where VariantID={0}", variantId);
                                DB.ExecuteSQL(sql.ToString());
                            }
                            catch (Exception ex)
                            {

                            }
                        }
                        else
                        {
                            try
                            {
                                sql = String.Format("update productvariant set IsRecurring=1,RecurringIntervalType=1 where VariantID={0}", variantId);
                                DB.ExecuteSQL(sql.ToString());
                            }
                            catch (Exception ex)
                            {

                            }
                        }

                    }

                }
                catch (Exception ex)
                {
                   // notaddedvalue.Add(string.Format("Variant id : {0}", variantId));

                    //AlertMessage.PushAlertMessage("Variant id : " + variantId.ToString(), AspDotNetStorefrontControls.AlertMessage.AlertType.Error);
                    SysLog.LogException(
                   ex,
                   MessageTypeEnum.GeneralException,
                   MessageSeverityEnum.Error);
                }
            }
        }

        protected void btnAll_Click(object sender, EventArgs e)
        {
            AddAllIntervalData();
        }
    }
}
