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
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Net.Mail;
using System.Configuration;


/// <summary>
/// Summary description for vdWS
/// </summary>
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
public class vdService : System.Web.Services.WebService
{

    public vdService()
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



    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
    public void UpdateOrderStatus(string poid, string itemName, string orderNum, string status, string gpItemObj)
    {
        SqlConnection myConnection = new SqlConnection(HL_CONN);

        SqlCommand myCommand = new SqlCommand("updateHL_PreOrdersStatus", myConnection);
        myCommand.CommandType = CommandType.StoredProcedure;
        
        myCommand.Parameters.AddWithValue("itemName", itemName);
        myCommand.Parameters.AddWithValue("PreOrderID", poid);
        myCommand.Parameters.AddWithValue("ProcessStatus", status);
        myCommand.Parameters.AddWithValue("VDOrderNum", orderNum);
        myCommand.Parameters.AddWithValue("GPItemObj", gpItemObj);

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

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
    public void UpdateOrderStatusByRxID(string rxID, string orderNum, string status, string gpItemObj)
    {
        SqlConnection myConnection = new SqlConnection(HL_CONN);

        SqlCommand myCommand = new SqlCommand("updateHL_PreOrdersStatusByRxID", myConnection);
        myCommand.CommandType = CommandType.StoredProcedure;
        
        myCommand.Parameters.AddWithValue("rxID", rxID);
        myCommand.Parameters.AddWithValue("ProcessStatus", status);
        myCommand.Parameters.AddWithValue("VDOrderNum", orderNum);
        myCommand.Parameters.AddWithValue("GPItemObj", gpItemObj);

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

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
    public string UpdateOrderStatusComplete(string poid, string itemName)
    {
        string ret = "";
        SqlConnection myConnection = new SqlConnection(HL_CONN);
        
        SqlCommand myCommand = new SqlCommand("updateHL_PreOrdersStatusComplete", myConnection);
        myCommand.CommandType = CommandType.StoredProcedure;

        myCommand.Parameters.AddWithValue("itemName", itemName);
        myCommand.Parameters.AddWithValue("PreOrderID", poid);

        DataTable dt = new DataTable();
        SqlDataAdapter da = new SqlDataAdapter(myCommand);

        try
        {
            myConnection.Open();
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            ret = ex.Message + " " + ex.StackTrace;
            dt.Rows.Add("error", ex);
        }
        finally
        {
            if (myConnection != null)
                if (myConnection.State == ConnectionState.Open)
                    myConnection.Close();
        }

        return ret;
    }
    
    [WebMethod]
    public string UpdateOrderItemAddtlV2(string ID, string HVSOrderNum, string HVSCustomerID, string shipped, string ShippingCost, string ShippingDate, string ShippingMethod, string TrackingNumber, string ShippingCompany, string RxQtyFilled, string RxID, string RxWrittenDate, string RxExpDate, string RxDateRequested, string RxRemainQty, string VetStateCode, string VetPostalCode, string RxComments)
    {
        string ret = "";

        try
        {
            SqlConnection myConnection = new SqlConnection(HL_CONN);

            SqlCommand myCommand = new SqlCommand("updateHL_PreOrdersRxItemAddtl", myConnection);
            myCommand.CommandType = CommandType.StoredProcedure;

            string status = "Imported";
            if (shipped.ToLower().Trim() == "shipped")
                status = "Shipped";
            else if (shipped.ToLower().Trim() == "voided")
                status = "Voided";

            if (ShippingCost == "") ShippingCost = "0.00";
            if (RxQtyFilled == "") RxQtyFilled = "0.00";
            if (RxRemainQty == "") RxRemainQty = "0.00";

            myCommand.Parameters.AddWithValue("ID", ID);
            myCommand.Parameters.AddWithValue("HVSOrderNum", HVSOrderNum);
            myCommand.Parameters.AddWithValue("HVSCustomerID", HVSCustomerID);
            myCommand.Parameters.AddWithValue("ShippingCost", ShippingCost);
            myCommand.Parameters.AddWithValue("ShippingDate", ShippingDate);
            myCommand.Parameters.AddWithValue("ShippingMethod", ShippingMethod);
            myCommand.Parameters.AddWithValue("TrackingNumber", TrackingNumber);
            myCommand.Parameters.AddWithValue("ShippingCompany", ShippingCompany);
            myCommand.Parameters.AddWithValue("RxQtyFilled", RxQtyFilled);
            myCommand.Parameters.AddWithValue("RxID", RxID);

            if (RxWrittenDate == "")
                myCommand.Parameters.AddWithValue("RxWrittenDate", DBNull.Value);
            else
                myCommand.Parameters.AddWithValue("RxWrittenDate", RxWrittenDate);

            if (RxExpDate == "")
                myCommand.Parameters.AddWithValue("RxExpDate", DBNull.Value);
            else
                myCommand.Parameters.AddWithValue("RxExpDate", RxExpDate);

            if (RxDateRequested == "")
                myCommand.Parameters.AddWithValue("RxDateRequested", DBNull.Value);
            else
                myCommand.Parameters.AddWithValue("RxDateRequested", RxDateRequested);

            myCommand.Parameters.AddWithValue("RxRemainQty", RxRemainQty);
            myCommand.Parameters.AddWithValue("VetStateCode", VetStateCode);
            myCommand.Parameters.AddWithValue("VetPostalCode", VetPostalCode);
            myCommand.Parameters.AddWithValue("OrderStatus", status);
            myCommand.Parameters.AddWithValue("RxComments", RxComments);

            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(myCommand);

            try
            {
                myConnection.Open();
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                ret = ex.Message + " " + ex.StackTrace;
                //dt.Rows.Add("error", ex);
            }
            finally
            {
                if (myConnection != null)
                    if (myConnection.State == ConnectionState.Open)
                        myConnection.Close();
            }
        }
        catch (Exception ex)
        {
            ret = ex.Message + " " + ex.StackTrace;
        }

        return ret;
    }

    [WebMethod]
    public string ChangeFax(string ID, string NewFax)
    {
        string ret = "";

        try
        {
            SqlConnection myConnection = new SqlConnection(HL_CONN);

            SqlCommand myCommand = new SqlCommand("updateHL_UpdateVetFax", myConnection);
            myCommand.CommandType = CommandType.StoredProcedure;

            myCommand.Parameters.AddWithValue("ID", ID);
            myCommand.Parameters.AddWithValue("NewFax", NewFax);

            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(myCommand);

            try
            {
                myConnection.Open();
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                ret = ex.Message + " " + ex.StackTrace;
                //dt.Rows.Add("error", ex);
            }
            finally
            {
                if (myConnection != null)
                    if (myConnection.State == ConnectionState.Open)
                        myConnection.Close();
            }
        }
        catch (Exception ex)
        {
            ret = ex.Message + " " + ex.StackTrace;
        }

        return ret;
    }

    [WebMethod]
    public string UpdateOrderComments(string ID, string RxComments)
    {
        string ret = "";

        try
        {
            SqlConnection myConnection = new SqlConnection(HL_CONN);
            
            SqlCommand myCommand = new SqlCommand("updateHL_UpdateOrderComments", myConnection);
            myCommand.CommandType = CommandType.StoredProcedure;
            
            myCommand.Parameters.AddWithValue("ID", ID);
            myCommand.Parameters.AddWithValue("RxComments", RxComments);

            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(myCommand);

            try
            {
                myConnection.Open();
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                ret = ex.Message + " " + ex.StackTrace;
                //dt.Rows.Add("error", ex);
            }
            finally
            {
                if (myConnection != null)
                    if (myConnection.State == ConnectionState.Open)
                        myConnection.Close();
            }
        }
        catch (Exception ex)
        {
            ret = ex.Message + " " + ex.StackTrace;
        }

        return ret;
    }


    [WebMethod]
    public string UpdateOrderItemAddtlV3(string ID, string HVSOrderNum, string HVSCustomerID, string shipped, string ShippingCost, string ShippingDate, string ShippingMethod, string TrackingNumber, string ShippingCompany, string RxQtyFilled, string RxID, string RxWrittenDate, string RxExpDate, string RxDateRequested, string RxRemainQty, string VetStateCode, string VetPostalCode)
    {
        string ret = "";

        try
        {
            SqlConnection myConnection = new SqlConnection(HL_CONN);

            SqlCommand myCommand = new SqlCommand("updateHL_PreOrdersRxItemAddtl3", myConnection);
            myCommand.CommandType = CommandType.StoredProcedure;

            string status = "Imported";
            if (shipped.ToLower().Trim() == "shipped")
                status = "Shipped";
            else if (shipped.ToLower().Trim() == "voided")
                status = "Voided";

            if (ShippingCost == "") ShippingCost = "0.00";
            if (RxQtyFilled == "") RxQtyFilled = "0.00";
            if (RxRemainQty == "") RxRemainQty = "0.00";

            myCommand.Parameters.AddWithValue("ID", ID);
            myCommand.Parameters.AddWithValue("HVSOrderNum", HVSOrderNum);
            myCommand.Parameters.AddWithValue("HVSCustomerID", HVSCustomerID);
            myCommand.Parameters.AddWithValue("ShippingCost", ShippingCost);
            myCommand.Parameters.AddWithValue("ShippingDate", ShippingDate);
            myCommand.Parameters.AddWithValue("ShippingMethod", ShippingMethod);
            myCommand.Parameters.AddWithValue("TrackingNumber", TrackingNumber);
            myCommand.Parameters.AddWithValue("ShippingCompany", ShippingCompany);
            myCommand.Parameters.AddWithValue("RxQtyFilled", RxQtyFilled);
            myCommand.Parameters.AddWithValue("RxID", RxID);

            if (RxWrittenDate == "")
                myCommand.Parameters.AddWithValue("RxWrittenDate", DBNull.Value);
            else
                myCommand.Parameters.AddWithValue("RxWrittenDate", RxWrittenDate);

            if (RxExpDate == "")
                myCommand.Parameters.AddWithValue("RxExpDate", DBNull.Value);
            else
                myCommand.Parameters.AddWithValue("RxExpDate", RxExpDate);

            if (RxDateRequested == "")
                myCommand.Parameters.AddWithValue("RxDateRequested", DBNull.Value);
            else
                myCommand.Parameters.AddWithValue("RxDateRequested", RxDateRequested);

            myCommand.Parameters.AddWithValue("RxRemainQty", RxRemainQty);
            myCommand.Parameters.AddWithValue("VetStateCode", VetStateCode);
            myCommand.Parameters.AddWithValue("VetPostalCode", VetPostalCode);
            myCommand.Parameters.AddWithValue("OrderStatus", status);

            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(myCommand);

            try
            {
                myConnection.Open();
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                ret = ex.Message + " " + ex.StackTrace;
                //dt.Rows.Add("error", ex);
            }
            finally
            {
                if (myConnection != null)
                    if (myConnection.State == ConnectionState.Open)
                        myConnection.Close();
            }
        }
        catch (Exception ex)
        {
            ret = ex.Message + " " + ex.StackTrace;
        }

        return ret;
    }

    [WebMethod]
    public string UpdateOrderItemAddtlV4(string ID, string HVSOrderNum, string shipped, string ShippingDate, string TrackingNumber, string RxQtyFilled, string RxWrittenDate, string RxExpDate, string RxRemainQty)
    {
        string ret = "";

        try
        {
            SqlConnection myConnection = new SqlConnection(HL_CONN);

            SqlCommand myCommand = new SqlCommand("updateHL_PreOrdersRxItemAddtl4", myConnection);
            myCommand.CommandType = CommandType.StoredProcedure;

            string status = "Imported";
            if (shipped.ToLower().Trim() == "shipped")
                status = "Shipped";
            else if (shipped.ToLower().Trim() == "voided")
                status = "Voided";
            
            if (RxQtyFilled == "") RxQtyFilled = "0.00";
            if (RxRemainQty == "") RxRemainQty = "0.00";

            myCommand.Parameters.AddWithValue("ID", ID);
            myCommand.Parameters.AddWithValue("HVSOrderNum", HVSOrderNum);
            myCommand.Parameters.AddWithValue("ShippingDate", ShippingDate);
            myCommand.Parameters.AddWithValue("TrackingNumber", TrackingNumber);
            myCommand.Parameters.AddWithValue("RxQtyFilled", RxQtyFilled);
            
            if (RxExpDate == "")
                myCommand.Parameters.AddWithValue("RxExpDate", DBNull.Value);
            else
                myCommand.Parameters.AddWithValue("RxExpDate", RxExpDate);

            if (RxWrittenDate == "")
                myCommand.Parameters.AddWithValue("RxWrittenDate", DBNull.Value);
            else
                myCommand.Parameters.AddWithValue("RxWrittenDate", RxWrittenDate);

            myCommand.Parameters.AddWithValue("RxRemainQty", RxRemainQty);
            myCommand.Parameters.AddWithValue("OrderStatus", status);

            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(myCommand);

            try
            {
                myConnection.Open();
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                ret = ex.Message + " " + ex.StackTrace;
                //dt.Rows.Add("error", ex);
            }
            finally
            {
                if (myConnection != null)
                    if (myConnection.State == ConnectionState.Open)
                        myConnection.Close();
            }
        }
        catch (Exception ex)
        {
            ret = ex.Message + " " + ex.StackTrace;
        }

        return ret;
    }


    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
    public XmlDocument GetEODStatus(string param)
    {
        SqlConnection myConnection = new SqlConnection(HL_CONN);

        SqlCommand myCommand = new SqlCommand("GetHL_PreOrdersEOD", myConnection);
        myCommand.CommandType = CommandType.StoredProcedure;

        DataTable dt = new DataTable();
        SqlDataAdapter da = new SqlDataAdapter(myCommand);

        string err = "";
        try
        {
            myConnection.Open();
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            dt.Rows.Add("error", ex);
            err = ex.Message;
        }
        finally
        {
            if (myConnection != null)
                if (myConnection.State == ConnectionState.Open)
                    myConnection.Close();
        }

        StringBuilder xmlReturn = new StringBuilder();

        if (dt != null && dt.Rows.Count > 0 && err == "")
        {
            foreach (DataRow dr in dt.Rows)
            {
                xmlReturn.Append("<Item>");

                foreach(DataColumn dc in dt.Columns)
                {
                    xmlReturn.Append("<" + dc.ColumnName + "><![CDATA[" + dr[dc.ColumnName].ToString() + "]]></" + dc.ColumnName + ">");
                }
                xmlReturn.Append("</Item>");
            }
        }

        bool outerXml = false;
        if (xmlReturn.Length == 0 && err.Length > 0)
            xmlReturn.Append("<xml>" + err + "</xml>");
        else if (xmlReturn.Length > 0)
        {
            outerXml = true;
            //xmlReturn.Append("<xml>" + xmlReturn.ToString() + "</xml>");
            //addError("GetEODStatus Xml", xmlReturn.ToString());
        }
        else
            xmlReturn.Append("<xml />");

        XmlDocument xDoc = new XmlDocument();

        try
        {
            if(outerXml)
                xDoc.LoadXml("<xml>" + xmlReturn.ToString() + "</xml>");
            else
                xDoc.LoadXml(xmlReturn.ToString());
        }
        catch(Exception ex)
        {
            xDoc.LoadXml("<xml><err>" + ex.Message + "</err></xml>");
        }

        return xDoc;
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
    public XmlDocument GetAllOrderItemsShipped24()
    {
        SqlConnection myConnection = new SqlConnection(HL_CONN);

        SqlCommand myCommand = new SqlCommand("GetAllOrderItemsShipped24", myConnection);
        myCommand.CommandType = CommandType.StoredProcedure;

        DataTable dt = new DataTable();
        SqlDataAdapter da = new SqlDataAdapter(myCommand);

        string err = "";
        try
        {
            myConnection.Open();
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            dt.Rows.Add("error", ex);
            err = ex.Message;
        }
        finally
        {
            if (myConnection != null)
                if (myConnection.State == ConnectionState.Open)
                    myConnection.Close();
        }

        string xmlReturn = "";
        if (dt != null && dt.Rows.Count > 0 && err == "")
        {
            try
            {
                using (StringWriter sw = new StringWriter())
                {
                    dt.TableName = "RxData";
                    dt.WriteXml(sw);
                    xmlReturn = sw.ToString();
                }
            }
            catch (Exception ex)
            {
                err = ex.Message;
            }
        }

        if (xmlReturn == "" && err.Length > 0)
            xmlReturn = "<xml><err>" + err + "</err></xml>";
        else if (xmlReturn.Length > 0)
        {
            addError("GetAllOrderItemsImported Xml", xmlReturn);
        }
        else
            xmlReturn = "<xml />";

        XmlDocument xDoc = new XmlDocument();
        try
        {
            xDoc.LoadXml(xmlReturn);
        }
        catch (Exception ex)
        {
            xDoc.LoadXml("<xml><err>" + ex.Message + "</err></xml>");
        }

        return xDoc;
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
    public XmlDocument GetAllOrderItemsWaiting()
    {
        SqlConnection myConnection = new SqlConnection(HL_CONN);

        SqlCommand myCommand = new SqlCommand("GetAllOrderItemsWaiting", myConnection);
        myCommand.CommandType = CommandType.StoredProcedure;

        DataTable dt = new DataTable();
        SqlDataAdapter da = new SqlDataAdapter(myCommand);

        string err = "";
        try
        {
            myConnection.Open();
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            dt.Rows.Add("error", ex);
            err = ex.Message;
        }
        finally
        {
            if (myConnection != null)
                if (myConnection.State == ConnectionState.Open)
                    myConnection.Close();
        }

        string xmlReturn = "";
        if (dt != null && dt.Rows.Count > 0 && err == "")
        {
            try
            {
                using (StringWriter sw = new StringWriter())
                {
                    dt.TableName = "RxData";
                    dt.WriteXml(sw);
                    xmlReturn = sw.ToString();
                }
            }
            catch (Exception ex)
            {
                err = ex.Message;
            }
        }

        if (xmlReturn == "" && err.Length > 0)
            xmlReturn = "<xml><err>" + err + "</err></xml>";
        else if (xmlReturn.Length > 0)
        {
            addError("GetAllOrderItemsWaiting Xml", xmlReturn);
        }
        else
            xmlReturn = "<xml />";

        XmlDocument xDoc = new XmlDocument();
        try
        {
            xDoc.LoadXml(xmlReturn);
        }
        catch (Exception ex)
        {
            xDoc.LoadXml("<xml><err>" + ex.Message + "</err></xml>");
        }

        return xDoc;
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
    public XmlDocument GetAllOrderItemsImportedV2(string subStatus)
    {
        SqlConnection myConnection = new SqlConnection(HL_CONN);

        SqlCommand myCommand = new SqlCommand("GetHL_ImportedOrderItemsAllV2", myConnection);
        myCommand.CommandType = CommandType.StoredProcedure;

        myCommand.Parameters.AddWithValue("SubStatus", subStatus);

        DataTable dt = new DataTable();
        SqlDataAdapter da = new SqlDataAdapter(myCommand);

        string err = "";
        try
        {
            myConnection.Open();
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            dt.Rows.Add("error", ex);
            err = ex.Message;
        }
        finally
        {
            if (myConnection != null)
                if (myConnection.State == ConnectionState.Open)
                    myConnection.Close();
        }

        string xmlReturn = "";
        if (dt != null && dt.Rows.Count > 0 && err == "")
        {
            try
            {
                using (StringWriter sw = new StringWriter())
                {
                    dt.TableName = "RxData";
                    dt.WriteXml(sw);
                    xmlReturn = sw.ToString();
                }
            }
            catch(Exception ex)
            {
                err = ex.Message;
            }
        }

        if (xmlReturn == "" && err.Length > 0)
            xmlReturn = "<xml><err>" + err + "</err></xml>";
        else if (xmlReturn.Length > 0)
        {
            //xmlReturn = "<xml><data><![CDATA[" + sb.ToString() + "]]></data></xml>";
            addError("GetAllOrderItemsImported Xml", xmlReturn);
        }
        else
            xmlReturn = "<xml />";

        XmlDocument xDoc = new XmlDocument();

        try
        {
            xDoc.LoadXml(xmlReturn);
        }
        catch (Exception ex)
        {
            xDoc.LoadXml("<xml><err>" + ex.Message + "</err></xml>");
        }

        return xDoc;
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
    public XmlDocument GetAllOrderItemsImported()
    {
        SqlConnection myConnection = new SqlConnection(HL_CONN);

        SqlCommand myCommand = new SqlCommand("GetHL_ImportedOrderItemsAll", myConnection);
        myCommand.CommandType = CommandType.StoredProcedure;
        
        DataTable dt = new DataTable();
        SqlDataAdapter da = new SqlDataAdapter(myCommand);

        string err = "";
        try
        {
            myConnection.Open();
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            dt.Rows.Add("error", ex);
            err = ex.Message;
        }
        finally
        {
            if (myConnection != null)
                if (myConnection.State == ConnectionState.Open)
                    myConnection.Close();
        }

        string xmlReturn = "";
        if (dt != null && dt.Rows.Count > 0 && err == "")
        {
            try
            {
                using (StringWriter sw = new StringWriter())
                {
                    dt.TableName = "RxData";
                    dt.WriteXml(sw);
                    xmlReturn = sw.ToString();
                }
            }
            catch (Exception ex)
            {
                err = ex.Message;
            }
        }

        if (xmlReturn == "" && err.Length > 0)
            xmlReturn = "<xml><err>" + err + "</err></xml>";
        else if (xmlReturn.Length > 0)
        {
            //xmlReturn = "<xml><data><![CDATA[" + sb.ToString() + "]]></data></xml>";
            addError("GetAllOrderItemsImported Xml", xmlReturn);
        }
        else
            xmlReturn = "<xml />";

        XmlDocument xDoc = new XmlDocument();

        try
        {
            xDoc.LoadXml(xmlReturn);
        }
        catch (Exception ex)
        {
            xDoc.LoadXml("<xml><err>" + ex.Message + "</err></xml>");
        }

        return xDoc;
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
    public XmlDocument GetSingleOrderItem(string orderNum)
    {
        SqlConnection myConnection = new SqlConnection(HL_CONN);

        SqlCommand myCommand = new SqlCommand("GetHL_SingleOrderItem", myConnection);
        myCommand.Parameters.AddWithValue("OrderNum", orderNum.Trim());
        myCommand.CommandType = CommandType.StoredProcedure;

        DataTable dt = new DataTable();
        SqlDataAdapter da = new SqlDataAdapter(myCommand);

        string err = "";
        try
        {
            myConnection.Open();
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            dt.Rows.Add("error", ex);
            err = ex.Message;
        }
        finally
        {
            if (myConnection != null)
                if (myConnection.State == ConnectionState.Open)
                    myConnection.Close();
        }

        string xmlReturn = "";
        if (dt != null && dt.Rows.Count > 0 && err == "")
        {
            try
            {
                using (StringWriter sw = new StringWriter())
                {
                    dt.TableName = "RxData";
                    dt.WriteXml(sw);
                    xmlReturn = sw.ToString();
                }
            }
            catch (Exception ex)
            {
                err = ex.Message;
            }
        }

        if (xmlReturn == "" && err.Length > 0)
            xmlReturn = "<xml><err>" + err + "</err></xml>";
        else if (xmlReturn.Length > 0)
        {
            //xmlReturn = "<xml><data><![CDATA[" + sb.ToString() + "]]></data></xml>";
            addError("GetSingleOrderItem Xml", xmlReturn);
        }
        else
            xmlReturn = "<xml />";

        XmlDocument xDoc = new XmlDocument();

        try
        {
            xDoc.LoadXml(xmlReturn);
        }
        catch (Exception ex)
        {
            xDoc.LoadXml("<xml><err>" + ex.Message + "</err></xml>");
        }

        return xDoc;
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
    public XmlDocument StopFaxing(string rxLineID)
    {
        string xmlReturn = "";
        SqlConnection myConnection = null;
        SqlCommand myCommand = null;

        try
        {
            myConnection = new SqlConnection(HL_CONN);
            myCommand = new SqlCommand("updateHL_Stopfaxing", myConnection);
            myCommand.Parameters.AddWithValue("RxLineID", rxLineID.Trim());
            myCommand.CommandType = CommandType.StoredProcedure;
            SqlDataAdapter myDataAdapter = new SqlDataAdapter(myCommand);
            myConnection.Open();

            DataSet ds = new DataSet();
            myDataAdapter.Fill(ds);
        }
        catch (SqlException ex)
        {
            xmlReturn = ex.Message;
        }
        finally
        {
            if (myCommand != null)
                myCommand.Dispose();
            if (myConnection != null)
                myConnection.Close();
        }

        if (xmlReturn == null) xmlReturn = "";
        if (xmlReturn == "")
            xmlReturn = "Blank Error";

        XmlDocument xDoc = new XmlDocument();

        try
        {
            xDoc.LoadXml("<xml><![CDATA[" + xmlReturn + "]]></xml>");
        }
        catch (Exception ex)
        {
            xDoc.LoadXml("<xml><err><![CDATA[" + ex.Message + "]]></err></xml>");
        }

        return xDoc;
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
    public XmlDocument StartFaxing(string rxLineID)
    {
        string xmlReturn = "";
        SqlConnection myConnection = null;
        SqlCommand myCommand = null;

        try
        {
            myConnection = new SqlConnection(HL_CONN);
            myCommand = new SqlCommand("updateHL_Startfaxing", myConnection);
            myCommand.Parameters.AddWithValue("RxLineID", rxLineID.Trim());
            myCommand.CommandType = CommandType.StoredProcedure;
            SqlDataAdapter myDataAdapter = new SqlDataAdapter(myCommand);
            myConnection.Open();

            DataSet ds = new DataSet();
            myDataAdapter.Fill(ds);
        }
        catch (SqlException ex)
        {
            xmlReturn = ex.Message;
        }
        finally
        {
            if (myCommand != null)
                myCommand.Dispose();
            if (myConnection != null)
                myConnection.Close();
        }

        if (xmlReturn == null) xmlReturn = "";
        if (xmlReturn == "")
            xmlReturn = "Blank Error";

        XmlDocument xDoc = new XmlDocument();

        try
        {
            xDoc.LoadXml("<xml><![CDATA[" + xmlReturn + "]]></xml>");
        }
        catch (Exception ex)
        {
            xDoc.LoadXml("<xml><err><![CDATA[" + ex.Message + "]]></err></xml>");
        }

        return xDoc;
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
    public XmlDocument GetFaxInfo(string rxLineID)
    {
        string xmlReturn = "";
        SqlConnection myConnection = null;
        SqlCommand myCommand = null;
        string retXml = "";

        try
        {
            myConnection = new SqlConnection(HL_CONN);
            myCommand = new SqlCommand("GetHL_FaxInfo", myConnection);
            myCommand.Parameters.AddWithValue("RxLineID", rxLineID.Trim());
            myCommand.CommandType = CommandType.StoredProcedure;
            SqlDataAdapter myDataAdapter = new SqlDataAdapter(myCommand);
            myConnection.Open();
            
            DataSet ds = new DataSet();
            myDataAdapter.Fill(ds);
            if (ds.Tables.Count > 1)
            {
                string petName = getTag("PetName", ds.Tables[0].Rows[0]["PetName"].ToString());
                string petType = getTag("PetType", ds.Tables[0].Rows[0]["PetType"].ToString());
                string petBreed = getTag("PetBreed", ds.Tables[0].Rows[0]["PetBreed"].ToString());
                string petGender = getTag("PetGender", ds.Tables[0].Rows[0]["PetGender"].ToString());
                string petWeight = getTag("PetWeight", ds.Tables[0].Rows[0]["PetWeight"].ToString());
                string petDOB = getTag("PetDOB", ds.Tables[0].Rows[0]["PetDateOfBirth"].ToString());
                string petAllergies = getTag("PetAllergies", ds.Tables[0].Rows[0]["PetAllergies"].ToString());
                string petConditions = getTag("PetConditions", ds.Tables[0].Rows[0]["PetConditions"].ToString());

                string vetName = getTag("VetName", ds.Tables[1].Rows[0]["VetName"].ToString());
                string vetClinic = getTag("VetClinic", ds.Tables[1].Rows[0]["VetClinic"].ToString());
                string vetPhone = getTag("VetPhone", ds.Tables[1].Rows[0]["VetPhone"].ToString());
                string vetFax = getTag("VetFax", ds.Tables[1].Rows[0]["VetFax"].ToString());

                string orderNumber = getTag("VDOrderNum", ds.Tables[2].Rows[0]["VDOrderNum"].ToString());
                string rxName = getTag("RxName", ds.Tables[2].Rows[0]["ItemName"].ToString());
                string rxQty = getTag("RxQty", ds.Tables[2].Rows[0]["RxQtyFilled"].ToString());
                string otherRx = "";
                //string shipAddress = ds.Tables[2].Rows[0]["RxQtyFilled"].ToString();
                string gpItemInfo = getTag("GPItemObj", ds.Tables[2].Rows[0]["GPItemObj"].ToString());
                string orderDate = getTag("OrderDate", ds.Tables[2].Rows[0]["LastUpdatedDate"].ToString());

                retXml = petName + "|" + petType + "|" + petBreed + "|" + petGender + "|" + petWeight + "|" + petDOB + "|";
                retXml = retXml + vetName + "|" + vetClinic + "|" + vetPhone + "|" + vetFax + "|";
                retXml = retXml + orderNumber + "|" + rxName + "|" + rxQty + "|" + gpItemInfo + "|" + orderDate + "|";
                retXml = retXml + petAllergies + "|" + petConditions;
            }
        }
        catch (SqlException ex)
        {
            xmlReturn = ex.Message;
        }
        finally
        {
            if (myCommand != null)
                myCommand.Dispose();
            if (myConnection != null)
                myConnection.Close();
        }

        if (xmlReturn == null) xmlReturn = "";
        if (xmlReturn == "")
            xmlReturn = "Blank Error";

        XmlDocument xDoc = new XmlDocument();

        try
        {
            xDoc.LoadXml("<xml><![CDATA[" + retXml + "]]></xml>");
        }
        catch (Exception ex)
        {
            xDoc.LoadXml("<xml><err><![CDATA[" + ex.Message + "]]></err></xml>");
        }

        return xDoc;
    }

    private string getTag(string tagName, string tagVal)
    {
        return tagVal;
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
    public XmlDocument GetPetVetInfo(string rxLineID)
    {
        string xmlReturn = "";
        SqlConnection myConnection = null;
        SqlCommand myCommand = null;

        try
        {
            myConnection = new SqlConnection(HL_CONN);
            myCommand = new SqlCommand("GetHL_PetVetInfo", myConnection);
            myCommand.Parameters.AddWithValue("RxLineID", rxLineID.Trim());
            myCommand.CommandType = CommandType.StoredProcedure;
            SqlDataAdapter myDataAdapter = new SqlDataAdapter(myCommand);
            myConnection.Open();

            DataSet ds = new DataSet();
            myDataAdapter.Fill(ds);
            if(ds.Tables.Count > 1)
            {
                string petName = ds.Tables[0].Rows[0]["PetName"].ToString();
                string petType = ds.Tables[0].Rows[0]["PetType"].ToString();
                string petBreed = ds.Tables[0].Rows[0]["PetBreed"].ToString();
                string petGender = ds.Tables[0].Rows[0]["PetGender"].ToString();
                string petWeight = ds.Tables[0].Rows[0]["PetWeight"].ToString();

                string vetName = ds.Tables[1].Rows[0]["VetName"].ToString();
                string vetClinic = ds.Tables[1].Rows[0]["VetClinic"].ToString();
                string vetPhone = ds.Tables[1].Rows[0]["VetPhone"].ToString();
                string vetFax = ds.Tables[1].Rows[0]["VetFax"].ToString();

                xmlReturn = "Pet Name: " + petName + Environment.NewLine;
                xmlReturn = xmlReturn + "Pet Type: " + petType + Environment.NewLine;
                xmlReturn = xmlReturn + "Pet Breed: " + petBreed + Environment.NewLine;
                xmlReturn = xmlReturn + "Pet Weight: " + petWeight + Environment.NewLine;
                xmlReturn = xmlReturn + "Pet Gender: " + petGender + Environment.NewLine + Environment.NewLine;
                xmlReturn = xmlReturn + "Vet Name: " + vetName + Environment.NewLine;
                xmlReturn = xmlReturn + "Vet Clinic: " + vetClinic + Environment.NewLine;
                xmlReturn = xmlReturn + "Vet Phone: " + vetPhone + Environment.NewLine;
                xmlReturn = xmlReturn + "Vet Fax: " + vetFax;
            }

            //XmlReader xmlr = myCommand.ExecuteXmlReader();

            //xmlr.Read();
            //int i = 0;
            //while (xmlr.ReadState != System.Xml.ReadState.EndOfFile)
            //{
            //    i++;
            //    string sData = xmlr.ReadOuterXml();
            //    if (i == 1)
            //        xmlReturn = xmlReturn + "<xml><PetInfo><![CDATA[" + sData + "]]></PetInfo>";
            //    else
            //        xmlReturn = xmlReturn + "<VetInfo><![CDATA[" + sData + "]]></VetInfo></xml>";

            //}
        }
        catch (SqlException ex)
        {
            xmlReturn = ex.Message;
        }
        finally
        {
            if (myCommand != null)
                myCommand.Dispose();
            if (myConnection != null)
                myConnection.Close();
        }

        if (xmlReturn == null) xmlReturn = "";
        if (xmlReturn == "")
            xmlReturn = "Blank Error";

        XmlDocument xDoc = new XmlDocument();

        try
        {
            xDoc.LoadXml("<xml><![CDATA[" + xmlReturn + "]]></xml>");
        }
        catch (Exception ex)
        {
            xDoc.LoadXml("<xml><err><![CDATA[" + ex.Message + "]]></err></xml>");
        }

        return xDoc;
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
    public XmlDocument GetTimestamps(string rxLineID)
    {
        string status = "";
        string xmlReturn = "";
        SqlConnection myConnection = null;
        SqlCommand myCommand = null;

        try
        {
            status = "Starting (" + rxLineID + ") ";
            myConnection = new SqlConnection(HL_CONN);
            myCommand = new SqlCommand("GetHL_TimeStamps", myConnection);
            myCommand.Parameters.AddWithValue("RxLineID", rxLineID.Trim());
            myCommand.CommandType = CommandType.StoredProcedure;
            SqlDataAdapter myDataAdapter = new SqlDataAdapter(myCommand);
            myConnection.Open();

            status = status + ", connection open";

            DataSet ds = new DataSet();
            myDataAdapter.Fill(ds);
            status = status + ", query done";
            if (ds.Tables.Count > 0)
            {
                status = status + ", RECORDS!";
                string lud = ds.Tables[0].Rows[0]["LastUpdatedDate"] == null? "": ds.Tables[0].Rows[0]["LastUpdatedDate"].ToString();
                string dsd = ds.Tables[0].Rows[0]["DeclinedStatusDate"] == null ? "" : ds.Tables[0].Rows[0]["DeclinedStatusDate"].ToString();
                string asd = ds.Tables[0].Rows[0]["ApprovedStatusDate"] == null ? "" : ds.Tables[0].Rows[0]["ApprovedStatusDate"].ToString();
                string isd = ds.Tables[0].Rows[0]["IssuesStatusDate"] == null ? "" : ds.Tables[0].Rows[0]["IssuesStatusDate"].ToString();
                string ship = ds.Tables[0].Rows[0]["ShippingDate"] == null ? "" : ds.Tables[0].Rows[0]["ShippingDate"].ToString();
                string fax = ds.Tables[0].Rows[0]["LastFaxSentTime"] == null ? "" : ds.Tables[0].Rows[0]["LastFaxSentTime"].ToString();
                string create = ds.Tables[0].Rows[0]["CreatedDate"] == null ? "" : ds.Tables[0].Rows[0]["CreatedDate"].ToString();

                status = status + ", after vars";

                xmlReturn = "Create Date: " + create + Environment.NewLine;
                xmlReturn = xmlReturn + "Last Update Date: " + lud + Environment.NewLine;
                xmlReturn = xmlReturn + "Last Fax Sent: " + fax + Environment.NewLine;
                xmlReturn = xmlReturn + "Declined Date: " + dsd + Environment.NewLine;
                xmlReturn = xmlReturn + "Approved Date: " + asd + Environment.NewLine;
                xmlReturn = xmlReturn + "Issues Date: " + isd + Environment.NewLine;
                xmlReturn = xmlReturn + "Ship Date: " + ship;

                status = status + ", after xml";
            }
        }
        catch (SqlException ex)
        {
            status = status + ", error: " + ex.Message;
            xmlReturn = ex.Message;
        }
        finally
        {
            if (myCommand != null)
                myCommand.Dispose();
            if (myConnection != null)
                myConnection.Close();
        }

        if (xmlReturn == null) xmlReturn = "";
        if (xmlReturn == "")
            xmlReturn = "Blank Error";

        XmlDocument xDoc = new XmlDocument();

        try
        {
            xDoc.LoadXml("<xml><![CDATA[" + xmlReturn + "]]></xml>");
        }
        catch (Exception ex)
        {
            xDoc.LoadXml("<xml><err><![CDATA[" + ex.Message + "]]></err></xml>");
        }

        return xDoc;
    }

    private static void addError(string message, string stackTrace)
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

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
    public void AddVDError(string message, string stackTrace)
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
   
}


public class Email
{
    public static string SendEmail(string sendEmail, string sendName, string subject, string body, string attachment)
    {
        List<string> files = new List<string>();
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
