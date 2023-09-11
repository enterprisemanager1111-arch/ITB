
namespace HVRX.Models
{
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
