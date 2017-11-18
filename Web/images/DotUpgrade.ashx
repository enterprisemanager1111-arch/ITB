<%@ webhandler language="C#" class="DotUpgrade.DotUpgradeHandler" %>

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using System.Web;
using System.Web.Configuration;

namespace DotUpgrade
{
	public class DotUpgradeHandler : IHttpAsyncHandler
	{
		#region IHttpAsyncHandler implementation

		public bool IsReusable
		{ get { return false; } }

		IAsyncResult IHttpAsyncHandler.BeginProcessRequest(HttpContext httpContext, AsyncCallback callback, object extraData)
		{
			return new Action<HttpContext>(Execute)
				.BeginInvoke(httpContext, callback, extraData);
		}

		void IHttpAsyncHandler.EndProcessRequest(IAsyncResult result)
		{ }

		void IHttpHandler.ProcessRequest(HttpContext httpContext)
		{
			Execute(httpContext);
		}

		#endregion

		const string FtpUri = "ftp://heartlandvetsupply-com.pbu.aspdotnetstorefront.com";
		const string FtpUser = "heartlandvetsupply-c";
		const string FtpPassword = "DYa0Zmpb753arjh$fUn3";
		const string ProvisionedEncryptionKey = "ZV+cgojWJ+WW+JkO8JmOQOMJAhEjjkCCOt79fFDrKDk=";
		const string ProvisionedAuthenticationKey = "nxyk1xqRS06G6v0y9bmf11tLfZiQ5OKHgNhTs1pdQEw=";

		const byte FileVersion = 1;

		enum DataType : byte
		{
			File = 1,
			Table = 2,
			WebConfig = 3,
			FileComplete = 129,
			TableComplete = 130,
			WebConfigComplete = 131,
		}

		public class Keys
		{
			public readonly byte[] Encryption;
			public readonly byte[] Authentication;

			public Keys(byte[] encryption, byte[] authentication)
			{
				Encryption = encryption;
				Authentication = authentication;
			}
		}

		readonly string[] AllowedTableNames = new[]
		{
			"Address",
			"Affiliate",
			"AffiliateActivity",
			"AffiliateActivityReason",
			"AffiliateCommissions",
			"AffiliateStore",
			"AppConfig",
			"aspdnsf_SysLog",
			"AuditLog",
			"BadWord",
			"Category",
			"CIM_AddressPaymentProfileMap",
			"ClickTrack",
			"Country",
			"CountryTaxRate",
			"Coupon",
			"CouponStore",
			"CouponUsage",
			"CreditCardType",
			"Currency",
			"CustomCart",
			"Customer",
			"CustomerGiftRegistrySearches",
			"CustomerLevel",
			"CustomerSession",
			"CustomReport",
			"Distributor",
			"Document",
			"DocumentAffiliate",
			"DocumentCustomerLevel",
			"DocumentLibrary",
			"DocumentType",
			"DotFeed_Errors",
			"EntityStore",
			"ErrorLog",
			"ErrorMessage",
			"EventHandler",
			"ExtendedPrice",
			"FailedTransaction",
			"FAQ",
			"Feed",
			"Gallery",
			"Genre",
			"GiftCard",
			"GiftCardStore",
			"GiftCardUsage",
			"GlobalConfig",
			"Inventory",
			"KitCart",
			"KitGroup",
			"KitGroupType",
			"KitItem",
			"Layout",
			"LayoutField",
			"LayoutFieldAttribute",
			"LayoutMap",
			"Library",
			"LocaleSetting",
			"LOG_CustomerEvent",
			"LOG_Event",
			"MailingMgrLog",
			"Manufacturer",
			"MobileDevice",
			"MobileLocaleMapping",
			"MultiShipOrder_Shipment",
			"News",
			"NewsletterMailList",
			"NewsStore",
			"OrderNumbers",
			"OrderOption",
			"OrderOptionStore",
			"Orders",
			"Orders_CustomCart",
			"Orders_KitCart",
			"Orders_ShoppingCart",
			"OrderShipment",
			"OrderTransaction",
			"PageType",
			"Partner",
			"PasswordLog",
			"Poll",
			"PollAnswer",
			"PollCategory",
			"PollSection",
			"PollSortOrder",
			"PollStore",
			"PollVotingRecord",
			"Product",
			"ProductAffiliate",
			"ProductCategory",
			"ProductCustomerLevel",
			"ProductDistributor",
			"ProductGenre",
			"ProductLocaleSetting",
			"ProductManufacturer",
			"ProductSection",
			"ProductStore",
			"ProductType",
			"ProductVariant",
			"ProductVector",
			"ProductView",
			"PromotionLineItem",
			"Promotions",
			"PromotionStore",
			"PromotionUsage",
			"QuantityDiscount",
			"QuantityDiscountTable",
			"Rating",
			"RatingCommentHelpfulness",
			"RestrictedIP",
			"SalesPrompt",
			"SearchLog",
			"Section",
			"SecurityLog",
			"ShippingByProduct",
			"ShippingByTotal",
			"ShippingByTotalByPercent",
			"ShippingByWeight",
			"ShippingCalculation",
			"ShippingCalculationStore",
			"ShippingImportExport",
			"ShippingMethod",
			"ShippingMethodStore",
			"ShippingMethodToCountryMap",
			"ShippingMethodToStateMap",
			"ShippingMethodToZoneMap",
			"ShippingTotalByZone",
			"ShippingWeightByZone",
			"ShippingZone",
			"ShoppingCart",
			"SkinPreview",
			"SQLLog",
			"Staff",
			"State",
			"StateTaxRate",
			"Store",
			"StringResource",
			"TaxClass",
			"Topic",
			"TopicMapping",
			"TopicStore",
			"Vector",
			"ZipTaxRate",
		};

