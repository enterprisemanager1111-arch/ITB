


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



IF NOT EXISTS(SELECT NULL FROM Topic WHERE Name = 'hvrx.modal.dob')
BEGIN
	INSERT INTO Topic(Name, Title, SETitle, SEDescription, SEKeywords, ShowInSiteMap, SkinID, HTMLOk, StoreID, CreatedOn, Published, IsFrequent, Description)
	VALUES('hvrx.modal.dob', 'hvrx.modal.dob', NULL, NULL, NULL, 0, 0, 1, 0, GETDATE(), 1, 1, '')
END
ELSE
BEGIN
    UPDATE Topic
	SET Description = ''
	WHERE Name = 'hvrx.modal.dob'
END