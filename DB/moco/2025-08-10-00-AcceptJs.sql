
IF NOT EXISTS(SELECT NULL FROM StringResource WHERE Name = 'recurringorder.edit.acceptjs.instructions')
BEGIN
	INSERT INTO StringResource(StoreID, Name, LocaleSetting, ConfigValue, CreatedOn)
	VALUES(1, 'recurringorder.edit.acceptjs.instructions', 'en-US', 'Use this screen to choose a new payment method to apply to the order or click cancel to go back', GetDate())
END
ELSE
BEGIN
    UPDATE StringResource
	SET ConfigValue = 'Use this screen to choose a new payment method to apply to the order or click cancel to go back'
	WHERE Name = 'recurringorder.edit.acceptjs.instructions'
END


IF NOT EXISTS(SELECT NULL FROM StringResource WHERE Name = 'recurringorder.edit.acceptjs.header')
BEGIN
	INSERT INTO StringResource(StoreID, Name, LocaleSetting, ConfigValue, CreatedOn)
	VALUES(1, 'recurringorder.edit.acceptjs.header', 'en-US', 'Select Payment Method For Recurring Order: {0}', GetDate())
END
ELSE
BEGIN
    UPDATE StringResource
	SET ConfigValue = 'Select Payment Method For Recurring Order: {0}'
	WHERE Name = 'recurringorder.edit.acceptjs.header'
END



IF NOT EXISTS(SELECT NULL FROM StringResource WHERE Name = 'recurringorder.edit.acceptjs.emptywallet')
BEGIN
	INSERT INTO StringResource(StoreID, Name, LocaleSetting, ConfigValue, CreatedOn)
	VALUES(1, 'recurringorder.edit.acceptjs.emptywallet', 'en-US', 'Your wallet is empty. Please add a payment method here: <a href="/Wallet">Add Payment Method</a>', GetDate())
END
ELSE
BEGIN
    UPDATE StringResource
	SET ConfigValue = 'Your wallet is empty. Please add a payment method here: <a href="/Wallet">Add Payment Method</a>'
	WHERE Name = 'recurringorder.edit.acceptjs.emptywallet'
END


IF NOT EXISTS(SELECT NULL FROM StringResource WHERE Name = 'checkout.wallet.delete.hasrecurring')
BEGIN
	INSERT INTO StringResource(StoreID, Name, LocaleSetting, ConfigValue, CreatedOn)
	VALUES(1, 'checkout.wallet.delete.hasrecurring', 'en-US', 'Payment Method is tied to a recurring order. Either change the payment method for the order or stop the recurring order on your account in order to delete this payment method.', GetDate())
END
ELSE
BEGIN
    UPDATE StringResource
	SET ConfigValue = 'Payment Method is tied to a recurring order. Either change the payment method for the order or stop the recurring order on your account in order to delete this payment method.'
	WHERE Name = 'checkout.wallet.delete.hasrecurring'
END


IF NOT EXISTS(SELECT NULL FROM StringResource WHERE Name = 'recurringorder.edit.acceptjs.btn.update')
BEGIN
	INSERT INTO StringResource(StoreID, Name, LocaleSetting, ConfigValue, CreatedOn)
	VALUES(1, 'recurringorder.edit.acceptjs.btn.update', 'en-US', 'Update Payment Method', GetDate())
END
ELSE
BEGIN
    UPDATE StringResource
	SET ConfigValue = 'Update Payment Method'
	WHERE Name = 'recurringorder.edit.acceptjs.btn.update'
END


IF NOT EXISTS(SELECT NULL FROM StringResource WHERE Name = 'recurringorder.edit.acceptjs.alert.overwrite')
BEGIN
	INSERT INTO StringResource(StoreID, Name, LocaleSetting, ConfigValue, CreatedOn)
	VALUES(1, 'recurringorder.edit.acceptjs.alert.overwrite', 'en-US', 'This will overwrite your current payment method with the new one you just selected.  Are you sure?', GetDate())
END
ELSE
BEGIN
    UPDATE StringResource
	SET ConfigValue = 'This will overwrite your current payment method with the new one you just selected.  Are you sure?'
	WHERE Name = 'recurringorder.edit.acceptjs.alert.overwrite'
END


IF NOT EXISTS(SELECT NULL FROM StringResource WHERE Name = 'recurringorder.updateinfo')
BEGIN
	INSERT INTO StringResource(StoreID, Name, LocaleSetting, ConfigValue, CreatedOn)
	VALUES(1, 'recurringorder.updateinfo', 'en-US', 'Update Payment Method', GetDate())
END
ELSE
BEGIN
    UPDATE StringResource
	SET ConfigValue = 'Update Payment Method'
	WHERE Name = 'recurringorder.updateinfo'
END


IF NOT EXISTS(SELECT NULL FROM StringResource WHERE Name = 'wallet.acceptjs.add.btn.update')
BEGIN
	INSERT INTO StringResource(StoreID, Name, LocaleSetting, ConfigValue, CreatedOn)
	VALUES(1, 'wallet.acceptjs.add.btn.update', 'en-US', 'Save Payment Method', GetDate())
END
ELSE
BEGIN
    UPDATE StringResource
	SET ConfigValue = 'Save Payment Method'
	WHERE Name = 'wallet.acceptjs.add.btn.update'
END


IF NOT EXISTS(SELECT NULL FROM StringResource WHERE Name = 'checkout.wallet.instruction')
BEGIN
	INSERT INTO StringResource(StoreID, Name, LocaleSetting, ConfigValue, CreatedOn)
	VALUES(1, 'checkout.wallet.instruction', 'en-US', '<div style="font-size:18px;font-weight:bold;margin-top:20px;margin-bottom:10px">Or select a payment method from your wallet.</div>', GetDate())
END
ELSE
BEGIN
    UPDATE StringResource
	SET ConfigValue = '<div style="font-size:18px;font-weight:bold;margin-top:20px;margin-bottom:10px">Or select a payment method from your wallet.</div>'
	WHERE Name = 'checkout.wallet.instruction'
END