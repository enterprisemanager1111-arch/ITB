// --------------------------------------------------------------------------------
// Copyright AspDotNetStorefront.com. All Rights Reserved.
// http://www.aspdotnetstorefront.com
// For details on this license please visit the product homepage at the URL above.
// THE ABOVE NOTICE MUST REMAIN INTACT.
// --------------------------------------------------------------------------------
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.ServiceModel;
using System.Xml;
using AspDotNetStorefront.Models;
using AspDotNetStorefrontCore;
using AspDotNetStorefrontGateways.Processors;
using AspDotNetStorefrontWSI;

namespace AspDotNetStorefront
{
	[ServiceBehavior(
		Name = "AspDotNetStorefrontImportWebService",
		IncludeExceptionDetailInFaults = true)]
	public class Ipx : IIpx
	{
		public string DoIt(string email, string password, string document)
		{
			return DoItUsernamePwd(email, password, document);
		}

		public string DoItUsernamePwd(string email, string password, string document)
		{
			var wsi = new WSI();
			if(!wsi.AuthenticateRequest(email, password))
				throw new ArgumentException("Authentication Failed");

			try
			{
				wsi.LoadFromString(document);
				wsi.DoIt();

				return wsi
					.GetResults()
					.InnerXml;
			}
			catch(XmlException)
			{
				throw new ArgumentException("Invalid Import XmlDocument");
			}
			catch
			{
				return wsi.GetResultsAsString();
			}
		}

        public List<ReminderEmail> GetRemainderEmailList()
        {
            List<ReminderEmail> str = new List<ReminderEmail>();
            try
            {



                using (var con = new SqlConnection(DB.GetDBConn()))
                {
                    con.Open();
                    using (var rs = DB.GetRS(@"SELECT c.Email,c.FirstName,c.LastName,sc.NextRecurringShipDate FROM ShoppingCart as sc WITH (NOLOCK) 
                    join Customer as c On  sc.CustomerID = c.CustomerID
                    WHERE sc.CartType = @CartType AND CONVERT(date, sc.NextRecurringShipDate) = CONVERT(date, DATEADD(DAY, 7, GETDATE()))", con, new SqlParameter("@CartType", (int)CartTypeEnum.RecurringCart)))
                    {
                        while (rs.Read())
                        {
                            str.Add(new ReminderEmail
                            {
                                Email = DB.RSField(rs, "Email"),
                                FirstName = DB.RSField(rs, "FirstName"),
                                LastName = DB.RSField(rs, "LastName"),
                                NextRecurringShipDate = DB.RSFieldDateTime(rs, "NextRecurringShipDate"),
                                OriginalRecurringOrderNumber = DB.RSFieldInt(rs, "OriginalRecurringOrderNumber")
                            });
                        }
                    }
                }
            }
            catch(Exception ex)
            {

            }
            return str;
        }

        public string GetValue()
        {
            string str = "";
            using (var con = new SqlConnection(DB.GetDBConn()))
            {
                con.Open();
                using (var rs = DB.GetRS(@"select * from dbo.AppConfig where AppConfigID in (107,108,109,110,111,112,113,114,115)", con))
                {
                    while (rs.Read())
                    {
                        str+= DB.RSField(rs, "Name");
                        str += "=";
                        str += DB.RSField(rs, "ConfigValue");
                        str += "|||";

                    }
                }
            }

            return str;
        }

        public string ProcessAllRecurringOrder()
        {
            var recurringOrderMgr = new RecurringOrderMgr();
            //return "Sucessfully process.";
            return recurringOrderMgr.ProcessRecurringOrderAllForExe().ToString();
        }


    }
}
