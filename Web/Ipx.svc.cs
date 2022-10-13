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
			bool isDebug = AppLogic.AppConfigBool("moco.wsi.debug.enabled");
            var wsi = new WSI();
            if (!wsi.AuthenticateRequest(email, password))
			{
				if(isDebug)
					SysLog.LogMessage("Authentication Failed: " + email, document, MessageTypeEnum.GeneralException, MessageSeverityEnum.Error);

                throw new ArgumentException("Authentication Failed");
			}

            try
            {
				if(isDebug)
					SysLog.LogMessage("Start WSI Call", document, MessageTypeEnum.Informational, MessageSeverityEnum.Message);

                wsi.LoadFromString(document);
                wsi.DoIt();

				string responseXml = wsi
                    .GetResults()
                    .InnerXml;

				if(isDebug)
					SysLog.LogMessage("End WSI Call", responseXml, MessageTypeEnum.Informational, MessageSeverityEnum.Message);

                return responseXml;
            }
			catch(XmlException x)
            {
				if(isDebug)
					SysLog.LogException(x, MessageTypeEnum.GeneralException, MessageSeverityEnum.Error);

                throw new ArgumentException("Invalid Import XmlDocument");
            }
			catch(Exception e)
            {
                string result = wsi.GetResultsAsString();
				if(isDebug)
				{
					SysLog.LogException(e, MessageTypeEnum.GeneralException, MessageSeverityEnum.Error);
					SysLog.LogMessage(result, string.Empty, MessageTypeEnum.Informational, MessageSeverityEnum.Message);
				}
				return result;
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
                    using (var rs = DB.GetRS(@"SELECT c.Email,c.FirstName,c.LastName,sc.NextRecurringShipDate,sc.OriginalRecurringOrderNumber,p.Name,sc.ProductPrice,sc.Quantity,sm.FixedRate,pv.Price FROM ShoppingCart as sc WITH (NOLOCK) 
                    join Customer as c On  sc.CustomerID = c.CustomerID
                    join ShippingMethod as sm on sc.ShippingMethodID = sm.ShippingMethodID
                    join Product as p on sc.ProductID = p.ProductID
                    join ProductVariant pv on sc.VariantID = pv.VariantID
                    WHERE sc.CartType = @CartType AND (sc.IsDelete is null or sc.IsDelete = 0) AND CONVERT(date, sc.NextRecurringShipDate) = CONVERT(date, DATEADD(DAY, 7, GETDATE()))", con, new SqlParameter("@CartType", (int)CartTypeEnum.RecurringCart)))
                    {
                        while (rs.Read())
                        {
                            string CustomerName = string.Format("{0} {1}", DB.RSField(rs, "FirstName"), DB.RSField(rs, "LastName"));
                            int OriginalRecurringOrderNumber = DB.RSFieldInt(rs, "OriginalRecurringOrderNumber");
                            decimal FixedRate = DB.RSFieldDecimal(rs, "FixedRate");
                            string Email = DB.RSField(rs, "Email");
                            string ProductName = DB.RSField(rs, "Name");
                            decimal ProductPrice = DB.RSFieldDecimal(rs, "Price");
                            int Quantity = DB.RSFieldInt(rs, "Quantity");
                            decimal productTotalPrice = ProductPrice * Quantity;
                            decimal Discount = (productTotalPrice * 5) / 100;
                            try
                            {
                                //str.Add(new ReminderEmail
                                //{
                                //    Email = DB.RSField(rs, "Email"),
                                //    FirstName = DB.RSField(rs, "FirstName"),
                                //    LastName = DB.RSField(rs, "LastName"),
                                //    NextRecurringShipDate = DB.RSFieldDateTime(rs, "NextRecurringShipDate"),
                                //    OriginalRecurringOrderNumber = DB.RSFieldInt(rs, "OriginalRecurringOrderNumber")


                                //});
                                //string body = @"<html>
                                //        <body>
                                //        <p> Dear <b>" + CustomerName + @"</b>,</p>
                                //        <br/>
                                //        <p>This is a reminder that the items listed in your order below are on an Auto Reship profile:</p>
                                //        <br/>
                                //        <p>Our Auto Reship program allows customers to avoid the hassle of having to continually reordering the same products while also offering a 5% discount to every shipment. Your Auto Reship is due to process in 1 week. If the credit card on file or your address has changed, please call customer service at 800-934-9398, also contact us if you need to make a change to or cancel your refill.  Please provide reference with your order number,<b> " + OriginalRecurringOrderNumber + @".</b></p>
                                //        <br/>
                                //        <p>You’re next charge including shipping is below:</p>
                                //        <p style='color: red;'>Item name (" + ProductName + @"): " + string.Format("${0:0.00}", ProductPrice) + @" </p>
                                //        <p style='color: red;'>Quantity: " + string.Format("{0}", Quantity) + @" </p>";
                                

                               



                               string body = @"<html>
                                        <body>
                                        <p> Dear <b>" + CustomerName + @"</b>,</p>
                                        <br/>
                                        <p>This is a reminder that the items listed in your order below are on an Auto Reship profile:</p>
                                        <br/>
                                        <p>Our Auto Reship program allows customers to avoid the hassle of having to continually reorder the same products while also offering a 5 % discount on every shipment.Your Auto Reship is due to process in 1 week.If the credit card on file or your address has changed, please call customer service at 800 - 934 - 9398.Contact us if you need to make a change to or cancel your refill. Please reference your order number,<b> " + OriginalRecurringOrderNumber + @".</b></p>
                                        <br/>
                                        <p>Your next charge including shipping is below:</p>
                                        <p style='color: red;'>Item name (" + ProductName + @"): " + string.Format("${0:0.00}", ProductPrice) + @" </p>
                                        <p style='color: red;'>Quantity: " + string.Format("{0}", Quantity) + @" </p>";


                                if (productTotalPrice < 75)
                                {
                                    decimal Total = FixedRate + productTotalPrice - Discount;
                                    body = body + "<p style='color: red;'>Shipping: " + string.Format("${0:0.00}", FixedRate) + @"  </p>
                                                    <p style='color: red;'>Discount: " + string.Format("${0:0.00}", Discount) + @" </p>
                                                   <p style='color: red;'>Total: " + string.Format("${0:0.00}", Total) + @" </p>";
                                }
                                else
                                {
                                    decimal Total = productTotalPrice - Discount;
                                    body = body + "<p style='color: red;'>Discount: " + string.Format("${0:0.00}", Discount) + @" </p>
                                                   <p style='color: red;'>Total: " + string.Format("${0:0.00}", Total) + @" </p>";
                                }

                                body = body + @"<br/>
                                        <p>If you have any further questions, please email us at customerservice@hvrx.com.Thank you for continuing to be a valued customer with Heartland Veterinary Pharmacy.</p>
                                </body>
                                </html>";

                                AppLogic.SendMail(subject: "Recurring order notification",
                                                    body: body,
                                                    useHtml: true,
                                                    fromAddress: "customerservice@hvrx.com",
                                                    fromName: "Sales",
                                                    toAddress: Email,
                                                    toName: string.Empty,
                                                    bccAddresses: string.Empty,
                                                    server: AppLogic.MailServer());

                                AppLogic.InsertEmailHistory(OriginalRecurringOrderNumber, CustomerName, DateTime.Now, Email, 1, "Successfully sent");

                            }
                            catch (Exception ex)
                            {
                                AppLogic.InsertEmailHistory(OriginalRecurringOrderNumber, CustomerName, DateTime.Now, Email, 0, ex.ToString());
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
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
                        str += DB.RSField(rs, "Name");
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
