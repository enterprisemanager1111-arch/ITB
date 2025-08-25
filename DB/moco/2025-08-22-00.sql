
IF NOT EXISTS(SELECT NULL FROM AppConfig WHERE NAME = 'moco.ga4.event.begin_checkout.threshold')
BEGIN
	INSERT INTO AppConfig(StoreID, Name, Description, ConfigValue, ValueType, AllowableValues, GroupName, SuperOnly, Hidden, CreatedOn)
	VALUES(0, 'moco.ga4.event.begin_checkout.threshold', 'the number of minutes to wait before allowing this event to be fired again', '20', 'integer', NULL, 'MOCO', 0, 0, GETDATE())
END
ELSE
BEGIN
	UPDATE AppConfig
	SET ConfigValue = '20'
	WHERE Name = 'moco.ga4.event.begin_checkout.threshold'
END

