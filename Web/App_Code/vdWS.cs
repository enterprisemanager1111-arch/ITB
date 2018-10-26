using System;
using System.Web.Services;
using System.IO;
using System.Xml;
using System.Globalization;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Data.SqlClient;
using System.Web.Script.Services;
using System.Web;
using System.Web.Hosting;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Net.Mail;
using System.Configuration;

/// <summary>
/// Summary description for vdWS
/// </summary>
[WebService(Namespace = "https://vetshipper.com")]
//[WebService(Namespace = "https://www.heartlandvetsupply.com")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
[System.Web.Script.Services.ScriptService]
public class vdWS : System.Web.Services.WebService {

    public vdWS () {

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


    private static void SaveData(string sql)
    {
        SqlConnection myConnection = new SqlConnection(HL_CONN);

        SqlCommand myCommand = new SqlCommand();
        myCommand.CommandType = CommandType.Text;
        myCommand.Connection = myConnection;
        myCommand.CommandText = sql;

        try
        {
            myCommand.Connection.Open();
            myCommand.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            string ss = ex.Message;
            ss = "";
        }
        finally
        {
            if (myConnection != null)
                if (myConnection.State == ConnectionState.Open)
                    myConnection.Close();
        }
    }


    [WebMethod]
    public String PopupOpenNotify(string data)
    {
        addError("Heartland Popup Opened", "");

        string subject = "Heartland Rx Popup Opened";
        if (data.IndexOf("error") > -1)
            subject = "Heartland Rx Popup Error";

        string body = "POID: " + data;
        if (data.IndexOf("error") > -1)
            body = "ERROR: " + data;
        
        Task t = new Task(() => { EmailService.SendEmail("wecare@vetdepot.com", "Vet Depot", subject, body, ""); });
        t.Start();

        t = new Task(() => { EmailService.SendEmail("avisarhagay@gmail.com", "Hagay Avisar", subject, body, ""); });
        t.Start();

        return "";
    }


    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
    public XmlDocument NewVDPreOrder(string xml)
    {
        addError("METHOD: NewVDPreOrder", "xml: " + xml);

        return UpdateVDPreOrder("", "", xml, "");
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

        addError("METHOD: AddVet", "rxToken: " + str_rxToken + "  poid: " + poid + "  xml: " + xml + "  CustID: " + CustomerID + "  CustName: " + CustomerName);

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
            XmlNodeList anodeList;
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
            //So we are removing these error status updates as it is hanging later orders...
            //DataTable dtResult_updateHL_PreOrders = updateHL_PreOrders(rxToken.ToString(), PreOrderID.ToString(), CustomerID, CustomerName, "error: " + errors + ". status:" + preOrderStatus);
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
    public XmlDocument VetLookup(string vetName, string clinicName, string city, string state)
    {
        string ret = "";
        //vets are separated by ^ character
        //fields within a vet are separated by | character
        //   NAME|CLINIC|CITY|STATE|ZIP|PHONE|FAX^NAME|CLINIC|CITY|STATE|ZIP|PHONE|FAX^NAME|CLINIC|CITY|STATE|ZIP|PHONE|FAX
        //var serviceReturn = "Dr. James Donald|Donald's Great Clinic|San Jose|CA|95035|(408) 444-4444|(408) 555-5555^Dr. John Colorado|John's CO Clinic|Arvada|CO|80007|(303) 444-4444|(303) 555-5555";

        //VetLookup_ByCityState
        //@City, @State

        //VetLookup_ByClinic
        //@ClinicName

        //VetLookup_ByName
        //@PrescriberName

        DataSet ds = null;
        if (city.Trim().Length > 0 && state.Trim().Length > 0)
            ds = VetLookupCityState(city.Trim(), state.Trim());
        else if (vetName.Trim().Length > 0)
            ds = VetLookupPrescriberName(vetName.Trim());
        else
            ds = VetLookupClinicName(clinicName.Trim());

        if(ds.Tables[0].Rows.Count > 0)
        {
            foreach(DataRow dr in ds.Tables[0].Rows)
            {
                if (ret.Length > 0)
                    ret = ret + "^";

                string drName = dr["PrescriberName"].ToString().Trim();
                string cName = dr["ClinicName"].ToString().Trim();
                string sAddress = dr["Address"].ToString().Trim();
                string sCity = dr["City"].ToString().Trim();
                string sState = dr["State"].ToString().Trim();
                string zip = dr["Zip"].ToString().Trim();
                string phone = dr["Phone"].ToString().Trim();
                string fax = dr["Fax"].ToString().Trim();

                //NAME|CLINIC|CITY|STATE|ZIP|PHONE|FAX
                ret = ret + drName + "|" + cName + "|" + sCity + "|" + sState + "|" + zip + "|" + phone + "|" + fax;
            }
        }
        
        //ret = "Dr. James Donald|Donald's Great Clinic|San Jose|CA|95035|(408) 444-4444|(408) 555-5555^Dr. John Colorado|John's CO Clinic|Arvada|CO|80007|(303) 444-4444|(303) 555-5555";
        ret = "<xml><data>" + ret.Replace("&", "&amp;") + "</data></xml>";
        XmlDocument xDoc = new XmlDocument();
        xDoc.LoadXml(ret);
        return xDoc;
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
    public XmlDocument EditVet(string str_rxToken, string poid, string xml, string CustomerID, string CustomerName)
    {
        addError("METHOD: EditVet", "rxToken: " + str_rxToken + "  poid: " + poid + "  xml: " + xml + "  CustID: " + CustomerID + "  CustName: " + CustomerName);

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
        addError("METHOD: AddPet", "rxToken: " + str_rxToken + "  poid: " + poid + "  xml: " + xml + "  CustID: " + CustomerID + "  CustName: " + CustomerName);

        string response = "error";
        Guid rxToken = Guid.Empty;
        string preOrderStatus = "start";
        bool fail = false;
        string errors = "";
        Guid PreOrderID = Guid.Empty;
        try
        {
            if (xml == null) xml = "";
            //addError("AddPet xml", xml);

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

            if (!Guid.TryParse(poid, out PreOrderID) )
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
            XmlNodeList anodeList;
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
                                                    //fail = true;
                                                    //errors += "\n invalid PetWeight for pet " + PetID;
                                                    sPetWeight = "1";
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
                                                if (!DateTime.TryParse(sPetDateOfBirth, out dDOB))
                                                {
                                                    addError("PET DOB FAIL - setting to 1/1/2010", sPetDateOfBirth);
                                                    sPetDateOfBirth = "2010-01-01";
                                                }
                                                else
                                                    sPetDateOfBirth = dDOB.Year.ToString() + "-" + dDOB.Month.ToString() + "-" + dDOB.Day.ToString();
                                                break;
                                            case "PetIsPregnant":
                                                sPetIsPregnant = bnode.InnerText.ToLower();
                                                if (sPetIsPregnant != "y" && sPetIsPregnant != "n" && sPetIsPregnant != "")
                                                {
                                                    fail = true;
                                                    errors += "\n invalid sPetIsPregnant(x) for pet " + PetID;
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
            //So we are removing these error status updates as it is hanging later orders...
            //DataTable dtResult_updateHL_PreOrders = updateHL_PreOrders(rxToken.ToString(), PreOrderID.ToString(), CustomerID, CustomerName, "error: " + errors + ". status:" + preOrderStatus);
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
        addError("METHOD: EditPet", "rxToken: " + str_rxToken + "  poid: " + poid + "  xml: " + xml + "  CustID: " + CustomerID + "  CustName: " + CustomerName);

        /*string response = "test";
        XmlDocument xd = new XmlDocument();
        xd.LoadXml("<xmldata><status>success</status><message>" + response + "</message></xmldata>");

        return xd;*/
        return AddPet(str_rxToken, poid, xml, CustomerID, CustomerName);

    }

    //public string ToStringFromXmlNode(this System.Xml.XmlNode node, int indentation)
    //{
    //    using (var sw = new System.IO.StringWriter())
    //    {
    //        using (var xw = new System.Xml.XmlTextWriter(sw))
    //        {
    //            xw.Formatting = System.Xml.Formatting.Indented;
    //            xw.Indentation = indentation;
    //            node.WriteContentTo(xw);
    //        }
    //        return sw.ToString();
    //    }
    //}

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
    public XmlDocument UpdateVDPreOrder(string str_rxToken, string poid, string xml, string rxXml)
    {
        string response = "error";
        Guid rxToken = Guid.Empty;
        string preOrderStatus = "start";
        bool fail = false;
        string errors = "";
        Guid PreOrderID = Guid.Empty;
        XmlDocument rxDoc = null;

        try
        {
            addError("METHOD: UpdateVDPreOrder", DateTime.UtcNow.ToShortDateString() + " " + DateTime.UtcNow.ToShortTimeString() + " poid: " + poid + " rxXml: " + rxXml + "  xml: " + xml);

            if (rxXml.Trim().Length > 0)
            {
                try
                {
                    rxXml = rxXml.Replace("&nbsp;", " ");
                    rxDoc = new XmlDocument();
                    rxDoc.LoadXml(rxXml);
                }
                catch (Exception ex)
                {
                    addError("rxXml error: " + ex.Message, ex.StackTrace);
                }
            }

            if (str_rxToken != "" && poid != "")
            {
                preOrderStatus = "preOrder Exists. start update";

                if (!Guid.TryParse(str_rxToken, out rxToken))
                {
                    fail = true;
                    errors += "\n invalid PreOrderID";
                    addError("Invalid PreOrderID: " + str_rxToken, "");
                }
            }
            else if (str_rxToken != "" ^ poid != "")
            {
                fail = true;
                errors += "\n invalid PreOrderID and rxToken";
                addError("Invalid rxtoken and PreOrderID: " + str_rxToken + "  and  " + poid, "");

            }

            IFormatProvider culture = new CultureInfo("en-US", true);
            XmlDocument xmldoc = new XmlDocument();
            try
            {
                if (xml == null || xml.Trim().Length == 0)
                {
                    xmldoc = GetVDPreOrder(str_rxToken, poid);

                    string theXml = "";
                    using (var stringWriter = new StringWriter())
                    using (var xmlTextWriter = XmlWriter.Create(stringWriter))
                    {
                        xmldoc.WriteTo(xmlTextWriter);
                        xmlTextWriter.Flush();
                        theXml = stringWriter.GetStringBuilder().ToString();
                    }
                }
                else
                {
                    xml = xml.Replace("&", "&amp;").Replace("'", "&apos;").Replace("\"", "&quot;");
                    xmldoc.LoadXml(xml);
                }
            }
            catch (Exception ex)
            {
                addError("xml doc load error: " + ex.Message, "");
                throw ex;
            }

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
                                            addError("Invalid PreOrderID A", "");
                                        }
                                        break;

                                    case "PartnerID":

                                        if (ynode.InnerText != "VetDepot")
                                        {
                                            fail = true;
                                            errors += "\n invalid partner";
                                            addError("Invalid partner", "");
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
                                                                    addError("updateHL_PreOrders failed for PreOrderID " + PreOrderID.ToString() + ". status: " + resultStatus, "");
                                                                }
                                                                else
                                                                    preOrderStatus = resultStatus;

                                                                break;
                                                        }
                                                    }
                                                    else
                                                        addError("Post pre-order update count ZERO", PreOrderID.ToString());
                                                }
                                                else
                                                {
                                                    fail = true;
                                                    errors += "\n failed to add/update preOrder - bad order of XML fields";
                                                    addError("failed to add/update preOrder - bad order of XML fields", "");
                                                }
                                            }
                                            catch (Exception e1)
                                            {
                                                fail = true;
                                                errors += "\n updateHL_PreOrders failed for PreOrderID " + PreOrderID.ToString() + ". error: " + e1.Message;
                                                addError("updateHL_PreOrders failed for PreOrderID " + PreOrderID.ToString() + ". error: " + e1.Message, "");
                                            }
                                        }

                                        List<MatchItem> matchItems = new List<MatchItem>();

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
                                                                    addError("invalid Quantity for item " + ItemID, "");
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
                                                                    addError("invalid ItemLineID for item " + ItemID, "");
                                                                }
                                                                break;
                                                            case "ItemImgURL":
                                                                ItemImgURL = bnode.InnerText;
                                                                if (ItemImgURL.IndexOf("https://www.vetdepot.com/") != 0)
                                                                {
                                                                    fail = true;
                                                                    errors += "\n invalid ItemImgURL for item " + ItemID;
                                                                    addError("invalid ItemImgURL for item " + ItemID, "");
                                                                }
                                                                break;