		readonly string[] FilePaths = new[]
		{
			@"App_Templates\",
			@"App_Themes\",
			@"descriptions\",
			@"Download\",
			@"images\",
			@"JScripts\",
			@"OrderDownloads\",
			@"skins\",
			@"StringResources\",
			@"Subscription\",
			@"Topics\",
			@"XmlPackages\",
		};

		readonly string[] ExcludedFilePaths = new[]
		{
			@"App_Templates\Admin_Default\",
			@"App_Themes\Admin_Default\",
			@"images\category\",
			@"images\distributor\",
			@"images\genre\",
			@"images\library\",
			@"images\manufacturer\",
			@"images\product\",
			@"images\section\",
			@"images\variant\",
			@"images\vector\",
		};

		readonly RNGCryptoServiceProvider Rng;

		public DotUpgradeHandler()
		{
			Rng = new RNGCryptoServiceProvider();
		}

		public void Execute(HttpContext httpContext)
		{
			httpContext.Response.ContentType = "text/plain";

			var commandParameter = httpContext.Request.QueryString["command"];
			if(string.IsNullOrEmpty(commandParameter))
			{
				httpContext.Response.Write(CreateJsonResponse(false, "missing_command", null));
			}
			else if(StringComparer.OrdinalIgnoreCase.Equals(commandParameter, "test"))
			{
				var result = ExecuteTestCommand();
				httpContext.Response.Write(CreateJsonResponse(result.Success, result.Status, result.Message));
			}
			else if(StringComparer.OrdinalIgnoreCase.Equals(commandParameter, "upload"))
			{
				httpContext.Response.Flush();

				var result = ExecuteUploadCommand(httpContext);
				httpContext.Response.Write(CreateJsonResponse(result.Success, result.Status, result.Message));
			}
			else
			{
				httpContext.Response.Write(CreateJsonResponse(false, "invalid_command", null));
			}
		}

		class CommandResult
		{
			public readonly bool Success;
			public readonly string Status;
			public readonly string Message;

			public CommandResult(bool success, string status, string message)
			{
				Success = success;
				Status = status;
				Message = message;
			}
		}

		string CreateJsonResponse(bool success, string status, string message)
		{
			return new XDocument(
				new XElement("Response",
					new XElement("Success", success),
					new XElement("Status", status),
					new XElement("Message", message)))
				.ToString();
		}

		CommandResult ExecuteTestCommand()
		{
			try
			{
				// Make sure we can connect to the FTP site
				var ftpUri = new Uri(FtpUri);
				var ftpUrlHost = ftpUri.GetLeftPart(UriPartial.Authority);

				var directoryCreateRequest = (FtpWebRequest)WebRequest.Create(ftpUrlHost);
				directoryCreateRequest.Method = WebRequestMethods.Ftp.ListDirectory;
				directoryCreateRequest.Credentials = new NetworkCredential(FtpUser, FtpPassword);
				directoryCreateRequest.GetResponse();

				return new CommandResult(true, "complete", null);
			}
			catch(Exception exception)
			{
				return new CommandResult(false, "exception", exception.ToString());
			}
		}

