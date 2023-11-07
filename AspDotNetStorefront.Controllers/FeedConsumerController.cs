using System;
using System.Collections.Generic;
using System.Web.Mvc;
using AspDotNetStorefrontCore;
using Hvrx.AppCode;
using HVRX.Models;

namespace AspDotNetStorefront.Controllers
{
    public class FeedConsumerController : Controller
    {
        [HttpPost]
        public JsonResult ConsumeCost(List<FeedConsumerCostItem> items)
        {
            string apiKey = Request.Headers["X-HVRX-Feed-ApiKey"];
            if (AppLogic.AppConfigBool("hvrx.feedconsumer.debug.enabled"))
            {
                LOGIT(apiKey, items);
            }
            if (!AppLogic.AppConfig("hvrx.feedconsumer.apikey").Equals(apiKey))
            {
                Response.StatusCode = 403;
                Response.TrySkipIisCustomErrors = true;
                return new JsonResult() { Data = new FeedConsumerResponse("Not Authorized", "Forbidden", 403) };
            }

            if (null == items || items.Count == 0)
            {
                return new JsonResult() { Data = new FeedConsumerResponse("No Items To Process") { ItemsProcessedCount = 0, ItemsReceivedCount = 0 } };
            }

            FeedConsumerProcessor processor = new FeedConsumerProcessor();
            return new JsonResult() { Data = processor.ProcessCostItems(items) };
        }

        void LOGIT(string apiKey, List<FeedConsumerCostItem> items)
        {
            try
            {
                if (null != items)
                {
                    string itemsJson = Newtonsoft.Json.JsonConvert.SerializeObject(items);
                    SysLog.LogMessage("ConsumeCost", "ApiKey:" + apiKey + " <br/>" + itemsJson, MessageTypeEnum.GeneralException, MessageSeverityEnum.Message);
                }
            }
            catch (Exception)
            {

            }
        }
    }
}
