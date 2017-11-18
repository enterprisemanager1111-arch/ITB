-- ------------------------------------------------------------------------------------------
-- Copyright AspDotNetStorefront.com.  All Rights Reserved.
-- http://www.aspdotnetstorefront.com
-- For details on this license please visit our homepage at the URL above.
-- THE ABOVE NOTICE MUST REMAIN INTACT.
-- ------------------------------------------------------------------------------------------

-- ------------------------------------------------------------------------------------------
-- Database Upgrade Script:
-- AspDotNetStorefront Version 10.0.0 to Latest Microsoft SQL Server 2008 or higher
-- ------------------------------------------------------------------------------------------

/*********** ASPDOTNETSTOREFRONT v10.0.0 to Latest *******************/
/*                                                                */
/*                                                                */
/* BACKUP YOUR EXISTING DATABASE BEFORE RUNNING THIS SCRIPT!!     */
/* BACKUP YOUR EXISTING DATABASE BEFORE RUNNING THIS SCRIPT!!     */
/* BACKUP YOUR EXISTING DATABASE BEFORE RUNNING THIS SCRIPT!!     */
/* BACKUP YOUR EXISTING DATABASE BEFORE RUNNING THIS SCRIPT!!     */
/*                                                                */
/*                                                                */
/* ************************************************************** */

IF NOT EXISTS(SELECT Name from AppConfig WHERE Name = 'RelatedProducts.NumberDisplayed')
BEGIN
	INSERT INTO [dbo].[AppConfig] ([StoreID], [Name], [Description], [ConfigValue], [ValueType], [AllowableValues], [GroupName], [SuperOnly], [Hidden], [CreatedOn], [UpdatedOn]) VALUES (0, N'RelatedProducts.NumberDisplayed', N'The maximum number of related products displayed at the bottom of product pages.', N'4', N'integer', NULL, N'DISPLAY', 0, 0, GETDATE(), GETDATE())
END
GO

--Cleanup
DELETE FROM AppConfig WHERE Name = 'Bongo.Extend.Enabled'
DELETE FROM AppConfig WHERE Name = 'Bongo.Extend.Script'
DELETE FROM AppConfig WHERE Name = 'PayPal.Express.UseIntegratedCheckout'
DELETE FROM AppConfig WHERE Name = 'PayPal.Express.IntegratedCheckout.SandboxURL'
DELETE FROM AppConfig WHERE Name = 'PayPal.Express.IntegratedCheckout.LiveURL'

--Recreate PayPal URL AppConfigs with their new URLs
DELETE FROM AppConfig WHERE Name = 'PayPal.Express.LiveURL'
INSERT INTO [dbo].[AppConfig] ([StoreID], [Name], [Description], [ConfigValue], [ValueType], [AllowableValues], [GroupName], [SuperOnly], [Hidden], [CreatedOn], [UpdatedOn]) 
VALUES (0, N'PayPal.Express.LiveURL', N'PayPal Express In-Context Checkout Live Site URL. Do not change this value without consulting PayPal support.', N'https://www.paypal.com/checkoutnow', NULL, NULL, N'GATEWAY', 1, 0, GETDATE(), GETDATE())

DELETE FROM AppConfig WHERE Name = 'PayPal.Express.SandboxURL'
INSERT INTO [dbo].[AppConfig] ([StoreID], [Name], [Description], [ConfigValue], [ValueType], [AllowableValues], [GroupName], [SuperOnly], [Hidden], [CreatedOn], [UpdatedOn]) 
VALUES (0, N'PayPal.Express.SandboxURL', N'PayPal Express In-Context Checkout Sandbox Site URL. Do not change this value without consulting PayPal support.', N'https://www.sandbox.paypal.com/checkoutnow', NULL, NULL, N'GATEWAY', 1, 0, GETDATE(), GETDATE())

--Update the PayPal callback url for IPN
UPDATE AppConfig
SET ConfigValue = 'paypalnotifications'
WHERE Name = 'PayPal.NotificationURL'
AND ConfigValue = 'paypalnotification.aspx'

UPDATE Store
SET StagingURI = ''
WHERE StagingURI = 'staging.mystore.com'

UPDATE Store
SET ProductionURI = 'www.samplesitename.com'
WHERE ProductionURI = 'www.mystore.com'

/*********** End 10.0.1 Changes *********************/

PRINT CHAR(10)
PRINT '*****Finalizing database upgrade*****'
-- Update database indexes
PRINT 'Updating database indexes...'
EXEC [dbo].[aspdnsf_UpdateIndexes]
-- Update store version
PRINT 'Updating Store Version...'
UPDATE [dbo].[AppConfig] SET [ConfigValue] = '10.0.1' WHERE [Name] = 'StoreVersion'
print '*****Database Upgrade Completed*****'

SET NOEXEC OFF
GO	