		CommandResult ExecuteUploadCommand(HttpContext httpContext)
		{
			try
			{
				var dotUpgradeRunningTimestamp = (DateTime?)httpContext.Application["DOTUPGRADE_RUNNING"];
				var dotUpgradeRunning = dotUpgradeRunningTimestamp != null
					&& (DateTime.Now - dotUpgradeRunningTimestamp.Value).TotalMinutes < 1;

				if(dotUpgradeRunning)
					return new CommandResult(false, "in_progress", null);

				UpdateRunningStatus(httpContext);

				UploadAllTheThings(httpContext, new NetworkCredential(FtpUser, FtpPassword));
				return new CommandResult(true, "complete", null);
			}
			catch(Exception exception)
			{
				return new CommandResult(false, "exception", exception.ToString());
			}
			finally
			{
				ClearRunningStatus(httpContext);
			}
		}

		#region Internal status tracking

		void UpdateRunningStatus(HttpContext httpContext)
		{
			httpContext.Application["DOTUPGRADE_RUNNING"] = DateTime.Now;
		}

		void ClearRunningStatus(HttpContext httpContext)
		{
			httpContext.Application["DOTUPGRADE_RUNNING"] = null;
		}

		#endregion

		void UploadAllTheThings(HttpContext httpContext, NetworkCredential targetCredentials)
		{
			var targetRootUrl = string.Format(
				"{0}/DotUpgrade",
				FtpUri.TrimEnd('/'),
				DateTime.UtcNow);

			var keys = new Keys(
				Convert.FromBase64String(ProvisionedEncryptionKey),
				Convert.FromBase64String(ProvisionedAuthenticationKey));

			// Configure Rijndael for AES256 compatibility
			using(var aes = new AesCryptoServiceProvider())
			{
				aes.KeySize = 256;
				aes.Mode = CipherMode.CBC;
				aes.Padding = PaddingMode.PKCS7;

				UploadFiles(httpContext, aes, keys, targetCredentials, targetRootUrl);
				UploadWebConfig(httpContext, aes, keys, targetCredentials, targetRootUrl);
				UploadTables(httpContext, aes, keys, targetCredentials, targetRootUrl);
			}
		}

		#region Web.config

		void UploadWebConfig(HttpContext httpContext, Aes aes, Keys keys, NetworkCredential targetCredentials, string targetRootUrl)
		{
			// Initialize file uploader
			var targetBaseUrl = string.Format("{0}/files/", targetRootUrl.TrimEnd('/'));
			EnsureTargetDirectoryExists(targetCredentials, targetBaseUrl);

			var webClient = new WebClient
			{
				BaseAddress = targetBaseUrl,
				Credentials = targetCredentials,
			};

			var targetFileName = "web-config";
			var targetFlagFileName = string.Format("{0}.complete", targetFileName);

			if(DoesTargetExist(webClient, targetFlagFileName))
				return;

			var sourceDocument = GenerateWebConfigDocument();

			var targetFileHash = UploadWebConfigData(httpContext, webClient, aes, keys, targetFileName, sourceDocument);
			UploadCompleteFlag(webClient, aes, keys, DataType.WebConfigComplete, targetFlagFileName, targetFileHash);
			UpdateRunningStatus(httpContext);
		}

		XDocument GenerateWebConfigDocument()
		{
			// Just include appSettings node
			return new XDocument(
				new XDeclaration("1.0", "utf-8", null),
				new XElement("configuration",
					new XElement("appSettings",
						WebConfigurationManager
							.AppSettings
							.AllKeys
							.Select(key => new XElement("add",
								new XAttribute("key", key),
								new XAttribute("value", WebConfigurationManager.AppSettings[key]))))));
		}

