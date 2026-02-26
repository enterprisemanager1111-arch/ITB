


IF NOT EXISTS(SELECT NULL FROM AppConfig WHERE NAME = 'KlaviyoPrivateApiKey')
BEGIN
	INSERT INTO AppConfig(StoreID, Name, Description, ConfigValue, ValueType, AllowableValues, GroupName, SuperOnly, Hidden, CreatedOn)
	VALUES(0, 'KlaviyoPrivateApiKey', 'Your Klaviyo Private Api Key', 'pk_40e19db3062d71d7804f9f74cb6bc6fc03', 'string', NULL, 'HVRX', 0, 0, GETDATE())
END
ELSE
BEGIN
	UPDATE AppConfig
	SET ConfigValue = 'pk_40e19db3062d71d7804f9f74cb6bc6fc03'
	WHERE Name = 'KlaviyoPrivateApiKey'
END