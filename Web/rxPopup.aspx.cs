using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using System.Data;
using System.Data.SqlClient;

namespace AspDotNetStorefront
{
    public partial class RxPopup : System.Web.UI.Page
    {
        public string rxToken = "";
        public string poid = "";
        public const string HL_CONN = "Data Source = 10.160.170.86; Initial Catalog = heartlandvetsupply; User Id = heartlandvetsupply; Password=xafRefu8;Persist Security Info=True;Packet Size = 4096";
        //public const string HL_CONN = "Data Source = 169.45.85.120; Initial Catalog = heartlandvetsupply; User Id = heartlandvetsupply; Password=xafRefu8;Persist Security Info=True;Packet Size = 4096";

        protected void Page_Load(object sender, EventArgs e)
        {
            rxToken = Request.QueryString["rxToken"].ToString().Trim();
            poid = Request.QueryString["poid"].ToString().Trim();

            if(Page.IsPostBack)
            {
                string editID = hdnPostbackEditID.Value;
                string postBackType = hdnPostbackType.Value;
                int rowID = 0;
                if(hdnPostbackRowNum.Value.Length > 0)
                    rowID = int.Parse(hdnPostbackRowNum.Value);
                int editIDInt = 0;
                if (editID.Length > 0)
                    editIDInt = int.Parse(editID);

                if (postBackType == "VET")
                    AddUpdateVet(rowID, editIDInt);
                else if (postBackType == "PET")
                    AddUpdateVet(rowID, editIDInt);
                else
                    AddUpdateVet(rowID, editIDInt);
            }
            else if (rxToken.Length > 0 && poid.Length > 0)
            {
                drpBreed.Attributes.Add("style", "display: none;");
                txtOtherPetType.Attributes.Add("style", "display: none;");

                for (int x=DateTime.Now.Year;x >= 1980; x--)
                    drpBDayYear.Items.Add(new ListItem(x.ToString(), x.ToString()));

                XmlDocument xDoc = GetVDPreOrder(rxToken, poid);
                string xmlString = xDoc.InnerXml;
                if (xmlString.ToLower().IndexOf("hl_errors") > -1)
                {
                    throw new Exception(xDoc.SelectSingleNode("HL_errors").InnerText);
                }

                XmlNodeList pets = xDoc.SelectNodes("//Pets/Pet");
                XmlNodeList vets = xDoc.SelectNodes("//Vets/Vet");

                string rxItemsInitial = "";
                XmlNodeList rxItems = xDoc.SelectNodes("//RxItems/Item");
                hdnTotalLines.Value = rxItems.Count.ToString();
                foreach (XmlNode rxItem in rxItems)
                {
                    string curPetID = rxItem.SelectSingleNode("PetID").InnerText;
                    curPetID = new string(curPetID.Where(c => char.IsDigit(c)).ToArray());
                    string curVetID = rxItem.SelectSingleNode("VetID").InnerText;
                    curVetID = new string(curVetID.Where(c => char.IsDigit(c)).ToArray());
                    string curRxMethod = rxItem.SelectSingleNode("RxMethod").InnerText;
                    string curLineNumStr = rxItem.SelectSingleNode("ItemLineID").InnerText.Trim();
                    curLineNumStr = new string(curLineNumStr.Where(c => char.IsDigit(c)).ToArray());
                    int curLineNum = int.Parse(curLineNumStr);
                    string id = "Item_" + curLineNum;
                    string curImageUrl = rxItem.SelectSingleNode("ItemImgURL").InnerText;
                    string curQty = rxItem.SelectSingleNode("ItemQuantity").InnerText;
                    string curName = rxItem.SelectSingleNode("ItemName").InnerText;
                    string curItemID = rxItem.SelectSingleNode("ItemID").InnerText;
                    string lineData = curLineNum + "_" + curItemID + "_" + curQty;
                    if (rxItemsInitial == "")
                        rxItemsInitial = lineData;
                    else
                        rxItemsInitial = rxItemsInitial + "," + lineData;

                    //make line num main div visble
                    SetDivVisible(curLineNum);

                    //set properties
                    SetImage(curLineNum, "litImage", curImageUrl.Replace("https", "http"));
                    SetLiteral(curLineNum, "litQty", "<strong class=\"f17\">Quantity <span class=\"ItemQuantity\">" + curQty + "</span></strong>");
                    SetLiteral(curLineNum, "litName", "<strong class=\"ItemName fl cb f17 mt10\">" + curName + "</strong>");
                    SetHidden(curLineNum, "hiddenItemCode", "<input id=\"hdnItemCode_lineNum\" type=\"hidden\" value=\"" + curItemID + "\" class=\"ItemID cssItemCode\" />");
                    SetButtonClick(curLineNum, "btnAddVet", "drpVet", "AddVet", true);
                    SetButtonClick(curLineNum, "btnEditVet", "drpVet", "AddVet", false);
                    SetButtonClick(curLineNum, "btnAddPet", "drpPet", "AddPet", true);
                    SetButtonClick(curLineNum, "btnEditPet", "drpPet", "AddPet", false);

                    int lastPetID = 0;
                    int lastVetID = 0;
                    if (pets != null && pets.Count > 0)
                    {
                        foreach (XmlNode pet in pets)
                        {
                            //ID|CustomerId|PetName|PetOwner|PetType|PetBreed|PetGender|PetWeight|PetAllergies|PetMedications|PetConditions|PetDOBMonth|PetDOBDay|PetDOBYear|PetIsPregnant
                            string petID = pet.SelectSingleNode("ID").InnerText;
                            petID = new string(petID.Where(c => char.IsDigit(c)).ToArray());
                            string petName = pet.SelectSingleNode("PetName").InnerText;

                            string petStr = petID;
                            petStr = petStr + "|" + pet.SelectSingleNode("CustomerId").InnerText.Replace("'", "").Replace("\"", "").Trim();
                            petStr = petStr + "|" + pet.SelectSingleNode("PetName").InnerText.Replace("'", "").Replace("\"", "").Trim();
                            petStr = petStr + "|" + pet.SelectSingleNode("PetOwner").InnerText.Replace("'", "").Replace("\"", "").Trim();
                            petStr = petStr + "|" + pet.SelectSingleNode("PetType").InnerText.Replace("'", "").Replace("\"", "").Trim();
                            petStr = petStr + "|" + pet.SelectSingleNode("PetBreed").InnerText.Replace("'", "").Replace("\"", "").Trim();
                            petStr = petStr + "|" + pet.SelectSingleNode("PetGender").InnerText.Replace("'", "").Replace("\"", "").Trim();
                            petStr = petStr + "|" + pet.SelectSingleNode("PetWeight").InnerText.Replace("'", "").Replace("\"", "").Trim();
                            petStr = petStr + "|" + pet.SelectSingleNode("PetAllergies").InnerText.Replace("'", "").Replace("\"", "").Trim();
                            petStr = petStr + "|" + pet.SelectSingleNode("PetMedications").InnerText.Replace("'", "").Replace("\"", "").Trim();
                            petStr = petStr + "|" + pet.SelectSingleNode("PetConditions").InnerText.Replace("'", "").Replace("\"", "").Trim();

                            string dobMonth = "";
                            string dobDay = "";
                            string dobYear = "";
                            if(pet.SelectSingleNode("PetDateOfBirth") != null && pet.SelectSingleNode("PetDateOfBirth").InnerText.Trim().Length > 0)
                            {
                                DateTime dt = DateTime.Parse(pet.SelectSingleNode("PetDateOfBirth").InnerText.Trim());
                                dobMonth = dt.Month.ToString();
                                dobDay = dt.Day.ToString();
                                dobYear = dt.Year.ToString();
                            }
                            petStr = petStr + "|" + dobMonth + "|" + dobDay + "|" + dobYear + "|" + pet.SelectSingleNode("PetIsPregnant").InnerText.Replace("'", "").Replace("\"", "").Trim();
                            
                            ListItem l = new ListItem(petName, petStr);
                            AddDrpItem(curLineNum, "drpPet", l);
                            if (petID.Length > 0) lastPetID = int.Parse(petID);
                        }
                    }

                    if (vets != null && vets.Count > 0)
                    {
                        foreach (XmlNode vet in vets)
                        {
                            //ID|CustomerId|VetName|VetClinic|VetPhone|VetFax|VetStateCode|VetPostalCode
                            string vetID = vet.SelectSingleNode("ID").InnerText.Replace(" ", "");
                            vetID = new string(vetID.Where(c => char.IsDigit(c)).ToArray());

                            if (hdnPostbackCustomerID.Value.Length == 0) hdnPostbackCustomerID.Value = vet.SelectSingleNode("CustomerId").InnerText.Trim();

                            string vetStr = vetID;
                            vetStr = vetStr + "|" + vet.SelectSingleNode("CustomerId").InnerText.Replace("'", "").Replace("\"", "").Trim();
                            vetStr = vetStr + "|" + vet.SelectSingleNode("VetName").InnerText.Replace("'", "").Replace("\"", "").Trim();
                            vetStr = vetStr + "|" + vet.SelectSingleNode("VetClinic").InnerText.Replace("'", "").Replace("\"", "").Trim();
                            vetStr = vetStr + "|" + vet.SelectSingleNode("VetPhone").InnerText.Replace("'", "").Replace("\"", "").Trim();
                            vetStr = vetStr + "|" + vet.SelectSingleNode("VetFax").InnerText.Replace("'", "").Replace("\"", "").Trim();
                            vetStr = vetStr + "|" + vet.SelectSingleNode("VetStateCode").InnerText.Replace("'", "").Replace("\"", "").Trim();
                            vetStr = vetStr + "|" + vet.SelectSingleNode("VetPostalCode").InnerText.Replace("'", "").Replace("\"", "").Trim();

                            string vetName = vet.SelectSingleNode("VetName").InnerText;
                            ListItem l = new ListItem(vetName, vetStr);
                            AddDrpItem(curLineNum, "drpVet", l);
                            if (vetID.Length > 0) lastVetID = int.Parse(vetID);
                        }
                    }

                    if (curRxMethod.Length > 0) SetSelectedDrpItem(curLineNum, "drpRxDelivery", curRxMethod);
                }
            }
            else
            {
                throw new Exception("No RxToken and/or POID");
            }

        }

