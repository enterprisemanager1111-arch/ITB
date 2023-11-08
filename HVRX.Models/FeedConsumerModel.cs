
using System.Runtime.Serialization;

namespace HVRX.Models
{
    [DataContract]
    public class FeedConsumerCostItem
    {
        [DataMember] public string FullSKU { get; set; }
        [DataMember] public string SKU { get; set; }
        [DataMember] public string SKUSuffix { get; set; }
        [DataMember] public decimal Cost { get; set; }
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

        public FeedConsumerResponse(string message, string status, int statusCode)
        {
            Status = status;
            Message = message;
            StatusCode = statusCode;
        }
    }
}
