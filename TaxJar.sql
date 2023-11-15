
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