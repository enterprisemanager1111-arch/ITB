using System;
using System.Web.Services;
using System.IO;
using System.Xml;
using System.Globalization;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Web.Script.Services;
using System.Web;
using System.Web.Hosting;

/// <summary>
/// Summary description for vdWS
/// </summary>
namespace AspDotNetStorefront
{
    [WebService(Namespace = "https://vetshipper.com")]
    //[WebService(Namespace = "https://www.heartlandvetsupply.com")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    [System.Web.Script.Services.ScriptService]
    public class vdWS : System.Web.Services.WebService
    {

        public vdWS()
        {

            //Uncomment the following line if using designed components 
            //InitializeComponent(); 
        }

        /////////////////////////////////
        /// 
        /// Heartland local DB - these methods are not for use on vetshipper, but as the remote HL api
        /// 
        //////////////////////////////////////

        public string ROOT_PATH = AppDomain.CurrentDomain.BaseDirectory.ToString() + "/images";
        public const string HL_CONN = "Data Source = 10.160.170.86; Initial Catalog = heartlandvetsupply; User Id = heartlandvetsupply; Password=xafRefu8;Persist Security Info=True;Packet Size = 4096";


        //public const string HL_CONN = "Data Source=10.160.170.86;Initial Catalog=heartlandvet_staging;User Id=heartlandvet_staging;Password=k7PeYena;Persist Security Info=True;Packet Size=4096";


        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public XmlDocument NewVDPreOrder(string xml)
        {
            return UpdateVDPreOrder("", "", xml);
        }
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public XmlDocument AddVet(string str_rxToken, string poid, string xml, string CustomerID, string CustomerName)
        {


            string response = "error";
            Guid rxToken = Guid.Empty;
            string preOrderStatus = "start";
            bool fail = false;
            string errors = "";
            Guid PreOrderID = Guid.Empty;
            try
            {


                if (str_rxToken != "" && poid != "")
                {
                    preOrderStatus = "preOrder Exists. start update";

                    if (!Guid.TryParse(str_rxToken, out rxToken))
                    {
                        fail = true;
                        errors += "\n invalid PreOrderID";

                    }
                }
                else if (str_rxToken != "" ^ poid != "")
                {
                    fail = true;
                    errors += "\n invalid PreOrderID and rxToken";

                }

                if (!Guid.TryParse(poid, out PreOrderID))
                {
                    fail = true;
                    errors += "\n invalid PreOrderID";

                }
                if (PreOrderID != Guid.Empty && CustomerID != "" && CustomerName != "")
                {
                    string newStatus = "";
                    //if new - create rxToken
                    if (rxToken == Guid.Empty)
                        rxToken = Guid.NewGuid();
                    else
                        newStatus = "preOrderUpdated";

                    DataTable dtResult_updateHL_PreOrders = updateHL_PreOrders(rxToken.ToString(), PreOrderID.ToString(), CustomerID, CustomerName, newStatus);
                    if (dtResult_updateHL_PreOrders != null && dtResult_updateHL_PreOrders.Rows != null && dtResult_updateHL_PreOrders.Rows.Count > 0)
                    {
                        string resultStatus = dtResult_updateHL_PreOrders.Rows[0][0].ToString();
                        switch (resultStatus)
                        {
                            case "new":
                                preOrderStatus = "preOrderCreated";
                                break;

                            default:
                                if (resultStatus.IndexOf("error") == 0)
                                {
                                    fail = true;
                                    errors += "\n updateHL_PreOrders failed for PreOrderID " + PreOrderID.ToString() + ". status: " + resultStatus;
                                }
                                else
                                    preOrderStatus = resultStatus;

                                break;
                        }
                    }
                }
                else
                {
                    fail = true;
                    errors += "\n failed to add/update preOrder - bad order of XML fields";
                }

                IFormatProvider culture = new CultureInfo("en-US", true);
                XmlDocument xmldoc = new XmlDocument();

                xml = xml.Replace("&", "&amp;").Replace("'", "&apos;").Replace("\"", "&quot;");
                xmldoc.LoadXml(xml);



                XmlNodeList xnodeList = xmldoc.ChildNodes; //.DocumentElement.ChildNodes;
                //XmlNodeList anodeList;
                XmlNodeList bnodeList;
                foreach (XmlNode xnode in xnodeList)
                {
                    switch (xnode.Name)
                    {
                        case "Vet":

                            //Vet vars
                            int VetID = -1;
                            string sVetName = "";
                            string sVetClinic = "";
                            string sVetPhone = "";
                            string sVetFax = "";
                            string sVetStateCode = "";
                            string sVetPostalCode = "";

                            bnodeList = xnode.ChildNodes;
                            foreach (XmlNode bnode in bnodeList)
                            {
                                switch (bnode.Name)
                                {
                                    case "VetID":
                                        if (!int.TryParse(bnode.InnerText.Replace("VET-", ""), out VetID))
                                        {
                                            VetID = -1;
                                            // fail = true;
                                            // errors += "\n invalid VetID for one of the customer's vets";
                                        }
                                        break;
                                    case "VetName":
                                        sVetName = bnode.InnerText;
                                        break;
                                    case "VetClinic":
                                        sVetClinic = bnode.InnerText;
                                        break;
                                    case "VetPhone":
                                        sVetPhone = bnode.InnerText;
                                        break;
                                    case "VetFax":
                                        sVetFax = bnode.InnerText;
                                        break;
                                    case "VetStateCode":
                                        sVetStateCode = bnode.InnerText;
                                        break;
                                    case "VetPostalCode":
                                        sVetPostalCode = bnode.InnerText;
                                        break;
                                }
                                if (fail)
                                    break;
                            }

                            if (!fail)
                            {
                                try
                                {
                                    //db: updateHL_CustomersVet
                                    if ((preOrderStatus.IndexOf("preOrderCreated") == 0 || preOrderStatus.IndexOf("preOrderUpdated") == 0)
                                            && sVetName != "" && sVetPhone != "")
                                    {
                                        DataTable dtResult_updateHL_CustomersVet = updateHL_CustomersVet(CustomerID, VetID, sVetName, sVetClinic, sVetPhone, sVetFax, sVetStateCode, sVetPostalCode);
                                        if (dtResult_updateHL_CustomersVet != null && dtResult_updateHL_CustomersVet.Rows != null && dtResult_updateHL_CustomersVet.Rows.Count > 0)
                                        {

                                            string resultStatus = dtResult_updateHL_CustomersVet.Rows[0][0].ToString();
                                            switch (resultStatus)
                                            {
                                                case "new":
                                                    preOrderStatus += ",customerVetCreated";
                                                    break;

                                                default:
                                                    if (resultStatus.IndexOf("error") == 0)
                                                    {
                                                        fail = true;
                                                        errors += "\n updateHL_CustomersVet failed for VetID " + VetID + ". status: " + resultStatus;
                                                    }
                                                    else
                                                        preOrderStatus += "," + resultStatus;

                                                    break;
                                            }

                                        }
                                    }
                                    else
                                    {
                                        fail = true;
                                        errors += "\n failed to add customer Vet - bad order of XML fields";
                                    }
                                }
                                catch (Exception e)
                                {
                                    fail = true;
                                    errors += "\n updateHL_CustomersVet failed for Vet " + VetID + ". error: " + e.Message;
                                }
                            }

                            break;
                    }
                    if (fail)
                        break;

                }




























            }
            catch (Exception e0)

            {
                fail = true;
                errors += "\n error: " + e0.Message;
            }

            if (fail)
            {
                response = "<HL_errors>error: " + errors + "</HL_errors>";
                DataTable dtResult_updateHL_PreOrders = updateHL_PreOrders(rxToken.ToString(), PreOrderID.ToString(), CustomerID, CustomerName, "error: " + errors + ". status:" + preOrderStatus);
            }
            else
            {
                if (preOrderStatus.IndexOf("preOrderUpdated") == 0)
                    response = "success";
                if (preOrderStatus.IndexOf("preOrderCreated") == 0)
                    response = "<Token>" + rxToken + "</Token>";
                else
                    response = preOrderStatus;

                DataTable dtResult_updateHL_PreOrders = updateHL_PreOrders(rxToken.ToString(), PreOrderID.ToString(), CustomerID, CustomerName, preOrderStatus);
            }
            XmlDocument xd = new XmlDocument();
            xd.LoadXml("<xmldata><status>success</status><message>" + response + "</message></xmldata>");

            return xd;
        }
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public XmlDocument EditVet(string str_rxToken, string poid, string xml, string CustomerID, string CustomerName)
        {
            /*string response = "test";
           XmlDocument xd = new XmlDocument();
           xd.LoadXml("<xmldata><status>success</status><message>" + response + "</message></xmldata>");

           return xd;*/
            return AddVet(str_rxToken, poid, xml, CustomerID, CustomerName);
        }
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public XmlDocument AddPet(string str_rxToken, string poid, string xml, string CustomerID, string CustomerName)
        {


            string response = "error";
            Guid rxToken = Guid.Empty;
            string preOrderStatus = "start";
            bool fail = false;
            string errors = "";
            Guid PreOrderID = Guid.Empty;
            try
            {


                if (str_rxToken != "" && poid != "")
                {
                    preOrderStatus = "preOrder Exists. start update";

                    if (!Guid.TryParse(str_rxToken, out rxToken))
                    {
                        fail = true;
                        errors += "\n invalid PreOrderID";

                    }
                }
                else if (str_rxToken != "" ^ poid != "")
                {
                    fail = true;
                    errors += "\n invalid PreOrderID and rxToken";

                }

                if (!Guid.TryParse(poid, out PreOrderID))
                {
                    fail = true;
                    errors += "\n invalid PreOrderID";

                }
                if (PreOrderID != Guid.Empty && CustomerID != "" && CustomerName != "")
                {
                    string newStatus = "";
                    //if new - create rxToken
                    if (rxToken == Guid.Empty)
                        rxToken = Guid.NewGuid();
                    else
                        newStatus = "preOrderUpdated";

                    DataTable dtResult_updateHL_PreOrders = updateHL_PreOrders(rxToken.ToString(), PreOrderID.ToString(), CustomerID, CustomerName, newStatus);
                    if (dtResult_updateHL_PreOrders != null && dtResult_updateHL_PreOrders.Rows != null && dtResult_updateHL_PreOrders.Rows.Count > 0)
                    {
                        string resultStatus = dtResult_updateHL_PreOrders.Rows[0][0].ToString();
                        switch (resultStatus)
                        {
                            case "new":
                                preOrderStatus = "preOrderCreated";
                                break;

                            default:
                                if (resultStatus.IndexOf("error") == 0)
                                {
                                    fail = true;
                                    errors += "\n updateHL_PreOrders failed for PreOrderID " + PreOrderID.ToString() + ". status: " + resultStatus;
                                }
                                else
                                    preOrderStatus = resultStatus;

                                break;
                        }
                    }
                }
                else
                {
                    fail = true;
                    errors += "\n failed to add/update preOrder - bad order of XML fields";
                }

                IFormatProvider culture = new CultureInfo("en-US", true);
                XmlDocument xmldoc = new XmlDocument();

                xml = xml.Replace("&", "&amp;").Replace("'", "&apos;").Replace("\"", "&quot;");
                xmldoc.LoadXml(xml);



                XmlNodeList xnodeList = xmldoc.ChildNodes; //.DocumentElement.ChildNodes;
                //XmlNodeList anodeList;
                XmlNodeList bnodeList;
                foreach (XmlNode xnode in xnodeList)
                {
                    switch (xnode.Name)
                    {
                        case "Pet":

                            //pet vars
                            int PetID = -1;
                            string sPetName = "";
                            string sPetOwner = "";
                            string sPetType = "";
                            string sPetBreed = "";
                            string sPetGender = "";
                            string sPetWeight = "";
                            string sPetAllergies = "";
                            string sPetMedications = "";
                            string sPetConditions = "";
                            string sPetDateOfBirth = "";
                            string sPetIsPregnant = "";

                            bnodeList = xnode.ChildNodes;
                            foreach (XmlNode bnode in bnodeList)
                            {
                                switch (bnode.Name)
                                {
                                    case "PetID":
                                        if (!int.TryParse(bnode.InnerText.Replace("PET-", ""), out PetID))
                                        {
                                            /*fail = true;
                                            errors += "\n invalid PetID for one of the customer's pets";*/
                                            PetID = -1;
                                        }
                                        break;
                                    case "PetName":
                                        sPetName = bnode.InnerText;
                                        break;
                                    case "PetOwner":
                                        sPetOwner = bnode.InnerText;
                                        break;
                                    case "PetType":
                                        sPetType = bnode.InnerText;
                                        break;
                                    case "PetBreed":
                                        sPetBreed = bnode.InnerText;
                                        break;
                                    case "PetGender":
                                        sPetGender = bnode.InnerText;
                                        if (sPetGender != "f" && sPetGender != "m" && sPetGender != "")
                                        {
                                            fail = true;
                                            errors += "\n invalid PetGender for pet " + PetID;
                                        }
                                        break;
                                    case "PetWeight":
                                        sPetWeight = bnode.InnerText;
                                        decimal dPetWeight = 0;
                                        if (!decimal.TryParse(sPetWeight, out dPetWeight) || dPetWeight <= 0)
                                        {
                                            fail = true;
                                            errors += "\n invalid PetWeight for pet " + PetID;
                                        }
                                        break;
                                    case "PetAllergies":
                                        sPetAllergies = bnode.InnerText;
                                        break;
                                    case "PetMedications":
                                        sPetMedications = bnode.InnerText;
                                        break;
                                    case "PetConditions":
                                        sPetConditions = bnode.InnerText;
                                        break;
                                    case "PetDateOfBirth":
                                        sPetDateOfBirth = bnode.InnerText;
                                        DateTime dDOB;
                                        //should match yyyy-mm-dd
                                        if (!DateTime.TryParseExact(sPetDateOfBirth, "yyyy-MM-dd", new CultureInfo("en-US"),
                                            DateTimeStyles.None, out dDOB))
                                        {
                                            fail = true;
                                            errors += "\n invalid PetDateOfBirth for pet " + PetID;
                                        }
                                        break;
                                    case "PetIsPregnant":
                                        sPetIsPregnant = bnode.InnerText.ToLower();
                                        if (sPetIsPregnant != "y" && sPetIsPregnant != "n" && sPetIsPregnant != "")
                                        {
                                            fail = true;
                                            errors += "\n invalid sPetIsPregnant for pet " + PetID;
                                        }
                                        break;

                                }
                                if (fail)
                                    break;
                            }

                            if (!fail)
                            {
                                try
                                {
                                    //db: updateHL_CustomersPet
                                    if ((preOrderStatus.IndexOf("preOrderCreated") == 0 || preOrderStatus.IndexOf("preOrderUpdated") == 0)
                                            && sPetName != "" && sPetType != "" && sPetWeight != "" && sPetDateOfBirth != "")
                                    {
                                        DataTable dtResult_updateHL_CustomersPet = updateHL_CustomersPet(CustomerID, PetID, sPetName, sPetOwner, sPetType, sPetBreed, sPetGender, sPetWeight, sPetAllergies, sPetMedications, sPetConditions, sPetDateOfBirth, sPetIsPregnant);
                                        if (dtResult_updateHL_CustomersPet != null && dtResult_updateHL_CustomersPet.Rows != null && dtResult_updateHL_CustomersPet.Rows.Count > 0)
                                        {
                                            string resultStatus = dtResult_updateHL_CustomersPet.Rows[0][0].ToString();
                                            switch (resultStatus)
                                            {
                                                case "new":
                                                    preOrderStatus += ",customerPetCreated";
                                                    break;

                                                default:
                                                    if (resultStatus.IndexOf("error") == 0)
                                                    {
                                                        fail = true;
                                                        errors += "\n updateHL_CustomersPet failed for PetID " + PetID + ". status: " + resultStatus;
                                                    }
                                                    else
                                                        preOrderStatus += "," + resultStatus;

                                                    break;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        fail = true;
                                        errors += "\n failed to add customer pet - bad order of XML fields";
                                    }
                                }
                                catch (Exception e)
                                {
                                    fail = true;
                                    errors += "\n updateHL_CustomersPet failed for pet " + PetID + ". error: " + e.Message;
                                }
                            }

                            break;
                    }
                    if (fail)
                        break;

                }




























            }
            catch (Exception e0)

            {
                fail = true;
                errors += "\n error: " + e0.Message;
            }

            if (fail)
            {
                response = "<HL_errors>error: " + errors + "</HL_errors>";
                DataTable dtResult_updateHL_PreOrders = updateHL_PreOrders(rxToken.ToString(), PreOrderID.ToString(), CustomerID, CustomerName, "error: " + errors + ". status:" + preOrderStatus);
            }
            else
            {
                if (preOrderStatus.IndexOf("preOrderUpdated") == 0)
                    response = "success";
                if (preOrderStatus.IndexOf("preOrderCreated") == 0)
                    response = "<Token>" + rxToken + "</Token>";
                else
                    response = preOrderStatus;

                DataTable dtResult_updateHL_PreOrders = updateHL_PreOrders(rxToken.ToString(), PreOrderID.ToString(), CustomerID, CustomerName, preOrderStatus);
            }
            XmlDocument xd = new XmlDocument();
            xd.LoadXml("<xmldata><status>success</status><message>" + response + "</message></xmldata>");

            return xd;
        }
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public XmlDocument EditPet(string str_rxToken, string poid, string xml, string CustomerID, string CustomerName)
        {
            /*string response = "test";
            XmlDocument xd = new XmlDocument();
            xd.LoadXml("<xmldata><status>success</status><message>" + response + "</message></xmldata>");

            return xd;*/
            return AddPet(str_rxToken, poid, xml, CustomerID, CustomerName);

        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public XmlDocument UpdateVDPreOrder(string str_rxToken, string poid, string xml)
        {
            string response = "error";
            Guid rxToken = Guid.Empty;
            string preOrderStatus = "start";
            bool fail = false;
            string errors = "";
            Guid PreOrderID = Guid.Empty;

            try
            {

                if (str_rxToken != "" && poid != "")
                {
                    preOrderStatus = "preOrder Exists. start update";

                    if (!Guid.TryParse(str_rxToken, out rxToken))
                    {
                        fail = true;
                        errors += "\n invalid PreOrderID";

                    }
                }
                else if (str_rxToken != "" ^ poid != "")
                {
                    fail = true;
                    errors += "\n invalid PreOrderID and rxToken";

                }


                // save xml to file
                string strOrderFileName = "VDPreOrderXML_" + DateTime.Now.ToString("yyyyMMddHHmm");
                if (preOrderStatus == "preOrder Exists. start update")
                    strOrderFileName += "_update";
                string strOrderFilePath = String.Format("{0}\\{1}.txt", ROOT_PATH, strOrderFileName);
                StreamWriter w = new StreamWriter(strOrderFilePath, false);
                w.Write(xml);
                w.Close();

                IFormatProvider culture = new CultureInfo("en-US", true);
                XmlDocument xmldoc = new XmlDocument();

                xml = xml.Replace("&", "&amp;").Replace("'", "&apos;").Replace("\"", "&quot;");
                xmldoc.LoadXml(xml);

                ArrayList curOrderItems = new ArrayList();

                string CustomerID = "";
                string CustomerName = "";

                try
                {

                    XmlNodeList xnodeList = xmldoc.ChildNodes; //.DocumentElement.ChildNodes;
                    foreach (XmlNode xnode in xnodeList)
                    {
                        switch (xnode.Name)
                        {
                            case "RxInfo":

                                XmlNodeList ynodeList = xnode.ChildNodes;
                                foreach (XmlNode ynode in ynodeList)
                                {
                                    XmlNodeList anodeList;
                                    XmlNodeList bnodeList;

                                    switch (ynode.Name)
                                    {
                                        case "PreOrderID":

                                            if (!Guid.TryParse(ynode.InnerText, out PreOrderID) || (poid != "" && poid != ynode.InnerText))
                                            {
                                                fail = true;
                                                errors += "\n invalid PreOrderID";

                                            }
                                            break;

                                        case "PartnerID":

                                            if (ynode.InnerText != "VetDepot")
                                            {
                                                fail = true;
                                                errors += "\n invalid partner";
                                            }
                                            break;

                                        case "CustomerID":
                                            CustomerID = ynode.InnerText;
                                            break;

                                        case "CustomerName":
                                            CustomerName = ynode.InnerText;
                                            break;

                                        case "RxItems":

                                            if (!fail)
                                            {
                                                //update to db preOrder details first
                                                try
                                                {
                                                    //db: updateHL_PreOrders
                                                    if (PreOrderID != Guid.Empty && CustomerID != "" && CustomerName != "")
                                                    {
                                                        string newStatus = "";
                                                        //if new - create rxToken
                                                        if (rxToken == Guid.Empty)
                                                            rxToken = Guid.NewGuid();
                                                        else
                                                            newStatus = "preOrderUpdated";

                                                        DataTable dtResult_updateHL_PreOrders = updateHL_PreOrders(rxToken.ToString(), PreOrderID.ToString(), CustomerID, CustomerName, newStatus);
                                                        if (dtResult_updateHL_PreOrders != null && dtResult_updateHL_PreOrders.Rows != null && dtResult_updateHL_PreOrders.Rows.Count > 0)
                                                        {
                                                            string resultStatus = dtResult_updateHL_PreOrders.Rows[0][0].ToString();
                                                            switch (resultStatus)
                                                            {
                                                                case "new":
                                                                    preOrderStatus = "preOrderCreated";
                                                                    break;

                                                                default:
                                                                    if (resultStatus.IndexOf("error") == 0)
                                                                    {
                                                                        fail = true;
                                                                        errors += "\n updateHL_PreOrders failed for PreOrderID " + PreOrderID.ToString() + ". status: " + resultStatus;
                                                                    }
                                                                    else
                                                                        preOrderStatus = resultStatus;

                                                                    break;
                                                            }
                                                        }
                                                    }
                                                    else
                                                    {
                                                        fail = true;
                                                        errors += "\n failed to add/update preOrder - bad order of XML fields";
                                                    }
                                                }
                                                catch (Exception e1)
                                                {
                                                    fail = true;
                                                    errors += "\n updateHL_PreOrders failed for PreOrderID " + PreOrderID.ToString() + ". error: " + e1.Message;
                                                }
                                            }

                                            //process xml RxItems
                                            anodeList = ynode.ChildNodes;
                                            foreach (XmlNode anode in anodeList)
                                            {
                                                switch (anode.Name)
                                                {
                                                    case "Item":
                                                        string ItemID = "";
                                                        int ItemQuantity = -1;
                                                        string ItemName = "";
                                                        int ItemLineID = -1;
                                                        string ItemImgURL = "";
                                                        int PetID = -1;
                                                        int VetID = -1;
                                                        string RxMethod = "";

                                                        bnodeList = anode.ChildNodes;
                                                        foreach (XmlNode bnode in bnodeList)
                                                        {
                                                            switch (bnode.Name)
                                                            {
                                                                case "ItemID":
                                                                    ItemID = bnode.InnerText;
                                                                    break;
                                                                case "ItemQuantity":
                                                                    if (!int.TryParse(bnode.InnerText, out ItemQuantity) || ItemQuantity <= 0)
                                                                    {
                                                                        fail = true;
                                                                        errors += "\n invalid Quantity for item " + ItemID;
                                                                    }
                                                                    break;
                                                                case "ItemName":
                                                                    ItemName = bnode.InnerText;
                                                                    break;
                                                                case "ItemLineID":
                                                                    if (!int.TryParse(bnode.InnerText, out ItemLineID))
                                                                    {
                                                                        fail = true;
                                                                        errors += "\n invalid ItemLineID for item " + ItemID;
                                                                    }
                                                                    break;
                                                                case "ItemImgURL":
                                                                    ItemImgURL = bnode.InnerText;
                                                                    if (ItemImgURL.IndexOf("https://www.vetdepot.com/") != 0)
                                                                    {
                                                                        fail = true;
                                                                        errors += "\n invalid ItemImgURL for item " + ItemID;
                                                                    }
                                                                    break;

                                                                //the following fields are only for updates:
                                                                case "PetID":
                                                                    if (!int.TryParse(bnode.InnerText, out PetID))
                                                                    {
                                                                        fail = true;
                                                                        errors += "\n invalid PetID for item " + ItemID;
                                                                    }
                                                                    break;
                                                                case "VetID":
                                                                    if (!int.TryParse(bnode.InnerText, out VetID))
                                                                    {
                                                                        fail = true;
                                                                        errors += "\n invalid VetID for item " + ItemID;
                                                                    }
                                                                    break;
                                                                case "RxMethod":
                                                                    RxMethod = bnode.InnerText;
                                                                    break;
                                                            }
                                                            if (fail)
                                                                break;
                                                        }

                                                        if (!fail)
                                                        {
                                                            try
                                                            {
                                                                //db: updateHL_PreOrdersRxItem
                                                                if ((preOrderStatus.IndexOf("preOrderCreated") == 0 || preOrderStatus.IndexOf("preOrderUpdated") == 0)
                                                                        && ItemID != "" && ItemLineID >= 0 && ItemName != "" && ItemQuantity >= 0 && ItemImgURL != "")
                                                                {
                                                                    DataTable dtResult_updateHL_PreOrdersRxItem =
                                                                                updateHL_PreOrdersRxItem(PreOrderID.ToString(), ItemID, ItemLineID, ItemName,
                                                                                                            ItemQuantity, ItemImgURL, PetID, VetID, RxMethod);
                                                                    if (dtResult_updateHL_PreOrdersRxItem != null && dtResult_updateHL_PreOrdersRxItem.Rows != null && dtResult_updateHL_PreOrdersRxItem.Rows.Count > 0)
                                                                    {
                                                                        string resultStatus = dtResult_updateHL_PreOrdersRxItem.Rows[0][0].ToString();
                                                                        switch (resultStatus)
                                                                        {
                                                                            case "new":
                                                                                preOrderStatus += ",preOrderItemCreated";
                                                                                break;

                                                                            default:
                                                                                if (resultStatus.IndexOf("error") == 0)
                                                                                {
                                                                                    fail = true;
                                                                                    errors += "\n updateHL_PreOrdersRxItem failed for ItemLineID " + ItemLineID.ToString() + ". status: " + resultStatus;
                                                                                }
                                                                                else
                                                                                    preOrderStatus += "," + resultStatus;

                                                                                break;
                                                                        }
                                                                    }
                                                                }
                                                                else
                                                                {
                                                                    fail = true;
                                                                    errors += "\n failed to add preOrder item - bad order of XML fields";
                                                                }

                                                            }
                                                            catch (Exception e)
                                                            {
                                                                fail = true;
                                                                errors += "\n updateHL_PreOrdersRxItem failed for item " + ItemID + ". error: " + e.Message; ;
                                                            }
                                                        }

                                                        break;
                                                }
                                                if (fail)
                                                    break;
                                            }
                                            break;

                                        case "Pets":
                                            anodeList = ynode.ChildNodes;
                                            foreach (XmlNode anode in anodeList)
                                            {
                                                switch (anode.Name)
                                                {
                                                    case "Pet":

                                                        //pet vars
                                                        int PetID = -1;
                                                        string sPetName = "";
                                                        string sPetOwner = "";
                                                        string sPetType = "";
                                                        string sPetBreed = "";
                                                        string sPetGender = "";
                                                        string sPetWeight = "";
                                                        string sPetAllergies = "";
                                                        string sPetMedications = "";
                                                        string sPetConditions = "";
                                                        string sPetDateOfBirth = "";
                                                        string sPetIsPregnant = "";

                                                        bnodeList = anode.ChildNodes;
                                                        foreach (XmlNode bnode in bnodeList)
                                                        {
                                                            switch (bnode.Name)
                                                            {
                                                                case "PetID":
                                                                    if (!int.TryParse(bnode.InnerText.Replace("PET-", ""), out PetID))
                                                                    {
                                                                        fail = true;
                                                                        errors += "\n invalid PetID for one of the customer's pets";
                                                                    }
                                                                    break;
                                                                case "PetName":
                                                                    sPetName = bnode.InnerText;
                                                                    break;
                                                                case "PetOwner":
                                                                    sPetOwner = bnode.InnerText;
                                                                    break;
                                                                case "PetType":
                                                                    sPetType = bnode.InnerText;
                                                                    break;
                                                                case "PetBreed":
                                                                    sPetBreed = bnode.InnerText;
                                                                    break;
                                                                case "PetGender":
                                                                    sPetGender = bnode.InnerText;
                                                                    if (sPetGender != "f" && sPetGender != "m" && sPetGender != "")
                                                                    {
                                                                        fail = true;
                                                                        errors += "\n invalid PetGender for pet " + PetID;
                                                                    }
                                                                    break;
                                                                case "PetWeight":
                                                                    sPetWeight = bnode.InnerText;
                                                                    decimal dPetWeight = 0;
                                                                    if (!decimal.TryParse(sPetWeight, out dPetWeight) || dPetWeight <= 0)
                                                                    {
                                                                        fail = true;
                                                                        errors += "\n invalid PetWeight for pet " + PetID;
                                                                    }
                                                                    break;
                                                                case "PetAllergies":
                                                                    sPetAllergies = bnode.InnerText;
                                                                    break;
                                                                case "PetMedications":
                                                                    sPetMedications = bnode.InnerText;
                                                                    break;
                                                                case "PetConditions":
                                                                    sPetConditions = bnode.InnerText;
                                                                    break;
                                                                case "PetDateOfBirth":
                                                                    sPetDateOfBirth = bnode.InnerText;
                                                                    DateTime dDOB;
                                                                    //should match yyyy-mm-dd
                                                                    if (!DateTime.TryParseExact(sPetDateOfBirth, "yyyy-MM-dd", new CultureInfo("en-US"),
                                                                        DateTimeStyles.None, out dDOB))
                                                                    {
                                                                        fail = true;
                                                                        errors += "\n invalid PetDateOfBirth for pet " + PetID;
                                                                    }
                                                                    break;
                                                                case "PetIsPregnant":
                                                                    sPetIsPregnant = bnode.InnerText.ToLower();
                                                                    if (sPetIsPregnant != "y" && sPetIsPregnant != "n" && sPetIsPregnant != "")
                                                                    {
                                                                        fail = true;
                                                                        errors += "\n invalid sPetIsPregnant for pet " + PetID;
                                                                    }
                                                                    break;

                                                            }
                                                            if (fail)
                                                                break;
                                                        }

                                                        if (!fail)
                                                        {
                                                            try
                                                            {
                                                                //db: updateHL_CustomersPet
                                                                if ((preOrderStatus.IndexOf("preOrderCreated") == 0 || preOrderStatus.IndexOf("preOrderUpdated") == 0)
                                                                        && PetID >= 0 && sPetName != "" && sPetType != "" && sPetWeight != "" && sPetDateOfBirth != "")
                                                                {
                                                                    DataTable dtResult_updateHL_CustomersPet = updateHL_CustomersPet(CustomerID, PetID, sPetName, sPetOwner, sPetType, sPetBreed, sPetGender, sPetWeight, sPetAllergies, sPetMedications, sPetConditions, sPetDateOfBirth, sPetIsPregnant);
                                                                    if (dtResult_updateHL_CustomersPet != null && dtResult_updateHL_CustomersPet.Rows != null && dtResult_updateHL_CustomersPet.Rows.Count > 0)
                                                                    {
                                                                        string resultStatus = dtResult_updateHL_CustomersPet.Rows[0][0].ToString();
                                                                        switch (resultStatus)
                                                                        {
                                                                            case "new":
                                                                                preOrderStatus += ",customerPetCreated";
                                                                                break;

                                                                            default:
                                                                                if (resultStatus.IndexOf("error") == 0)
                                                                                {
                                                                                    fail = true;
                                                                                    errors += "\n updateHL_CustomersPet failed for PetID " + PetID + ". status: " + resultStatus;
                                                                                }
                                                                                else
                                                                                    preOrderStatus += "," + resultStatus;

                                                                                break;
                                                                        }
                                                                    }
                                                                }
                                                                else
                                                                {
                                                                    fail = true;
                                                                    errors += "\n failed to add customer pet - bad order of XML fields";
                                                                }
                                                            }
                                                            catch (Exception e)
                                                            {
                                                                fail = true;
                                                                errors += "\n updateHL_CustomersPet failed for pet " + PetID + ". error: " + e.Message;
                                                            }
                                                        }

                                                        break;
                                                }
                                                if (fail)
                                                    break;
                                            }
                                            break;

                                        case "Vets":
                                            anodeList = ynode.ChildNodes;
                                            foreach (XmlNode anode in anodeList)
                                            {
                                                switch (anode.Name)
                                                {
                                                    case "Vet":

                                                        //Vet vars
                                                        int VetID = -1;
                                                        string sVetName = "";
                                                        string sVetClinic = "";
                                                        string sVetPhone = "";
                                                        string sVetFax = "";
                                                        string sVetStateCode = "";
                                                        string sVetPostalCode = "";

                                                        bnodeList = anode.ChildNodes;
                                                        foreach (XmlNode bnode in bnodeList)
                                                        {
                                                            switch (bnode.Name)
                                                            {
                                                                case "VetID":
                                                                    if (!int.TryParse(bnode.InnerText.Replace("VET-", ""), out VetID))
                                                                    {
                                                                        fail = true;
                                                                        errors += "\n invalid VetID for one of the customer's vets";
                                                                    }
                                                                    break;
                                                                case "VetName":
                                                                    sVetName = bnode.InnerText;
                                                                    break;
                                                                case "VetClinic":
                                                                    sVetClinic = bnode.InnerText;
                                                                    break;
                                                                case "VetPhone":
                                                                    sVetPhone = bnode.InnerText;
                                                                    break;
                                                                case "VetFax":
                                                                    sVetFax = bnode.InnerText;
                                                                    break;
                                                                case "VetStateCode":
                                                                    sVetStateCode = bnode.InnerText;
                                                                    break;
                                                                case "VetPostalCode":
                                                                    sVetPostalCode = bnode.InnerText;
                                                                    break;
                                                            }
                                                            if (fail)
                                                                break;
                                                        }

                                                        if (!fail)
                                                        {
                                                            try
                                                            {
                                                                //db: updateHL_CustomersVet
                                                                if ((preOrderStatus.IndexOf("preOrderCreated") == 0 || preOrderStatus.IndexOf("preOrderUpdated") == 0)
                                                                        && VetID >= 0 && sVetName != "" && sVetPhone != "")
                                                                {
                                                                    DataTable dtResult_updateHL_CustomersVet = updateHL_CustomersVet(CustomerID, VetID, sVetName, sVetClinic, sVetPhone, sVetFax, sVetStateCode, sVetPostalCode);
                                                                    if (dtResult_updateHL_CustomersVet != null && dtResult_updateHL_CustomersVet.Rows != null && dtResult_updateHL_CustomersVet.Rows.Count > 0)
                                                                    {

                                                                        string resultStatus = dtResult_updateHL_CustomersVet.Rows[0][0].ToString();
                                                                        switch (resultStatus)
                                                                        {
                                                                            case "new":
                                                                                preOrderStatus += ",customerVetCreated";
                                                                                break;

                                                                            default:
                                                                                if (resultStatus.IndexOf("error") == 0)
                                                                                {
                                                                                    fail = true;
                                                                                    errors += "\n updateHL_CustomersVet failed for VetID " + VetID + ". status: " + resultStatus;
                                                                                }
                                                                                else
                                                                                    preOrderStatus += "," + resultStatus;

                                                                                break;
                                                                        }

                                                                    }
                                                                }
                                                                else
                                                                {
                                                                    fail = true;
                                                                    errors += "\n failed to add customer Vet - bad order of XML fields";
                                                                }
                                                            }
                                                            catch (Exception e)
                                                            {
                                                                fail = true;
                                                                errors += "\n updateHL_CustomersVet failed for Vet " + VetID + ". error: " + e.Message;
                                                            }
                                                        }

                                                        break;
                                                }
                                                if (fail)
                                                    break;
                                            }
                                            break;
                                    }
                                    if (fail)
                                        break;
                                }
                                break;
                        }
                        if (fail)
                            break;
                    }
                }
                catch (Exception e0)
                {
                    fail = true;
                    errors += "\n error: " + e0.Message;
                }

                if (fail)
                {
                    response = "<HL_errors>error: " + errors + "</HL_errors>";
                    DataTable dtResult_updateHL_PreOrders = updateHL_PreOrders(rxToken.ToString(), PreOrderID.ToString(), CustomerID, CustomerName, "error: " + errors + ". status:" + preOrderStatus);
                }
                else
                {
                    if (preOrderStatus.IndexOf("preOrderUpdated") == 0)
                        response = "success";
                    if (preOrderStatus.IndexOf("preOrderCreated") == 0)
                        response = "<Token>" + rxToken + "</Token>";
                    else
                        response = preOrderStatus;

                    DataTable dtResult_updateHL_PreOrders = updateHL_PreOrders(rxToken.ToString(), PreOrderID.ToString(), CustomerID, CustomerName, preOrderStatus);
                }

            }
            catch (Exception ex)
            {
                response = "<HL_errors>error: " + ex.Message + "</HL_errors>";
            }

            //return response;
            /*
             * cXmlResponse cx = new cXmlResponse();
            cx.status = "success";
            cx.message = response;
            return (cXmlResponse)cx;
            */

            XmlDocument xd = new XmlDocument();
            xd.LoadXml("<xmldata><status>success</status><message>" + response + "</message></xmldata>");

            return xd;

        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public XmlDocument GetVDPreOrder(string rxToken, string poid)
        {
            string response = "error";
            string CustomerId = "";
            string preOrderStatus = "";
            bool fail = false;
            string xmlResult = "";
            string errors = "";

            try
            {

                DataSet dsGetHL_PreOrders = GetHL_PreOrders(rxToken, poid);
                if (dsGetHL_PreOrders != null && dsGetHL_PreOrders.Tables != null && dsGetHL_PreOrders.Tables.Count > 0)
                {
                    for (int i = 0; i < dsGetHL_PreOrders.Tables.Count; i++)
                    {
                        DataTable dt = dsGetHL_PreOrders.Tables[i];
                        switch (i)
                        {
                            case 0:
                                CustomerId = dt.Rows[0][0].ToString();
                                preOrderStatus = dt.Rows[0][1].ToString();
                                if (preOrderStatus.IndexOf("preOrderCreated") != 0 && preOrderStatus.IndexOf("preOrderUpdated") != 0)
                                {
                                    fail = true;
                                    errors += "preOrderStatus invalid: " + preOrderStatus;
                                }
                                /*else
                                {
                                    xmlResult = "<RxInfo>" +
                                                     "<PreOrderID>" + poid + "</PreOrderID>" +
                                                     "<CustomerID>" + CustomerId + "</CustomerID>";
                                }
                                */
                                break;

                            case 1:
                                xmlResult += dt.Rows[0][0].ToString().Replace("</RxInfo>", "").Replace("preOrderId>", "PreOrderID>")
                                                .Replace("CustomerId>", "CustomerID>");
                                break;

                            default:
                                xmlResult += dt.Rows[0][0].ToString().Replace("PartNumber>", "ItemID>");
                                break;
                        }
                        if (fail)
                        {
                            break;
                        }

                    }
                }
                else
                {
                    fail = true;
                    errors += "no data";
                }

                if (fail)
                {
                    //error
                    response = "<HL_errors>error: " + errors + "</HL_errors>";
                }
                else
                {
                    xmlResult += "</RxInfo>";
                    response = xmlResult;

                }
            }
            catch (Exception ex)
            {
                response = "<HL_errors>error: " + ex.Message + "</HL_errors>";
            }

            //return response;
            /*
            cXmlResponse cx = new cXmlResponse();
            cx.status = "success";
            cx.message = response;
            return (cXmlResponse)cx;
            */

            XmlDocument xd = new XmlDocument();
            xd.LoadXml(response);

            return xd;
        }

        private DataSet GetHL_PreOrders(string rxToken, string poid)
        {

            //first part - get non xml data

            SqlConnection myConnection = new SqlConnection(HL_CONN);
            SqlCommand myCommand = new SqlCommand("GetHL_PreOrders0", myConnection);
            myCommand.CommandType = CommandType.StoredProcedure;

            myCommand.Parameters.AddWithValue("@rxToken", rxToken);
            myCommand.Parameters.AddWithValue("@PreOrderID", poid);

            SqlDataAdapter myDataAdapter = new SqlDataAdapter(myCommand);
            DataSet myDataSet = new DataSet();

            int numberOfRows = 0;

            try
            {
                myConnection.Open();
                numberOfRows = myDataAdapter.Fill(myDataSet);
            }
            catch (SqlException ex)
            {
                //Log Error
                myDataSet.Tables.Add();
                myDataSet.Tables[0].Rows.Add("error", ex);
            }
            finally
            {
                if (myCommand != null)
                    myCommand.Dispose();
                if (myConnection != null)
                    myConnection.Close();
            }

            //second part - get xml data
            if (numberOfRows > 0)
            {
                myConnection = new SqlConnection(HL_CONN);
                myCommand = new SqlCommand("GetHL_PreOrders", myConnection);
                myCommand.CommandType = CommandType.StoredProcedure;

                myCommand.Parameters.AddWithValue("@rxToken", rxToken);
                myCommand.Parameters.AddWithValue("@PreOrderID", poid);

                try
                {
                    myConnection.Open();

                    XmlReader xmlr = myCommand.ExecuteXmlReader();

                    xmlr.Read();
                    int i = 0;
                    while (xmlr.ReadState != System.Xml.ReadState.EndOfFile)
                    {
                        i++;
                        string sData = xmlr.ReadOuterXml();

                        myDataSet.Tables.Add();
                        myDataSet.Tables[i].Columns.Add("Column1", typeof(string));
                        myDataSet.Tables[i].Rows.Add(sData);

                    }

                    //int numberOfRows = myDataAdapter.Fill(myDataSet);
                }
                catch (SqlException ex)
                {
                    //Log Error
                    myDataSet.Tables.Add();
                    myDataSet.Tables[0].Rows.Add("error", ex);
                }
                finally
                {
                    if (myCommand != null)
                        myCommand.Dispose();
                    if (myConnection != null)
                        myConnection.Close();
                }
            }
            return myDataSet;
        }

        private DataTable updateHL_CustomersVet(string CustomerID, int VetID, string sVetName, string sVetClinic,
                                                string sVetPhone, string sVetFax, string sVetStateCode, string sVetPostalCode)
        {
            SqlConnection myConnection = new SqlConnection(HL_CONN);

            SqlCommand myCommand = new SqlCommand("updateHL_CustomersVet", myConnection);
            myCommand.CommandType = CommandType.StoredProcedure;

            myCommand.Parameters.AddWithValue("CustomerID", CustomerID);
            myCommand.Parameters.AddWithValue("VetID", VetID);
            myCommand.Parameters.AddWithValue("sVetName", sVetName);
            myCommand.Parameters.AddWithValue("sVetClinic", sVetClinic);
            myCommand.Parameters.AddWithValue("sVetPhone", sVetPhone);
            myCommand.Parameters.AddWithValue("sVetFax", sVetFax);
            myCommand.Parameters.AddWithValue("sVetStateCode", sVetStateCode);
            myCommand.Parameters.AddWithValue("sVetPostalCode", sVetPostalCode);

            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(myCommand);

            try
            {
                myConnection.Open();
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                dt.Rows.Add("error", ex);
            }
            finally
            {
                if (myConnection != null)
                    if (myConnection.State == ConnectionState.Open)
                        myConnection.Close();
            }

            return dt;
        }

        private DataTable updateHL_CustomersPet(string CustomerID, int PetID, string sPetName, string sPetOwner,
                                                string sPetType, string sPetBreed, string sPetGender, string sPetWeight,
                                                string sPetAllergies, string sPetMedications,
                                                string sPetConditions, string sPetDateOfBirth, string sPetIsPregnant)
        {
            SqlConnection myConnection = new SqlConnection(HL_CONN);

            SqlCommand myCommand = new SqlCommand("updateHL_CustomersPet", myConnection);
            myCommand.CommandType = CommandType.StoredProcedure;

            myCommand.Parameters.AddWithValue("CustomerID", CustomerID);
            myCommand.Parameters.AddWithValue("PetID", PetID);
            myCommand.Parameters.AddWithValue("sPetName", sPetName);
            myCommand.Parameters.AddWithValue("sPetOwner", sPetOwner);
            myCommand.Parameters.AddWithValue("sPetType", sPetType);
            myCommand.Parameters.AddWithValue("sPetBreed", sPetBreed);
            myCommand.Parameters.AddWithValue("sPetGender", sPetGender);
            myCommand.Parameters.AddWithValue("sPetWeight", sPetWeight);
            myCommand.Parameters.AddWithValue("sPetAllergies", sPetAllergies);
            myCommand.Parameters.AddWithValue("sPetMedications", sPetMedications);
            myCommand.Parameters.AddWithValue("sPetConditions", sPetConditions);
            myCommand.Parameters.AddWithValue("sPetDateOfBirth", sPetDateOfBirth);
            myCommand.Parameters.AddWithValue("sPetIsPregnant", sPetIsPregnant);

            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(myCommand);

            try
            {
                myConnection.Open();
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                dt.Rows.Add("error", ex);
            }
            finally
            {
                if (myConnection != null)
                    if (myConnection.State == ConnectionState.Open)
                        myConnection.Close();
            }

            return dt;
        }

        private DataTable updateHL_PreOrdersRxItem(string PreOrderID, string ItemID, int ItemLineID,
                                                    string ItemName, int ItemQuantity, string ItemImgURL,
                                                    int PetID, int VetID, string RxMethod)
        {
            SqlConnection myConnection = new SqlConnection(HL_CONN);

            SqlCommand myCommand = new SqlCommand("updateHL_PreOrdersRxItem", myConnection);
            myCommand.CommandType = CommandType.StoredProcedure;

            myCommand.Parameters.AddWithValue("PreOrderID", PreOrderID);
            myCommand.Parameters.AddWithValue("ItemID", ItemID);
            myCommand.Parameters.AddWithValue("ItemLineID", ItemLineID);
            myCommand.Parameters.AddWithValue("ItemName", ItemName);
            myCommand.Parameters.AddWithValue("ItemQuantity", ItemQuantity);
            myCommand.Parameters.AddWithValue("ItemImgURL", ItemImgURL);
            myCommand.Parameters.AddWithValue("PetID", PetID);
            myCommand.Parameters.AddWithValue("VetID", VetID);
            myCommand.Parameters.AddWithValue("RxMethod", RxMethod);

            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(myCommand);

            try
            {
                myConnection.Open();
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                dt.Rows.Add("error", ex);
            }
            finally
            {
                if (myConnection != null)
                    if (myConnection.State == ConnectionState.Open)
                        myConnection.Close();
            }

            return dt;
        }

        private static DataTable updateHL_PreOrders(string rxToken, string PreOrderID, string CustomerID,
                                                    string CustomerName, string newStatus)
        {
            SqlConnection myConnection = new SqlConnection(HL_CONN);

            SqlCommand myCommand = new SqlCommand("updateHL_PreOrders", myConnection);
            myCommand.CommandType = CommandType.StoredProcedure;

            myCommand.Parameters.AddWithValue("rxToken", rxToken);
            myCommand.Parameters.AddWithValue("PreOrderID", PreOrderID);
            myCommand.Parameters.AddWithValue("CustomerID", CustomerID);
            myCommand.Parameters.AddWithValue("CustomerName", CustomerName);
            myCommand.Parameters.AddWithValue("newStatus", newStatus);

            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(myCommand);

            try
            {
                myConnection.Open();
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                dt.Rows.Add("error", ex);
            }
            finally
            {
                if (myConnection != null)
                    if (myConnection.State == ConnectionState.Open)
                        myConnection.Close();
            }

            return dt;
        }
    }

    public class cXmlResponse
    {
        public string status;
        public string message;
    }
}



