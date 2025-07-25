using System;
using System.Data;
using System.Data.SqlClient;
using AspDotNetStorefrontCore;

namespace Hvrx.AppCode
{
	public static class HvrxCustomerHelper
	{
		public static DateTime? GetCustomerDateOfBirth(int customerId)
		{
			DateTime? dt = null;
			const string sql = @"select DateOfBirth from customer where customerid = @customerid";
			using(var dbconn = DB.dbConn())
			{
				dbconn.Open();
				using(IDataReader rs = DB.GetRS(sql, dbconn, new SqlParameter[] { new SqlParameter("@customerid", customerId) }))
				{
					if(rs.Read())
					{
						dt = DB.RSFieldDateTime(rs, "DateOfBirth");
					}
				}
			}
			return dt;
		}

		public static void SaveCustomerDateOfBirth(int customerId, DateTime dateOfBirth)
		{
			const string sql = @"Update Customer Set DateOfBirth=@dob Where CustomerID=@customerId";
			DB.ExecuteSQL(sql, new SqlParameter[] {
				new SqlParameter("@dob", dateOfBirth),
				new SqlParameter("@customerId", customerId)
			});
		}
	}
}