        // OnClientClick="javascript:AddVet(true, '1', ''); return false;"
        private void SetButtonClick(int curLineNum, string btnName, string drpName, string functionName, bool isAdd)
        {
            //ItemTemp1_btnEditVet
            //AddVet(isEdit, drpClientID, rowNum) 

            //ItemTemp1_drpVet
            
            string litFullName = "ItemTemp" + curLineNum.ToString() + "_" + btnName;
            Button b = (Button)FindAnyControl(litFullName);

            litFullName = "ItemTemp" + curLineNum.ToString() + "_" + drpName;
            DropDownList drp = (DropDownList)FindAnyControl(litFullName);

            if (isAdd)
                b.OnClientClick = "javascript:" + functionName + "(false, '" + curLineNum.ToString() + "', '" + drp.ClientID + "'); return false;";
            else
                b.OnClientClick = "javascript:" + functionName + "(true, '" + curLineNum.ToString() + "', '" + drp.ClientID + "'); return false;";
        }

        private void SetLiteral(int curLineNum, string litName, string val)
        {
            //ItemTemp1_litImage
            string litFullName = "ItemTemp" + curLineNum.ToString() + "_" + litName;
            
            Literal l = (Literal)FindAnyControl(litFullName);
            l.Text = val;
        }

        private void SetHidden(int curLineNum, string hidName, string val)
        {
            //ItemTemp1_hiddenItemCode
            string litFullName = "ItemTemp" + curLineNum.ToString() + "_" + hidName;

            HiddenField h = (HiddenField)FindAnyControl(litFullName);
            h.Value = val;
        }

