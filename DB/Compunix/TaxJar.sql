
if (select count(*) from AppConfig with(nolock) where name like 'Compunix.TaxJar.%') = 0
begin
	insert into AppConfig(Name, Description, GroupName, ValueType) values('Compunix.TaxJar.ApiKey','Your API key from tax jar','COMPUNIX.TAXJAR','string')
	insert into AppConfig(Name, Description, GroupName, ValueType, ConfigValue) values('Compunix.TaxJar.Enabled','','COMPUNIX.TAXJAR','boolean', 'false')
	insert into AppConfig(Name, Description, GroupName, ValueType, ConfigValue) values('Compunix.TaxJar.EnableLogging','','COMPUNIX.TAXJAR','boolean', 'false')
	insert into AppConfig(Name, Description, GroupName, ValueType, ConfigValue) values('Compunix.TaxJar.Orders.Enabled','This will enable the orders integration with taxjar','COMPUNIX.TAXJAR','boolean', 'false')
	insert into AppConfig(Name, Description, GroupName, ValueType, ConfigValue) values('Compunix.TaxJar.TaxesUrl','','COMPUNIX.TAXJAR','string', 'https://api.taxjar.com/v2/taxes')
	insert into AppConfig(Name, Description, GroupName, ValueType, ConfigValue) values('Compunix.TaxJar.OrdersUrl','','COMPUNIX.TAXJAR','string', 'https://api.taxjar.com/v2/transactions/orders')
	--insert into AppConfig(Name, Description, GroupName, ValueType, ConfigValue) values('TaxJar.RefundsUrl','','COMPUNIX.TAXJAR','string', 'https://api.taxjar.com/v2/transactions/refunds')
end


IF NOT EXISTS(SELECT NULL FROM AppConfig WHERE NAME = 'Compunix.TaxJar.TestMode.Enabled')
BEGIN
	INSERT INTO AppConfig(StoreID, Name, Description, ConfigValue, ValueType, AllowableValues, GroupName, SuperOnly, Hidden, CreatedOn)
	VALUES(0, 'Compunix.TaxJar.TestMode.Enabled', 'If true and Compunix.TaxJar.Enabled is false then this will allow testing TaxJar with the customer account with email set in Compunix.TaxJar.TestMode.Email', 'false', 'boolean', NULL, 'COMPUNIX', 0, 0, GETDATE())
END
ELSE
BEGIN
	UPDATE AppConfig
	SET ConfigValue = 'false'
	WHERE Name = 'Compunix.TaxJar.TestMode.Enabled'
END


IF NOT EXISTS(SELECT NULL FROM AppConfig WHERE NAME = 'Compunix.TaxJar.TestMode.Email')
BEGIN
	INSERT INTO AppConfig(StoreID, Name, Description, ConfigValue, ValueType, AllowableValues, GroupName, SuperOnly, Hidden, CreatedOn)
	VALUES(0, 'Compunix.TaxJar.TestMode.Email', 'The customer account with this email will be allowed to test TaxJar', '', 'string', NULL, 'COMPUNIX', 0, 0, GETDATE())
END
ELSE
BEGIN
	UPDATE AppConfig
	SET ConfigValue = ''
	WHERE Name = 'Compunix.TaxJar.TestMode.Email'
END