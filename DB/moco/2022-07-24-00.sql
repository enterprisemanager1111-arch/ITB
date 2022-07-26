


update StringResource
set ConfigValue = 'or <a href="{0}" style="color:#D9534F;">continue shopping</a>'
where name = 'checkout.continueshoppingtext'


IF NOT EXISTS(SELECT NULL FROM StringResource WHERE Name = 'hvrx.checkout.place-order-btn-under')
BEGIN
	INSERT INTO StringResource(StoreID, Name, LocaleSetting, ConfigValue, CreatedOn)
	VALUES(1, 'hvrx.checkout.place-order-btn-under', 'en-US', '<p>If unable to "place order" please confirm all steps are in green and completed.</p>', GetDate())
END
ELSE
BEGIN
    UPDATE StringResource
	SET ConfigValue = '<p>If unable to "place order" please confirm all steps are in green and completed.</p>'
	WHERE Name = 'hvrx.checkout.place-order-btn-under'
END