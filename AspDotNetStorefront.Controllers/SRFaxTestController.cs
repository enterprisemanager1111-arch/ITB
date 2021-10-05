using AspDotNetStorefrontCore;
using System;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace AspDotNetStorefront.Controllers
{
    public class SRFaxTestController : Controller
    {
        public async Task<ActionResult> QueueFax()
        {
            string vetName = "test vet";
            string orderNumber = "test order number";
            string phoneNumber = "5555555555";
            string faxNumber = "8662823510";
            string ownerName = "this is a test of the new api";
            string rxName = "test rxName";
            string rxQuantity = "1";
            string petName = "test pet name";
            string species = "test species";
            string otherRX = "test other rx";
            string conditions = "test conditions";
            string allergies = "test allergies";
            string ShippingAddress = "test shipping address";
            string OrderDate = "test order date";
            string DOB = "test dob";
            string Weight = "test weight";

            RxRequestFormApiData requestForm =
                AppLogic.CreateRXRequestFormApiData(vetName, orderNumber, phoneNumber, faxNumber, ownerName, rxName, rxQuantity, petName, species, otherRX, conditions, allergies, ShippingAddress, OrderDate, DOB, Weight);


            if(null == requestForm)
            {
                throw new Exception("Request Form Is Null");
            }

            var x = await AppLogic.SrFax_Queue_Fax_With_Response(requestForm);

            return Content(string.Empty);
        }
    }
}
