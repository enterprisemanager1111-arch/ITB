


IF NOT EXISTS(SELECT NULL FROM AppConfig WHERE NAME = 'hvrx.recurringorderprocessor.emailstatuscheck.xdays')
BEGIN
	INSERT INTO AppConfig(StoreID, Name, Description, ConfigValue, ValueType, AllowableValues, GroupName, SuperOnly, Hidden, CreatedOn)
	VALUES(0, 'hvrx.recurringorderprocessor.emailstatuscheck.xdays', 'The number of past days to check to see if any email history emails have been sent', '7', 'integer', NULL, 'MOCO', 0, 0, GETDATE())
END
ELSE
BEGIN
	UPDATE AppConfig
	SET ConfigValue = '7'
	WHERE Name = 'hvrx.recurringorderprocessor.emailstatuscheck.xdays'
END


IF NOT EXISTS(SELECT NULL FROM AppConfig WHERE NAME = 'hvrx.recurringorderprocessor.emailstatuscheck.to')
BEGIN
	INSERT INTO AppConfig(StoreID, Name, Description, ConfigValue, ValueType, AllowableValues, GroupName, SuperOnly, Hidden, CreatedOn)
	VALUES(0, 'hvrx.recurringorderprocessor.emailstatuscheck.to', 'The email address to send notification to if email history isnt working', 'brad.shaver@morrisonconsulting-llc.com', 'string', NULL, 'MOCO', 0, 0, GETDATE())
END
ELSE
BEGIN
	UPDATE AppConfig
	SET ConfigValue = 'brad.shaver@morrisonconsulting-llc.com'
	WHERE Name = 'hvrx.recurringorderprocessor.emailstatuscheck.to'
END


IF NOT EXISTS(SELECT NULL FROM AppConfig WHERE NAME = 'hvrx.recurringorderprocessor.emailstatuscheck.bcc')
BEGIN
	INSERT INTO AppConfig(StoreID, Name, Description, ConfigValue, ValueType, AllowableValues, GroupName, SuperOnly, Hidden, CreatedOn)
	VALUES(0, 'hvrx.recurringorderprocessor.emailstatuscheck.bcc', '', '', 'string', NULL, 'MOCO', 0, 0, GETDATE())
END
ELSE
BEGIN
	UPDATE AppConfig
	SET ConfigValue = ''
	WHERE Name = 'hvrx.recurringorderprocessor.emailstatuscheck.bcc'
END


IF NOT EXISTS(SELECT NULL FROM AppConfig WHERE NAME = 'hvrx.recurringorderprocessor.emailstatuscheck.subject')
BEGIN
	INSERT INTO AppConfig(StoreID, Name, Description, ConfigValue, ValueType, AllowableValues, GroupName, SuperOnly, Hidden, CreatedOn)
	VALUES(0, 'hvrx.recurringorderprocessor.emailstatuscheck.subject', '', 'HVRX - Reminder Email Status Check Fail', 'string', NULL, 'MOCO', 0, 0, GETDATE())
END
ELSE
BEGIN
	UPDATE AppConfig
	SET ConfigValue = 'HVRX - Reminder Email Status Check Fail'
	WHERE Name = 'hvrx.recurringorderprocessor.emailstatuscheck.subject'
END