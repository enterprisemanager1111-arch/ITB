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
			string[] debugIpBlackList = AppLogic.AppConfig("moco.wsi.debug.ip.blacklist").Split(',');
			bool isBlackListIp = IsBlackListIp(debugIpBlackList,GetIp());

			if(isDebug && !isBlackListIp)
			{
				SysLog.LogMessage("[WSI]::[Recevied DoItUsernamePwd Request]::[Email:" + email + "]", document, MessageTypeEnum.GeneralException, MessageSeverityEnum.Message);
				var headers = System.Web.HttpContext.Current?.Request?.Headers;
				if(null != headers)
				{
					var sb = new StringBuilder();
					sb.Append("<headers>");
					foreach(var key in headers.AllKeys)
					{
						sb.Append("<item>");
						sb.Append($"<key>{key}</key>");
						sb.Append($"<value>{headers[key]}</value>");
						sb.Append("</item>");
					}
					sb.Append("</headers>");

					SysLog.LogMessage("[WSI]::[Request Headers]", sb.ToString(), MessageTypeEnum.Informational, MessageSeverityEnum.Message);
				}
			}

            var wsi = new WSI();
            if (!wsi.AuthenticateRequest(email, password))
            {
                if (isDebug && !isBlackListIp)
                    SysLog.LogMessage("[WSI]::[Authentication Failed]", document, MessageTypeEnum.GeneralException, MessageSeverityEnum.Error);

                throw new ArgumentException("Authentication Failed");
            }

            try
            {
                if (isDebug && !isBlackListIp)
                    SysLog.LogMessage("[WSI]::[Start WSI Call]", document, MessageTypeEnum.Informational, MessageSeverityEnum.Message);

                wsi.LoadFromString(document);
                wsi.DoIt();

                string responseXml = wsi
                    .GetResults()
                    .InnerXml;

                if (isDebug && !isBlackListIp)
                    SysLog.LogMessage("[WSI]::[End WSI Call]", responseXml, MessageTypeEnum.Informational, MessageSeverityEnum.Message);

                return responseXml;
            }
            catch (XmlException x)
            {
                if (isDebug && !isBlackListIp)
                    SysLog.LogException(x, MessageTypeEnum.GeneralException, MessageSeverityEnum.Error);

                throw new ArgumentException("Invalid Import XmlDocument");
            }
            catch (Exception e)
            {
                string result = wsi.GetResultsAsString();
                if (isDebug && !isBlackListIp)
                {
                    SysLog.LogException(e, MessageTypeEnum.GeneralException, MessageSeverityEnum.Error);
                    SysLog.LogMessage(result, string.Empty, MessageTypeEnum.Informational, MessageSeverityEnum.Message);
                }
                return result;
            }

        }

		private bool IsBlackListIp(string[] debugIpBlackList, string ip)
		{
			if(string.IsNullOrWhiteSpace(ip) || null == debugIpBlackList)
			{
				return false;
			}

			return debugIpBlackList.Any(x => x.Equals(ip));
		}

		string GetIp()
		{
			string realIp = null;
			var request = System.Web.HttpContext.Current?.Request;

			if(null != request)
			{
				realIp =
					request.Headers["CF-Connecting-IP"] ??
					request.Headers["True-Client-IP"] ??
					request.Headers["X-Forwarded-For"] ??
					request.UserHostAddress; // fallback (Cloudflare edge IP)
			}

			return realIp;
		}

		//There is an exe on the server that calls this method
		//The checkout sets up the recurring cart after the original order is created
		//so all we need is the original order number and customer id
		//the calculations will come from the aspdnsf cart object
		public List<ReminderEmail> GetRemainderEmailList()
        {
            List<ReminderEmail> emailList = new List<ReminderEmail>();
            try
            {
                using (var con = new SqlConnection(DB.GetDBConn()))
                {
                    con.Open();
                    using (var rs = DB.GetRS(@"
                    SELECT c.CustomerID, sc.OriginalRecurringOrderNumber
                    FROM ShoppingCart as sc WITH (NOLOCK) 
                    join Customer as c on sc.CustomerID = c.CustomerID
                    WHERE sc.CartType = 2 AND isnull(sc.IsDelete,0) = 0
                    AND CONVERT(date, sc.NextRecurringShipDate) = CONVERT(date, DATEADD(DAY, 7, GETDATE()))
                    ORDER BY OriginalRecurringOrderNumber", con))
                    {
                        while (rs.Read())
                        {
                            int OriginalRecurringOrderNumber = DB.RSFieldInt(rs, "OriginalRecurringOrderNumber");
                            int customerId = DB.RSFieldInt(rs, "CustomerId");

                            try
                            {
                                ReminderEmail reminderEmail = emailList.FirstOrDefault(x => x.OriginalRecurringOrderNumber == OriginalRecurringOrderNumber);
                                if (null == reminderEmail)
                                {
                                    reminderEmail = new ReminderEmail();
                                    reminderEmail.OriginalRecurringOrderNumber = OriginalRecurringOrderNumber;
                                    reminderEmail.CustomerId = customerId;
                                    emailList.Add(reminderEmail);
                                }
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
                    string customerFullName = string.Empty;
                    string customerEmail = string.Empty;
                    try
                    {
                        Customer c = new Customer(email.CustomerId);
                        ShoppingCart cart = new ShoppingCart(c.SkinID, c, CartTypeEnum.RecurringCart, email.OriginalRecurringOrderNumber, false, 0);

                        customerFullName = c.FullName();
                        customerEmail = c.EMail;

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
                            <p>Your next charge including shipping is below:</p>", customerFullName, email.OriginalRecurringOrderNumber);



                        sb.Append("<table><thead><tr><th>Item</th><th>Price</th><th>Quantity</th><th></th></tr></thead><tbody>");
                        foreach (var item in cart.CartItems)
                        {
                            sb.Append("<tr>");
                            sb.AppendFormat("<td>{0} - {1}</td>", item.ProductName, item.VariantName);
                            sb.AppendFormat("<td>{0:C}</td>", item.Price);
                            sb.AppendFormat("<td>{0}</td>", item.Quantity);
                            sb.Append("</tr>");
                        }

                        //spacing
                        sb.Append("<tr><td></td></tr>");

                        decimal cartTotal = cart.Total(true);
                        decimal shippingTotal = cart.ShippingTotal(true, true);
                        decimal recurringDiscount = cart.RecurringDiscount();

                        if (cartTotal < freeShippingThreshold)
                        {
                            sb.Append("<tr>");
                            sb.AppendFormat("<td>Shipping: {0:C}</td>", shippingTotal);
                            sb.Append("</tr>");
                            sb.Append("<tr>");
                            sb.AppendFormat("<td>Discount: {0:C}</td>", recurringDiscount);
                            sb.Append("</tr>");
                            sb.Append("<tr>");
                            sb.AppendFormat("<td>Total: {0:C}</td>", cartTotal);
                            sb.Append("</tr>");
                        }
                        else
                        {
                            sb.Append("<tr>");
                            sb.AppendFormat("<td>Discount: {0:C}</td>", recurringDiscount);
                            sb.Append("</tr>");
                            sb.Append("<tr>");
                            sb.AppendFormat("<td>Total: {0:C}</td>", cartTotal - shippingTotal);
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
                                            toAddress: customerEmail,
                                            toName: string.Empty,
                                            bccAddresses: AppLogic.AppConfig("hvrx.reminderemail.bcc"),
                                            server: AppLogic.MailServer());

                        AppLogic.InsertEmailHistory(email.OriginalRecurringOrderNumber, customerFullName, DateTime.Now, customerEmail, 1, "Successfully sent");
                    }
                    catch (Exception ex)
                    {
                        AppLogic.InsertEmailHistory(email.OriginalRecurringOrderNumber, customerFullName, DateTime.Now, customerEmail, 0, ex.ToString());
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
            bool isDebug = AppLogic.AppConfigBool("moco.wsi.debug.enabled");
            string returnMessage = string.Empty;
            try
            {
                var recurringOrderMgr = new RecurringOrderMgr();
                returnMessage = recurringOrderMgr.ProcessRecurringOrderAllForExe();

                if (isDebug)
                    SysLog.LogMessage("[WSI::ProcessAllRecurringOrder]", returnMessage, MessageTypeEnum.Informational, MessageSeverityEnum.Message);

            }
            catch (Exception e)
            {
                if (isDebug)
                    SysLog.LogMessage("[WSI::ProcessAllRecurringOrder]", returnMessage, MessageTypeEnum.Informational, MessageSeverityEnum.Message);

                SysLog.LogException(e, MessageTypeEnum.GeneralException, MessageSeverityEnum.Error);
            }

            return returnMessage;
        }
    }
}
