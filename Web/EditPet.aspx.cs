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
using System.Threading.Tasks;
using System.Net;
using System.Net.Mail;
using System.Configuration;

public partial class vdAPI567_EditPet : System.Web.UI.Page
{
    public const string HL_CONN = "Data Source = 10.160.170.86; Initial Catalog = heartlandvetsupply; User Id = heartlandvetsupply; Password=xafRefu8;Persist Security Info=True;Packet Size = 4096";
    public string ROOT_PATH = AppDomain.CurrentDomain.BaseDirectory.ToString() + "/images";
    //public const string HL_CONN = "Data Source = 169.45.85.120; Initial Catalog = heartlandvetsupply; User Id = heartlandvetsupply; Password=xafRefu8;Persist Security Info=True;Packet Size = 4096";
    public string PetID = "";
    public string scid = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        if(Page.IsPostBack == false)
        {
            if (Request.QueryString["PetID"] != null) PetID = Request.QueryString["PetID"].ToString().Trim();
            if (Request.QueryString["scid"] != null) scid = Request.QueryString["scid"].ToString().Trim();

            Response.Write(PetID + " " + scid);
        }
        else
        {

        }
    }
    
    public static void addError(string message, string stackTrace)
    {
        SqlConnection myConnection = new SqlConnection(HL_CONN);
        myConnection.Open();
        SqlCommand myCommand = new SqlCommand("addHL_Error", myConnection);
        myCommand.CommandType = CommandType.Text;
        myCommand.CommandText = "INSERT INTO HL_Errors (Message, StackTrace, LastUpdateDate) VALUES ('" + message.Replace("'", "''") + "', '" + stackTrace.Replace("'", "''") + "', CURRENT_TIMESTAMP)";
        
        try
        {
            myCommand.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (myConnection != null)
                if (myConnection.State == ConnectionState.Open)
                    myConnection.Close();
        }

    }
    
}
