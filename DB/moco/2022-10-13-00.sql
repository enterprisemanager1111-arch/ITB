


IF NOT EXISTS(SELECT NULL FROM AppConfig WHERE NAME = 'moco.wsi.debug.enabled')
BEGIN
	INSERT INTO AppConfig(StoreID, Name, Description, ConfigValue, ValueType, AllowableValues, GroupName, SuperOnly, Hidden, CreatedOn)
	VALUES(0, 'moco.wsi.debug.enabled', 'if true then logs wsi calls to syslog', 'false', 'boolean', NULL, 'MOCO', 0, 0, GETDATE())
END
ELSE
BEGIN
	UPDATE AppConfig
	SET ConfigValue = 'false'
	WHERE Name = 'moco.wsi.debug.enabled'
END


IF NOT EXISTS(SELECT NULL FROM AppConfig WHERE NAME = 'moco.systemlog.details.decode')
BEGIN
	INSERT INTO AppConfig(StoreID, Name, Description, ConfigValue, ValueType, AllowableValues, GroupName, SuperOnly, Hidden, CreatedOn)
	VALUES(0, 'moco.systemlog.details.decode', 'if true then will html decode log details', 'false', 'boolean', NULL, 'MOCO', 0, 0, GETDATE())
END
ELSE
BEGIN
	UPDATE AppConfig
	SET ConfigValue = 'false'
	WHERE Name = 'moco.systemlog.details.decode'
END