        private void SetImage(int curLineNum, string imgName, string val)
        {
            //ItemTemp1_litImage
            string imgFullName = "ItemTemp" + curLineNum.ToString() + "_" + imgName;

            Image i = (Image)FindAnyControl(imgFullName);
            i.ImageUrl = val;
        }

        private void AddDrpItem(int curLineNum, string drpName, ListItem l)
        {
            //ItemTemp1_drpPet
            DropDownList drp = (DropDownList)FindAnyControl("ItemTemp" + curLineNum.ToString() + "_" + drpName);
            drp.Items.Add(l);
        }

        private void SetSelectedDrpItem(int curLineNum, string drpName, string id)
        {
            //ItemTemp1_divRxDelivery
            DropDownList drp = (DropDownList)FindAnyControl("ItemTemp" + curLineNum.ToString() + "_" + drpName);
            foreach (ListItem l in drp.Items)
            {
                l.Selected = false;
                if (l.Value == id)
                    l.Selected = true;
            }
        }

        private void SetDivVisible(int curLineNum)
        {
            if (curLineNum == 1) ItemTemp1_divMain.Attributes["style"] = "";
            //else if (divName.ToLower() == "ItemTemp2_divMain")
            //    ItemTemp2_divMain.Attributes["style"] = "";
        }

        private void PostCodeHolder()
        {
            //            var proceed = true;
            //            //$dataXml.find("Items").each(function () {
            //            $dataXml.find("RxItems").each(function() {
            //                var curLineNum = $(this).find("ItemLineID").html();

            //                var $curItem = $("#Item_" + curLineNum);

            //                var pID = $curItem.find(".row2 select#petcode_" + curLineNum).val();
            //                var vID = $curItem.find(".row2 select#vetcode_" + curLineNum).val();
            //                var rxM = $curItem.find(".row2 select#rxdelivery_" + curLineNum).val();

            //                if (pID == null || pID == "" || pID == "-1" || pID == "0")
            //                {
            //                    alert("You must select a pet for each RxItem before proceeding.");
            //                    event.preventDefault();
            //        proceed = false;
            //                    return false;
            //        }

            //                if (vID == null || vID == "" || vID == "-1" || vID == "0") {
            //                    alert("You must select a vet for each RxItem before proceeding.");
            //        event.preventDefault();
            //        proceed = false;
            //                    return false;
            //        }

            //                $(this).find("PetID").html(pID);
            //                $(this).find("VetID").html(vID);
            //                $(this).find("RxMethod").html(rxM);

            //        rxItems += curLineNum + "_" + $(this).find("ItemID").html() + "_" + $(this).find("ItemQuantity").html() + ",";

            //            });

            //            $dataXml.find("Pets Pet").each(function ()
            //    {
            //        try
            //        {
            //                    $(this).find("PetDateOfBirth").html(dateTo_yyyy_mm_dd($(this).find("PetDateOfBirth").html()));
            //        }
            //        catch (ex) { }
            //    });

            //            if (proceed == false) {
            //                event.preventDefault();
            //                return false;
            //    }

            //            if (rxItems.length > 0) {
            //                rxItems = rxItems.substring(0, rxItems.length - 1);
            //            }

            //var postXml = "<RxItemAssoc>";
            //var x = 1;
            //            for (; ;) {
            //                var $curItem = $("#Item_" + x);
            //                if ($curItem.find(".row1 .ItemName").html() == null)
            //                    break;
            //                else {
            //                    postXml = postXml + "<Item>"
            //                    var itemName = $curItem.find(".row1 .ItemName").html();
            //var itemQty = $curItem.find(".row1 .ItemQuantity").html();
            //var itemID = $curItem.find(".row1 .ItemID").val();
            //postXml = postXml + "<Name>" + itemName + "</Name><Qty>" + itemQty + "</Qty><ID>" + itemID + "</ID>";

            //                    var petID = $curItem.find(".row2 select#petcode_" + x).val();
            //var petName = $curItem.find(".row2 select#petcode_" + x).find("option:selected").text();
            //postXml = postXml + "<PetID>" + petID + "</PetID><PetName>" + petName + "</PetName>";

            //                    var vetID = $curItem.find(".row2 select#vetcode_" + x).val();
            //var vetName = $curItem.find(".row2 select#vetcode_" + x).find("option:selected").text();
            //postXml = postXml + "<VetID>" + vetID + "</VetID><VetName>" + vetName + "</VetName>";

            //                    var deliveryID = $curItem.find(".row2 select#rxdelivery_" + x).val();
            //var deliveryName = $curItem.find(".row2 select#rxdelivery_" + x).find("option:selected").text();
            //postXml = postXml + "<DeliveryID>" + deliveryID + "</DeliveryID><DeliveryName>" + deliveryName + "</DeliveryName>";
            //                    postXml = postXml + "</Item>"

            //                    x = x + 1;
            //                }
            //            }
            //            postXml = postXml + "</RxItemAssoc>";

            //            var params = { str_rxToken: rxToken, poid: poid, xml: $dataXml.html(), rxXml: postXml };
            //            var result = callWebServiceHL(params, "UpdateVDPreOrder");
            //            if (result.msg == "success") {
            //                if (result.result.indexOf("error") == 0) {
            //                    alert(result.result);
            //                }
            //                else {
            //                    redirectParam = getParameterByName("later_rx");

            //var newLoc = "https://www.vetdepot.com/allivetRxReturn.html?rxValid=true&preOrderId=" + poid + "&rXToken=" + rxToken + "&rxItems=" + rxItemsInitial;
            //                    if (redirectParam != null && redirectParam == "1")
            //                        newLoc = "https://www.vetdepot.com/popup-redirect.html";

            //                    location.href = newLoc;
            //                }
            //            }
            //            else {
            //                alert("error occured. try again");
            //            }

            //            event.preventDefault();

        }

