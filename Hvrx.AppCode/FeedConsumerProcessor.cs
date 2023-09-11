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
        public FeedConsumerResponse ProcessItems(List<FeedConsumerGTINItem> items)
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
            catch (Exception e)
            {
                SysLog.LogException(e, MessageTypeEnum.DatabaseException, MessageSeverityEnum.Error);
                message = e.Message;
            }

            return new FeedConsumerResponse(message) { ItemsProcessedCount = itemsProcessed, ItemsReceivedCount = itemCount };
        }

        DataTable ToDataTable(List<FeedConsumerGTINItem> items)
        {
            string json = Newtonsoft.Json.JsonConvert.SerializeObject(items);
            return Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(json);
        }
    }
}
