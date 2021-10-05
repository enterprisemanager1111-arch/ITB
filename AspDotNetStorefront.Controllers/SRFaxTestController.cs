using AspDotNetStorefrontCore;
using System;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Web.Mvc;

namespace AspDotNetStorefront.Controllers
{
    public class SRFaxTestController : Controller
    {
        public ActionResult QueueFax()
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
                AppLogic.CreateRXRequestForm(vetName, orderNumber, phoneNumber, faxNumber, ownerName, rxName, rxQuantity, petName, species, otherRX, conditions, allergies, ShippingAddress, OrderDate, DOB, Weight);


            if(null == requestForm)
            {
                throw new Exception("Request Form Is Null");
            }

            faxNumber = Regex.Replace(faxNumber, "[^0-9]", "");
            if (!faxNumber.StartsWith("1"))
            {
                faxNumber = "1" + faxNumber;
            }

            string response = AppLogic.SendSecureFax(vetName, faxNumber, requestForm);

            var x = string.Empty;

            return Content(string.Empty);
        }
    }
}