                                                            //the following fields are only for updates:
                                                            case "PetID":
                                                                if (!int.TryParse(bnode.InnerText, out PetID))
                                                                {
                                                                    fail = true;
                                                                    errors += "\n invalid PetID for item " + ItemID;
                                                                    addError("invalid PetID for item " + ItemID, "");
                                                                }
                                                                break;
                                                            case "VetID":
                                                                if (!int.TryParse(bnode.InnerText, out VetID))
                                                                {
                                                                    fail = true;
                                                                    errors += "\n invalid VetID for item " + ItemID;
                                                                    addError("invalid VetID for item " + ItemID, "");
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
                                                            addError("1", "");

                                                            //db: updateHL_PreOrdersRxItem
                                                            if ((preOrderStatus.IndexOf("preOrderCreated") == 0 || preOrderStatus.IndexOf("preOrderUpdated") == 0)
                                                                    && ItemID != "" && ItemLineID >= 0 && ItemName != "" && ItemQuantity >= 0 && ItemImgURL != "")
                                                            {
                                                                addError("2", "");

                                                                PetID = -1;
                                                                VetID = -1;
                                                                RxMethod = "";


                                                                //ItemID is populated above
                                                                //so now we need to match the RxItem line with the item id


                                                                //get petid, vetid, and rxmethod from xml
                                                                try
                                                                {
                                                                    if (rxDoc != null)
                                                                    {
                                                                        XmlNodeList xList = rxDoc.SelectNodes("//Item");
                                                                        //for (int tt = 0; tt < xList.Count; tt++)
                                                                        //{
                                                                        //    XmlNode xNode = xList[tt];

                                                                        //    string sID = xNode.SelectSingleNode("ID").InnerText;

                                                                        //    if(ItemID == sID)
                                                                        //    {
                                                                        //        //we have a match
                                                                        //        string sPetID = xNode.SelectSingleNode("PetID").InnerText;
                                                                        //        string sVetID = xNode.SelectSingleNode("VetID").InnerText;
                                                                        //        string sDeliveryName = xNode.SelectSingleNode("DeliveryName").InnerText;
                                                                        //        if (sPetID.Length > 0)
                                                                        //            PetID = int.Parse(sPetID);

                                                                        //        if (sVetID.Length > 0)
                                                                        //            VetID = int.Parse(sVetID);

                                                                        //        if (sDeliveryName.Length > 0)
                                                                        //            RxMethod = sDeliveryName;

                                                                        //        break;
                                                                        //    }

                                                                        //}

                                                                        for (int tt = 0; tt < xList.Count; tt++)
                                                                        {
                                                                            XmlNode xNode = xList[tt];

                                                                            string sID = xNode.SelectSingleNode("ID").InnerText;
                                                                            string sPetID = xNode.SelectSingleNode("PetID").InnerText;
                                                                            string sVetID = xNode.SelectSingleNode("VetID").InnerText;
                                                                            string sDeliveryName = xNode.SelectSingleNode("DeliveryName").InnerText;

                                                                            if (sID == ItemID)
                                                                            {
                                                                                if (sPetID.Length > 0)
                                                                                    PetID = int.Parse(sPetID);

                                                                                if (sVetID.Length > 0)
                                                                                    VetID = int.Parse(sVetID);

                                                                                if (sDeliveryName.Length > 0)
                                                                                    RxMethod = sDeliveryName;

                                                                                xNode.SelectSingleNode("ID").InnerText = "";

                                                                                break;
                                                                            }
                                                                        }

                                                                    }
                                                                }
                                                                catch (Exception ex)
                                                                {
                                                                    addError("Error in rxXml Processing: " + ex.Message, ex.StackTrace);
                                                                }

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
                                                                                addError("updateHL_PreOrdersRxItem failed for ItemLineID " + ItemLineID.ToString() + ". status: " + resultStatus, "");
                                                                            }
                                                                            else
                                                                                preOrderStatus += "," + resultStatus;

                                                                            break;
                                                                    }
                                                                }
                                                                else
                                                                    addError("After Rx Update - ZERO Count!", PreOrderID.ToString());
                                                            }
                                                            else
                                                            {
                                                                fail = true;
                                                                errors += "\n failed to add preOrder item - bad order of XML fields";
                                                                addError("failed to add preOrder item - bad order of XML fields", "");
                                                            }

                                                        }
                                                        catch (Exception e)
                                                        {
                                                            fail = true;
                                                            errors += "\n updateHL_PreOrdersRxItem failed for item " + ItemID + ". error: " + e.Message;
                                                            addError("updateHL_PreOrdersRxItem failed for item " + ItemID + ". error: " + e.Message, e.StackTrace);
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
                                            string xmlPet = anode.InnerXml;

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
                                                            case "ID":
                                                                if (!int.TryParse(bnode.InnerText, out PetID))
                                                                {
                                                                    fail = true;
                                                                    errors += "\n invalid PetID for one of the customer's pets";
                                                                    addError("INVALID PET ID: " + PetID.ToString(), "");
                                                                }
                                                                break;
                                                            //case "PetID":
                                                            //    if (!int.TryParse(bnode.InnerText.Replace("PET-", ""), out PetID))
                                                            //    {
                                                            //        fail = true;
                                                            //        errors += "\n invalid PetID for one of the customer's pets";
                                                            //    }
                                                            //    break;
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
                                                                    //fail = true;
                                                                    //errors += "\n invalid PetWeight for pet " + PetID;
                                                                    sPetWeight = "1";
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
                                                                string[] dobStrArray = sPetDateOfBirth.Split(char.Parse("T"));
                                                                if (!DateTime.TryParse(dobStrArray[0], out dDOB))
                                                                {
                                                                    addError("PET DOB FAIL - setting to 1/1/2010", sPetDateOfBirth);
                                                                    sPetDateOfBirth = "2010-01-01";
                                                                }
                                                                else
                                                                    sPetDateOfBirth = dDOB.Year.ToString() + "-" + dDOB.Month.ToString() + "-" + dDOB.Day.ToString();
                                                                break;
                                                            case "PetIsPregnant":
                                                                sPetIsPregnant = bnode.InnerText.ToLower();
                                                                if (sPetIsPregnant == null) sPetIsPregnant = "";
                                                                if (sPetIsPregnant.Trim().Length == 0) sPetIsPregnant = "n";
                                                                if (sPetIsPregnant.Trim() == "0") sPetIsPregnant = "n";
                                                                if (sPetIsPregnant.Trim() == "1") sPetIsPregnant = "n";
                                                                if (sPetIsPregnant != "y" && sPetIsPregnant != "n" && sPetIsPregnant != "")
                                                                {
                                                                    fail = true;
                                                                    errors += "\n inv preg for pet " + PetID + " dal is now: " + sPetIsPregnant;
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
                                                                //&& PetID >= 0 
                                                                DataTable dtResult_updateHL_CustomersPet = updateHL_CustomersPet(CustomerID, PetID, sPetName, sPetOwner, sPetType, sPetBreed, sPetGender, sPetWeight, sPetAllergies, sPetMedications, sPetConditions, sPetDateOfBirth, sPetIsPregnant);

                                                                if (dtResult_updateHL_CustomersPet == null)
                                                                    addError("Pet datatable is null", "");
                                                                else if (dtResult_updateHL_CustomersPet.Rows.Count == 0)
                                                                    addError("Pet datarable zero rows...", "");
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
                                                                                errors += "\n updateHL_CustomersPet failed for PetID (1) " + PetID + ". status: " + resultStatus;
                                                                                addError("Pet Proc bad", "updateHL_CustomersPet failed for PetID " + errors);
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
                                                                string stuff = "preOrderStatus = " + preOrderStatus + " PetID = " + PetID.ToString() + " PetName = " + sPetName;
                                                                stuff = stuff + " PetType=" + sPetType + " PetWeight = " + sPetWeight + " DOB: " + sPetDateOfBirth;
                                                                addError("Pet proc not qualify: ", stuff);
                                                            }
                                                        }
                                                        catch (Exception e)
                                                        {
                                                            fail = true;
                                                            errors += "\n updateHL_CustomersPet failed for pet (2) " + PetID + ". error: " + e.Message;
                                                            addError("UpdateVDPreOrder Fail Pet", e.Message + "  " + e.StackTrace);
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
                                                            case "ID":
                                                                if (!int.TryParse(bnode.InnerText, out VetID))
                                                                {
                                                                    fail = true;
                                                                    errors += "\n invalid VetID for one of the customer's vets";
                                                                    addError("VET ID INVALID: " + VetID.ToString(), "");
                                                                }
                                                                break;
                                                            //case "VetID":
                                                            //    if (!int.TryParse(bnode.InnerText.Replace("VET-", ""), out VetID))
                                                            //    {
                                                            //        fail = true;
                                                            //        errors += "\n invalid VetID for one of the customer's vets";
                                                            //    }
                                                            //    break;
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
                                                                //&& VetID >= 0 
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
                //So we are removing these error status updates as it is hanging later orders...
                //DataTable dtResult_updateHL_PreOrders = updateHL_PreOrders(rxToken.ToString(), PreOrderID.ToString(), CustomerID, CustomerName, "error: " + errors + ". status:" + preOrderStatus);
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


        addError("METHOD: GetVDPreOrder", "rxToken: " + rxToken + "  poid: " + poid);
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
                            xmlResult += dt.Rows[0][0].ToString().Replace("</RxInfo>","").Replace("preOrderId>","PreOrderID>")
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

        sPetDateOfBirth = sPetDateOfBirth.Replace("T", " ");

        DateTime dob1;
        bool b = DateTime.TryParse(sPetDateOfBirth, out dob1);
        if (b == false)
            dob1 = new DateTime(2010, 1, 1);
        sPetDateOfBirth = dob1.ToString("yyyy-MM-dd");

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
            addError("CUST PET ERROR", sPetDateOfBirth + " XX " + ex.Message);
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
        addError("updateHL_PreOrdersRxItem ENTER", "");
        string params1 = "PreOrderID: " + PreOrderID + "  ItemID: " + ItemID + "  ItemLineID: " + ItemLineID + "  ItemName: " + ItemName + "  ItemQty: " + ItemQuantity.ToString();
        params1 = params1 + "  ItemImageUrl: " + ItemImgURL + "  PetID: " + PetID.ToString() + "  VetID: " + VetID.ToString() + "  RxMethod: " + RxMethod;
        addError("updateHL_PreOrdersRxItem Params:", params1);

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
            addError("updateHL_PreOrdersRxItem Error: " + ex.Message, params1);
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
        return updateHL_PreOrders(rxToken, PreOrderID, CustomerID, CustomerName, newStatus, "");
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
    public static void addError(string message, string stackTrace)
    {
        SqlConnection myConnection = new SqlConnection(HL_CONN);

        SqlCommand myCommand = new SqlCommand("addHL_Error", myConnection);
        myCommand.CommandType = CommandType.StoredProcedure;

        myCommand.Parameters.AddWithValue("message", message);
        myCommand.Parameters.AddWithValue("stackTrace", stackTrace);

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

    }

    private static DataTable updateHL_PreOrders(string rxToken, string PreOrderID, string CustomerID,
                                                string CustomerName, string newStatus, string xmlText)
    {
        SqlConnection myConnection = new SqlConnection(HL_CONN);

        SqlCommand myCommand = new SqlCommand("updateHL_PreOrders", myConnection);
        myCommand.CommandType = CommandType.StoredProcedure;

        myCommand.Parameters.AddWithValue("rxToken", rxToken);
        myCommand.Parameters.AddWithValue("PreOrderID", PreOrderID);
        myCommand.Parameters.AddWithValue("CustomerID", CustomerID);
        myCommand.Parameters.AddWithValue("CustomerName", CustomerName);
        myCommand.Parameters.AddWithValue("newStatus", newStatus);
        myCommand.Parameters.AddWithValue("xmlText", xmlText);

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

    private DataSet VetLookupClinicName(string clinicName)
    {
        SqlConnection myConnection = new SqlConnection(HL_CONN);
        SqlCommand myCommand = new SqlCommand("VetLookup_ByClinic", myConnection);
        myCommand.CommandType = CommandType.StoredProcedure;

        myCommand.Parameters.AddWithValue("@ClinicName", clinicName);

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

        return myDataSet;
    }


    private DataSet VetLookupPrescriberName(string drName)
    {
        SqlConnection myConnection = new SqlConnection(HL_CONN);
        SqlCommand myCommand = new SqlCommand("VetLookup_ByName", myConnection);
        myCommand.CommandType = CommandType.StoredProcedure;

        myCommand.Parameters.AddWithValue("@PrescriberName", drName);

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

        return myDataSet;
    }


    private DataSet VetLookupCityState(string city, string state)
    {
        SqlConnection myConnection = new SqlConnection(HL_CONN);
        SqlCommand myCommand = new SqlCommand("VetLookup_ByCityState", myConnection);
        myCommand.CommandType = CommandType.StoredProcedure;

        myCommand.Parameters.AddWithValue("@City", city);
        myCommand.Parameters.AddWithValue("@State", state);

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
        
        return myDataSet;
    }


}

public class cXmlResponse
{
    public string status;
    public string message;
}

public class MatchItem
{
    public string ID = "";
    public string PetID = "";
    public string VetID = "";
}


public class EmailService
{
    public static string SendEmail(string sendEmail, string sendName, string subject, string body, string attachment)
    {
        List<string> files = new List<string>();
        if (attachment.Length > 0)
            files.Add(attachment);
        return SendEmail(sendEmail, sendName, subject, body, files);
    }

    public static string SendEmail(string sendEmail, string sendName, string subject, string body, List<string> attachments)
    {
        string emailError = "";

        try
        {
            string fromEmail = "vetdepotprocess@gmail.com";
            string fromEmailName = "Vet Depot Processor";
            string fromPassword = "tstr1234";
            string emailServer = "smtp.gmail.com";
            var fromAddress = new MailAddress(fromEmail, fromEmailName);
            var toAddress = new MailAddress(sendEmail, sendName);

            var smtp = new SmtpClient
            {
                Host = emailServer,
                Port = 587,
                EnableSsl = true,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(fromAddress.Address, fromPassword)
            };
            var message = new MailMessage(fromAddress, toAddress);
            message.Subject = subject;
            message.Body = body;
            if (attachments.Count > 0)
            {
                foreach (string s in attachments)
                    message.Attachments.Add(new Attachment(s));
            }

            smtp.Send(message);
        }
        catch (Exception ex)
        {
            emailError = ex.Message;
            if (ex.InnerException != null && ex.InnerException.Message.Length > 0)
                emailError = emailError + " INNER: " + ex.InnerException.Message;

            emailError = emailError + "  " + ex.StackTrace;
        }

        return emailError;
    }
}


