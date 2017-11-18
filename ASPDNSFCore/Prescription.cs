using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text;



namespace AspDotNetStorefrontCore
{
    public static class Prescription
    {
        //JWL
        /// <summary>
        /// Shopping cart line item from HtmlHelperExtensions.EditorForCartMany
        /// Pet selection user interface
        /// </summary>
        /// <param name="VariantID"></param>
        /// <param name="ShoppingCartRecordID"></param>
        /// <param name="CustomerID"></param>
        /// <returns></returns>
        public static string GetPet(int VariantID, int ShoppingCartRecordID, int CustomerID)
        {

            StringBuilder tmpS = new StringBuilder();

            if (PrescriptionRequired(VariantID))
            {
                tmpS.Append("<div>");

                bool DataExist = false;
                string SqlPet = "SELECT Id, PetName, Species, convert(varchar(10), DOB, 101) as 'DOB', Weight, Allergies, Medications, Conditions, CustomerID FROM Pets where CustomerID=" + CustomerID.ToString();
                DataTable pt = new DataTable();
                using (SqlConnection conn = new SqlConnection(DB.GetDBConn()))
                {
                    conn.Open();
                    pt.Load(DB.GetRS(SqlPet, conn));
                    conn.Close();
                }
                if (pt.Rows.Count >= 1)
                {
                    DataExist = true;
                }

                bool VetExist = false;
                string SqlVet = "SELECT Id, VeterinarianName, Phone, Fax, CustomerID, ContactType FROM Vets where CustomerID=" + CustomerID.ToString();
                DataTable vt = new DataTable();
                using (SqlConnection conn = new SqlConnection(DB.GetDBConn()))
                {
                    conn.Open();
                    vt.Load(DB.GetRS(SqlPet, conn));
                    conn.Close();
                }
                if (vt.Rows.Count >= 1)
                {
                    VetExist = true;
                }

                if (DataExist)
                {
                    tmpS.Append("Pet Exists <br/>");
                    tmpS.Append(ConvertDataTableToHTML(pt));
                }
                else
                {
                    tmpS.Append("No Pet in DB <br/>");
                }
                if (VetExist)
                {
                    tmpS.Append("Vet Exists <br/>");
                    tmpS.Append(ConvertDataTableToHTML(vt));
                }
                else
                {
                    tmpS.Append("No Vet in DB <br/>");
                }


                tmpS.Append("</div>");


            }
            return tmpS.ToString();
        }

        /// <summary>
        /// Bool - Does product require prescription?
        /// </summary>
        /// <param name="ProductID"></param>
        /// <returns></returns>
        public static bool PrescriptionRequired(int VariantID)
        {
            if (VariantID != 0)
            {
                //string sql = "SELECT count(*) as 'N' FROM ProductSection WHERE ProductID = " + ProductID + " AND SectionID = 106";
                string sql = "SELECT count(*) as 'N' FROM ProductVariant WHERE VariantID = " + VariantID + " AND SKUSuffix like '%-RX%'";
                int output = DB.GetSqlN(sql);
                if (output >= 1)
                {
                    return (true);
                }
                else { return (false); }
            }
            else { return false; }
        }

        public static bool VaccineShipping(int VariantID)
        {
            if (VariantID != 0)
            {
                //string sql = "SELECT count(*) as 'N' FROM ProductSection WHERE ProductID = " + ProductID + " AND SectionID = 106";
                string sql = "SELECT count(*) as 'N' FROM ProductVariant WHERE VariantID = " + VariantID + " AND IsImport = 1";
                int output = DB.GetSqlN(sql);
                if (output >= 1)
                {
                    return (true);
                }
                else { return (false); }
            }
            else { return false; }
        }

        public static string ConvertDataTableToHTML(DataTable dt)
        {
            string html = "<table>";
            //add header row
            html += "<tr>";
            for (int i = 0; i < dt.Columns.Count; i++)
                html += "<td>" + dt.Columns[i].ColumnName + "</td>";
            html += "</tr>";
            //add rows
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                html += "<tr>";
                for (int j = 0; j < dt.Columns.Count; j++)
                    html += "<td>" + dt.Rows[i][j].ToString() + "</td>";
                html += "</tr>";
            }
            html += "</table>";
            return html;
        }
    }



    public class PrescriptionCartItem
    {
        public int ShoppingCartRecordID { get; set; }
        public int ProductId { get; set; }
        public string ProductSku { get; set; }
    }
}
