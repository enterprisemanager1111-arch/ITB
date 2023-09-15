

create table FeedConsumerCost(
	FullSKU nvarchar(100), 
	SKU nvarchar(50), 
	SKUSuffix nvarchar(50), 
	Cost decimal(18,2)
)


IF NOT EXISTS(SELECT NULL FROM AppConfig WHERE NAME = 'hvrx.feedconsumer.apikey')
BEGIN
	INSERT INTO AppConfig(StoreID, Name, Description, ConfigValue, ValueType, AllowableValues, GroupName, SuperOnly, Hidden, CreatedOn)
	VALUES(0, 'hvrx.feedconsumer.apikey', '', 'test', 'string', NULL, 'MOCO', 0, 0, GETDATE())
END
ELSE
BEGIN
	UPDATE AppConfig
	SET ConfigValue = 'test'
	WHERE Name = 'hvrx.feedconsumer.apikey'
END
