// --------------------------------------------------------------------------------
// Copyright AspDotNetStorefront.com. All Rights Reserved.
// http://www.aspdotnetstorefront.com
// For details on this license please visit the product homepage at the URL above.
// THE ABOVE NOTICE MUST REMAIN INTACT. 
// --------------------------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Web.Mvc;
using AspDotNetStorefront.Filters;
using AspDotNetStorefront.Models;
using AspDotNetStorefrontCore;

namespace AspDotNetStorefront.Controllers
{
    public class HomeController : Controller
    {
        [PageTypeFilter(PageTypes.Home)]
        public ActionResult Index()
        {
            var customer = HttpContext.GetCustomer();

            var homePageAd = new PayPalAd(PayPalAd.TargetPage.Home);

            var homeViewModel = new HomeViewModel
            {
                PayPalAd = homePageAd.Show
                    ? homePageAd.ImageScript
                    : string.Empty,
                PageTitle = string.Format(
                    AppLogic.GetString("default.aspx.1", customer.SkinID, customer.LocaleSetting),
                    AppLogic.AppConfig("StoreName")),
            };

            return View(homeViewModel);

        }

        [HttpPost]
        public JsonResult SendAutomatedFaxes(AutomatedFaxesRequest request)
        {
            if (request == null) return Json(new AutomatedFaxesResponse { Result = "Invalid Request" });
            if ((request.AccessCode ?? string.Empty) != "7c3cdd3d-1e1a-472a-a6c1-9b565ddaad51") return Json(new AutomatedFaxesResponse { Result = "Invalid Request" });

            var response = new AutomatedFaxesResponse { FaxNumbersSent = new List<string>() };
            var prescriptionsToFax = PrescriptionToFax.GetPrescriptionsToFax().Where(p => !p.StopFaxes && p.CountFaxesSent < 3);
            foreach (var p in prescriptionsToFax)
            {
                try
                {
                    MultipartFormDataContent requestForm = AppLogic.CreateRXRequestForm(p.VeterinaryName, p.OrderNumber, p.VeterinaryPhone, p.VeterinaryFax,
                        p.CustomerName, p.Prescription, p.PrescriptionQuantity, p.PetName, p.PetSpecies, p.PetMedications, p.PetConditions, p.PetAllergies,
                        p.ShippingAddress, p.OrderDate, p.PetDOB, p.PetWeight);

                    if (requestForm != null)
                    {
                        p.VeterinaryFax = Regex.Replace(p.VeterinaryFax, "[^0-9]", "");
                        if (!p.VeterinaryFax.StartsWith("1"))
                        {
                            p.VeterinaryFax = "1" + p.VeterinaryFax;
                        }

                        AppLogic.SendSecureFax(p.VeterinaryName, p.VeterinaryFax, requestForm);
                        response.FaxNumbersSent.Add(p.VeterinaryFax);

                        PrescriptionToFax.UpdateFaxSent(p.OrderNumber, ++p.CountFaxesSent, DateTime.Now);
                    }
                }
                catch (Exception ex)
                {
                    response.Result = ex.Message;
                    break;
                }
            }

            return Json(response);
        }
    }

    public class AutomatedFaxesRequest
    {
        public string AccessCode { get; set; }
    }

    public class AutomatedFaxesResponse
    {
        public string Result { get; set; }
        public List<string> FaxNumbersSent { get; set; } //Fax numbers where it was successfully sent
    }
}