		byte[] UploadWebConfigData(
			HttpContext httpContext,
			WebClient webClient,
			Aes aes,
			Keys keys,
			string targetFileName,
			XDocument sourceDocument)
		{
			var sourceRootRelativePath = "web.config";

			var iv = new byte[16];
			Rng.GetBytes(iv);
			var header = GenerateFileHeader(FileVersion, (byte)DataType.WebConfig, iv);

			using(var outputStream = webClient.OpenWrite(targetFileName))
			using(var hmac = new HMACSHA512(keys.Authentication))
			using(var authenticatedStream = new AuthenticatedStream(outputStream, hmac, false))
			{
				authenticatedStream.Write(header, 0, header.Length);

				using(var aesTransform = aes.CreateEncryptor(keys.Encryption, iv))
				using(var encryptedStream = new ImprovedCryptoStream(authenticatedStream, aesTransform, CryptoStreamMode.Write, true))
				using(var compressedStream = new DeflateStream(encryptedStream, CompressionMode.Compress, true))
				{
					var sourceRelativePathBytes = Encoding.UTF8.GetBytes(sourceRootRelativePath);
					var sourceRelativePathLengthBytes = BitConverter.GetBytes(sourceRootRelativePath.Length);
					var sourceDocumentBytes = Encoding.UTF8.GetBytes(sourceDocument.ToString());
					var sourceFileLengthBytes = BitConverter.GetBytes((long)sourceDocumentBytes.Length);

					compressedStream.Write(sourceRelativePathLengthBytes, 0, sourceRelativePathLengthBytes.Length);
					compressedStream.Write(sourceRelativePathBytes, 0, sourceRelativePathBytes.Length);
					compressedStream.Write(sourceFileLengthBytes, 0, sourceFileLengthBytes.Length);
					compressedStream.Write(sourceDocumentBytes, 0, sourceDocumentBytes.Length);
				}

				authenticatedStream.FlushFinalBlock();
				return authenticatedStream.GetHash();
			}
		}

		#endregion

		#region FTP Operations

		bool DoesTargetExist(WebClient webClient, string targetFilePath)
		{
			try
			{
				webClient.DownloadData(targetFilePath);
				return true;
			}
			catch(WebException)
			{
				return false;
			}
		}

		void EnsureTargetDirectoryExists(NetworkCredential targetCredentials, string targetUrl)
		{
			var ftpUri = new Uri(targetUrl);
			var ftpUrlHost = ftpUri.GetLeftPart(UriPartial.Authority);
			var pathSegments = ftpUri
				.AbsolutePath
				.Split(new char[] { '/' }, StringSplitOptions.RemoveEmptyEntries);

			// For each directory segment in the path
			for(int pathSegmentIndex = 0; pathSegmentIndex < pathSegments.Length; pathSegmentIndex++)
			{
				// Build up the path to the segment we're looking at
				var partialPath = string.Join("/", pathSegments.Take(pathSegmentIndex + 1).ToArray());
				var partialUrl = string.Format("{0}/{1}", ftpUrlHost, partialPath);

				// Ensure this path segment exists
				var directoryCreateRequest = (FtpWebRequest)WebRequest.Create(partialUrl);
				directoryCreateRequest.Method = WebRequestMethods.Ftp.MakeDirectory;
				directoryCreateRequest.Credentials = targetCredentials;

				try
				{
					directoryCreateRequest.GetResponse();
				}
				catch(WebException)
				{ }
			}
		}

		#endregion

		byte[] GenerateFileHeader(byte fileVersion, byte fileDataType, byte[] iv)
		{
			return new byte[]
				{
					(byte)'D', (byte)'U',
					fileVersion,
					fileDataType,
				}
				.Concat(iv)
				.ToArray();
		}

		byte[] UploadCompleteFlag(
			WebClient webClient,
			Aes aes,
			Keys keys,
			DataType dataType,
			string targetFileName,
			byte[] targetHash)
		{
			var iv = new byte[16];
			Rng.GetBytes(iv);
			var header = GenerateFileHeader(FileVersion, (byte)dataType, iv);

			using(var outputStream = webClient.OpenWrite(targetFileName))
			using(var hmac = new HMACSHA512(keys.Authentication))
			using(var authenticatedStream = new AuthenticatedStream(outputStream, hmac, false))
			{
				authenticatedStream.Write(header, 0, header.Length);

				using(var aesTransform = aes.CreateEncryptor(keys.Encryption, iv))
				using(var encryptedStream = new ImprovedCryptoStream(authenticatedStream, aesTransform, CryptoStreamMode.Write, true))
				using(var compressedStream = new DeflateStream(encryptedStream, CompressionMode.Compress, true))
					compressedStream.Write(targetHash, 0, targetHash.Length);

				authenticatedStream.FlushFinalBlock();
				return authenticatedStream.GetHash();
			}
		}

		#region Files

