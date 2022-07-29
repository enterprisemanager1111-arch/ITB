


IF NOT EXISTS(SELECT NULL FROM AppConfig WHERE NAME = 'hvs.cjcookie.enabled')
BEGIN
	INSERT INTO AppConfig(StoreID, Name, Description, ConfigValue, ValueType, AllowableValues, GroupName, SuperOnly, Hidden, CreatedOn)
	VALUES(0, 'hvs.cjcookie.enabled', 'enable / disable cjcookie', 'true', 'boolean', NULL, 'MOCO', 0, 0, GETDATE())
END
ELSE
BEGIN
	UPDATE AppConfig
	SET ConfigValue = 'true'
	WHERE Name = 'hvs.cjcookie.enabled'
END


IF NOT EXISTS(SELECT NULL FROM AppConfig WHERE NAME = 'hvs.cjcookie.s2s.enabled')
BEGIN
	INSERT INTO AppConfig(StoreID, Name, Description, ConfigValue, ValueType, AllowableValues, GroupName, SuperOnly, Hidden, CreatedOn)
	VALUES(0, 'hvs.cjcookie.s2s.enabled', 'enable / disable cj cookie server tracking', 'true', 'boolean', NULL, 'MOCO', 0, 0, GETDATE())
END
ELSE
BEGIN
	UPDATE AppConfig
	SET ConfigValue = 'true'
	WHERE Name = 'hvs.cjcookie.s2s.enabled'
END


IF NOT EXISTS(SELECT NULL FROM AppConfig WHERE NAME = 'hvs.cjcookie.cid')
BEGIN
	INSERT INTO AppConfig(StoreID, Name, Description, ConfigValue, ValueType, AllowableValues, GroupName, SuperOnly, Hidden, CreatedOn)
	VALUES(0, 'hvs.cjcookie.cid', 'CID for cj cookie', '1564604', 'string', NULL, 'MOCO', 0, 0, GETDATE())
END
ELSE
BEGIN
	UPDATE AppConfig
	SET ConfigValue = '1564604'
	WHERE Name = 'hvs.cjcookie.cid'
END


IF NOT EXISTS(SELECT NULL FROM AppConfig WHERE NAME = 'hvs.cjcookie.type')
BEGIN
	INSERT INTO AppConfig(StoreID, Name, Description, ConfigValue, ValueType, AllowableValues, GroupName, SuperOnly, Hidden, CreatedOn)
	VALUES(0, 'hvs.cjcookie.type', 'cj cookie type', '433883', 'string', NULL, 'MOCO', 0, 0, GETDATE())
END
ELSE
BEGIN
	UPDATE AppConfig
	SET ConfigValue = '433883'
	WHERE Name = 'hvs.cjcookie.type'
END


IF NOT EXISTS(SELECT NULL FROM AppConfig WHERE NAME = 'hvs.cjcookie.signature')
BEGIN
	INSERT INTO AppConfig(StoreID, Name, Description, ConfigValue, ValueType, AllowableValues, GroupName, SuperOnly, Hidden, CreatedOn)
	VALUES(0, 'hvs.cjcookie.signature', 'cj cookie signature', '9dc7c54fc7b82e0047f0534f641e0964', 'string', NULL, 'MOCO', 0, 0, GETDATE())
END
ELSE
BEGIN
	UPDATE AppConfig
	SET ConfigValue = '9dc7c54fc7b82e0047f0534f641e0964'
	WHERE Name = 'hvs.cjcookie.signature'
END



IF NOT EXISTS(SELECT NULL FROM AppConfig WHERE NAME = 'hvs.cjcookie.domain')
BEGIN
	INSERT INTO AppConfig(StoreID, Name, Description, ConfigValue, ValueType, AllowableValues, GroupName, SuperOnly, Hidden, CreatedOn)
	VALUES(0, 'hvs.cjcookie.domain', 'domain for cookie', '.heartlandvetsupply.com', 'string', NULL, 'MOCO', 0, 0, GETDATE())
END
ELSE
BEGIN
	UPDATE AppConfig
	SET ConfigValue = '.heartlandvetsupply.com'
	WHERE Name = 'hvs.cjcookie.domain'
END