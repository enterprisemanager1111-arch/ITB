using System;
using System.Data.SqlClient;
using AspDotNetStorefrontCore;

namespace GatewayAcceptJs
{
	public static class AcceptJsDataUtility
	{
		public static Int64 GetProfileId(int customerId)
		{
			return DB.GetSqlNLong(
				@"select top 1 CIM_ProfileId as N
					from customer
					where CustomerID = @customerId",
				new SqlParameter("@customerId", customerId));
		}
	}
}
