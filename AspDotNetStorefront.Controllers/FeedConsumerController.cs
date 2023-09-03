using System.Web.Mvc;
using AspDotNetStorefrontCore;

namespace AspDotNetStorefront.Controllers
{
    public class FeedConsumerController : Controller
    {
        [HttpPost]
        public JsonResult ConsumeGTIN()
        {
            string apiKey = Request.Headers["X-HVRX-Feed-ApiKey"];
            if (!AppLogic.AppConfig("hvrx.feedconsumer.apikey").Equals(apiKey))
            {
                Response.StatusCode = 403;
                Response.TrySkipIisCustomErrors = true;
                return new JsonResult() { Data = new FeedConsumerResponse("Not Authorized") };
            }

            return new JsonResult() { Data = "Success" };
        }
    }

    public class FeedConsumerResponse
    {
        public string Message { get; private set; }

        public FeedConsumerResponse(string message)
        {
            Message = message;
        }
    }
}
