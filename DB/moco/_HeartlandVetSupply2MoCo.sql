DECLARE @StageName VARCHAR(50)
SET @StageName = 'stage'
DECLARE @Email VARCHAR(50)
SET @Email = @StageName + '@mcdev.us'
set nocount on 
DECLARE @cmd varchar(8000)  

--heartlandvet_conn
--heartlandvet_Pass!

IF NOT EXISTS (SELECT NULL FROM sys.database_principals WHERE name = 'heartlandvet_conn')
	CREATE USER heartlandvet_conn FOR LOGIN heartlandvet_conn;
ELSE
	EXEC sp_change_users_login 'Auto_Fix', 'heartlandvet_conn'
EXEC sp_addrolemember 'db_owner', 'heartlandvet_conn';

PRINT 'URI'
	UPDATE Store SET DevelopmentURI='aspdotnetstorefront.heartlandvetsupply.localhost',
		StagingURI='aspdotnetstorefront.heartlandvetsupply.mcdev.us'
									WHERE ProductionURI='www.heartlandvetsupply.com'; 
		
PRINT 'Customers'
	UPDATE Customer SET LockedUntil=DATEADD(dd,-1,GETDATE());
	UPDATE CUSTOMER SET Email = 'user'+CAST(CustomerID as varchar(10))+ @Email 
	WHERE Email NOT LIKE '%morrisonconsulting-llc.com%' 
		AND Email != 'john.p.morrison@gmail.com'
		AND IsAdmin = 0; 

PRINT 'Distributor'
	UPDATE Distributor SET Email = 'distributor'+CAST(DistributorID as varchar(10))+ @Email 
	WHERE Email NOT LIKE '%morrisonconsulting-llc.com%' 
		AND Email != 'john.p.morrison@gmail.com'
		AND Email NOT IN (SELECT Email FROM dbo.Customer WHERE IsAdmin <> 0 )

PRINT 'Orders'
	UPDATE Orders SET Email = 'order'+CAST(OrderNumber as varchar(10))+ @Email 
	WHERE Email NOT LIKE '%morrisonconsulting-llc.com%' 
		AND Email != 'john.p.morrison@gmail.com'
		AND Email NOT IN (SELECT Email FROM dbo.Customer WHERE IsAdmin <> 0 )

PRINT 'Mail me'
	UPDATE AppConfig SET ConfigValue = 'smtp.morrisonconsulting.biz' WHERE Name = 'MailMe_Server';
	UPDATE AppConfig SET ConfigValue = @Email WHERE Name = 'MailMe_ToAddress';
	UPDATE AppConfig SET ConfigValue = @Email WHERE Name = 'MailMe_FromAddress'
	UPDATE AppConfig SET ConfigValue = '25' WHERE Name = 'MailMe_Port';
	UPDATE AppConfig SET ConfigValue = '' WHERE Name = 'MailMe_User';
	UPDATE AppConfig SET ConfigValue = '' WHERE Name = 'MailMe_Pwd';
	UPDATE AppConfig SET ConfigValue = '0' WHERE Name = 'MailMe_UseSSL';
	UPDATE AppConfig SET ConfigValue = @Email WHERE Name = 'GotOrderEMailTo';

PRINT 'Disable SSL'
	UPDATE AppConfig SET ConfigValue = 'false' WHERE Name = 'UseSSL'
PRINT 'UseLiveTransactions'
	UPDATE AppConfig SET ConfigValue = 'false' WHERE Name = 'UseLiveTransactions'
PRINT 'DelayedDropShipNotifications'
	UPDATE AppConfig SET ConfigValue = 'true' WHERE Name = 'DelayedDropShipNotifications'
PRINT 'APPCONFIG'	
	UPDATE AppConfig SET ConfigValue = 'aesys' WHERE Name = 'AdminDir';
	UPDATE AppConfig SET ConfigValue='true' WHERE Name='OrdersExportUpload.Debug';
	UPDATE AppConfig SET ConfigValue='false' WHERE Name='OrdersExportUpload.DeleteLocalFileAfterUpload';
	UPDATE AppConfig SET Description=ConfigValue , ConfigValue=''WHERE Name='OrdersExportUpload.FTP.Server';
	UPDATE AppConfig SET ConfigValue='Manual' WHERE Name='PaymentGateway'; 

