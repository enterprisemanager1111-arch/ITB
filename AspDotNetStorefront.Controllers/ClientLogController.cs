using System;
using System.Web.Mvc;
using Newtonsoft.Json;

namespace AspDotNetStorefront.Controllers
{
	public class ClientLogController : Controller
	{
		[HttpPost]
		public ActionResult Post()
		{
			try
			{
				string json;
				using(var reader = new System.IO.StreamReader(Request.InputStream))
				{
					json = reader.ReadToEnd();
				}

				if(string.IsNullOrWhiteSpace(json))
					return new HttpStatusCodeResult(400);

				ClientLogMessage logMessage;
				try
				{
					logMessage = JsonConvert.DeserializeObject<ClientLogMessage>(json);
				}
				catch
				{
					return new HttpStatusCodeResult(400);
				}

				if(logMessage == null || string.IsNullOrWhiteSpace(logMessage.Message))
					return new HttpStatusCodeResult(400);

				// Insert into DB...
				using(var conn = new System.Data.SqlClient.SqlConnection(AspDotNetStorefrontCore.DB.GetDBConn()))
				using(var cmd = new System.Data.SqlClient.SqlCommand())
				{
					cmd.Connection = conn;

					cmd.CommandText = @"
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ClientJsLog' AND type = 'U')
BEGIN
    CREATE TABLE dbo.ClientJsLog
    (
        LogID INT IDENTITY(1,1) PRIMARY KEY,
        LogLevel NVARCHAR(50) NOT NULL,
        Message NVARCHAR(MAX) NOT NULL,
        Url NVARCHAR(500) NULL,
        UserAgent NVARCHAR(500) NULL,
        ClientIP NVARCHAR(50) NULL,
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
    )
END";
					conn.Open();
					cmd.ExecuteNonQuery();

					cmd.CommandText = @"
INSERT INTO dbo.ClientJsLog (LogLevel, Message, Url, UserAgent, ClientIP)
VALUES (@Level, @Message, @Url, @UserAgent, @ClientIP)";

					cmd.Parameters.Clear();
					cmd.Parameters.AddWithValue("@Level", logMessage.Level ?? "Info");
					cmd.Parameters.AddWithValue("@Message", logMessage.Message);
					cmd.Parameters.AddWithValue("@Url", Request.RawUrl ?? string.Empty);
					cmd.Parameters.AddWithValue("@UserAgent", Request.UserAgent ?? string.Empty);
					cmd.Parameters.AddWithValue("@ClientIP", GetClientIP());

					cmd.ExecuteNonQuery();
				}
			}
			catch(Exception ex)
			{
				AspDotNetStorefrontCore.SysLog.LogException(ex, AspDotNetStorefrontCore.MessageTypeEnum.GeneralException, AspDotNetStorefrontCore.MessageSeverityEnum.Message);
			}

			return new HttpStatusCodeResult(200);
		}

		string GetClientIP()
		{
			string ip = Request.Headers["CF-Connecting-IP"];

			if(string.IsNullOrEmpty(ip))
				ip = Request.Headers["X-Forwarded-For"];

			if(string.IsNullOrEmpty(ip))
				ip = Request.UserHostAddress;

			return ip;
		}
	}

	public class ClientLogMessage
	{
		public string Level { get; set; }
		public string Message { get; set; }
	}
}