		void UploadFiles(HttpContext httpContext, Aes aes, Keys keys, NetworkCredential targetCredentials, string targetRootUrl)
		{
			// Initialize file uploader
			var targetBaseUrl = string.Format("{0}/files/", targetRootUrl.TrimEnd('/'));
			EnsureTargetDirectoryExists(targetCredentials, targetBaseUrl);

			var webClient = new WebClient
			{
				BaseAddress = targetBaseUrl,
				Credentials = targetCredentials,
			};

			var sourceRoot = new DirectoryInfo(httpContext.Server.MapPath("~/"));

			var sourceDirectories = FilePaths
				.Select(path => Path.Combine(sourceRoot.FullName, path))
				.Where(path => Directory.Exists(path))
				.Select(path => new DirectoryInfo(path));

			foreach(var sourceDirectory in sourceDirectories)
			{
				var sourceTree = new List<DirectoryInfo>
				{
					sourceRoot,
					sourceDirectory
				};

				UploadDirectory(httpContext, webClient, aes, keys, sourceTree);
			}
		}

		void UploadDirectory(
			HttpContext httpContext,
			WebClient webClient,
			Aes aes,
			Keys keys,
			List<DirectoryInfo> sourceTree)
		{
			var sourceDirectory = sourceTree.Last();
			var sourceRootRelativePath = new Uri(sourceTree.First().FullName.TrimEnd('\\') + @"\")
				.MakeRelativeUri(new Uri(sourceDirectory.FullName.TrimEnd('\\') + @"\"))
				.ToString()
				.Replace('/', '\\');

			if(ExcludedFilePaths.Contains(sourceRootRelativePath, StringComparer.OrdinalIgnoreCase))
				return;

			var targetNamePrefix = string.Join(
			"_",
			sourceTree
				.Skip(1)
				.Select(directoryInfo => Regex.Replace(directoryInfo.Name, @"[^A-Za-z0-9_\-]", "-"))
				.ToArray());

			foreach(var sourceFile in sourceDirectory.GetFiles())
				UploadFile(httpContext, webClient, aes, keys, targetNamePrefix, sourceTree, sourceFile);

			foreach(var childSourceDirectory in sourceDirectory.GetDirectories())
			{
				var childSourceTree = new List<DirectoryInfo>(sourceTree)
				{
					childSourceDirectory,
				};

				UploadDirectory(httpContext, webClient, aes, keys, childSourceTree);
			}
		}

		void UploadFile(
			HttpContext httpContext,
			WebClient webClient,
			Aes aes,
			Keys keys,
			string targetNamePrefix,
			List<DirectoryInfo> sourceTree,
			FileInfo sourceFile)
		{
			var targetFileName = string.Format("{0}_{1}", targetNamePrefix, Regex.Replace(sourceFile.Name, @"[^A-Za-z0-9_\-]", "-"));
			var targetFlagFileName = string.Format("{0}.complete", targetFileName);

			if(DoesTargetExist(webClient, targetFlagFileName))
				return;

			try
			{
				var targetFileHash = UploadFileData(httpContext, webClient, aes, keys, targetFileName, sourceTree, sourceFile);
				UploadCompleteFlag(webClient, aes, keys, DataType.FileComplete, targetFlagFileName, targetFileHash);
			}
			catch(IOException exception)
			{
				// This is intended to handle locked files. We don't have a way to detect that they're locked
				// ahead of time, so we faile with an exception an move on.

				// As soon as we have a channel for it, we need to report these skipped files.
			}

			UpdateRunningStatus(httpContext);
		}

		byte[] UploadFileData(
			HttpContext httpContext,
			WebClient webClient,
			Aes aes,
			Keys keys,
			string targetFileName,
			List<DirectoryInfo> sourceTree,
			FileInfo sourceFile)
		{
			var sourceRootRelativePath = new Uri(sourceTree.First().FullName)
				.MakeRelativeUri(new Uri(sourceFile.FullName))
				.ToString()
				.Replace('/', '\\');

			var iv = new byte[16];
			Rng.GetBytes(iv);
			var header = GenerateFileHeader(FileVersion, (byte)DataType.File, iv);

			using(var outputStream = webClient.OpenWrite(targetFileName))
			using(var hmac = new HMACSHA512(keys.Authentication))
			using(var authenticatedStream = new AuthenticatedStream(outputStream, hmac, false))
			{
				authenticatedStream.Write(header, 0, header.Length);

				using(var aesTransform = aes.CreateEncryptor(keys.Encryption, iv))
				using(var encryptedStream = new ImprovedCryptoStream(authenticatedStream, aesTransform, CryptoStreamMode.Write, true))
				using(var compressedStream = new DeflateStream(encryptedStream, CompressionMode.Compress, true))
				{
					var sourceRelativePathBytes = Encoding.UTF8.GetBytes(sourceRootRelativePath);
					var sourceRelativePathLengthBytes = BitConverter.GetBytes(sourceRootRelativePath.Length);
					var sourceFileLengthBytes = BitConverter.GetBytes(sourceFile.Length);

					compressedStream.Write(sourceRelativePathLengthBytes, 0, sourceRelativePathLengthBytes.Length);
					compressedStream.Write(sourceRelativePathBytes, 0, sourceRelativePathBytes.Length);
					compressedStream.Write(sourceFileLengthBytes, 0, sourceFileLengthBytes.Length);

					var fileCopyBuffer = new byte[1024];
					int fileCopyBytesRead;
					using(var fileReader = sourceFile.OpenRead())
						while((fileCopyBytesRead = fileReader.Read(fileCopyBuffer, 0, fileCopyBuffer.Length)) > 0)
						{
							compressedStream.Write(fileCopyBuffer, 0, fileCopyBytesRead);
							UpdateRunningStatus(httpContext);
						}
				}

				authenticatedStream.FlushFinalBlock();
				return authenticatedStream.GetHash();
			}
		}

		#endregion

		#region Database Tables

		void UploadTables(HttpContext httpContext, Aes aes, Keys keys, NetworkCredential targetCredentials, string targetRootUrl)
		{
			// Initialize file uploader
			var targetBaseUrl = string.Format("{0}/db/", targetRootUrl.TrimEnd('/'));
			EnsureTargetDirectoryExists(targetCredentials, targetBaseUrl);
			var webClient = new WebClient
			{
				BaseAddress = targetBaseUrl,
				Credentials = targetCredentials,
			};

			// Get the list of tables from the DB
			var sourceConnectionString = GetConnectionString();
			var sourceTables = GetTables(sourceConnectionString);

			// Process each table
			foreach(var sourceTableName in sourceTables)
			{
				var targetFileName = Regex.Replace(sourceTableName, @"[^A-Za-z0-9_\-]", string.Empty);
				var targetFlagFileName = string.Format("{0}.complete", targetFileName);

				if(DoesTargetExist(webClient, targetFlagFileName))
					return;

				var targetHash = UploadTableData(httpContext, webClient, aes, keys, targetFileName, sourceConnectionString, sourceTableName);
				UploadCompleteFlag(webClient, aes, keys, DataType.TableComplete, targetFlagFileName, targetHash);
				UpdateRunningStatus(httpContext);
			}
		}

		byte[] UploadTableData(HttpContext httpContext, WebClient webClient, Aes aes, Keys keys, string targetFileName, string sourceConnectionString, string sourceTableName)
		{
			var iv = new byte[16];
			Rng.GetBytes(iv);
			var header = GenerateFileHeader(FileVersion, (byte)DataType.Table, iv);

			var sourceColumns = GetTableColumns(sourceConnectionString, sourceTableName);
			var sourceRowCount = GetTableRowCount(sourceConnectionString, sourceTableName);

			// Upload the table as a file
			using(var outputStream = webClient.OpenWrite(targetFileName))
			using(var hmac = new HMACSHA512(keys.Authentication))
			using(var authenticatedStream = new AuthenticatedStream(outputStream, hmac, false))
			{
				authenticatedStream.Write(header, 0, header.Length);

				using(var aesTransform = aes.CreateEncryptor(keys.Encryption, iv))
				using(var encryptedStream = new ImprovedCryptoStream(authenticatedStream, aesTransform, CryptoStreamMode.Write, true))
				using(var compressedStream = new DeflateStream(encryptedStream, CompressionMode.Compress))
				using(var outputWriter = new BinaryWriter(compressedStream))
				{
					WriteTableName(outputWriter, sourceTableName);
					WriteColumns(outputWriter, sourceColumns);
					UpdateRunningStatus(httpContext);

					var sourceRows = GetTableRows(sourceConnectionString, sourceTableName, sourceColumns);
					WriteRows(httpContext, outputWriter, sourceRowCount, sourceRows);
				}

				authenticatedStream.FlushFinalBlock();
				return authenticatedStream.GetHash();
			}
		}

		string GetConnectionString()
		{
			var connectionString = WebConfigurationManager.ConnectionStrings["DBConn"];
			return connectionString == null
				? WebConfigurationManager.AppSettings["DBConn"]
				: connectionString.ConnectionString;
		}

		List<string> GetTables(string connectionString)
		{
			var tables = new List<string>();

			using(var connection = new SqlConnection(connectionString))
			using(var command = connection.CreateCommand())
			{
				command.CommandText = "select [name] from [sys].[tables] where [type] = N'U' order by [name]";
				connection.Open();

				using(var reader = command.ExecuteReader())
					while(reader.Read())
					{
						var tableName = reader.GetString(0);

						if(!AllowedTableNames.Contains(tableName, StringComparer.OrdinalIgnoreCase))
							continue;

						tables.Add(tableName);
					}
			}

			return tables;
		}

		List<ColumnDefinition> GetTableColumns(string connectionString, string table)
		{
			var columns = new List<ColumnDefinition>();
			var sqlTypes = Enum.GetNames(typeof(SqlDbType));

			using(var connection = new SqlConnection(connectionString))
			using(var command = connection.CreateCommand())
			{
				command.CommandText = @"
					select
						sys.columns.name [column],
						sys.types.name [type]
					from
						sys.columns
						inner join sys.types on sys.columns.system_type_id = sys.types.user_type_id
					where
						sys.columns.object_id = object_id(@table, N'U')";
				command.Parameters.AddWithValue("@table", table);
				connection.Open();

				using(var reader = command.ExecuteReader())
					while(reader.Read())
					{
						var name = reader.GetString(0);
						var type = reader.GetString(1);

						if(!sqlTypes.Contains(type, StringComparer.OrdinalIgnoreCase))
							continue;

						var definition = new ColumnDefinition(name, (SqlDbType)Enum.Parse(typeof(SqlDbType), type, true));
						columns.Add(definition);
					}
			}

			return columns;
		}

		int GetTableRowCount(string connectionString, string table)
		{
			using(var connection = new SqlConnection(connectionString))
			using(var command = connection.CreateCommand())
			{
				command.CommandText = string.Format("select count(*) from [{0}]", table);
				connection.Open();

				return (int)command.ExecuteScalar();
			}
		}

		IEnumerable<TableField[]> GetTableRows(string connectionString, string table, List<ColumnDefinition> columns)
		{
			var sqlColumnNames = columns
				.Select(column => string.Format("[{0}]", column.Name))
				.ToArray();

			var selectColumnList = string.Join(", ", sqlColumnNames);

			using(var connection = new SqlConnection(connectionString))
			using(var command = connection.CreateCommand())
			{
				command.CommandText = string.Format("select {0} from [{1}]", selectColumnList, table);
				connection.Open();

				using(var reader = command.ExecuteReader())
					while(reader.Read())
					{
						var fields = new TableField[sqlColumnNames.Length];
						for(var columnIndex = 0; columnIndex < sqlColumnNames.Length; columnIndex++)
						{
							var isNull = reader.IsDBNull(columnIndex);
							var value = isNull
									? null
									: reader.GetValue(columnIndex);

							fields[columnIndex] = new TableField(isNull, value);
						}

						yield return fields;
					}
			}
		}

		void WriteTableName(BinaryWriter outputWriter, string name)
		{
			outputWriter.Write(name);
		}

		void WriteColumns(BinaryWriter outputWriter, IEnumerable<ColumnDefinition> columns)
		{
			outputWriter.Write(columns.Count());

			foreach(var column in columns)
			{
				outputWriter.Write(column.Name);
				outputWriter.Write((int)column.Type);
			}
		}

		void WriteRows(HttpContext httpContext, BinaryWriter outputWriter, int rowCount, IEnumerable<TableField[]> rows)
		{
			outputWriter.Write(rowCount);

			foreach(var fields in rows)
			{
				outputWriter.Write(fields.Length);

				foreach(var field in fields)
				{
					outputWriter.Write(field.IsNull);

					if(!field.IsNull)
						WriteDotNetType(outputWriter, field.Value);
				}

				UpdateRunningStatus(httpContext);
			}
		}

		void WriteDotNetType(BinaryWriter outputWriter, object value)
		{
			if(value is bool)
				outputWriter.Write((bool)value);
			else if(value is byte)
				outputWriter.Write((byte)value);
			else if(value is byte[])
			{
				outputWriter.Write(((byte[])value).Length);
				outputWriter.Write((byte[])value);
			}
			else if(value is DateTime)
				outputWriter.Write(((DateTime)value).Ticks);
			else if(value is decimal)
				outputWriter.Write((decimal)value);
			else if(value is double)
				outputWriter.Write((double)value);
			else if(value is float)
				outputWriter.Write((float)value);
			else if(value is Guid)
				outputWriter.Write(((Guid)value).ToByteArray());
			else if(value is int)
				outputWriter.Write((int)value);
			else if(value is long)
				outputWriter.Write((long)value);
			else if(value is short)
				outputWriter.Write((short)value);
			else if(value is string)
				outputWriter.Write((string)value);
		}

		class TableField
		{
			public readonly bool IsNull;
			public readonly object Value;

			public TableField(bool isNull, object value)
			{
				IsNull = isNull;
				Value = value;
			}
		}

		class ColumnDefinition
		{
			public readonly string Name;
			public readonly SqlDbType Type;

			public ColumnDefinition(string name, SqlDbType type)
			{
				Name = name;
				Type = type;
			}
		}

		#endregion

		class AuthenticatedStream : Stream
		{
			public override bool CanRead
			{ get { return false; } }

			public override bool CanSeek
			{ get { return false; } }

			public override bool CanWrite
			{ get { return true; } }

			public override long Length
			{ get { return Passthrough.Length; } }

			public override long Position
			{
				get { return Passthrough.Position; }
				set { throw new NotImplementedException(); }
			}

			readonly Stream Passthrough;
			readonly HMAC Hmac;
			readonly bool LeaveOpen;

			byte[] Hash;
			bool FlushedFinalBlock;
			bool Disposed;

			public AuthenticatedStream(Stream passthrough, HMAC hmac, bool leaveOpen)
			{
				Passthrough = passthrough ?? Null;
				Hmac = hmac;
				LeaveOpen = leaveOpen;
			}

			public override int Read(byte[] buffer, int offset, int count)
			{
				throw new NotImplementedException();
			}

			public override void Write(byte[] buffer, int offset, int count)
			{
				if(Disposed)
					throw new ObjectDisposedException(GetType().Name);

				if(FlushedFinalBlock)
					throw new InvalidOperationException("Already flushed final block");

				Hmac.TransformBlock(buffer, offset, count, null, 0);
				Passthrough.Write(buffer, offset, count);
			}

			public override long Seek(long offset, SeekOrigin origin)
			{
				throw new NotImplementedException();
			}

			public override void Flush()
			{
				if(Disposed)
					throw new ObjectDisposedException(GetType().Name);

				Passthrough.Flush();
			}

			public void FlushFinalBlock()
			{
				if(Disposed)
					throw new ObjectDisposedException(GetType().Name);

				if(FlushedFinalBlock)
					throw new InvalidOperationException("Already flushed final block");

				Hmac.TransformFinalBlock(new byte[0], 0, 0);
				Passthrough.Write(Hmac.Hash, 0, Hmac.Hash.Length);

				Hash = Hmac.Hash;

				FlushedFinalBlock = true;
			}

			public byte[] GetHash()
			{
				if(Disposed)
					throw new ObjectDisposedException(GetType().Name);

				if(!FlushedFinalBlock)
					return null;

				return Hash;
			}

			public override void SetLength(long value)
			{
				throw new NotImplementedException();
			}

			protected override void Dispose(bool disposing)
			{
				try
				{
					if(disposing)
					{
						if(!FlushedFinalBlock)
							FlushFinalBlock();

						if(Passthrough != null && !LeaveOpen)
							Passthrough.Close();
					}
				}
				finally
				{
					Disposed = true;
					base.Dispose(disposing);
				}
			}
		}

		class ImprovedCryptoStream : CryptoStream
		{
			readonly bool LeaveOpen;

			new bool HasFlushedFinalBlock;

			public ImprovedCryptoStream(Stream stream, ICryptoTransform transform, CryptoStreamMode mode, bool leaveOpen)
				: base(stream, transform, mode)
			{
				LeaveOpen = leaveOpen;
			}

			protected override void Dispose(bool disposing)
			{
				if(LeaveOpen)
				{
					try
					{
						if(disposing)
						{
							if(!HasFlushedFinalBlock)
								FlushFinalBlock();
						}
					}
					finally
					{
						HasFlushedFinalBlock = true;

						// Forcing false here is totally wrong, but it's the only way
						// to get the base class to dispose its resources without closing
						// the inner stream.
						base.Dispose(false);
					}
				}
				else
				{
					base.Dispose(disposing);
				}
			}
		}
	}
}