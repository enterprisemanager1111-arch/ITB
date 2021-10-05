

IF NOT EXISTS(SELECT NULL FROM AppConfig WHERE NAME = 'hvrx.srfax.accountnumber')
BEGIN
	INSERT INTO AppConfig(StoreID, Name, Description, ConfigValue, ValueType, AllowableValues, GroupName, SuperOnly, Hidden, CreatedOn)
	VALUES(0, 'hvrx.srfax.accountnumber', 'your srfax account number found in account summary', '', 'string', NULL, 'hvrx', 0, 0, GETDATE())
END
ELSE
BEGIN
	UPDATE AppConfig
	SET ConfigValue = ''
	WHERE Name = 'hvrx.srfax.accountnumber'
END

IF NOT EXISTS(SELECT NULL FROM AppConfig WHERE NAME = 'hvrx.srfax.accountpassword')
BEGIN
	INSERT INTO AppConfig(StoreID, Name, Description, ConfigValue, ValueType, AllowableValues, GroupName, SuperOnly, Hidden, CreatedOn)
	VALUES(0, 'hvrx.srfax.accountpassword', 'your srfax account password', '', 'string', NULL, 'hvrx', 0, 0, GETDATE())
END
ELSE
BEGIN
	UPDATE AppConfig
	SET ConfigValue = ''
	WHERE Name = 'hvrx.srfax.accountpassword'
END

IF NOT EXISTS(SELECT NULL FROM AppConfig WHERE NAME = 'hvrx.srfax.senderfaxnumber')
BEGIN
	INSERT INTO AppConfig(StoreID, Name, Description, ConfigValue, ValueType, AllowableValues, GroupName, SuperOnly, Hidden, CreatedOn)
	VALUES(0, 'hvrx.srfax.senderfaxnumber', 'the 10 digit fax number associated to your srfax account found on account summary', '', 'string', NULL, 'hvrx', 0, 0, GETDATE())
END
ELSE
BEGIN
	UPDATE AppConfig
	SET ConfigValue = ''
	WHERE Name = 'hvrx.srfax.senderfaxnumber'
END

IF NOT EXISTS(SELECT NULL FROM AppConfig WHERE NAME = 'hvrx.srfax.senderemail')
BEGIN
	INSERT INTO AppConfig(StoreID, Name, Description, ConfigValue, ValueType, AllowableValues, GroupName, SuperOnly, Hidden, CreatedOn)
	VALUES(0, 'hvrx.srfax.senderemail', 'the email address associated to your srfax account found on they my account section', '', 'string', NULL, 'hvrx', 0, 0, GETDATE())
END
ELSE
BEGIN
	UPDATE AppConfig
	SET ConfigValue = ''
	WHERE Name = 'hvrx.srfax.senderemail'
END

IF NOT EXISTS(SELECT NULL FROM AppConfig WHERE NAME = 'hvrx.srfax.logging.response.enabled')
BEGIN
	INSERT INTO AppConfig(StoreID, Name, Description, ConfigValue, ValueType, AllowableValues, GroupName, SuperOnly, Hidden, CreatedOn)
	VALUES(0, 'hvrx.srfax.logging.response.enabled', 'if true then responses are logged to aspdnsf syslog', 'false', 'boolean', NULL, 'hvrx', 0, 0, GETDATE())
END
ELSE
BEGIN
	UPDATE AppConfig
	SET ConfigValue = 'false'
	WHERE Name = 'hvrx.srfax.logging.response.enabled'
END

IF NOT EXISTS(SELECT NULL FROM AppConfig WHERE NAME = 'hvrx.srfax.includesubusers')
BEGIN
	INSERT INTO AppConfig(StoreID, Name, Description, ConfigValue, ValueType, AllowableValues, GroupName, SuperOnly, Hidden, CreatedOn)
	VALUES(0, 'hvrx.srfax.includesubusers', '"Y" or "N" if "Y" then faxes received by sub users will be returned in look ups', 'Y', 'enum', 'Y,N', 'hvrx', 0, 0, GETDATE())
END
ELSE
BEGIN
	UPDATE AppConfig
	SET ConfigValue = 'Y'
	WHERE Name = 'hvrx.srfax.includesubusers'
END
