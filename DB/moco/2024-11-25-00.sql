


IF NOT EXISTS(SELECT NULL FROM AppConfig WHERE NAME = 'reCAPTCHA.RequiredOnStoreLoginIpFilter')
BEGIN
	INSERT INTO AppConfig(StoreID, Name, Description, ConfigValue, ValueType, AllowableValues, GroupName, SuperOnly, Hidden, CreatedOn)
	VALUES(0, 'reCAPTCHA.RequiredOnStoreLoginIpFilter', 'Comma separated list of ip addresses that will not be required to use the recaptcha', '', 'string', NULL, 'reCAPTCHA', 0, 0, GETDATE())
END
ELSE
BEGIN
	UPDATE AppConfig
	SET ConfigValue = ''
	WHERE Name = 'reCAPTCHA.RequiredOnStoreLoginIpFilter'
END

IF NOT EXISTS(SELECT NULL FROM AppConfig WHERE NAME = 'reCAPTCHA.RequiredOnCreateAccountIpFilter')
BEGIN
	INSERT INTO AppConfig(StoreID, Name, Description, ConfigValue, ValueType, AllowableValues, GroupName, SuperOnly, Hidden, CreatedOn)
	VALUES(0, 'reCAPTCHA.RequiredOnCreateAccountIpFilter', 'Comma separated list of ip addresses that will not be required to use the recaptcha', '', 'string', NULL, 'reCAPTCHA', 0, 0, GETDATE())
END
ELSE
BEGIN
	UPDATE AppConfig
	SET ConfigValue = ''
	WHERE Name = 'reCAPTCHA.RequiredOnCreateAccountIpFilter'
END

IF NOT EXISTS(SELECT NULL FROM AppConfig WHERE NAME = 'reCAPTCHA.RequiredOnCheckoutIpFilter')
BEGIN
	INSERT INTO AppConfig(StoreID, Name, Description, ConfigValue, ValueType, AllowableValues, GroupName, SuperOnly, Hidden, CreatedOn)
	VALUES(0, 'reCAPTCHA.RequiredOnCheckoutIpFilter', 'Comma separated list of ip addresses that will not be required to use the recaptcha', '', 'string', NULL, 'reCAPTCHA', 0, 0, GETDATE())
END
ELSE
BEGIN
	UPDATE AppConfig
	SET ConfigValue = ''
	WHERE Name = 'reCAPTCHA.RequiredOnCheckoutIpFilter'
END

IF NOT EXISTS(SELECT NULL FROM AppConfig WHERE NAME = 'reCAPTCHA.RequiredOnContactFormIpFilter')
BEGIN
	INSERT INTO AppConfig(StoreID, Name, Description, ConfigValue, ValueType, AllowableValues, GroupName, SuperOnly, Hidden, CreatedOn)
	VALUES(0, 'reCAPTCHA.RequiredOnContactFormIpFilter', 'Comma separated list of ip addresses that will not be required to use the recaptcha', '', 'string', NULL, 'reCAPTCHA', 0, 0, GETDATE())
END
ELSE
BEGIN
	UPDATE AppConfig
	SET ConfigValue = ''
	WHERE Name = 'reCAPTCHA.RequiredOnContactFormIpFilter'
END