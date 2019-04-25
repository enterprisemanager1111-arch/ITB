using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using System.IO;
using System.Xml;
using System.Globalization;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Web.Script.Services;
using System.Web.Hosting;
using System.Text;
using System.Xml.Serialization;

public partial class GMCFeed : System.Web.UI.Page
{
    public string ROOT_PATH = AppDomain.CurrentDomain.BaseDirectory.ToString() + "/images";
    public const string HL_CONN = "Data Source = 10.160.147.249; Initial Catalog = heartlandvetsupply; User Id = heartlandvetsupply; Password=xafRefu8;Persist Security Info=True;Packet Size = 4096";

    protected void Page_Load(object sender, EventArgs e)
    {
        Page.Server.ScriptTimeout = 180;

        int itemCount = 0;

        StringBuilder sb = new StringBuilder();
        sb.AppendLine("<?xml version='1.0' encoding='UTF-8'?>");
        sb.AppendLine("<rss version='2.0' xmlns:dotfeed='dotfeed.aspdotnetstorefront.com' dotfeed:itemCount='" + itemCount.ToString() + "' dotfeed:convertProcessor='DotFeed.Processor.GoogleProductSearch.GoogleProductSearchConvert, DotFeed.Processor.GoogleProductSearch'>");
        sb.AppendLine("<channel>");
        sb.AppendLine("<title>HeartlandVetSupply.com</title>");
        sb.AppendLine("<link>http://www.heartlandvetsupply.com/</link>");
        sb.AppendLine("<description>HeartlandVetSupply.com</description>");

        DataTable dt = GetATDataTable();
        foreach (DataRow dr in dt.Rows)
        {
            var identifierExists = false;
            //for each item
            sb.AppendLine("<item dotfeed:skinId=\"\" xmlns:g=\"http://base.google.com/ns/1.0\" xmlns:dotfeed=\"dotfeed.aspdotnetstorefront.com\">");
            sb.AppendLine("<g:id>" + dr["pvarid"].ToString().Trim() + "--</g:id>");

            sb.AppendLine("<title>" + xmlEscape(dr["name"].ToString().Trim()) + " - " + xmlEscape(dr["VariantName"].ToString().Trim()) + "</title>");
            sb.AppendLine("<description>" + xmlEscape(dr["ProductFroogleDescription"].ToString().Trim()) + "</description>");
            sb.AppendLine("<g:google_product_category>" + dr["googleproductcategory"].ToString().Trim() + "</g:google_product_category>");

            string cats = dr["Categories"].ToString().Trim();
            if (cats.Length > 0)
            {
                XmlDocument xDocCats = new XmlDocument();
                xDocCats.LoadXml("<xml>" + cats + "</xml>");
                XmlNodeList xList = xDocCats.SelectNodes("//c");
                foreach (XmlNode xNode in xList)
                {
                    string catName = xNode.Attributes["Name"].InnerText.Trim();
                    sb.AppendLine("<g:product_type>" + xmlEscape(catName) + "</g:product_type>");
                }
            }

            sb.AppendLine("<link>" + GetProductUrl(dr["productid"].ToString().Trim(), dr["sename"].ToString().Trim()) + "</link>");

            string imgOverride = dr["ImageFileNameOverride"].ToString().Trim();
            if (imgOverride.Length > 0)
                sb.AppendLine("<g:image_link>" + GetProductImageUrlOverride(imgOverride) + "</g:image_link>");
            else
                sb.AppendLine("<g:image_link>" + GetProductImageUrl(dr["productid"].ToString().Trim()) + "</g:image_link>");

            sb.AppendLine("<g:additional_image_link />");
            sb.AppendLine("<g:condition>new</g:condition>");

            if (dr["inventory"].ToString().Trim().Length > 0)
            {
                decimal dStock = decimal.Parse(dr["inventory"].ToString().Trim());

                if (dStock > 0)
                    sb.AppendLine("<g:availability>in stock</g:availability>");
                else
                    sb.AppendLine("<g:availability>out of stock</g:availability>");
            }
            else
                sb.AppendLine("<g:availability>out of stock</g:availability>");

            sb.AppendLine("<g:price>" + formatPrice(dr["price"].ToString().Trim()) + "</g:price>");
            sb.AppendLine("<g:sale_price>" + formatPriceSale(dr["saleprice"].ToString().Trim()) + "</g:sale_price>");
            sb.AppendLine("<g:sale_price_effective_date />");

            //Google Merchant Center requires are least one of these fields to be present for an identifier
            if (dr["GTIN"].ToString().Trim().Length > 0 || dr["ManufacturerPartNumber"].ToString().Trim().Length > 0)
                identifierExists = true;

            if (identifierExists)
            {
                //As of 11/4/2018, all products in feed have a Brand value, but if this changes then this fields has to be part of the condition for identifierExists
                sb.AppendLine("<g:brand>" + xmlEscape(dr["Brand"].ToString().Trim()) + "</g:brand>");

                if (dr["GTIN"].ToString().Trim().Length > 0)
                    sb.AppendLine("<g:gtin>" + xmlEscape(dr["GTIN"].ToString().Trim()) + "</g:gtin>");
                else
                    sb.AppendLine("<g:gtin />");

                if (dr["ManufacturerPartNumber"].ToString().Trim().Length > 0)
                    sb.AppendLine("<g:mpn>" + xmlEscape(dr["ManufacturerPartNumber"].ToString().Trim()) + "</g:mpn>");
                else
                    sb.AppendLine("<g:mpn />");
            }

            sb.AppendLine("<g:item_group_id>" + xmlEscape(dr["SKU"].ToString().Trim()) + "</g:item_group_id>");
            sb.AppendLine("<g:color />");
            sb.AppendLine("<g:material />");
            sb.AppendLine("<g:pattern />");
            sb.AppendLine("<g:size />");
            sb.AppendLine("<g:gender />");
            sb.AppendLine("<g:age_group />");

            if (dr["Weight"].ToString().Trim().Length > 0)
                sb.AppendLine("<g:shipping_weight>" + dr["Weight"].ToString().Trim() + " LBS</g:shipping_weight>");
            else
                sb.AppendLine("<g:shipping_weight />");

            sb.AppendLine("<g:shipping_length />");
            sb.AppendLine("<g:shipping_width />");
            sb.AppendLine("<g:shipping_height />");
            sb.AppendLine("<g:excluded_destination />");
            sb.AppendLine("<g:expiration_date />");
            sb.AppendLine("<g:adwords_redirect />");
            sb.AppendLine("<g:custom_label_0 />");
            sb.AppendLine("<g:custom_label_1 />");
            sb.AppendLine("<g:custom_label_2 />");
            sb.AppendLine("<g:custom_label_3 />");
            sb.AppendLine("<g:custom_label_4 />");
            if (identifierExists)
            {
                sb.AppendLine("<g:identifier_exists />");
            }
            else
            {
                sb.AppendLine("<g:identifier_exists>FALSE</g:identifier_exists>");
            }
            sb.AppendLine("<g:multipack />");
            sb.AppendLine("<g:adult />");
            sb.AppendLine("<mobile_link />");
            sb.AppendLine("<g:availability_date />");
            sb.AppendLine("<g:size_type />");
            sb.AppendLine("<g:size_system />");
            sb.AppendLine("<g:shipping_label />");
            sb.AppendLine("<g:is_bundle />");
            sb.AppendLine("<g:unit_pricing_measure />");
            sb.AppendLine("<g:unit_pricing_base_measure />");
            sb.AppendLine("<g:promotion_id />");

            sb.AppendLine("</item>");
            //end for each
        }

        sb.AppendLine("</channel>");
        sb.AppendLine("</rss>");

        XmlDocument xDoc = new XmlDocument();
        xDoc.LoadXml(sb.ToString());

        Response.ContentType = "text/xml";
        Response.ContentEncoding = System.Text.Encoding.UTF8;
        xDoc.Save(Response.Output);
    }

