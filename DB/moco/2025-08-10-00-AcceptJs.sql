
IF NOT EXISTS(SELECT NULL FROM StringResource WHERE Name = 'recurringorder.edit.acceptjs.instructions')
BEGIN
	INSERT INTO StringResource(StoreID, Name, LocaleSetting, ConfigValue, CreatedOn)
	VALUES(1, 'recurringorder.edit.acceptjs.instructions', 'en-US', '', GetDate())
END
ELSE
BEGIN
    UPDATE StringResource
	SET ConfigValue = ''
	WHERE Name = 'recurringorder.edit.acceptjs.instructions'
END