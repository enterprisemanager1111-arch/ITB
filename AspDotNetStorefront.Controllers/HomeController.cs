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
using System.Threading.Tasks;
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
        public async Task<JsonResult> SendAutomatedFaxes(AutomatedFaxesRequest request)
        {
            if (request == null) return Json(new AutomatedFaxesResponse { Result = "Invalid Request" });
            if ((request.AccessCode ?? string.Empty) != "7c3cdd3d-1e1a-472a-a6c1-9b565ddaad51") return Json(new AutomatedFaxesResponse { Result = "Invalid Request" });

            var response = new AutomatedFaxesResponse { FaxNumbersSent = new List<string>() };
            var prescriptionsToFax = PrescriptionToFax.GetPrescriptionsToFax().Where(p => !p.StopFaxes && p.CountFaxesSent < 3);
            foreach (var p in prescriptionsToFax)
            {
                //Check that 48 hours have passed
                //If the current date is greater than the last fax sent date plus 48 hours, then send
                var enoughHoursPassed = DateTime.Now > p.LastDateFaxSent.AddHours(48);
                if (enoughHoursPassed)
                {
                    try
                    {
                        var fax = p.VeterinaryFax;
                        MultipartFormDataContent requestForm = AppLogic.CreateRXRequestForm(p.VeterinaryName,
                            p.OrderNumber, p.VeterinaryPhone, p.VeterinaryFax,
                            p.CustomerName, p.Prescription, p.PrescriptionQuantity, p.PetName, p.PetSpecies,
                            p.PetMedications, p.PetConditions, p.PetAllergies,
                            p.ShippingAddress, p.OrderDate, p.PetDOB, p.PetWeight);

                        if (requestForm != null)
                        {
                            p.VeterinaryFax = Regex.Replace(p.VeterinaryFax, "[^0-9]", "");
                            if (!p.VeterinaryFax.StartsWith("1"))
                            {
                                p.VeterinaryFax = "1" + p.VeterinaryFax;
                            }

                            var sFaxResponse =
                                await AppLogic.SendSecureFaxReturnResponse(p.VeterinaryName, p.VeterinaryFax,
                                    requestForm);

                            if (sFaxResponse != null)
                            {
                                response.FaxNumbersSent.Add(p.VeterinaryFax);
                                PrescriptionToFax.UpdateFaxSent(p.OrderNumber, ++p.CountFaxesSent, DateTime.Now);
                                PrescriptionToFaxHistory.Insert(p.OrderNumber, sFaxResponse.SendFaxQueueId,
                                    sFaxResponse.Message, fax);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        response.Result = ex.Message;
                        break;
                    }
                }
            }

            return Json(response);
        }

        [HttpPost]
        public async Task<JsonResult> UpdateAutomatedFaxStatuses(AutomatedFaxesRequest request)
        {
            if (request == null) return Json(new AutomatedFaxesResponse { Result = "Invalid Request" });
            if ((request.AccessCode ?? string.Empty) != "7c3cdd3d-1e1a-472a-a6c1-9b565ddaad51") return Json(new AutomatedFaxesResponse { Result = "Invalid Request" });

            var response = new AutomatedFaxesResponse { FaxNumbersSent = new List<string>() };
            var prescriptionsToFax = PrescriptionToFaxHistory.GetPrescriptionToFaxHistoryForUpdates();
            if (prescriptionsToFax != null && prescriptionsToFax.Any())
            {
                var sFaxResponse = await AppLogic.GetUpdatedFaxInformation();
                if (sFaxResponse != null && sFaxResponse.isSuccess)
                {
                    foreach (var p in prescriptionsToFax)
                    {
                        try
                        {
                            var faxResponse = sFaxResponse.OutboundFaxItems.FirstOrDefault(f =>
                                f.SendFaxQueueId.Equals(p.SendFaxQueueId, StringComparison.OrdinalIgnoreCase));
                            if (faxResponse != null)
                            {
                                response.FaxNumbersSent.Add(faxResponse.RecipientFax);
                                PrescriptionToFaxHistory.UpdateFaxHistory(faxResponse.SendFaxQueueId, faxResponse.ResultMessage);
                            }
                        }
                        catch (Exception ex)
                        {
                            response.Result = ex.Message;
                            break;
                        }
                    }
                }

            }

            return Json(response);
        }

        [HttpPost]
        public async Task<JsonResult> PurgeData(PurgeDataRequest request)
        {
            if (request == null) return Json(new PurgeDataResponse { Result = "Invalid Request" });
            if ((request.AccessCode ?? string.Empty) != "7c3cdd3d-1e1a-472a-a6c1-9b565ddaad51") return Json(new PurgeDataResponse { Result = "Invalid Request" });

            var response = new PurgeDataResponse();
            try
            {
                response.RecordsDeleted = await AppLogic.PurgeData();
            }
            catch (Exception ex)
            {
                response.Result = ex.Message;
            }

            return Json(response);
        }
    }

    public class PurgeDataRequest
    {
        public string AccessCode { get; set; }
    }

    public class PurgeDataResponse
    {
        public string Result { get; set; }
        public int RecordsDeleted { get; set; }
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