    private string xmlEscape(string input)
    {
        return System.Security.SecurityElement.Escape(input);
    }

    private string formatPrice(string price)
    {
        if (price.Length > 0)
        {
            decimal dPrice = decimal.Parse(price);
            return "$" + dPrice.ToString("0.00");
        }
        else
            return "$0.00";
    }

    private string formatPriceSale(string salePrice)
    {
        if (salePrice.Length > 0)
        {
            decimal dPrice = decimal.Parse(salePrice);
            if (dPrice > 0)
                return "$" + dPrice.ToString("0.00");
            else
                return "";
        }
        else
            return "";
    }


    private DataTable GetATDataTable()
    {
        SqlConnection myConnection = new SqlConnection(HL_CONN);

        SqlCommand myCommand = new SqlCommand("jwl_AdTaxiFeed", myConnection);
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

        return dt;
    }

    private string GetProductUrl(string productID, string seName)
    {
        return "https://www.heartlandvetsupply.com/p-" + productID + "-" + seName + ".aspx";
    }

    private string GetProductImageUrl(string prodID)
    {
        if (prodID.ToLower().IndexOf(".jpg") >= 0)
            return "https://www.heartlandvetsupply.com/images/product/medium/" + prodID;
        else
            return "https://www.heartlandvetsupply.com/images/product/medium/" + prodID + "_1_.jpg";
    }

    private string GetProductImageUrlOverride(string imageOverrideUrl)
    {
        return "https://www.heartlandvetsupply.com/images/product/large/" + imageOverrideUrl;
    }
}
