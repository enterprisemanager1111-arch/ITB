


IF NOT EXISTS(SELECT NULL FROM AppConfig WHERE NAME = 'moco.wsi.debug.ip.blacklist')
BEGIN
	INSERT INTO AppConfig(StoreID, Name, Description, ConfigValue, ValueType, AllowableValues, GroupName, SuperOnly, Hidden, CreatedOn)
	VALUES(0, 'moco.wsi.debug.ip.blacklist', 'comma separated list of ip addresses to ignore from wsi log', '', 'string', NULL, 'MOCO', 0, 0, GETDATE())
END
ELSE
BEGIN
	UPDATE AppConfig
	SET ConfigValue = ''
	WHERE Name = 'moco.wsi.debug.ip.blacklist'
END