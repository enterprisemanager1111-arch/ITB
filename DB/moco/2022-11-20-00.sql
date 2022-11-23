


IF NOT EXISTS(SELECT NULL FROM StringResource WHERE Name = 'account.firstname.regex')
BEGIN
	INSERT INTO StringResource(StoreID, Name, LocaleSetting, ConfigValue, CreatedOn)
	VALUES(1, 'account.firstname.regex', 'en-US', 'Only Letters Are Allowed', GetDate())
END
ELSE
BEGIN
    UPDATE StringResource
	SET ConfigValue = 'Only Letters Are Allowed'
	WHERE Name = 'account.firstname.regex'
END