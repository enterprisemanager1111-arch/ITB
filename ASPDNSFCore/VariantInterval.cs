using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AspDotNetStorefrontCore
{
    public class VariantInterval
    {
        #region Private Variables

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
        public VariantInterval()
        {
         
        }

        public static List<VariantInterval> GetVariants(int ProductVariantID)
        {
            var lstInterval = new List<VariantInterval>();

            var sql = @"select I.IntervalID,I.[Name],I.DisplayOrder,IV.DiscountPercent from Intervals I
                join Interval_Variant IV on I.IntervalID = IV.IntervalID where IV.ProductVariantID = " + ProductVariantID.ToString();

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

        public static VariantInterval GetVariantIntervalDetail(int ProductVariantID,int IntervalID)
        {
            var lstInterval = new List<VariantInterval>();

            var sql = @"select I.IntervalID,I.[Name],I.DisplayOrder,IV.DiscountPercent,I.Days,IV.ProductVariantID from Intervals I
                join Interval_Variant IV on I.IntervalID = IV.IntervalID where I.IntervalID!=1 and IV.ProductVariantID = " + ProductVariantID.ToString()+ " and IV.IntervalID = "+IntervalID;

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


            VariantInterval variantInterval=new VariantInterval();
            if(lstInterval.Count>0)
            {
                variantInterval.days = lstInterval.FirstOrDefault().m_days;
                variantInterval.intervalid = lstInterval.FirstOrDefault().m_intervalid;
                variantInterval.discountpercent = lstInterval.FirstOrDefault().m_discountpercent;
                variantInterval.displayorder = lstInterval.FirstOrDefault().m_displayorder;
                variantInterval.variantid= lstInterval.FirstOrDefault().m_variantid;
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
            name= DB.RSField(rs, "Name");
            displayorder = DB.RSFieldInt(rs, "DisplayOrder");
            days= DB.RSFieldInt(rs, "Days");
        }
    }
}