        private Control FindAnyControl(string controlId)
        {
            if (controlId == "ItemTemp1_litImage") return ItemTemp1_litImage;
            else if (controlId == "ItemTemp1_litQty") return ItemTemp1_litQty;
            else if (controlId == "ItemTemp1_litName") return ItemTemp1_litName;
            else if (controlId == "ItemTemp1_hiddenItemCode") return ItemTemp1_hiddenItemCode;
            else if (controlId == "ItemTemp1_drpPet") return ItemTemp1_drpPet;
            else if (controlId == "ItemTemp1_btnAddPet") return ItemTemp1_btnAddPet;
            else if (controlId == "ItemTemp1_btnEditPet") return ItemTemp1_btnEditPet;
            else if (controlId == "ItemTemp1_drpVet") return ItemTemp1_drpVet;
            else if (controlId == "ItemTemp1_btnAddVet") return ItemTemp1_btnAddVet;
            else if (controlId == "ItemTemp1_btnEditVet") return ItemTemp1_btnEditVet;
            else if (controlId == "ItemTemp1_drpRxDelivery") return ItemTemp1_drpRxDelivery;
            else if (controlId == "ItemTemp1_divRxCardContainer") return ItemTemp1_divRxCardContainer;
            else if (controlId == "ItemTemp1_litImage") return ItemTemp1_litImage;
            
            return null;
        }
        