PRINT 'ORDERS'
	UPDATE orders SET TransactionCommand=NULL, AuthorizationResult=NULL, VoidTXCommand=NULL, VoidTXResult=NULL, CaptureTXCommand=NULL, CaptureTXResult=NULL, RefundTXCommand=NULL, RefundTXResult=NULL;
    DELETE dbo.Address WHERE CustomerID NOT IN (SELECT CustomerID FROM dbo.customer WITH (NOLOCK));
	IF exists (select * from dbo.sysobjects with (nolock) where type = 'u' and name = 'address')
		IF exists (select * from dbo.syscolumns with (nolock) where id = object_id('address') and name = 'CardExtraCode')
		BEGIN
			SET @cmd = 'update [dbo].address set CardNumber=''1111111111111111'', CardStartDate=''11/11'', CardIssueNumber=''111111111'', CardExtraCode=''1111'',CardExpirationMonth=''11'', CardExpirationYear=''1111''  where CustomerID not in (select CustomerID from ShoppingCart where CartType=2)'
			EXEC (@cmd)
			SET @cmd = ''
			SET @cmd = 'update [dbo].address set CardNumber=NULL, CardStartDate=NULL, CardIssueNumber=NULL, CardExtraCode=NULL,CardExpirationMonth=NULL, CardExpirationYear=NULL where CustomerID not in (select CustomerID from ShoppingCart where CartType=2)'
			EXEC (@cmd)
			SET @cmd = ''
		END 
		ELSE
		BEGIN
			SET @cmd = 'update [dbo].address set CardNumber=''1111111111111111'', CardStartDate=''11/11'', CardIssueNumber=''11111111'', CardExpirationMonth=''11'', CardExpirationYear=''1111''  where CustomerID not in (select CustomerID from ShoppingCart where CartType=2)'
			EXEC (@cmd)
			SET @cmd = ''
			SET @cmd = 'update [dbo].address set CardNumber=NULL, CardStartDate=NULL, CardIssueNumber=NULL, CardExpirationMonth=NULL, CardExpirationYear=NULL  where CustomerID not in (select CustomerID from ShoppingCart where CartType=2)'
			EXEC (@cmd)
			SET @cmd = ''
		END 
	ELSE
	BEGIN
		-- erase credit card info from all customer records (recurring orders were not supported in these old versions)
		IF exists (select * From sysobjects so with (nolock) join [dbo].syscolumns sc on so.id = sc.id where so.type= 'u' and so.name = 'customer' and sc.name = 'CardNumber') BEGIN
			SET @cmd = 'update [dbo].Customer SET CardNumber = ''1111111111111111'''
			EXEC (@cmd)
			SET @cmd = ''
			SET @cmd = 'update [dbo].Customer SET CardNumber = null'
			EXEC (@cmd)
			SET @cmd = ''
		END 
	END
		 
	IF exists (select * From dbo.sysobjects so with (nolock) join [dbo].syscolumns sc on so.id = sc.id where so.type= 'u' and so.name = 'orders' and sc.name = 'CardExtraCode') BEGIN
		SET @cmd = 'update [dbo].Orders SET CardExtraCode = ''1111'''
		EXEC (@cmd)
		SET @cmd = ''
		SET @cmd = 'update [dbo].Orders SET CardExtraCode = null'
		EXEC (@cmd)
		SET @cmd = ''
	END 
	  
	  

PRINT 'SELECT'
	SELECT * FROM AppConfig WHERE Name LIKE 'MailMe_%' OR NAME = 'GotOrderEMailTo'
	SELECT * FROM AppConfig WHERE Name IN ('UseLiveTransactions','UseSSL','DelayedDropShipNotifications')


	
----REDUCE THE LOG

--USE [heartlandvetsupply]; 
--TRUNCATE TABLE [heartlandvetsupply].dbo.Profile;
--DBCC SHRINKDATABASE (heartlandvetsupply, TRUNCATEONLY); 
--ALTER DATABASE [heartlandvetsupply] SET RECOVERY SIMPLE; 
--DBCC SHRINKFILE ([petmedicals_log], 1);
--ALTER DATABASE [heartlandvetsupply] SET RECOVERY FULL; 
