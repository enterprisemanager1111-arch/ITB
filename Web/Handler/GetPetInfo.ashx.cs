using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Data;
using AspDotNetStorefrontCore;

namespace AspDotNetStorefront.Handler
{
    /// <summary>
    /// Summary description for GetPetInfo
    /// </summary>
    public class GetPetInfo : IHttpHandler
    {

        public void ProcessRequest(HttpContext context)
        {
            var PetInfo = GetData(context.Request["Name"]);
            JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
            string serPet = javaScriptSerializer.Serialize(PetInfo);
            context.Response.ContentType = "text/json";
            context.Response.Write(serPet);
        }

        public bool IsReusable
        {
            get
            {
                return false;
            }
        }
        private PetInfo GetData(string PetName)
        {
            string Sqlid = "SELECT  PetName,Species,Medicine,Signi_Medicine,convert(varchar(10), DOB, 101) as 'DOB',VeterinarianName,Phone,Fax,ContactType FROM petdetails where PetName='" + PetName + "' and CustomerID=" + Customer.Current.CustomerID + "";
            DataTable dt = new DataTable();
            using (System.Data.SqlClient.SqlConnection conn = new System.Data.SqlClient.SqlConnection(DB.GetDBConn()))
            {
                conn.Open();
                dt.Load(DB.GetRS(Sqlid, conn));
                conn.Close();
            }
            var pet = new PetInfo();
            if (dt.Rows.Count >= 1)
            {

                pet.Name1 = dt.Rows[0]["PetName"].ToString();
                pet.Species1 = dt.Rows[0]["Species"].ToString();
                pet.Medicine1 = dt.Rows[0]["Medicine"].ToString();
                pet.Signi_Medicine1 = dt.Rows[0]["Signi_Medicine"].ToString();
                pet.DOB1 = dt.Rows[0]["DOB"].ToString();
                pet.VeterinarianName1 = dt.Rows[0]["VeterinarianName"].ToString();
                pet.Phone1 = dt.Rows[0]["Phone"].ToString();
                pet.Fax1 = dt.Rows[0]["Fax"].ToString();
            }

            else
            {
                return null;
            }
            return pet;
        }
        public class PetInfo
        {
            public string Name1 { get; set; }
            public string Species1 { get; set; }
            public string Medicine1 { get; set; }
            public string Signi_Medicine1 { get; set; }
            public string DOB1 { get; set; }
            public string VeterinarianName1 { get; set; }
            public string Phone1 { get; set; }
            public string Fax1 { get; set; }
        }
    }
}