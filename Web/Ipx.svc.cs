// --------------------------------------------------------------------------------
// Copyright AspDotNetStorefront.com. All Rights Reserved.
// http://www.aspdotnetstorefront.com
// For details on this license please visit the product homepage at the URL above.
// THE ABOVE NOTICE MUST REMAIN INTACT.
// --------------------------------------------------------------------------------
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.ServiceModel;
using System.Text;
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
            List<ReminderEmail> emailList = new List<ReminderEmail>();
            try
            {
                using (var con = new SqlConnection(DB.GetDBConn()))
                {
                    con.Open();
                    using (var rs = DB.GetRS(@"
                    SELECT c.Email,c.FirstName,c.LastName,sc.NextRecurringShipDate,sc.OriginalRecurringOrderNumber,
                    o.OrderSubtotal, o.OrderTax, o.OrderShippingCosts, o.OrderTotal, isnull(abs(o.RecurringDiscount), 0) as RecurringDiscount,
                    (select concat(osc.OrderedProductName,' - ',OrderedProductVariantName) from Orders_ShoppingCart osc where osc.ShoppingCartRecID = sc.ShoppingCartRecID and osc.OrderNumber = o.OrderNumber) as OrderedProductName, 
                    (select osc.OrderedProductPrice from Orders_ShoppingCart osc where osc.ShoppingCartRecID = sc.ShoppingCartRecID and osc.OrderNumber = o.OrderNumber) as OrderedProductPrice,  
                    (select osc.OrderedProductRegularPrice from Orders_ShoppingCart osc where osc.ShoppingCartRecID = sc.ShoppingCartRecID and osc.OrderNumber = o.OrderNumber) as OrderedProductRegularPrice, 
                    (select osc.OrderedProductSalePrice from Orders_ShoppingCart osc where osc.ShoppingCartRecID = sc.ShoppingCartRecID and osc.OrderNumber = o.OrderNumber) as OrderedProductSalePrice, 
                    (select osc.OrderedProductExtendedPrice from Orders_ShoppingCart osc where osc.ShoppingCartRecID = sc.ShoppingCartRecID and osc.OrderNumber = o.OrderNumber) as OrderedProductExtendedPrice, 
                    (select osc.Quantity from Orders_ShoppingCart osc where osc.ShoppingCartRecID = sc.ShoppingCartRecID and osc.OrderNumber = o.OrderNumber) as Quantity
                    FROM ShoppingCart as sc WITH (NOLOCK) 
                    inner join Orders o on sc.OriginalRecurringOrderNumber = o.OrderNumber
                    join Customer as c On  sc.CustomerID = c.CustomerID
                    WHERE sc.CartType = 2 AND isnull(sc.IsDelete,0) = 0
                    AND CONVERT(date, sc.NextRecurringShipDate) = CONVERT(date, DATEADD(DAY, 7, GETDATE()))
                    ORDER BY OriginalRecurringOrderNumber", con))
                    {
                        while (rs.Read())
                        {
                            string CustomerName = string.Format("{0} {1}", DB.RSField(rs, "FirstName"), DB.RSField(rs, "LastName"));
                            int OriginalRecurringOrderNumber = DB.RSFieldInt(rs, "OriginalRecurringOrderNumber");
                            decimal OrderShippingCosts = DB.RSFieldDecimal(rs, "OrderShippingCosts");
                            string Email = DB.RSField(rs, "Email");
                            string OrderedProductName = DB.RSField(rs, "OrderedProductName");
                            decimal OrderedProductRegularPrice = DB.RSFieldDecimal(rs, "OrderedProductRegularPrice");
                            int Quantity = DB.RSFieldInt(rs, "Quantity");
                            decimal Discount = DB.RSFieldDecimal(rs, "RecurringDiscount");
                            decimal OrderSubtotal = DB.RSFieldDecimal(rs, "OrderSubtotal");
                            decimal OrderTotal = DB.RSFieldDecimal(rs, "OrderTotal");

                            try
                            {
                                ReminderEmail reminderEmail = emailList.FirstOrDefault(x => x.OriginalRecurringOrderNumber == OriginalRecurringOrderNumber);
                                if (null == reminderEmail)
                                {
                                    reminderEmail = new ReminderEmail();
                                    reminderEmail.Email = Email;
                                    reminderEmail.FullName = CustomerName;
                                    reminderEmail.OrderSubTotal = OrderSubtotal;
                                    reminderEmail.OrderTotal = OrderTotal;
                                    reminderEmail.OriginalRecurringOrderNumber = OriginalRecurringOrderNumber;
                                    reminderEmail.RecurringDiscount = Discount;
                                    reminderEmail.ShippingCost = OrderShippingCosts;
                                    emailList.Add(reminderEmail);
                                }

                                ReminderEmailItem item = new ReminderEmailItem();
                                item.Name = OrderedProductName;
                                item.Price = OrderedProductRegularPrice;
                                item.Quantity = Quantity;
                                reminderEmail.Items.Add(item);

                            }
                            catch (Exception ex)
                            {
                                SysLog.LogException(ex, MessageTypeEnum.GeneralException, MessageSeverityEnum.Error);
                            }
                        }
                    }
                }

                decimal freeShippingThreshold = AppLogic.AppConfigNativeDecimal("FreeShippingThreshold");
                foreach (var email in emailList)
                {
                    try
                    {
                        StringBuilder sb = new StringBuilder();
                        sb.AppendFormat(@"<html>
                            <body>
                            <p> Dear <b>{0}</b>, </p>
                            <br/>
                            <p>This is a reminder that the items listed in your order below are on an Auto Reship profile:</p>
                            <br/>
                            <p>Our Auto Reship program allows customers to avoid the hassle of having to continually reorder the 
                                same products while also offering a discount on every shipment.Your Auto Reship is due to process in 1 week.
                                If the credit card on file or your address has changed, please call customer service at <a href='tel:18009349398'>800-934-9398</a>.  
                                Contact us if you need to make a change to or cancel your refill. 
                                Please reference your order number,<b> {1}.</b></p>
                            <br/>
                            <p>Your next charge including shipping is below:</p>", email.FullName, email.OriginalRecurringOrderNumber);


                        sb.Append("<table><thead><tr><th>Item</th><th>Price</th><th>Quantity</th><th></th></tr></thead><tbody>");
                        foreach (var item in email.Items)
                        {
                            sb.Append("<tr>");
                            sb.AppendFormat("<td>{0}</td>", item.Name);
                            sb.AppendFormat("<td>{0:C}</td>", item.Price);
                            sb.AppendFormat("<td>{0}</td>", item.Quantity);
                            sb.Append("</tr>");
                        }

                        //spacing
                        sb.Append("<tr><td></td></tr>");

                        if (email.OrderSubTotal < freeShippingThreshold)
                        {
                            sb.Append("<tr>");
                            sb.AppendFormat("<td>Shipping: {0:C}</td>", email.ShippingCost);
                            sb.Append("</tr>");
                            sb.Append("<tr>");
                            sb.AppendFormat("<td>Discount: {0:C}</td>", email.RecurringDiscount);
                            sb.Append("</tr>");
                            sb.Append("<tr>");
                            sb.AppendFormat("<td>Total: {0:C}</td>", email.OrderTotal);
                            sb.Append("</tr>");
                        }
                        else
                        {
                            sb.Append("<tr>");
                            sb.AppendFormat("<td>Discount: {0:C}</td>", email.RecurringDiscount);
                            sb.Append("</tr>");
                            sb.Append("<tr>");
                            sb.AppendFormat("<td>Total: {0:C}</td>", email.OrderTotal);
                            sb.Append("</tr>");
                        }
                        sb.Append("</tbody></table>");

                        sb.Append(@"<br/>
                        <p>If you have any further questions, please email us at 
                        <a href='mailto:customerservice@hvrx.com'>customerservice@hvrx.com</a>.
                        Thank you for continuing to be a valued customer with Heartland Veterinary Pharmacy.</p>
                    </body>
                    </html>");

                        AppLogic.SendMail(subject: "Recurring order notification",
                                            body: sb.ToString(),
                                            useHtml: true,
                                            fromAddress: "customerservice@hvrx.com",
                                            fromName: "Sales",
                                            toAddress: email.Email,
                                            toName: string.Empty,
                                            bccAddresses: AppLogic.AppConfig("hvrx.reminderemail.bcc"),
                                            server: AppLogic.MailServer());

                        AppLogic.InsertEmailHistory(email.OriginalRecurringOrderNumber, email.FullName, DateTime.Now, email.Email, 1, "Successfully sent");
                    }
                    catch (Exception ex)
                    {
                        AppLogic.InsertEmailHistory(email.OriginalRecurringOrderNumber, email.FullName, DateTime.Now, email.Email, 0, ex.ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                SysLog.LogException(ex, MessageTypeEnum.GeneralException, MessageSeverityEnum.Error);
            }

            //not sure what is supposed to be 
            //returned if anything??
            return new List<ReminderEmail>();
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
