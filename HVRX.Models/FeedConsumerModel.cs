
using System.Runtime.Serialization;

namespace HVRX.Models
{
    public class FeedConsumerCostItem
    {
        public string FullSKU { get; set; }
        public string SKU { get; set; }
        public string SKUSuffix { get; set; }
        public decimal Cost { get; set; }
    }

    [DataContract]
    public class FeedConsumerResponse
    {
        [DataMember] public string Status { get; set; }
        [DataMember] public int StatusCode { get; set; }
        [DataMember] public string Message { get; set; }
        [DataMember] public int ItemsReceivedCount { get; set; }
        [DataMember] public int ItemsProcessedCount { get; set; }

        public FeedConsumerResponse(string message)
        {
            Status = "OK";
            StatusCode = 200;
            Message = message;
        }
    }
}
