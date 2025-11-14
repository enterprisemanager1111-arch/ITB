



IF NOT EXISTS(SELECT NULL FROM StringResource WHERE Name = 'hvrx.recurringorderedit.modal.body')
BEGIN
	INSERT INTO StringResource(StoreID, Name, LocaleSetting, ConfigValue, CreatedOn)
	VALUES(1, 'hvrx.recurringorderedit.modal.body', 'en-US', 'Select a future date for your next shipment, then click Set Date, and then Update to save changes', GetDate())
END
ELSE
BEGIN
    UPDATE StringResource
	SET ConfigValue = 'Select a future date for your next shipment, then click Set Date, and then Update to save changes'
	WHERE Name = 'hvrx.recurringorderedit.modal.body'
END



IF NOT EXISTS(SELECT NULL FROM AppConfig WHERE NAME = 'hvrx.recurringorderedit.modal.enabled')
BEGIN
	INSERT INTO AppConfig(StoreID, Name, Description, ConfigValue, ValueType, AllowableValues, GroupName, SuperOnly, Hidden, CreatedOn)
	VALUES(0, 'hvrx.recurringorderedit.modal.enabled', 'if true then allows users to edit their recurring order next ship date', 'true', 'boolean', NULL, 'MOCO', 0, 0, GETDATE())
END
ELSE
BEGIN
	UPDATE AppConfig
	SET ConfigValue = 'true'
	WHERE Name = 'hvrx.recurringorderedit.modal.enabled'
END