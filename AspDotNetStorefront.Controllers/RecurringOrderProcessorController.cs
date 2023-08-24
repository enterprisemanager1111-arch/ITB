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
    }
}
