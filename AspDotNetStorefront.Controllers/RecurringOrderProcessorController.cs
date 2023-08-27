using System;
using System.Data.SqlClient;
using System.Net;
using System.Web.Mvc;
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
    }
}
