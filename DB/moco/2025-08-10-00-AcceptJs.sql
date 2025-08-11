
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


IF NOT EXISTS(SELECT NULL FROM StringResource WHERE Name = 'recurringorder.edit.acceptjs.header')
BEGIN
	INSERT INTO StringResource(StoreID, Name, LocaleSetting, ConfigValue, CreatedOn)
	VALUES(1, 'recurringorder.edit.acceptjs.header', 'en-US', 'Select Wallet For Recurring Order: {0}', GetDate())
END
ELSE
BEGIN
    UPDATE StringResource
	SET ConfigValue = 'Select Wallet For Recurring Order: {0}'
	WHERE Name = 'recurringorder.edit.acceptjs.header'
END



IF NOT EXISTS(SELECT NULL FROM StringResource WHERE Name = 'recurringorder.edit.acceptjs.emptywallet')
BEGIN
	INSERT INTO StringResource(StoreID, Name, LocaleSetting, ConfigValue, CreatedOn)
	VALUES(1, 'recurringorder.edit.acceptjs.emptywallet', 'en-US', 'Your wallet is empty. Please add a payment profile here: <a href="/Wallet">Add Payment Type</a>', GetDate())
END
ELSE
BEGIN
    UPDATE StringResource
	SET ConfigValue = 'Your wallet is empty. Please add a payment profile here: <a href="/Wallet">Add Payment Type</a>'
	WHERE Name = 'recurringorder.edit.acceptjs.emptywallet'
END


IF NOT EXISTS(SELECT NULL FROM StringResource WHERE Name = 'checkout.wallet.delete.hasrecurring')
BEGIN
	INSERT INTO StringResource(StoreID, Name, LocaleSetting, ConfigValue, CreatedOn)
	VALUES(1, 'checkout.wallet.delete.hasrecurring', 'en-US', 'Payment type is tied to a recurring order. Either change the payment type or stop the recurring order on your account in order to delete this payment type.', GetDate())
END
ELSE
BEGIN
    UPDATE StringResource
	SET ConfigValue = 'Payment type is tied to a recurring order. Either change the payment type or stop the recurring order on your account in order to delete this payment type.'
	WHERE Name = 'checkout.wallet.delete.hasrecurring'
END