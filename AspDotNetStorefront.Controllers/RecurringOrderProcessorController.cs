using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Text;
using System.Web.Mvc;
using AspDotNetStorefront.Models;
using AspDotNetStorefrontCore;
using AspDotNetStorefrontGateways.Processors;

/// <summary>
/// This controller is designed to be used in conjuction with an external process 
/// to kick off the processing of the recurring orders queue
/// Currently this is done via AWS CloudWatch
/// </summary>
namespace AspDotNetStorefront.Controllers
{
    public class RecurringOrderProcessorController : Controller
    {
        [HttpGet]
        public ActionResult Process(string sk)
        {
            try
            {
                bool isDebug = AppLogic.AppConfigBool("hvrx.recurringorderprocessor.debug.enabled");
                string storeSharedKey = AppLogic.AppConfig("hvrx.recurringorderprocessor.sharedkey");

                if(!storeSharedKey.Equals(sk))
                {
                    if (isDebug)
                        SysLog.LogMessage("[RecurringOrderProcessorController::Process]", $"Shared Key Incorrect: Request:[{sk ?? string.Empty}]  Store:[{storeSharedKey}]", MessageTypeEnum.Informational, MessageSeverityEnum.Message);

                    return new HttpStatusCodeResult(HttpStatusCode.Forbidden);
                }

                var recurringOrderMgr = new RecurringOrderMgr();
                string returnMessage = recurringOrderMgr.ProcessRecurringOrderAllForExe();               

                if (isDebug)
                    SysLog.LogMessage("[RecurringOrderProcessorController::Process]", returnMessage, MessageTypeEnum.Informational, MessageSeverityEnum.Message);
            
                DB.ExecuteSQL("INSERT INTO RecurringOrderProcessorLog(Result) VALUES(@returnMessage)", new SqlParameter[] { new SqlParameter("@returnMessage", returnMessage) });

                ProcessReminderEmails();
            }
            catch(Exception e)
            {
                SysLog.LogException(e, MessageTypeEnum.DatabaseException, MessageSeverityEnum.Error);
            }

            //not returning the result
            //only logs need to know
            return new HttpStatusCodeResult(HttpStatusCode.OK,"OK");
        }

        [HttpGet]
        public ActionResult ReminderEmailStatusCheck(string sk)
        {
            try
            {
                string storeSharedKey = AppLogic.AppConfig("hvrx.recurringorderprocessor.sharedkey");

                if (!storeSharedKey.Equals(sk))
                {
                    return new HttpStatusCodeResult(HttpStatusCode.Forbidden);
                }

                //check if GetRemainderEmailList in Ipx.svc.cs has run in the past 7 days
                int xDays = AppLogic.AppConfigNativeInt("hvrx.recurringorderprocessor.emailstatuscheck.xdays");
                int numOfEmailsSentInLast7Days = AppLogic.EmailHistoryCountInLastXDays(xDays);
                if(0 == numOfEmailsSentInLast7Days)
                {
                    string subject = AppLogic.AppConfig("hvrx.recurringorderprocessor.emailstatuscheck.subject");
                    string to = AppLogic.AppConfig("hvrx.recurringorderprocessor.emailstatuscheck.to");
                    string bccList = AppLogic.AppConfig("hvrx.recurringorderprocessor.emailstatuscheck.bcc");

                    //notify someone no emails have been sent in last x days
                    AppLogic.SendMail(
                        subject:subject,
                        toAddress: to,
                        bccAddresses: bccList,
                        body: $"The reminder email process has not sent an email in the past {xDays} days"
                    );
                }
            }
            catch (Exception e)
            {
                SysLog.LogException(e, MessageTypeEnum.DatabaseException, MessageSeverityEnum.Error);
            }

            return new HttpStatusCodeResult(HttpStatusCode.OK, "OK");
        }

        //This was pulled from Ipx.svc.cs::GetRemainderEmailList
        void ProcessReminderEmails()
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
        }
    }
}
