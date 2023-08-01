using System;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using AspDotNetStorefrontCore;
using iTextSharp.text.pdf;

namespace Hvrx.Test
{
    [TestClass]
    public class PdfTest
    {
        [TestMethod]
        public void HVSRXFormCreateTest()
        {
            string fileName = $"HVSRXForm{Guid.NewGuid()}.pdf";
            string fileSaveLocation = CommonLogic.SafeMapPath($"~/images/{fileName}");
            string vetName = nameof(vetName);
            string orderNumber = nameof(orderNumber);
            string phoneNumber = nameof(phoneNumber);
            string faxNumber = nameof(faxNumber);
            string ownerName = nameof(ownerName);
            string rxName = nameof(rxName);
            string rxQuantity = nameof(rxQuantity);
            string petName = nameof(petName);
            string species = nameof(species);
            string otherRX = nameof(otherRX);
            string conditions = nameof(conditions);
            string allergies = nameof(allergies);
            string ShippingAddress = nameof(ShippingAddress);
            string OrderDate = nameof(OrderDate);
            string DOB = nameof(DOB);
            string Weight = nameof(Weight);

            using (FileStream stream = new FileStream(@"C:\dev\git\hvrx\Hvrx.Test\images\"+fileName, FileMode.Create))
            {
                string templateFileLocation = @"C:\dev\git\hvrx\Hvrx.Test\images\HVSRXForm.pdf";
                PdfReader reader = new PdfReader(templateFileLocation);
                using (PdfStamper stamper = new PdfStamper(reader, stream))
                {
                    try
                    {
                        AcroFields fields = stamper.AcroFields;

                        fields.SetField("DVM clinic", vetName);
                        fields.SetField("Pending Order", orderNumber);
                        fields.SetField("Phone", phoneNumber);
                        fields.SetField("Fax", faxNumber);
                        fields.SetField("Medication Name and Strength", rxName);
                        fields.SetField("Patient Name", petName);
                        fields.SetField("Quantity Requested", rxQuantity);
                        fields.SetField("Owner Name", ownerName);
                        fields.SetField("Date of Request", OrderDate);
                        fields.SetField("Patient Date of Birth", DOB);
                        fields.SetField("Patient Weight", Weight);
                        fields.SetField("Owner Address", ShippingAddress);

                        string CxDog = "0";
                        string CxCat = "0";
                        string CxHorse = "0";
                        string CxOther = "0";
                        string OtherSpecies = "";

                        switch (species)
                        {
                            case "Dog":
                                CxDog = "Yes";
                                break;
                            case "Cat":
                                CxCat = "Yes";
                                break;
                            case "Horse":
                                CxHorse = "Yes";
                                break;
                            default:
                                CxOther = "Yes";
                                OtherSpecies = species;
                                break;
                        }
                        fields.SetField("Canine", CxDog);
                        fields.SetField("Equine", CxHorse);
                        fields.SetField("Feline", CxCat);
                        fields.SetField("Other", CxOther);
                        if (CxOther == "Yes")
                        {
                            fields.SetField("other", species);
                        }

                        //fields.SetField("no generics", "0");
                        fields.SetField("is18Plus", "Yes");
                        //fields.SetField("noGeneric", "X");
                        //fields.SetField("undefined", "");

                        stamper.FormFlattening = true;
                    }
                    catch (Exception e)
                    {
                        SysLog.LogException(e, MessageTypeEnum.GeneralException, MessageSeverityEnum.Error);
                        Assert.Fail(e.Message);
                    }
                }
            }
            //end
        }



    }
}
