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
    public partial class VetLookup : System.Web.UI.Page
    {
        public string rxToken = "";
        public string poid = "";
        public const string HL_CONN = "Data Source = 10.160.170.86; Initial Catalog = heartlandvetsupply; User Id = heartlandvetsupply; Password=xafRefu8;Persist Security Info=True;Packet Size = 4096";

        protected void Page_Load(object sender, EventArgs e)
        {
            if(Page.IsPostBack)
            {
                string ret = VetLookupCode(txtVetName.Text, txtClinicName.Text, txtCity.Text, drpState.SelectedValue);
                List<string> lstResult = ret.Split(char.Parse("^")).ToList();

                string theHTMLResult = "";
                foreach(string s in lstResult)
                {
                    string[] vals = s.Split(char.Parse("|"));
                    string theName = vals[0].Replace("\"", "").Replace("'", "");
                    string theClinic = vals[1].Replace("\"", "").Replace("'", "");
                    string theCity = vals[2].Replace("\"", "").Replace("'", "");
                    string theState = vals[3].Replace("\"", "").Replace("'", "");
                    string theZip = vals[4].Replace("\"", "").Replace("'", "");
                    string thePhone = vals[5].Replace("\"", "").Replace("'", "");
                    string theFax = vals[6].Replace("\"", "").Replace("'", "");

                    string vetShortName = theName + "/" + theClinic + " (" + theCity + ", " + theState + ")";
                    theHTMLResult = theHTMLResult + "<a href=\"javascript:LookupItemClick('" + theName + "', '" + theClinic + "', '" + theCity + "', '" + theState + "', '" + theZip + "', '" + thePhone + "', '" + theFax + "');\" class=\"fl\">" + vetShortName + "</a><br/>";
                }

                litResults.Text = theHTMLResult;
            }
        }


        public string VetLookupCode(string vetName, string clinicName, string city, string state)
        {
            string ret = "";
            //vets are separated by ^ character
            //fields within a vet are separated by | character
            //   NAME|CLINIC|CITY|STATE|ZIP|PHONE|FAX^NAME|CLINIC|CITY|STATE|ZIP|PHONE|FAX^NAME|CLINIC|CITY|STATE|ZIP|PHONE|FAX
            //string serviceReturn = "Dr. James Donald|Donald's Great Clinic|San Jose|CA|95035|(408) 444-4444|(408) 555-5555^Dr. John Colorado|John's CO Clinic|Arvada|CO|80007|(303) 444-4444|(303) 555-5555^Dr. James Donald|Donald's Great Clinic|San Jose|CA|95035|(408) 444-4444|(408) 555-5555^Dr. John Colorado|John's CO Clinic|Arvada|CO|80007|(303) 444-4444|(303) 555-5555^Dr. James Donald|Donald's Great Clinic|San Jose|CA|95035|(408) 444-4444|(408) 555-5555^Dr. John Colorado|John's CO Clinic|Arvada|CO|80007|(303) 444-4444|(303) 555-5555^Dr. James Donald|Donald's Great Clinic|San Jose|CA|95035|(408) 444-4444|(408) 555-5555^Dr. John Colorado|John's CO Clinic|Arvada|CO|80007|(303) 444-4444|(303) 555-5555^Dr. James Donald|Donald's Great Clinic|San Jose|CA|95035|(408) 444-4444|(408) 555-5555^Dr. John Colorado|John's CO Clinic|Arvada|CO|80007|(303) 444-4444|(303) 555-5555^Dr. James Donald|Donald's Great Clinic|San Jose|CA|95035|(408) 444-4444|(408) 555-5555^Dr. John Colorado|John's CO Clinic|Arvada|CO|80007|(303) 444-4444|(303) 555-5555^Dr. James Donald|Donald's Great Clinic|San Jose|CA|95035|(408) 444-4444|(408) 555-5555^Dr. John Colorado|John's CO Clinic|Arvada|CO|80007|(303) 444-4444|(303) 555-5555^Dr. James Donald|Donald's Great Clinic|San Jose|CA|95035|(408) 444-4444|(408) 555-5555^Dr. John Colorado|John's CO Clinic|Arvada|CO|80007|(303) 444-4444|(303) 555-5555^Dr. James Donald|Donald's Great Clinic|San Jose|CA|95035|(408) 444-4444|(408) 555-5555^Dr. John Colorado|John's CO Clinic|Arvada|CO|80007|(303) 444-4444|(303) 555-5555^Dr. James Donald|Donald's Great Clinic|San Jose|CA|95035|(408) 444-4444|(408) 555-5555^Dr. John Colorado|John's CO Clinic|Arvada|CO|80007|(303) 444-4444|(303) 555-5555";
            //return serviceReturn;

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

            if (ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr in ds.Tables[0].Rows)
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
            //ret = "<xml><data>" + ret.Replace("&", "&amp;") + "</data></xml>";
            //XmlDocument xDoc = new XmlDocument();
            //xDoc.LoadXml(ret);
            return ret;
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

}