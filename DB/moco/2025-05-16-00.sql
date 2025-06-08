


IF NOT EXISTS(SELECT NULL FROM StringResource WHERE Name = 'admin.reports.customerslifetimevaluelabel')
BEGIN
	INSERT INTO StringResource(StoreID, Name, LocaleSetting, ConfigValue, CreatedOn)
	VALUES(1, 'admin.reports.customerslifetimevaluelabel', 'en-US', 'Customer Lifetime Value', GetDate())
END
ELSE
BEGIN
    UPDATE StringResource
	SET ConfigValue = 'Customer Lifetime Value'
	WHERE Name = 'admin.reports.customerslifetimevaluelabel'
END


IF NOT EXISTS(SELECT NULL FROM StringResource WHERE Name = 'admin.reports.customerlifetimevalue')
BEGIN
	INSERT INTO StringResource(StoreID, Name, LocaleSetting, ConfigValue, CreatedOn)
	VALUES(1, 'admin.reports.customerlifetimevalue', 'en-US', 'Customer Lifetime Value', GetDate())
END
ELSE
BEGIN
    UPDATE StringResource
	SET ConfigValue = 'Customer Lifetime Value'
	WHERE Name = 'admin.reports.customerlifetimevalue'
END


IF NOT EXISTS(SELECT NULL FROM StringResource WHERE Name = 'admin.reports.customerlifetimevaluedescription')
BEGIN
	INSERT INTO StringResource(StoreID, Name, LocaleSetting, ConfigValue, CreatedOn)
	VALUES(1, 'admin.reports.customerlifetimevaluedescription', 'en-US', 'life time value description', GetDate())
END
ELSE
BEGIN
    UPDATE StringResource
	SET ConfigValue = 'life time value description'
	WHERE Name = 'admin.reports.customerlifetimevaluedescription'
END