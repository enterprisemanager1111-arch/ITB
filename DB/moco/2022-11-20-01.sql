



IF NOT EXISTS(SELECT NULL FROM AppConfig WHERE NAME = 'hvrx.recurringdiscount.firstorderdiscount.amount')
BEGIN
	INSERT INTO AppConfig(StoreID, Name, Description, ConfigValue, ValueType, AllowableValues, GroupName, SuperOnly, Hidden, CreatedOn)
	VALUES(0, 'hvrx.recurringdiscount.firstorderdiscount.amount', 'The discount amount 0 to 100 for first auto ship orders', '20', 'decimal', NULL, 'MOCO', 0, 0, GETDATE())
END
ELSE
BEGIN
	UPDATE AppConfig
	SET ConfigValue = '20'
	WHERE Name = 'hvrx.recurringdiscount.firstorderdiscount.amount'
END


IF NOT EXISTS(SELECT NULL FROM AppConfig WHERE NAME = 'hvrx.recurringdiscount.firstorderdiscount.enabled')
BEGIN
	INSERT INTO AppConfig(StoreID, Name, Description, ConfigValue, ValueType, AllowableValues, GroupName, SuperOnly, Hidden, CreatedOn)
	VALUES(0, 'hvrx.recurringdiscount.firstorderdiscount.enabled', 'enable / disable first auto ship order discounts', 'true', 'boolean', NULL, 'MOCO', 0, 0, GETDATE())
END
ELSE
BEGIN
	UPDATE AppConfig
	SET ConfigValue = 'true'
	WHERE Name = 'hvrx.recurringdiscount.firstorderdiscount.enabled'
END


IF NOT EXISTS(SELECT NULL FROM AppConfig WHERE NAME = 'hvrx.recurringdiscount.firstorderdiscount.excludelist.manufacturer')
BEGIN
	INSERT INTO AppConfig(StoreID, Name, Description, ConfigValue, ValueType, AllowableValues, GroupName, SuperOnly, Hidden, CreatedOn)
	VALUES(0, 'hvrx.recurringdiscount.firstorderdiscount.excludelist.manufacturer', 'comma separated list of manufacturer ids to not allow first autoship order discounts', '48,167', 'string', NULL, 'MOCO', 0, 0, GETDATE())
END
ELSE
BEGIN
	UPDATE AppConfig
	SET ConfigValue = '48,167'
	WHERE Name = 'hvrx.recurringdiscount.firstorderdiscount.excludelist.manufacturer'
END