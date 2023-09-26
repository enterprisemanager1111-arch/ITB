using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using AspDotNetStorefrontCore;
using HVRX.Models;

namespace Hvrx.AppCode
{
    public class FeedConsumerProcessor
    {
        public FeedConsumerResponse ProcessCostItems(List<FeedConsumerCostItem> items)
        {
            int itemCount = items.Count;
            int itemsProcessed = 0;
            string message = "Success";
            string status = "OK";
            int statusCode = 200;

            try
            {
                DB.ExecuteSQL("TRUNCATE TABLE FeedConsumerCost");

                using (var copy = new SqlBulkCopy(DB.GetDBConn()))
                {
                    copy.DestinationTableName = "FeedConsumerCost";
                    // Add mappings so that the column order doesn't matter
                    copy.ColumnMappings.Add("FullSKU", "FullSKU");
                    copy.ColumnMappings.Add("Cost", "Cost");
                    copy.ColumnMappings.Add("SKU", "SKU");
                    copy.ColumnMappings.Add("SKUSuffix", "SKUSuffix");
                    copy.WriteToServer(ToDataTable(items));
                }

                itemsProcessed = DB.GetSqlN(@"
                    select pv.VariantID, concat(p.SKU, pv.SKUSuffix) as FullSKU, pv.Cost
                    into #tempSku
                    from Product p
                    inner join ProductVariant pv on p.ProductId = pv.ProductId

                    update #tempSku
                    set #tempSku.Cost = f.Cost
                    from #tempSku t
                    inner join FeedConsumerCost f on t.FullSKU = f.FullSKU

					declare @processCount int = (
						select count(*)
						from ProductVariant pv
						inner join #tempSku t on pv.VariantID = t.VariantID
						where isnull(pv.cost,0) <> t.Cost
					)

                    update ProductVariant
                    set ProductVariant.Cost = t.Cost
                    from ProductVariant pv
                    inner join #tempSku t on pv.VariantID = t.VariantID
					where isnull(pv.cost,0) <> t.Cost					

                    drop table #tempSku

                    select @processCount as N
                ");
            }
            catch (Exception e)
            {
                SysLog.LogException(e, MessageTypeEnum.DatabaseException, MessageSeverityEnum.Error);
                message = e.Message;
                statusCode = 500;
                status = "Internal Server Error";
            }

            return new FeedConsumerResponse(message) { ItemsProcessedCount = itemsProcessed, ItemsReceivedCount = itemCount, Status = status, StatusCode = statusCode };
        }

        DataTable ToDataTable(List<FeedConsumerCostItem> items)
        {
            string json = Newtonsoft.Json.JsonConvert.SerializeObject(items);
            return Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(json);
        }
    }
}
