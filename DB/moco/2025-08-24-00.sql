


IF NOT EXISTS(SELECT NULL FROM StringResource WHERE Name = 'admin.reports.voidedordersreport')
BEGIN
	INSERT INTO StringResource(StoreID, Name, LocaleSetting, ConfigValue, CreatedOn)
	VALUES(1, 'admin.reports.voidedordersreport', 'en-US', 'Voided Orders', GetDate())
END
ELSE
BEGIN
    UPDATE StringResource
	SET ConfigValue = 'Voided Orders'
	WHERE Name = 'admin.reports.voidedordersreport'
END


IF NOT EXISTS(SELECT NULL FROM StringResource WHERE Name = 'admin.reports.voidedordersdescription')
BEGIN
	INSERT INTO StringResource(StoreID, Name, LocaleSetting, ConfigValue, CreatedOn)
	VALUES(1, 'admin.reports.voidedordersdescription', 'en-US', 'Voided orders by date range', GetDate())
END
ELSE
BEGIN
    UPDATE StringResource
	SET ConfigValue = 'Voided orders by date range'
	WHERE Name = 'admin.reports.voidedordersdescription'
END






IF NOT EXISTS(SELECT NULL FROM StringResource WHERE Name = 'admin.reports.refundedordersreport')
BEGIN
	INSERT INTO StringResource(StoreID, Name, LocaleSetting, ConfigValue, CreatedOn)
	VALUES(1, 'admin.reports.refundedordersreport', 'en-US', 'Refunded Orders', GetDate())
END
ELSE
BEGIN
    UPDATE StringResource
	SET ConfigValue = 'Refunded Orders'
	WHERE Name = 'admin.reports.refundedordersreport'
END


IF NOT EXISTS(SELECT NULL FROM StringResource WHERE Name = 'admin.reports.refundedordersdescription')
BEGIN
	INSERT INTO StringResource(StoreID, Name, LocaleSetting, ConfigValue, CreatedOn)
	VALUES(1, 'admin.reports.refundedordersdescription', 'en-US', 'Refunded orders by date range', GetDate())
END
ELSE
BEGIN
    UPDATE StringResource
	SET ConfigValue = 'Refunded orders by date range'
	WHERE Name = 'admin.reports.refundedordersdescription'
END