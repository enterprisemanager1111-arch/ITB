namespace AspDotNetStorefront.Controllers
{
    public class ReceivedFaxRequest
    {
        public string AccessCode { get; set; }

        public string OrderNumber { get; set; }

        public string FaxFileName { get; set; }
    }
}