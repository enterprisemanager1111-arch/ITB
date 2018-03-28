using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;



namespace AspDotNetStorefrontCore
{
    public class PrescriptionToFaxHistory
    {
        public string SendFaxQueueId { get; set; }
        public string OrderNumber { get; set; }
        public string Note { get; set; }
        public string FaxNumber { get; set; }
        public DateTime SentDate { get; set; }

        public static void UpdateFaxHistory(string sendFaxQueueId, string note)
        {
            try
            {
                var cmd = new SqlCommand(string.Format(@"UPDATE PrescriptionToFaxHistory set Note=@note
                                                                                      where SendFaxQueueId=@sendFaxQueueId"));
                using (var cn = new SqlConnection(DB.GetDBConn()))
                {
                    cmd.Connection = cn;
                    cn.Open();
                    using (cmd)
                    {
                        cmd.Parameters.AddWithValue("@note", note);
                        cmd.Parameters.AddWithValue("@sendFaxQueueId", sendFaxQueueId);

                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                SysLog.LogException(ex, MessageTypeEnum.GeneralException, MessageSeverityEnum.Error);
            }
        }

        public static void Insert(string orderNumber, string sFaxId, string note, string faxNumber)
        {
            try
            {
                var cmd = new SqlCommand(@"INSERT INTO [dbo].[PrescriptionToFaxHistory]
           ([SendFaxQueueId]
            ,OrderNumber
           ,[Note]
           ,FaxNumber
           )
     VALUES
           (@sFaxId,
            @orderNumber,
            @note, @faxNumber)");
                using (var cn = new SqlConnection(DB.GetDBConn()))
                {
                    cmd.Connection = cn;
                    cn.Open();
                    using (cmd)
                    {
                        cmd.Parameters.AddWithValue("@sFaxId", sFaxId);
                        cmd.Parameters.AddWithValue("@orderNumber", orderNumber);
                        cmd.Parameters.AddWithValue("@note", note);
                        cmd.Parameters.AddWithValue("@faxNumber", faxNumber);

                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                SysLog.LogException(ex, MessageTypeEnum.GeneralException, MessageSeverityEnum.Error);
            }
        }

        public static List<PrescriptionToFaxHistory> GetPrescriptionToFaxHistoryForUpdates()
        {
            string query = "SELECT * from PrescriptionToFaxHistory where Note = 'Fax is received and being processed' and SendFaxQueueId != '-1'";
            DataTable dataTable = new DataTable();
            using (SqlConnection conn = new SqlConnection(DB.GetDBConn()))
            {
                conn.Open();
                dataTable.Load(DB.GetRS(query, conn));
                conn.Close();
            }

            List<PrescriptionToFaxHistory> faxHistories = new List<PrescriptionToFaxHistory>();
            foreach (DataRow dr in dataTable.Rows)
            {
                var pres = ConvertObject(dr);
                faxHistories.Add(pres);
            }

            return faxHistories;
        }

        public static List<PrescriptionToFaxHistory> GetPrescriptionToFaxHistory(string orderNumber)
        {
            string query = "SELECT * from PrescriptionToFaxHistory where OrderNumber = " + orderNumber;
            DataTable dataTable = new DataTable();
            using (SqlConnection conn = new SqlConnection(DB.GetDBConn()))
            {
                conn.Open();
                dataTable.Load(DB.GetRS(query, conn));
                conn.Close();
            }

            List<PrescriptionToFaxHistory> faxHistories = new List<PrescriptionToFaxHistory>();
            foreach (DataRow dr in dataTable.Rows)
            {
                var pres = ConvertObject(dr);
                faxHistories.Add(pres);
            }

            return faxHistories;
        }

        private static PrescriptionToFaxHistory ConvertObject(DataRow dr)
        {
            var p = new PrescriptionToFaxHistory
            {
                SendFaxQueueId = dr["SendFaxQueueId"].ToString(),
                SentDate = Convert.ToDateTime(dr["SentDate"].ToString()),
                OrderNumber = dr["OrderNumber"].ToString(),
                Note = dr["Note"].ToString(),
                FaxNumber = dr["FaxNumber"].ToString()
            };

            return p;
        }
    }

    public class PrescriptionToFax
    {
        public int PrescriptionToFaxID { get; set; }
        public string OrderNumber { get; set; }
        public string VeterinaryID { get; set; }
        public string VeterinaryName { get; set; }
        public string VeterinaryPhone { get; set; }
        public string VeterinaryFax { get; set; }
        public string CustomerName { get; set; }
        public string Prescription { get; set; }
        public string PrescriptionQuantity { get; set; }
        public int PetID { get; set; }
        public string PetName { get; set; }
        public string PetSpecies { get; set; }
        public string PetMedications { get; set; }
        public string PetConditions { get; set; }
        public string PetAllergies { get; set; }
        public string ShippingAddress { get; set; }
        public string OrderDate { get; set; }
        public string PetDOB { get; set; }
        public string PetWeight { get; set; }
        public bool StopFaxes { get; set; }
        public int CountFaxesSent { get; set; }
        public DateTime LastDateFaxSent { get; set; }

        public static List<PrescriptionToFax> GetPrescriptionsToFax()
        {
            string query = "SELECT * from PrescriptionToFax where StopFax = 0";
            DataTable dataTable = new DataTable();
            using (SqlConnection conn = new SqlConnection(DB.GetDBConn()))
            {
                conn.Open();
                dataTable.Load(DB.GetRS(query, conn));
                conn.Close();
            }

            List<PrescriptionToFax> prescriptions = new List<PrescriptionToFax>();
            foreach (DataRow dr in dataTable.Rows)
            {
                var pres = ConvertObject(dr);
                prescriptions.Add(pres);
            }

            return prescriptions;
        }

        public static PrescriptionToFax GetPrescriptionToFax(string orderNumber)
        {
            string query = "SELECT * from PrescriptionToFax where OrderNumber = " + orderNumber;
            DataTable dataTable = new DataTable();
            using (SqlConnection conn = new SqlConnection(DB.GetDBConn()))
            {
                conn.Open();
                dataTable.Load(DB.GetRS(query, conn));
                conn.Close();
            }

            List<PrescriptionToFax> prescriptions = new List<PrescriptionToFax>();
            foreach (DataRow dr in dataTable.Rows)
            {
                var pres = ConvertObject(dr);
                prescriptions.Add(pres);
            }

            if (prescriptions.Any())
            {
                return prescriptions[0];
            }

            return null;
        }



        private static PrescriptionToFax ConvertObject(DataRow dr)
        {
            var p = new PrescriptionToFax
            {
                CustomerName = dr["CustomerName"].ToString(),
                CountFaxesSent = Convert.ToInt32(dr["FaxSentCount"]),
                LastDateFaxSent = Convert.ToDateTime(dr["FaxLastSentDate"]),
                OrderDate = dr["OrderDate"].ToString(),
                OrderNumber = dr["OrderNumber"].ToString(),
                PetAllergies = dr["PetAllergies"].ToString(),
                PetConditions = dr["PetConditions"].ToString(),
                PetDOB = dr["PetDOB"].ToString(),
                PetID = Convert.ToInt32(dr["PetID"]),
                PetMedications = dr["PetMedications"].ToString(),
                PetName = dr["PetName"].ToString(),
                PetSpecies = dr["PetSpecies"].ToString(),
                PetWeight = dr["PetWeight"].ToString(),
                Prescription = dr["Prescription"].ToString(),
                PrescriptionQuantity = dr["PrescriptionQuantity"].ToString(),
                ShippingAddress = dr["ShippingAddress"].ToString(),
                StopFaxes = Convert.ToBoolean(dr["StopFax"]),
                VeterinaryFax = dr["VeterinaryFax"].ToString(),
                VeterinaryID = dr["VeterinaryID"].ToString(),
                VeterinaryName = dr["VeterinaryName"].ToString(),
                VeterinaryPhone = dr["VeterinaryPhone"].ToString()
            };

            return p;
        }

        public static void ToggleSendFaxes(string orderNumber, bool enableFaxes = false)
        {
            try
            {
                var cmd = new SqlCommand(string.Format(@"UPDATE PrescriptionToFax set StopFax=@stopFax 
                                                                                      where OrderNumber=@orderNumber"));
                using (var cn = new SqlConnection(DB.GetDBConn()))
                {
                    cmd.Connection = cn;
                    cn.Open();
                    using (cmd)
                    {
                        cmd.Parameters.AddWithValue("@stopFax", !enableFaxes);
                        cmd.Parameters.AddWithValue("@orderNumber", orderNumber);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                SysLog.LogException(ex, MessageTypeEnum.GeneralException, MessageSeverityEnum.Error);
            }
        }

        public static void UpdateFaxSent(string orderNumber, int faxSentCount, DateTime faxLastSentDate)
        {
            try
            {
                var cmd = new SqlCommand(string.Format(@"UPDATE PrescriptionToFax set FaxSentCount=@faxSentCount, 
                                                                                      FaxLastSentDate=@faxLastSentDate
                                                                                      where OrderNumber=@orderNumber"));
                using (var cn = new SqlConnection(DB.GetDBConn()))
                {
                    cmd.Connection = cn;
                    cn.Open();
                    using (cmd)
                    {
                        cmd.Parameters.AddWithValue("@faxSentCount", faxSentCount);
                        cmd.Parameters.AddWithValue("@faxLastSentDate", faxLastSentDate);
                        cmd.Parameters.AddWithValue("@orderNumber", orderNumber);

                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                SysLog.LogException(ex, MessageTypeEnum.GeneralException, MessageSeverityEnum.Error);
            }
        }

        public static void Insert(string orderNumber, int vetId, string vetPhone, string vetFax, string vetName, int customerId, string fullName, string prescription, string quantity, int petId, string petName,
            string petSpecies, string petMedications, string petConditions, string petAllergies, string shippingAddress, string orderDate, string petDOB, string petWeight)
        {
            try
            {
                var cmd = new SqlCommand(@"INSERT INTO [dbo].[PrescriptionToFax]
           ([OrderNumber]
           ,[VeterinaryID]
           ,[VeterinaryName]
           ,[VeterinaryPhone]
           ,[VeterinaryFax]
           ,[CustomerID]
           ,[CustomerName]
           ,[Prescription]
           ,[PrescriptionQuantity]
           ,[PetID]
           ,[PetName]
           ,[PetSpecies]
           ,[PetMedications]
           ,[PetConditions]
           ,[PetAllergies]
           ,[ShippingAddress]
           ,[OrderDate]
           ,[PetDOB]
           ,[PetWeight]
           )
     VALUES
           (@orderNumber,
           @veterinaryId,
            @veterinaryName, @veterinaryPhone, @veterinaryFax, @customerId, @customerName, @prescription, @prescriptionQuantity, @petId, @petName, @petSpecies, @petMedications, @petConditions,
@petAllergies, @shipppingAddress, @orderDate, @petDob, @petWeight)");
                using (var cn = new SqlConnection(DB.GetDBConn()))
                {
                    cmd.Connection = cn;
                    cn.Open();
                    using (cmd)
                    {
                        cmd.Parameters.AddWithValue("@orderNumber", orderNumber);
                        cmd.Parameters.AddWithValue("@veterinaryId", vetId);
                        cmd.Parameters.AddWithValue("@veterinaryName", vetName);
                        cmd.Parameters.AddWithValue("@veterinaryPhone", vetPhone);
                        cmd.Parameters.AddWithValue("@veterinaryFax", vetFax);
                        cmd.Parameters.AddWithValue("@customerId", customerId);
                        cmd.Parameters.AddWithValue("@customerName", fullName);
                        cmd.Parameters.AddWithValue("@prescription", prescription);
                        cmd.Parameters.AddWithValue("@prescriptionQuantity", quantity);
                        cmd.Parameters.AddWithValue("@petId", petId);
                        cmd.Parameters.AddWithValue("@petName", petName);
                        cmd.Parameters.AddWithValue("@petSpecies", petSpecies);
                        cmd.Parameters.AddWithValue("@petMedications", petMedications);
                        cmd.Parameters.AddWithValue("@petConditions", petConditions);
                        cmd.Parameters.AddWithValue("@petAllergies", petAllergies);
                        cmd.Parameters.AddWithValue("@shipppingAddress", shippingAddress);
                        cmd.Parameters.AddWithValue("@orderDate", orderDate);
                        cmd.Parameters.AddWithValue("@petDob", petDOB);
                        cmd.Parameters.AddWithValue("@petWeight", petWeight);

                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                SysLog.LogException(ex, MessageTypeEnum.GeneralException, MessageSeverityEnum.Error);
            }
        }
    }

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
