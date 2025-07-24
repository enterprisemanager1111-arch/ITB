


IF NOT EXISTS(SELECT NULL FROM AppConfig WHERE NAME = 'hvrx.product.restricted.dob')
BEGIN
	INSERT INTO AppConfig(StoreID, Name, Description, ConfigValue, ValueType, AllowableValues, GroupName, SuperOnly, Hidden, CreatedOn)
	VALUES(0, 'hvrx.product.restricted.dob', 'comma separated list of product ids that require a date of birth on the customer record', '', 'string', NULL, 'MOCO', 0, 0, GETDATE())
END
ELSE
BEGIN
	UPDATE AppConfig
	SET ConfigValue = ''
	WHERE Name = 'hvrx.product.restricted.dob'
END