        public XmlDocument GetVDPreOrder(string rxToken, string poid)
        {
            //XmlDocument xDocTemp = new XmlDocument();
            ////xDocTemp.Load("c:\\temp\\rxPopup_xml_format.xml");
            ////xDocTemp.Load("c:\\temp\\rxPopup_xml_format_errors.xml");
            //xDocTemp.LoadXml(GetTextXml());
            //return xDocTemp;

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
        
        //private string GetTextXml()
        //{
        //    string s = "";

        //    s = s + "<RxInfo>";
        //    s = s + "  ​<ID>​45523​</ID>";
        //    s = s + "  ​<AFFILIATE_ORDERID>";
        //    s = s + "  </AFFILIATE_ORDERID>​";
        //    s = s + "  <PreOrderID>​3ccb63b3-28de-4421-a9ee-e43b86ede29f​</PreOrderID>";
        //    s = s + "  ​<rxToken>​268e291e-4c6c-49e3-bb16-9df9326da2e2​</rxToken>​";
        //    s = s + "  <rxItems>";
        //    s = s + "  </rxItems>";
        //    s = s + "  ​	<CustomerID>​DEPOT-382626​</CustomerID>";
        //    s = s + "  ​<status>​preOrderUpdated​</status>";
        //    s = s + "  ​<CustomerName>​Kathlyn Boland​</CustomerName>";
        //    s = s + "  ​<rxXml>";
        //    s = s + "  </rxXml>";
        //    s = s + "  ​<LastUpdateDate>​2018-06-04T10:12:48.117​</LastUpdateDate>​";
        //    s = s + "  <RxItems>";
        //    s = s + "    <Item>";
        //    s = s + "      ​<ID>​22143​</ID>​";
        //    s = s + "      <ItemID>​30160-1​</ItemID>";
        //    s = s + "      ​<ItemName>​Felimazole Tabs 2.5 mg, 100 Tablets​</ItemName>";
        //    s = s + "      ​<ItemLineID>​1​</ItemLineID>";
        //    s = s + "      ​<ItemImgURL>​https://www.vetdepot.com/resize/images/Felimazole-Tabs-2-5-mg-100-Tablets.jpg​</ItemImgURL>";
        //    s = s + "      ​<ItemQuantity>​100​</ItemQuantity>";
        //    s = s + "      ​<preOrderId>​3ccb63b3-28de-4421-a9ee-e43b86ede29f​</preOrderId>";
        //    s = s + "     ​<PetID>​8670​</PetID>";
        //    s = s + "      ​<VetID>​11995​</VetID>";
        //    s = s + "      ​<RxMethod>​Pharmacy Contacts Vet​</RxMethod>";
        //    s = s + "      ​<ProcessStatus>​Complete​</ProcessStatus>";
        //    s = s + "      ​<VDOrderNum>​617719​</VDOrderNum>​";
        //    s = s + "      <GPItemObj />";
        //    s = s + "      ​<LastUpdateDate>​Jun  4 2018 10:12AM                               ​</LastUpdateDate>";
        //    s = s + "      ​<LastUpdatedDate>​2018-06-04T10:12:48.177​</LastUpdatedDate>";
        //    s = s + "      ​<TrackingNumber>​N/A (not on file)​</TrackingNumber>";
        //    s = s + "      ​<IsRefill>​0​</IsRefill>";
        //    s = s + "      ​<NumFaxesSent>​1​</NumFaxesSent>";
        //    s = s + "      ​<LastFaxSentTime>​2018-06-04T12:30:00​</LastFaxSentTime>";
        //    s = s + "      ​<LastFaxSentStatus>​Initial Fax​</LastFaxSentStatus>​";
        //    s = s + "      <StopFaxing>​0​</StopFaxing>";
        //    s = s + "      ​<FirstSentFromTool>​0​</FirstSentFromTool>​";
        //    s = s + "      <CreatedDate>​2018-05-31T12:42:55.780​</CreatedDate>";
        //    s = s + "      ​";
        //    s = s + "    </Item>​";
        //    s = s + "  </RxItems>";
        //    s = s + "  ​<Pets>";
        //    s = s + "    ​<Pet>";
        //    s = s + "      ​<ID>​7718​</ID>";
        //    s = s + "      ​<CustomerId>​DEPOT-382626​</CustomerId>​";
        //    s = s + "      <PetName>​Weezel​</PetName>​";
        //    s = s + "      <PetOwner>​Kathlyn Boland​</PetOwner>​";
        //    s = s + "      <PetType>​Cat​</PetType>​";
        //    s = s + "      <PetBreed>​Unknown​</PetBreed>​";
        //    s = s + "      <PetGender>​m​</PetGender>";
        //    s = s + "      ​<PetWeight>​17.00​</PetWeight>​";
        //    s = s + "      <PetAllergies>​</PetAllergies>";
        //    s = s + "      ​<PetMedications>";
        //    s = s + "        ​";
        //    s = s + "        ​";
        //    s = s + "      </PetMedications>​";
        //    s = s + "      <PetConditions>";
        //    s = s + "        ​";
        //    s = s + "        ​";
        //    s = s + "      </PetConditions>";
        //    s = s + "      ​<PetDateOfBirth>​12-12-2002​</PetDateOfBirth>";
        //    s = s + "      ​<PetIsPregnant>​n​</PetIsPregnant>";
        //    s = s + "      ​<PetID>​7718​</PetID>";
        //    s = s + "      ​";
        //    s = s + "    </Pet>​";
        //    s = s + "  </Pets>";
        //    s = s + "  ​<Vets>";
        //    s = s + "    ​<Vet>";
        //    s = s + "      ​";
        //    s = s + "      <ID>​11992​</ID>​";
        //    s = s + "      <CustomerId>​DEPOT-382626​</CustomerId>​";
        //    s = s + "      <VetName>​DR. JAMES C. ZGODA DVM​</VetName>";
        //    s = s + "      ​<VetClinic>​OTTERKILL ANIMAL HOSPITAL​</VetClinic>​";
        //    s = s + "      <VetPhone>​8454272854​</VetPhone>";
        //    s = s + "      ​<VetFax>​8454272344​</VetFax>";
        //    s = s + "      ​<VetStateCode>";
        //    s = s + "        ​";
        //    s = s + "        ​";
        //    s = s + "      </VetStateCode>";
        //    s = s + "      ​<VetPostalCode>";
        //    s = s + "        ​";
        //    s = s + "        ​";
        //    s = s + "      </VetPostalCode>";
        //    s = s + "      ​<VetID>​11992​</VetID>​";
        //    s = s + "    </Vet>";
        //    s = s + "  </Vets>";
        //    s = s + "  ​";
        //    s = s + "</RxInfo>";

        //    return s;
        //}

        private void AddUpdateVet(int rowNum, int vetID)
        {
            SqlConnection myConnection = new SqlConnection(HL_CONN);
            SqlCommand myCommand = null;
            myConnection.Open();

            int newID = 0;
            try
            {
                string sql = "";
                if (vetID > 0)
                {
                    sql = "UPDATE HL_CustomersVets SET VetName='" + hdnVetName.Value.Trim().Replace("'", "''") + "', ";
                    sql = sql + "VetClinic = '" + hdnVetClinicName.Value.Trim().Replace("'", "''") + "', VetPhone='" + hdnVetPhone.Value.Trim().Replace("'", "''") + "', ";
                    sql = sql + "VetFax='" + hdnVetFax.Value.Trim().Replace("'", "''") + "', VetStateCode='" + hdnVetStateCode.Value + "', ";
                    sql = sql + "VetPostalCode ='" + hdnVetPostalCode.Value.Trim().Replace("'", "''") + "' WHERE ID=" + vetID.ToString();

                    myCommand = new SqlCommand(sql, myConnection);
                    myCommand.CommandType = CommandType.Text;
                    myCommand.ExecuteNonQuery();
                }
                else
                {
                    sql = "INSERT INTO HL_CustomersVets (CustomerId, VetName, VetClinic, VetPhone, VetFax, VetStateCode, VetPostalCode) VALUES (";
                    sql = sql + "'" + hdnPostbackCustomerID.Value.Trim().Replace("'", "''") + "', '" + hdnVetName.Value.Trim().Replace("'", "''") + "', ";
                    sql = sql + "'" + hdnVetClinicName.Value.Trim().Replace("'", "''") + "', '" + hdnVetPhone.Value.Trim().Replace("'", "''") + "', ";
                    sql = sql + "'" + hdnVetFax.Value.Trim().Replace("'", "''") + "', '" + hdnVetStateCode.Value + "', ";
                    sql = sql + "'" + hdnVetPostalCode.Value.Trim().Replace("'", "''") + "')";

                    myCommand = new SqlCommand(sql, myConnection);
                    myCommand.CommandType = CommandType.Text;
                    myCommand.ExecuteNonQuery();

                    sql = "SELECT TOP 1 ID FROM HL_CustomersVets ORDER BY ID DESC";
                    DataSet ds = new DataSet();
                    myCommand = new SqlCommand(sql, myConnection);
                    myCommand.CommandType = CommandType.Text;

                    SqlDataAdapter myDataAdapter = new SqlDataAdapter(myCommand);
                    
                    try
                    {
                        newID = myDataAdapter.Fill(ds);
                        newID = int.Parse(ds.Tables[0].Rows[0]["ID"].ToString());

                        sql = "UPDATE HL_CustomersVets SET VetID=" + newID + " WHERE ID=" + newID.ToString();
                        myCommand = new SqlCommand(sql, myConnection);
                        myCommand.CommandType = CommandType.Text;
                        myCommand.ExecuteNonQuery();
                    }
                    catch(Exception ex)
                    {

                    }
                }
            }
            catch (SqlException ex)
            {

            }
            finally
            {
                if (myCommand != null)
                    myCommand.Dispose();
                if (myConnection != null)
                    myConnection.Close();
            }

            int totalLines = int.Parse(hdnTotalLines.Value);

            //now here is code that has to execute after the add or update
            if(vetID > 0)
            {
                //Need to go through all the dropdowns for vets, and within each is vet data - we need to 'update' that data for each dropdown
                for(int x=1;x<=totalLines;x++)
                {
                    DropDownList drp = (DropDownList)FindAnyControl("ItemTemp" + x.ToString() + "_drpVet");
                    foreach(ListItem l in drp.Items)
                    {
                        l.Text = hdnVetName.Value;
                        string vetStr = vetID.ToString();
                        vetStr = vetStr + "|" + hdnPostbackCustomerID.Value.Replace("'", "").Replace("\"", "").Trim();
                        vetStr = vetStr + "|" + hdnVetName.Value.Replace("'", "").Replace("\"", "").Trim();
                        vetStr = vetStr + "|" + hdnVetClinicName.Value.Replace("'", "").Replace("\"", "").Trim();
                        vetStr = vetStr + "|" + hdnVetPhone.Value.Replace("'", "").Replace("\"", "").Trim();
                        vetStr = vetStr + "|" + hdnVetFax.Value.Replace("'", "").Replace("\"", "").Trim();
                        vetStr = vetStr + "|" + hdnVetStateCode.Value.Replace("'", "").Replace("\"", "").Trim();
                        vetStr = vetStr + "|" + hdnVetPostalCode.Value.Replace("'", "").Replace("\"", "").Trim();
                        l.Value = vetStr;
                    }
                }
            }
            else
            {
                if (newID > 0) vetID = newID;

                //need to go through all the dropdowns and add the new vet to each.  Then for the current row, we need to select the new vet in that particular dropdown
                for (int x = 1; x <= totalLines; x++)
                {
                    //get dropdown
                    DropDownList drp = (DropDownList)FindAnyControl("ItemTemp" + x.ToString() + "_drpVet");
                    ListItem l = new ListItem();
                    l.Text = hdnVetName.Value;
                    string vetStr = vetID.ToString();
                    vetStr = vetStr + "|" + hdnPostbackCustomerID.Value.Replace("'", "").Replace("\"", "").Trim();
                    vetStr = vetStr + "|" + hdnVetName.Value.Replace("'", "").Replace("\"", "").Trim();
                    vetStr = vetStr + "|" + hdnVetClinicName.Value.Replace("'", "").Replace("\"", "").Trim();
                    vetStr = vetStr + "|" + hdnVetPhone.Value.Replace("'", "").Replace("\"", "").Trim();
                    vetStr = vetStr + "|" + hdnVetFax.Value.Replace("'", "").Replace("\"", "").Trim();
                    vetStr = vetStr + "|" + hdnVetStateCode.Value.Replace("'", "").Replace("\"", "").Trim();
                    vetStr = vetStr + "|" + hdnVetPostalCode.Value.Replace("'", "").Replace("\"", "").Trim();
                    l.Value = vetStr;
                    drp.Items.Add(l);

                    if(x == rowNum) drp.SelectedIndex = drp.Items.Count - 1;
                }
            }
        }

        private void AddUpdatePet(int rowNum, int petID)
        {
            SqlConnection myConnection = new SqlConnection(HL_CONN);
            SqlCommand myCommand = null;
            myConnection.Open();

            int newID = 0;
            string isPrego = "0";
            if (hdnPetPrego.Value == "1") isPrego = "1";

            DateTime dobDate;
            string dobStr = hdnDOBMonth + "/" + hdnDOBDay.Value + "/" + hdnDOBYear.Value;
            bool b = DateTime.TryParse(dobStr, out dobDate);
            if (b)
                dobStr = dobDate.ToShortDateString();
            else
                dobStr = "";

            try
            {
                string sql = "";
                if (petID > 0)
                {
                    sql = "UPDATE HL_CustomersPets SET PetName='" + hdnPetName.Value.Trim().Replace("'", "''") + "', ";
                    sql = sql + "PetOwner = '" + hdnPetOwner.Value.Trim().Replace("'", "''") + "', PetType='" + hdnPetType.Value.Trim().Replace("'", "''") + "', ";
                    sql = sql + "PetBreed='" + hdnPetBreed.Value.Trim().Replace("'", "''") + "', PetGender='" + hdnPetGender.Value + "', ";
                    sql = sql + "PetWeight ='" + hdnPetWeight.Value.Trim().Replace("'", "''") + "', PetAllergies='" + hdnPetAllergies.Value.Trim().Replace("'", "''") + "', ";
                    sql = sql + "PetMedications ='" + hdnPetMeds.Value.Trim().Replace("'", "''") + "', PetConditions='" + hdnPetConditions.Value.Trim().Replace("'", "''") + "', ";
                    sql = sql + "PetDateOfBirth ='" + dobStr + "', PetIsPregnant='" + isPrego + "' ";
                    sql = sql + " WHERE ID=" + petID.ToString();
                    
                    myCommand = new SqlCommand(sql, myConnection);
                    myCommand.CommandType = CommandType.Text;
                    myCommand.ExecuteNonQuery();
                }
                else
                {
                    sql = "INSERT INTO HL_CustomersPets (CustomerId, PetName, PetOwner, PetType, PetBreed, PetGender, PetWeight, PetAllergies, PetMedications, PetConditions, PetDateOfBirth, PetIsPregnant) VALUES (";
                    sql = sql + "'" + hdnPostbackCustomerID.Value.Trim().Replace("'", "''") + "', '" + hdnPetName.Value.Trim().Replace("'", "''") + "', ";
                    sql = sql + "'" + hdnPetOwner.Value.Trim().Replace("'", "''") + "', '" + hdnPetType.Value.Trim().Replace("'", "''") + "', ";
                    sql = sql + "'" + hdnPetBreed.Value.Trim().Replace("'", "''") + "', '" + hdnPetGender.Value + "', ";
                    sql = sql + "'" + hdnPetWeight.Value.Trim().Replace("'", "''") + "', '" + hdnPetAllergies.Value.Trim().Replace("'", "''") + "', ";
                    sql = sql + "'" + hdnPetMeds.Value.Trim().Replace("'", "''") + "', '" + hdnPetConditions.Value.Trim().Replace("'", "''") + ", ";
                    sql = sql + "'" + dobStr + "', '" + hdnPetConditions.Value.Trim().Replace("'", "''") + ", ";

                    myCommand = new SqlCommand(sql, myConnection);
                    myCommand.CommandType = CommandType.Text;
                    myCommand.ExecuteNonQuery();

                    sql = "SELECT TOP 1 ID FROM HL_CustomersPets ORDER BY ID DESC";
                    DataSet ds = new DataSet();
                    myCommand = new SqlCommand(sql, myConnection);
                    myCommand.CommandType = CommandType.Text;

                    SqlDataAdapter myDataAdapter = new SqlDataAdapter(myCommand);
                    
                    try
                    {
                        newID = myDataAdapter.Fill(ds);
                        newID = int.Parse(ds.Tables[0].Rows[0]["ID"].ToString());

                        sql = "UPDATE HL_CustomersPets SET PetID=" + newID + " WHERE ID=" + newID.ToString();
                        myCommand = new SqlCommand(sql, myConnection);
                        myCommand.CommandType = CommandType.Text;
                        myCommand.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {

                    }
                }
            }
            catch (SqlException ex)
            {

            }
            finally
            {
                if (myCommand != null)
                    myCommand.Dispose();
                if (myConnection != null)
                    myConnection.Close();
            }

            int totalLines = int.Parse(hdnTotalLines.Value);

            //now here is code that has to execute after the add or update
            if (petID > 0)
            {
                //Need to go through all the dropdowns for vets, and within each is vet data - we need to 'update' that data for each dropdown
                for (int x = 1; x <= totalLines; x++)
                {
                    DropDownList drp = (DropDownList)FindAnyControl("ItemTemp" + x.ToString() + "_drpPet");
                    foreach (ListItem l in drp.Items)
                    {
                        //ID|CustomerId|PetName|PetOwner|PetType|PetBreed|PetGender|PetWeight|PetAllergies|PetMedications|PetConditions|
                        //PetDOBMonth |PetDOBDay|PetDOBYear|PetIsPregnant
                        l.Text = hdnVetName.Value;
                        string petStr = petID.ToString();
                        petStr = petStr + "|" + hdnPostbackCustomerID.Value.Replace("'", "").Replace("\"", "").Trim();
                        petStr = petStr + "|" + hdnPetName.Value.Replace("'", "").Replace("\"", "").Trim();
                        petStr = petStr + "|" + hdnPetOwner.Value.Replace("'", "").Replace("\"", "").Trim();
                        petStr = petStr + "|" + hdnPetType.Value.Replace("'", "").Replace("\"", "").Trim();
                        petStr = petStr + "|" + hdnPetBreed.Value.Replace("'", "").Replace("\"", "").Trim();
                        petStr = petStr + "|" + hdnPetGender.Value.Replace("'", "").Replace("\"", "").Trim();
                        petStr = petStr + "|" + hdnPetWeight.Value.Replace("'", "").Replace("\"", "").Trim();
                        petStr = petStr + "|" + hdnPetAllergies.Value.Replace("'", "").Replace("\"", "").Trim();
                        petStr = petStr + "|" + hdnPetMeds.Value.Replace("'", "").Replace("\"", "").Trim();
                        petStr = petStr + "|" + hdnPetConditions.Value.Replace("'", "").Replace("\"", "").Trim();
                        petStr = petStr + "|" + hdnDOBMonth.Value.Replace("'", "").Replace("\"", "").Trim();
                        petStr = petStr + "|" + hdnDOBDay.Value.Replace("'", "").Replace("\"", "").Trim();
                        petStr = petStr + "|" + hdnDOBYear.Value.Replace("'", "").Replace("\"", "").Trim();
                        petStr = petStr + "|" + hdnPetPrego.Value.Replace("'", "").Replace("\"", "").Trim();

                        l.Value = petStr;
                    }
                }
            }
            else
            {
                if (newID > 0) petID = newID;

                //need to go through all the dropdowns and add the new vet to each.  Then for the current row, we need to select the new vet in that particular dropdown
                for (int x = 1; x <= totalLines; x++)
                {
                    //get dropdown
                    DropDownList drp = (DropDownList)FindAnyControl("ItemTemp" + x.ToString() + "_drpVet");
                    ListItem l = new ListItem();
                    l.Text = hdnVetName.Value;
                    string petStr = petID.ToString();
                    petStr = petStr + "|" + hdnPostbackCustomerID.Value.Replace("'", "").Replace("\"", "").Trim();
                    petStr = petStr + "|" + hdnPetName.Value.Replace("'", "").Replace("\"", "").Trim();
                    petStr = petStr + "|" + hdnPetOwner.Value.Replace("'", "").Replace("\"", "").Trim();
                    petStr = petStr + "|" + hdnPetType.Value.Replace("'", "").Replace("\"", "").Trim();
                    petStr = petStr + "|" + hdnPetBreed.Value.Replace("'", "").Replace("\"", "").Trim();
                    petStr = petStr + "|" + hdnPetGender.Value.Replace("'", "").Replace("\"", "").Trim();
                    petStr = petStr + "|" + hdnPetWeight.Value.Replace("'", "").Replace("\"", "").Trim();
                    petStr = petStr + "|" + hdnPetAllergies.Value.Replace("'", "").Replace("\"", "").Trim();
                    petStr = petStr + "|" + hdnPetMeds.Value.Replace("'", "").Replace("\"", "").Trim();
                    petStr = petStr + "|" + hdnPetConditions.Value.Replace("'", "").Replace("\"", "").Trim();
                    petStr = petStr + "|" + hdnDOBMonth.Value.Replace("'", "").Replace("\"", "").Trim();
                    petStr = petStr + "|" + hdnDOBDay.Value.Replace("'", "").Replace("\"", "").Trim();
                    petStr = petStr + "|" + hdnDOBYear.Value.Replace("'", "").Replace("\"", "").Trim();
                    petStr = petStr + "|" + hdnPetPrego.Value.Replace("'", "").Replace("\"", "").Trim();
                    l.Value = petStr;
                    drp.Items.Add(l);

                    if (x == rowNum) drp.SelectedIndex = drp.Items.Count - 1;
                }
            }
        }

    }


}






