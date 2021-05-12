using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace AspDotNetStorefrontCore
{
    public class VariantInterval
    {
        #region Private Variables
        const string SelectListValueField = "Value";
        const string SelectListDataField = "Text";

        private int m_variantid;
        private int m_intervalid;
        private decimal m_discountpercent;
        private string m_name;
        private int m_displayorder;
        private int m_days;
        #endregion


        #region public Variable
        public int variantid;
        public int intervalid;
        public decimal discountpercent;
        public string name;
        public int displayorder;
        public int days;
        #endregion

        /// <summary>
        /// Constructor for ProductVariant that will populate the properties from the database
        /// </summary>
        /// <param name="ProductVariantID">The ID of the ProductVariant to retrieve data for</param>
        public VariantInterval(int ProductVariantID)
        {
            using (var conn = new SqlConnection(DB.GetDBConn()))
            {
                conn.Open();
                using (var rs = DB.GetRS(@"select I.IntervalID,I.[Name],I.DisplayOrder,IV.DiscountPercent,I.Days from Intervals I
                join Interval_Variant IV on I.IntervalID = IV.IntervalID where Iv.ProductVariantID = " + ProductVariantID.ToString(), conn))
                {
                    if (rs.Read())
                        Load(rs);
                }
            }
        }
        public VariantInterval(IDataReader rs)
        {
            Load(rs);
        }


        public VariantInterval(IDataReader rs, int test = 0)
        {
            LoadInterval(rs);
        }

        public VariantInterval()
        {

        }

        public static List<VariantInterval> GetVariants(int ProductVariantID)
        {
            var lstInterval = new List<VariantInterval>();

            var sql = @"select I.IntervalID,I.[Name],I.DisplayOrder,IV.DiscountPercent from Intervals I
                join Interval_Variant IV on I.IntervalID = IV.IntervalID where IV.ProductVariantID = " + ProductVariantID.ToString()+ " order by DisplayOrder";

            using (var conn = new SqlConnection(DB.GetDBConn()))
            {
                conn.Open();

                using (var rs = DB.GetRS(sql, conn))
                {

                    while (rs.Read())
                    {
                        var pv = new VariantInterval(rs);

                        lstInterval.Add(pv);
                    }

                    rs.Close();
                    rs.Dispose();
                }

                conn.Close();
                conn.Dispose();
            }
            return lstInterval;
        }

        public static VariantInterval GetVariantIntervalDetail(int ProductVariantID, int IntervalID)
        {
            var lstInterval = new List<VariantInterval>();

            var sql = @"select I.IntervalID,I.[Name],I.DisplayOrder,IV.DiscountPercent,I.Days,IV.ProductVariantID from Intervals I
                join Interval_Variant IV on I.IntervalID = IV.IntervalID where I.IntervalID!=1 and IV.ProductVariantID = " + ProductVariantID.ToString() + " and IV.IntervalID = " + IntervalID;

            using (var conn = new SqlConnection(DB.GetDBConn()))
            {
                conn.Open();

                using (var rs = DB.GetRS(sql, conn))
                {

                    while (rs.Read())
                    {
                        var pv = new VariantInterval(rs);

                        lstInterval.Add(pv);
                    }

                    rs.Close();
                    rs.Dispose();
                }

                conn.Close();
                conn.Dispose();
            }


            VariantInterval variantInterval = new VariantInterval();
            if (lstInterval.Count > 0)
            {
                variantInterval.days = lstInterval.FirstOrDefault().m_days;
                variantInterval.intervalid = lstInterval.FirstOrDefault().m_intervalid;
                variantInterval.discountpercent = lstInterval.FirstOrDefault().m_discountpercent;
                variantInterval.displayorder = lstInterval.FirstOrDefault().m_displayorder;
                variantInterval.variantid = lstInterval.FirstOrDefault().m_variantid;
                return variantInterval;
            }
            else
            {
                return lstInterval?.FirstOrDefault();
            }


        }
        /// <summary>
        /// Loads data from the database and populates the properties of the variant
        /// </summary>
        /// <param name="rs">IDataReader containing variant data</param>
        public void Load(IDataReader rs)
        {
            m_variantid = DB.RSFieldInt(rs, "ProductVariantID");
            m_intervalid = DB.RSFieldInt(rs, "IntervalID");
            m_discountpercent = DB.RSFieldDecimal(rs, "DiscountPercent");
            m_name = DB.RSField(rs, "Name");
            m_displayorder = DB.RSFieldInt(rs, "DisplayOrder");
            m_days = DB.RSFieldInt(rs, "Days");


            variantid = DB.RSFieldInt(rs, "ProductVariantID");
            intervalid = DB.RSFieldInt(rs, "IntervalID");
            discountpercent = DB.RSFieldDecimal(rs, "DiscountPercent");
            name = DB.RSField(rs, "Name");
            displayorder = DB.RSFieldInt(rs, "DisplayOrder");
            days = DB.RSFieldInt(rs, "Days");
        }
        public void LoadInterval(IDataReader rs)
        {
            m_intervalid = DB.RSFieldInt(rs, "IntervalID");
            m_name = DB.RSField(rs, "Name");
        }

        public static VariantInterval GetVariantIntervalListDetail(int IntervalID)
        {
            var lstInterval = new List<VariantInterval>();

            var sql = @"select I.IntervalID,I.[Name],I.DisplayOrder from Intervals I
                where I.IntervalID =" + IntervalID;

            using (var conn = new SqlConnection(DB.GetDBConn()))
            {
                conn.Open();

                using (var rs = DB.GetRS(sql, conn))
                {

                    while (rs.Read())
                    {
                        var pv = new VariantInterval(rs, IntervalID);

                        lstInterval.Add(pv);
                    }

                    rs.Close();
                    rs.Dispose();
                }

                conn.Close();
                conn.Dispose();
            }


            VariantInterval variantInterval = new VariantInterval();

            return lstInterval?.FirstOrDefault();
        }

        public static SelectList BuildIntervalTypes(string selectedValue = null)
        {
            return new SelectList(
                items: VariantInterval.GetIntervals().Select(cardType => new SelectListItem
                {
                    Text = cardType.Name,
                    Value = cardType.RecurringIntervalType
                }),
                dataValueField: SelectListValueField,
                dataTextField: SelectListDataField,
                selectedValue: selectedValue);
        }

        public static IEnumerable<VariantInterval> GetVariantIntervalList()
        {
            var lstInterval = new List<VariantInterval>();

            var sql = @"select I.IntervalID,I.[Name],I.DisplayOrder from Intervals I
               where I.IntervalID!=1";

            using (var conn = new SqlConnection(DB.GetDBConn()))
            {
                conn.Open();

                using (var rs = DB.GetRS(sql, conn))
                {

                    while (rs.Read())
                    {
                        var pv = new VariantInterval(rs, 0);

                        lstInterval.Add(pv);
                    }

                    rs.Close();
                    rs.Dispose();
                }

                conn.Close();
                conn.Dispose();
            }
            return lstInterval;
        }
        public readonly string RecurringIntervalType;
        public readonly string Name;
        public VariantInterval(string name, int intervalid)
        {
            Name = name;
            RecurringIntervalType = intervalid.ToString();
        }
        static IEnumerable<VariantInterval> GetIntervals()
        {
            var query = @"select I.IntervalID as RecurringIntervalType,I.[Name] from Intervals I
               where I.IntervalID!=1";

            using (var connection = DB.dbConn())
            {
                connection.Open();
                using (var reader = DB.GetRS(query, connection))
                    while (reader.Read())
                        //yield return DB.RSField(reader, "IntervalID");
                        yield return new VariantInterval(
                            intervalid: DB.RSFieldInt(reader, "RecurringIntervalType"),
                            name: DB.RSField(reader, "Name"));
            }
        }
    }
}
