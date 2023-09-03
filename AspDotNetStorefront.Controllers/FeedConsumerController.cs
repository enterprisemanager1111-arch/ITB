using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web.Mvc;
using AspDotNetStorefrontCore;

namespace AspDotNetStorefront.Controllers
{
    public class FeedConsumerController : Controller
    {
        [HttpPost]
        public JsonResult ConsumeGTIN(List<FeedConsumerGTINItem> items)
        {
            string apiKey = Request.Headers["X-HVRX-Feed-ApiKey"];
            if (!AppLogic.AppConfig("hvrx.feedconsumer.apikey").Equals(apiKey))
            {
                Response.StatusCode = 403;
                Response.TrySkipIisCustomErrors = true;
                return new JsonResult() { Data = new FeedConsumerResponse("Not Authorized") };
            }
            
            if(null == items || items.Count == 0)
            {
                return new JsonResult() { Data = new FeedConsumerResponse("No Items To Process") { ItemsProcessedCount = 0, ItemsReceivedCount = 0 } };
            }

            return ProcessItems(items);
        }

        JsonResult ProcessItems(List<FeedConsumerGTINItem> items)
        {
            int itemCount = items.Count;
            int itemsProcessed = 0;
            string message = "Success";

            try
            {
                DB.ExecuteSQL("TRUNCATE TABLE FeedConsumerGTIN");

                using (var copy = new SqlBulkCopy(DB.GetDBConn()))
                {
                    copy.DestinationTableName = "FeedConsumerGTIN";
                    // Add mappings so that the column order doesn't matter
                    copy.ColumnMappings.Add("FullSKU", "FullSKU");
                    copy.ColumnMappings.Add("GTIN", "GTIN");
                    copy.ColumnMappings.Add("SKU", "SKU");
                    copy.ColumnMappings.Add("SKUSuffix", "SKUSuffix");
                    copy.WriteToServer(ToDataTable(items));
                }

                itemsProcessed = DB.GetSqlN(@"
                    select pv.VariantID, concat(p.SKU, pv.SKUSuffix) as FullSKU, pv.GTIN
                    into #tempSku
                    from Product p
                    inner join ProductVariant pv on p.ProductId = pv.ProductId

                    update #tempSku
                    set #tempSku.GTIN = f.GTIN
                    from #tempSku t
                    inner join FeedConsumerGTIN f on t.FullSKU = f.FullSKU

                    update ProductVariant
                    set ProductVariant.GTIN = t.GTIN
                    from ProductVariant pv
                    inner join #tempSku t on pv.VariantID = t.VariantID

                    drop table #tempSku

                    select @@ROWCOUNT as N
                ");
            }
            catch(Exception e)
            {
                Response.StatusCode = 500;
                Response.TrySkipIisCustomErrors = true;
                SysLog.LogException(e, MessageTypeEnum.DatabaseException, MessageSeverityEnum.Error);
                message = e.Message;
            }

            return new JsonResult() { Data = new FeedConsumerResponse(message) { ItemsProcessedCount = itemsProcessed, ItemsReceivedCount = itemCount } };
        }

        DataTable ToDataTable(List<FeedConsumerGTINItem> items)
        {
            string json = Newtonsoft.Json.JsonConvert.SerializeObject(items);
            return Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(json);            
        }
    }

    public class FeedConsumerGTINItem
    {
        public string FullSKU { get; set; }
        public string GTIN { get; set; }
        public string SKU { get; set; }
        public string SKUSuffix { get; set; }
    }

    public class FeedConsumerResponse
    {
        public string Message { get; set; }
        public int ItemsReceivedCount { get; set; }
        public int ItemsProcessedCount { get; set; }

        public FeedConsumerResponse(string message)
        {
            Message = message;
        }
    }
}
