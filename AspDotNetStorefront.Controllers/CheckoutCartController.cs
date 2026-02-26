// --------------------------------------------------------------------------------
// Copyright AspDotNetStorefront.com. All Rights Reserved.
// http://www.aspdotnetstorefront.com
// For details on this license please visit the product homepage at the URL above.
// THE ABOVE NOTICE MUST REMAIN INTACT. 
// --------------------------------------------------------------------------------
using AspDotNetStorefront.Caching.ObjectCaching;
using AspDotNetStorefront.Classes.Checkout;
using AspDotNetStorefront.Filters;
using AspDotNetStorefront.Models;
using AspDotNetStorefront.Routing;
using AspDotNetStorefrontCore;
using Hvrx.DataAccess;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace AspDotNetStorefront.Controllers
{
    [SecureAccessFilter(forceHttps: true)]
    public class CheckoutCartController : Controller
    {
        readonly NoticeProvider NoticeProvider;
        readonly ICachedShoppingCartProvider CachedShoppingCartProvider;
        readonly CartActionProvider CartActionProvider;
        private EntityDataContext db = new EntityDataContext();
        private int customerId { get; set; }

        public CheckoutCartController(NoticeProvider noticeProvider, ICachedShoppingCartProvider cachedShoppingCartProvider, CartActionProvider cartActionProvider)
        {
            NoticeProvider = noticeProvider;
            CachedShoppingCartProvider = cachedShoppingCartProvider;
            CartActionProvider = cartActionProvider;
            customerId = Customer.Current.CustomerID;
        }

        [SecureAccessFilter(forceHttps: true)]
        public ActionResult CheckoutCart()
        {
            var customer = HttpContext.GetCustomer();
            var cart = CachedShoppingCartProvider.Get(customer, CartTypeEnum.ShoppingCart, AppLogic.StoreID());
            var cartViewModel = GetShoppingCartViewModel(cart, customer);
            return PartialView(ViewNames.CheckoutCartPartial, cartViewModel);
        }

        [HttpPost]
        [SecureAccessFilter(forceHttps: true)]
        public ActionResult CheckoutCart([Bind(Include = "CartItems")] ShoppingCartViewModel cartViewModel)
        {
            if (!ModelState.IsValid)
                return RedirectToAction(ActionNames.CheckoutCart);

            var customer = HttpContext.GetCustomer();
            var notices = new List<Notice>();

            // Make request, check status
            var response = UpdateCartFromViewModel(cartViewModel, customer, CartTypeEnum.ShoppingCart);

            switch (response.Status)
            {
                case CartActionStatus.Forbidden:
                    throw new HttpException(403, "Forbidden");
                case CartActionStatus.RequiresLogin:
                case CartActionStatus.SessionTimeout:
                    {
                        foreach (var message in response.Messages)
                            NoticeProvider.PushNotice(message.ConvertToNotice());
                        return RedirectToAction(ActionNames.SignIn, ControllerNames.Account);
                    }
                default:
                    break;
            }

            // Push any returned notices
            if (response.Messages.Any())
                foreach (var message in response.Messages)
                    NoticeProvider.PushNotice(message.ConvertToNotice());

            return RedirectToAction(ActionNames.Index, ControllerNames.Checkout);
        }

        #region Pet

        [HttpGet]
        public ActionResult GetPets()
        {
            return new JsonResult()
            {
                Data = db.Pets.Where(x => x.CustomerID == customerId).ToList(),
                JsonRequestBehavior = JsonRequestBehavior.AllowGet
            };
        }

        [HttpPost]
        public ActionResult SavePet(FormCollection form)
        {
			IQueryable<Pet> returnData = null;
			try
			{
				DateTime dob;
				DateTime.TryParse(form["Pet.DOB"], out dob);

				int weight;
				Int32.TryParse(form["Pet.Weight"], out weight);

				db.Pets.InsertOnSubmit(new Pet()
				{
					PetName = ClampString(form["Pet.PetName"],100),
					Allergies = ClampString(form["Pet.Allergies"], 200),
					Conditions = ClampString(form["Pet.Conditions"], 200),
					CustomerID = customerId,
					DOB = dob,
					Medications = ClampString(form["Pet.Medications"], 200),
					Species = ClampString(form["Pet.Species"], 100),
					Weight = weight
				});
				db.SubmitChanges();

				returnData = db.Pets.Where(x => x.CustomerID == customerId);
			}
			catch(Exception e)
			{
				Response.StatusCode = (int)HttpStatusCode.InternalServerError;
				SysLog.LogException(e, MessageTypeEnum.GeneralException, MessageSeverityEnum.Error);
			}
			return new JsonResult()
            {
                Data = returnData?.ToList() ?? new List<Pet>(),
				JsonRequestBehavior = JsonRequestBehavior.AllowGet
            };
        }		

        [HttpPost]
        public ActionResult EditPet(FormCollection form)
        {
			IQueryable<Pet> returnData = null;
			try
			{
				Pet pet = db.Pets.Where(x => x.Id == Int32.Parse(form["Pet.Id"])).FirstOrDefault();
				pet.PetName = ClampString(form["Pet.PetName"],100);//100chars
				pet.Allergies = ClampString(form["Pet.Allergies"],200);//200chars
				pet.Conditions = ClampString(form["Pet.Conditions"],200);//200chars
				pet.CustomerID = customerId;
				DateTime dob;
				if(DateTime.TryParse(form["Pet.DOB"], out dob))
					pet.DOB = dob;
				pet.Medications = ClampString(form["Pet.Medications"],200);//200chars
				pet.Species = ClampString(form["Pet.Species"],100);//100chars
				int weight;
				if(Int32.TryParse(form["Pet.Weight"], out weight))
					pet.Weight = weight;

				db.SubmitChanges();

				returnData = db.Pets.Where(x => x.CustomerID == customerId);
			}
			catch(Exception e)
			{
				Response.StatusCode = (int)HttpStatusCode.InternalServerError;
				SysLog.LogException(e, MessageTypeEnum.GeneralException, MessageSeverityEnum.Error);
			}

            return new JsonResult()
            {
                Data = returnData?.ToList() ?? new List<Pet>(),
                JsonRequestBehavior = JsonRequestBehavior.AllowGet
            };
        }

        [HttpPost]
        public ActionResult DeletePet(FormCollection form)
        {
			IQueryable<Pet> returnData = null;
			try
			{
				int petId = Int32.Parse(form["Pet.Id"]);
				db.ItemPetVets.DeleteAllOnSubmit(db.ItemPetVets.Where(x => x.PetID == petId).ToList());

				Pet pet = db.Pets.Where(x => x.Id == petId).FirstOrDefault();
				db.Pets.DeleteOnSubmit(pet);
				db.SubmitChanges();

				returnData = db.Pets.Where(x => x.CustomerID == customerId);
			}
			catch(Exception e)
			{
				Response.StatusCode = (int)HttpStatusCode.InternalServerError;
				SysLog.LogException(e, MessageTypeEnum.GeneralException, MessageSeverityEnum.Error);
			}

			return new JsonResult()
			{
				Data = returnData?.ToList() ?? new List<Pet>(),
                JsonRequestBehavior = JsonRequestBehavior.AllowGet
            };
        }	

		#endregion

		#region Vet

		[HttpGet]
        public ActionResult GetVets()
        {
            return new JsonResult()
            {
                Data = db.Vets.Where(x => x.CustomerID == customerId).ToList(),
                JsonRequestBehavior = JsonRequestBehavior.AllowGet
            };
        }

        [HttpPost]
        public ActionResult SaveVet(FormCollection form)
        {
            db.Vets.InsertOnSubmit(new Vet()
            {
                CustomerID = customerId,
                VeterinarianName = form["Vet.VeterinarianName"],
                Fax = form["Vet.Fax"],
                Phone = form["Vet.Phone"]
            });
            db.SubmitChanges();

            return new JsonResult()
            {
                Data = db.Vets.Where(x => x.CustomerID == customerId).ToList(),
                JsonRequestBehavior = JsonRequestBehavior.AllowGet
            };
        }

        [HttpPost]
        public ActionResult EditVet(FormCollection form)
        {
            Vet vet = db.Vets.Where(x => x.Id == Int32.Parse(form["Vet.Id"])).FirstOrDefault();
            vet.CustomerID = customerId;
            vet.VeterinarianName = form["Vet.VeterinarianName"];
            vet.Phone = form["Vet.Phone"];
            vet.Fax = form["Vet.Fax"];

            db.SubmitChanges();

            return new JsonResult()
            {
                Data = db.Vets.Where(x => x.CustomerID == customerId).ToList(),
                JsonRequestBehavior = JsonRequestBehavior.AllowGet
            };
        }

        [HttpPost]
        public ActionResult DeleteVet(FormCollection form)
        {
            int vetId = Int32.Parse(form["Vet.Id"]);
            //delete future orphaned db entries...
            db.ItemPetVets.DeleteAllOnSubmit(db.ItemPetVets.Where(x => x.VetID == vetId).ToList());

            Vet vet = db.Vets.Where(x => x.Id == vetId).FirstOrDefault();
            db.Vets.DeleteOnSubmit(vet);
            db.SubmitChanges();

            return new JsonResult()
            {
                Data = db.Vets.Where(x => x.CustomerID == customerId).ToList(),
                JsonRequestBehavior = JsonRequestBehavior.AllowGet
            };
        }

        #endregion

        #region PetVet

        [HttpGet]
        public ActionResult LoadShoppingCartItems(int scId)
        {
            return new JsonResult()
            {
                Data = listShoppingCartItems(scId),
                JsonRequestBehavior = JsonRequestBehavior.AllowGet
            };
        }

        [HttpGet]
        public ActionResult SavePetVet(int petId, int vetId, int shoppingCartId, string contactType)
        {

            if(db.ItemPetVets.Where(p=> p.PetID == petId && p.VetID == vetId && p.ShoppingCartID == shoppingCartId).Count() > 0)
            {
                //ItemPetVet item = db.ItemPetVets.FirstOrDefault(p => p.PetID == petId && p.VetID == vetId && p.ShoppingCartID == shoppingCartId);
                //db.UpdateItemPetVet(item);
            }
            else
            {
                db.ItemPetVets.InsertOnSubmit(new ItemPetVet()
                {
                    PetID = petId,
                    VetID = vetId,
                    ShoppingCartID = shoppingCartId,
                    ContactType = contactType
                });
                db.SubmitChanges();
            }            

            return new JsonResult()
            {
                Data = listShoppingCartItems(shoppingCartId),
                JsonRequestBehavior = JsonRequestBehavior.AllowGet
            };
        }

        [HttpGet]
        public ActionResult AllRequiredComplete()
        {
            var customer = HttpContext.GetCustomer();
            var cart = CachedShoppingCartProvider.Get(customer, CartTypeEnum.ShoppingCart, AppLogic.StoreID());
            bool hasFilledOutAllItems = true;

            //pulled code from check in place order method
            foreach (var itm in cart.CartItems)
            {
                if (Prescription.PrescriptionRequired(itm.VariantID))
                {
                    string sql = "SELECT Count(id)AS N FROM ItemPetVet where ShoppingCartID = " + itm.ShoppingCartRecordID.ToString();
                    int output = DB.GetSqlN(sql);
                    if (output <= 0)
                    {
                        hasFilledOutAllItems = false;
                        break;
                    }
                }
            }

            return new JsonResult()
            {
                Data = hasFilledOutAllItems,
                JsonRequestBehavior = JsonRequestBehavior.AllowGet
            };
        }

        [HttpGet]
        public ActionResult DeletePetVet(int id, int scrId)
        {
            db.ItemPetVets.DeleteOnSubmit(db.ItemPetVets.Where(x => x.Id == id).First());
            db.SubmitChanges();

            return new JsonResult()
            {
                Data = listShoppingCartItems(scrId),
                JsonRequestBehavior = JsonRequestBehavior.AllowGet
            };
        }

        #endregion

        #region LookupVets

        [HttpGet]
        public ActionResult LookupVets(string Zip, string city, string phone)
        {
            string keyId = null;
            string url = null;

            #region get values from config

            if (ConfigurationManager.AppSettings.AllKeys.Contains("PetToolsVetApiKeyId"))
            {
                keyId = ConfigurationManager.AppSettings["PetToolsVetApiKeyId"];
            }

            if (ConfigurationManager.AppSettings.AllKeys.Contains("PetToolsVetApiUrl"))
            {
                url = ConfigurationManager.AppSettings["PetToolsVetApiUrl"];
            }

            #endregion

            var externalVetDetails = Enumerable.Empty<LookupVetDetails>();
            if (!string.IsNullOrEmpty(Zip) || !string.IsNullOrEmpty(city) || !string.IsNullOrEmpty(phone))
            {
                Int64 retval = 0;
                var st = new DateTime(1970, 1, 1);
                TimeSpan t = (DateTime.Now.ToUniversalTime() - st);
                retval = (Int64)(t.TotalMilliseconds + 0.5);

                if (!string.IsNullOrEmpty(keyId) && !string.IsNullOrEmpty(url))
                {
                    var petToolsApi = $"{url}?key_id={keyId}";
                    if (!string.IsNullOrEmpty(Zip))
                    {
                        petToolsApi += $"&zip={Zip}";
                    }
                    if (!string.IsNullOrEmpty(city))
                    {
                        petToolsApi += $"&city={city}";
                    }
                    if (!string.IsNullOrEmpty(phone))
                    {
                        petToolsApi += $"&phone={phone}";
                    }
                    petToolsApi += $"&expires={Math.Floor((decimal)retval / 1000 + 120)}"; //http://tickstodatetime.com/

                    WebRequest request = WebRequest.Create(petToolsApi);
                    request.Headers.Add("Origin", "https://www.heartlandvetsupply.com");
                    // Get the response.  
                    WebResponse response = request.GetResponse();
                    // Get the stream containing content returned by the server.  
                    Stream dataStream = response.GetResponseStream();
                    // Open the stream using a StreamReader for easy access.  
                    StreamReader reader = new StreamReader(dataStream);
                    // Read the content.  
                    string responseFromServer = reader.ReadToEnd();
                    var result = VetApiData.FromJson(responseFromServer);
                    if (result.Clinics != null && result.Clinics.Any())
                    {
                        externalVetDetails = result.Clinics.Select(c => new LookupVetDetails
                        {
                            City = c.City,
                            Phone = c.Phone,
                            State = c.State,
                            Vet_Fax = c.Fax,
                            Street_Name = c.Address,
                            Vet_name = c.Name,
                            Zip_Code = c.Zip.ToString()
                        });
                    }
                }
            }

            var databaseVets = db.LookupVetDetails.Where(x => (Zip != "" && x.Zip_Code == Zip) 
                                                           || (city != "" && x.City.ToLower().Contains(city.ToLower())) 
                                                           || (phone != "" && x.Phone == phone)).ToList();
            var finalResult = databaseVets.Concat(externalVetDetails).OrderBy(v => v.Vet_name).ToList();

            return new JsonResult()
            {
                Data = finalResult,
                JsonRequestBehavior = JsonRequestBehavior.AllowGet
            };
        }

		#endregion

		#region Helpers
		string ClampString(string text, int maxLength)
		{
			if(string.IsNullOrWhiteSpace(text) || maxLength <= 1 || text.Length <= maxLength)
			{
				return text;
			}

			return text.Substring(0, maxLength);
		}

		private List<ItemPetVetModel> listShoppingCartItems(int scId)
        {
            List<ItemPetVetModel> model = new List<ItemPetVetModel>();
            foreach (var item in db.ItemPetVets.Where(x => x.ShoppingCartID == scId).ToList())
            {
                Pet pet = db.Pets.Where(x => x.Id == item.PetID).FirstOrDefault();

                model.Add(new ItemPetVetModel()
                {
                    Id = item.Id,
                    PetName = pet.PetName,
                    VetName = db.Vets.Where(x => x.Id == item.VetID).Select(x => x.VeterinarianName).FirstOrDefault(),
                    Species = pet.Species,
                });
            }

            return model;
        }

        ShoppingCartViewModel GetShoppingCartViewModel(ShoppingCart cart, Customer customer)
        {
            var viewCartItems = new List<ShoppingCartItemViewModel>();
            foreach (var cartItem in cart.CartItems)
            {
                var recurringVariants = ProductVariant.GetVariants(cartItem.ProductID, false)
                    .Where(pc => pc.IsRecurring
                        && pc.Published
                        && !pc.Deleted);
                var recurringIntervalOptions = new SelectList(recurringVariants, "VariantID", "LocaleName", cartItem.VariantID.ToString());

                var promotionText = cartItem.ThisShoppingCart.DiscountResults
                    .Where(dr => dr.DiscountedItems
                        .Where(di => di.ShoppingCartRecordId == cartItem.ShoppingCartRecordID)
                        .Any())
                    .Select(dr => dr.Promotion.UsageText)
                    .FirstOrDefault();

                string intervalDetails = string.Empty;

                if (cartItem.IsRecurring)
                {
                    VariantInterval intervalDetail = VariantInterval.GetVariantIntervalDetail(cartItem.VariantID, cartItem.RecurringIntervalType);
                    decimal intervalCalculation = 0;
                    DateTime nextShipment = DateTime.Now;



                    if (intervalDetail != null)
                    {
                        //intervalCalculation = cartItem.RegularPrice - ((cartItem.RegularPrice * intervalDetail.discountpercent) / 100);
                        nextShipment = DateTime.Now.AddDays(intervalDetail.days);
                        //intervalDetails = string.Format("Price : {0} Next Shipment Date : {1}", @String.Format("{0:0.00}", intervalCalculation), nextShipment.ToShortDateString());
                        intervalDetails = string.Format("Next Shipment Date : {0}", nextShipment.ToShortDateString());
                    }
                }

                viewCartItems.Add(new ShoppingCartItemViewModel
                {
                    Id = cartItem.ShoppingCartRecordID,
                    ProductId = cartItem.ProductID,
                    VariantId = cartItem.VariantID,
                    RecurringVariantId = cartItem.VariantID,    //Have to set this here for the dropdown's SelectedValue to be right
                    ProductName = cartItem.ProductName,
                    VariantName = cartItem.VariantName,
                    ChosenColor = AppLogic.CleanSizeColorOption(cartItem.ChosenColor),
                    ChosenColorSkuModifier = cartItem.ChosenColorSKUModifier,
                    ChosenSize = AppLogic.CleanSizeColorOption(cartItem.ChosenSize),
                    ChosenSizeSkuModifier = cartItem.ChosenColorSKUModifier,
                    ProductSku = cartItem.SKU,
                    Price = cartItem.Price,
                    PriceDisplay = cartItem.RegularPriceRateDisplayFormat,
                    Notes = cartItem.Notes,
                    Quantity = cartItem.Quantity,
                    ProductUrl = Url.BuildProductLink(
                        id: cartItem.ProductID,
                        seName: cartItem.SEName),
                    ProductImageUrl = cartItem.ProductPicURL,
                    ProductImageAlternateText = cartItem.SEAltText,
                    ShowCartImages = true, // jwl test - AppLogic.AppConfigBool("ShowPicsInCart"),
                    ShowRecurringDropDown = recurringVariants.Any() && AppLogic.AppConfigBool("AllowRecurringFrequencyChangeInCart"),
                    RecurringIntervalOptions = recurringIntervalOptions,
                    LinkToProduct = AppLogic.AppConfigBool("LinkToProductPageInCart"),
                    TextOption = cartItem.TextOptionDisplayFormat,
                    TextOptionLabel = cartItem.TextOptionPrompt,
                    LineItemPromotionText = promotionText,
                    SubTotalDisplay = cartItem.RegularPriceRateDisplayFormat,
                    VatDisplay = cartItem.VatRateDisplayFormat,
                    IsAKit = cartItem.IsAKit,
                    KitDetails = cartItem.KitComposition.Compositions
                        .Select(comp => new KitCartItemViewModel
                        {
                            Name = comp.Name,
                            IsImage = comp.ContentIsImage,
                            TextOption = comp.TextOption
                        })
                        .ToList(),
                    ShowEditLink =
                        (AppLogic.AppConfigBool("ShowEditButtonInCartForKitProducts") && cartItem.IsAKit)
                        || (AppLogic.AppConfigBool("ShowEditButtonInCartForRegularProducts") && !cartItem.IsAKit),
                    EditUrl = string.Format(
                        "{0}?cartRecordId={1}",
                        Url.BuildProductLink(
                            id: cartItem.ProductID,
                            seName: cartItem.SEName),
                        cartItem.ShoppingCartRecordID),
                    RestrictedQuantities = new SelectList(cartItem.RestrictedQuantities),
                    ShowSku = !cartItem.IsSystem
                        && cartItem.SKU.Length > 0,
                    ContactTypeOptions = new List<SelectListItem>()
                    {
                        new SelectListItem() { Text = "I have refills on file", Value = "I have refills on file"  },
                        new SelectListItem() { Text = "I want Heartland to contact my vet", Value = "I want Heartland to contact my vet" },                    
                        new SelectListItem() { Text = "I will mail in the prescription", Value = "I will mail in the prescription" }                    
                    },
                    //jwl
                    IsPrescriptionRequired = Prescription.PrescriptionRequired(cartItem.VariantID),
                    IntervalID = cartItem.IntervalID,
                    RecurringDetail= intervalDetails
                });

            }

            var maximumCartItemsToDisplay = AppLogic.AppConfigNativeInt("MaximumNumberOfCartItemsToDisplay");

            var cartViewModel = new ShoppingCartViewModel
            {
                CartItems = viewCartItems,
                MaximumCartItemsToDisplay = maximumCartItemsToDisplay,
                UseMaximumCartItemBehavor = maximumCartItemsToDisplay > 0 && viewCartItems.Count() > maximumCartItemsToDisplay,
                SubTotal = Localization.CurrencyStringForDisplayWithExchangeRate(
                    cart.SubTotal(false, false, true, true, true, true),
                    customer.CurrencySetting),
                SpeciesOptions = new List<SelectListItem>()
                {
                    new SelectListItem() { Text = "Dog", Value = "Dog", Selected = true  },
                    new SelectListItem() { Text = "Cat", Value = "Cat" },
                    new SelectListItem() { Text = "Horse", Value = "Horse" },
                    new SelectListItem() { Text = "Other", Value = "Other" }
                },
                //StateOptions = State
                //    .GetAllStatesForCountry(1).ToList().Select(c => new SelectListItem
                //    {
                //        Text = c.Abbreviation,
                //        Value = c.Abbreviation
                //    }).ToList()
            };

            return cartViewModel;
        }

        CartActionResponse UpdateCartFromViewModel(ShoppingCartViewModel cartViewModel, Customer customer, CartTypeEnum cartType)
        {
            if (cartViewModel.CartItems == null)
                return null;

            var cart = CachedShoppingCartProvider.Get(customer, cartType, AppLogic.StoreID());
            var messages = new List<CartActionMessage>();
            CartActionResponse response = null;

            foreach (var cartItem in cartViewModel.CartItems)
            {
                // Is this a Recurring Interval (Variant) change only?
                if (cartItem.RecurringVariantId != 0
                    && cartItem.VariantId != cartItem.RecurringVariantId
                    && AppLogic.AppConfigBool("AllowRecurringFrequencyChangeInCart")) // Update Recurring Interval (Variant)
                    response = CartActionProvider.ReplaceRecurringIntervalVariantInCart(
                        customer: customer,
                        cartType: cartType,
                        shoppingCartRecId: cartItem.Id,
                        oldVariantId: cartItem.VariantId,
                        newVariantId: cartItem.RecurringVariantId);
                else // Perform regular Qty Update
                    response = CartActionProvider.UpdateItemQuantityInCart(new UpdateQuantityContext()
                    {
                        Customer = customer,
                        CartType = cartType,
                        ShoppingCartRecId = cartItem.Id,
                        Quantity = cartItem.Quantity
                    });

                if (response.Status != CartActionStatus.Success)
                    return response;

                messages.AddRange(response.Messages.ToList());
            }

            return new CartActionResponse(
                updatedCart: response.UpdatedCart ?? cart,
                status: CartActionStatus.Success,
                messages: messages);
        }

        #endregion
    }

    public partial class VetApiData
    {
        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("clinics")]
        public Clinic[] Clinics { get; set; }
    }

    public partial class Clinic
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("address")]
        public string Address { get; set; }

        [JsonProperty("city")]
        public string City { get; set; }

        [JsonProperty("state")]
        public string State { get; set; }

        [JsonProperty("zip")]
        public long Zip { get; set; }

        [JsonProperty("phone")]
        public string Phone { get; set; }

        [JsonProperty("fax")]
        public string Fax { get; set; }
    }

    public partial class VetApiData
    {
        public static VetApiData FromJson(string json) => JsonConvert.DeserializeObject<VetApiData>(json);
    }

    public static class Serialize
    {
        public static string ToJson(this VetApiData self) => JsonConvert.SerializeObject(self);
    }
}
