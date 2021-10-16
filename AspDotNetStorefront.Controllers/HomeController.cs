// --------------------------------------------------------------------------------
// Copyright AspDotNetStorefront.com. All Rights Reserved.
// http://www.aspdotnetstorefront.com
// For details on this license please visit the product homepage at the URL above.
// THE ABOVE NOTICE MUST REMAIN INTACT. 
// --------------------------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Mime;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web.Mvc;
using System.Xml.Serialization;
using AspDotNetStorefront.Filters;
using AspDotNetStorefront.Models;
using AspDotNetStorefrontCore;
using Newtonsoft.Json;

namespace AspDotNetStorefront.Controllers
{
    public class HomeController : Controller
    {
        private const string API_KEY = "7c3cdd3d-1e1a-472a-a6c1-9b565ddaad51";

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
            SysLog.LogMessage("SendAutomatedFaxes Recieved", null != request ? request.AccessCode : string.Empty, MessageTypeEnum.Informational, MessageSeverityEnum.Message);
            if (request == null) return Json(new AutomatedFaxesResponse { Result = "Invalid Request" });
            if ((request.AccessCode ?? string.Empty) != API_KEY) return Json(new AutomatedFaxesResponse { Result = "Invalid Request" });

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
                        if (!string.IsNullOrEmpty(p.VeterinaryFax))
                        {
                            RxRequestFormApiData requestForm = AppLogic.CreateRXRequestFormApiData(p.VeterinaryName,
                                p.OrderNumber, p.VeterinaryPhone, p.VeterinaryFax,
                                p.CustomerName, p.Prescription, p.PrescriptionQuantity, p.PetName, p.PetSpecies,
                                p.PetMedications, p.PetConditions, p.PetAllergies,
                                p.ShippingAddress, p.OrderDate, p.PetDOB, p.PetWeight);

                            if (requestForm != null)
                            {
                                var sFaxResponse = await AppLogic.SrFax_Queue_Fax_With_Response(requestForm);

                                if (sFaxResponse != null)
                                {
                                    if (!p.StopFaxes == false)
                                    {
                                        AppLogic.sendAutoEmailForFax(p.CustomerID, p.CustomerName, p.OrderNumber);
                                    }

                                    response.FaxNumbersSent.Add(p.VeterinaryFax);
                                    PrescriptionToFax.UpdateFaxSent(p.OrderNumber, ++p.CountFaxesSent, DateTime.Now);
                                    PrescriptionToFaxHistory.Insert(p.OrderNumber, sFaxResponse.SendFaxQueueId,
                                        sFaxResponse.Message, fax, p.Prescription);
                                }
                            }
                            else
                            {
                                SysLog.LogMessage("RxRequestFormApiData NULL", $"OrderNumber: {p.OrderNumber}", MessageTypeEnum.Informational, MessageSeverityEnum.Message);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        SysLog.LogException(ex, MessageTypeEnum.GeneralException, MessageSeverityEnum.Error);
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
            if ((request.AccessCode ?? string.Empty) != API_KEY) return Json(new AutomatedFaxesResponse { Result = "Invalid Request" });

            var response = new AutomatedFaxesResponse { FaxNumbersSent = new List<string>() };
            var prescriptionsToFax = PrescriptionToFaxHistory.GetPrescriptionToFaxHistoryForUpdates();
            if (prescriptionsToFax != null && prescriptionsToFax.Any())
            {
                var sFaxResponse = await AppLogic.GetUpdatedFaxInformation();
                if (sFaxResponse != null && sFaxResponse.IsSuccess)
                {
                    foreach (var p in prescriptionsToFax)
                    {
                        try
                        {
                            var faxResponse = sFaxResponse.Result.FirstOrDefault(f => 
                                !string.IsNullOrWhiteSpace(f.SendFaxQueueId()) &&
                                f.SendFaxQueueId().Equals(p.SendFaxQueueId, StringComparison.OrdinalIgnoreCase));

                            if (faxResponse != null)
                            {
                                response.FaxNumbersSent.Add(faxResponse.ToFaxNumber);
                                string note = "OK";
                                if (!string.IsNullOrWhiteSpace(faxResponse.ErrorCode))
                                {
                                    note = $"[ErrorCode:{faxResponse.ErrorCode}]-[SentStatus:{faxResponse.SentStatus}]";
                                }
                                else if (!faxResponse.SentStatus.EqualsIgnoreCase("Sent"))
                                {
                                    note = $"[SentStatus:{faxResponse.SentStatus}]";
                                }
                                PrescriptionToFaxHistory.UpdateFaxHistory(faxResponse.SendFaxQueueId(), note);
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
            if ((request.AccessCode ?? string.Empty) != API_KEY) return Json(new PurgeDataResponse { Result = "Invalid Request" });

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

        [HttpPost]
        public async Task<JsonResult> NewFaxReceived(ReceivedFaxRequest request)
        {
            if (request == null) return Json(new ReceivedFaxResponse { Result = "Invalid Request" });
            if ((request.AccessCode ?? string.Empty) != API_KEY) return Json(new ReceivedFaxResponse { Result = "Invalid Request" });

            var response = new ReceivedFaxResponse();
            try
            {
                response.Success = await PrescriptionToFax.AddFaxReceivedBackFromVet(request.OrderNumber, request.FaxFileName);
            }
            catch (Exception ex)
            {
                response.Result = ex.Message;
            }

            return Json(response);
        }

        //[HttpPost]
        //public async Task<XmlResult> ProductFeed()
        //{
        //    //if (key != "7c3cdd3d-1e1a-472a-a6c1-9b565ddaad51") return new XmlResult(new ProductFeedResponse { Status = "Invalid Request" });

        //    //var products = await AppLogic.GetProductFeed();
        //    var response = new ProductFeedResponse
        //    {
        //        Status = "OK",
        //        Products = new List<ProductDTO>()
        //    };

        //    return new XmlResult(response);
        //}

        [HttpGet]
        public ContentResult GetHomeSliders()
        {
            var homeSlidersXML = new Topic("Home.Sliders");

            XmlSerializer serializer = new XmlSerializer(typeof(Sliders));
            Sliders homeSliders;
            if (homeSlidersXML.ContentsRAW != string.Empty)
            {
                using (TextReader reader = new StringReader(homeSlidersXML.ContentsRAW))
                {
                    homeSliders = (Sliders)serializer.Deserialize(reader);
                }
                var homeSlidersJson = JsonConvert.SerializeObject(homeSliders);
                return Content(homeSlidersJson, contentType: "application/json");
            }


            return Content(null, contentType: "application/json");
        }
    }

    //public class XmlResult : ActionResult
    //{
    //    private object objectToSerialize;

    //    /// <summary>
    //    /// Initializes a new instance of the <see cref="XmlResult"/> class.
    //    /// </summary>
    //    /// <param name="objectToSerialize">The object to serialize to XML.</param>
    //    public XmlResult(object objectToSerialize)
    //    {
    //        this.objectToSerialize = objectToSerialize;
    //    }

    //    /// <summary>
    //    /// Gets the object to be serialized to XML.
    //    /// </summary>
    //    public object ObjectToSerialize
    //    {
    //        get { return this.objectToSerialize; }
    //    }

    //    /// <summary>
    //    /// Serialises the object that was passed into the constructor to XML and writes the corresponding XML to the result stream.
    //    /// </summary>
    //    /// <param name="context">The controller context for the current request.</param>
    //    public override void ExecuteResult(ControllerContext context)
    //    {
    //        if (this.objectToSerialize != null)
    //        {
    //            context.HttpContext.Response.Clear();
    //            var xs = new System.Xml.Serialization.XmlSerializer(this.objectToSerialize.GetType());
    //            context.HttpContext.Response.ContentType = "text/xml";
    //            xs.Serialize(context.HttpContext.Response.Output, this.objectToSerialize);
    //        }
    //    }
    //}
}

