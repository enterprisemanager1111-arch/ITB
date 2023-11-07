


IF NOT EXISTS(SELECT NULL FROM AppConfig WHERE NAME = 'hvrx.feed.gpfullsku.key')
BEGIN
	INSERT INTO AppConfig(StoreID, Name, Description, ConfigValue, ValueType, AllowableValues, GroupName, SuperOnly, Hidden, CreatedOn)
	VALUES(0, 'hvrx.feed.gpfullsku.key', 'the shared key for the gp xml feed', 'test', 'string', NULL, 'MOCO', 0, 0, GETDATE())
END
ELSE
BEGIN
	UPDATE AppConfig
	SET ConfigValue = 'test'
	WHERE Name = 'hvrx.feed.gpfullsku.key'
END