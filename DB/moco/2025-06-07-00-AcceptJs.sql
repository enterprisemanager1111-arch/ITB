

IF NOT EXISTS(SELECT NULL FROM AppConfig WHERE NAME = 'AcceptJs.Live.ApiLoginId')
BEGIN
	INSERT INTO AppConfig(StoreID, Name, Description, ConfigValue, ValueType, AllowableValues, GroupName, SuperOnly, Hidden, CreatedOn)
	VALUES(0, 'AcceptJs.Live.ApiLoginId', 'Live Accept.js API login ID provided by A.Net', '', 'string', NULL, 'Gateway', 0, 0, GETDATE())
END
ELSE
BEGIN
	UPDATE AppConfig
	SET ConfigValue = ''
	WHERE Name = 'AcceptJs.Live.ApiLoginId'
END


IF NOT EXISTS(SELECT NULL FROM AppConfig WHERE NAME = 'AcceptJs.Test.ApiLoginId')
BEGIN
	INSERT INTO AppConfig(StoreID, Name, Description, ConfigValue, ValueType, AllowableValues, GroupName, SuperOnly, Hidden, CreatedOn)
	VALUES(0, 'AcceptJs.Test.ApiLoginId', 'Test Accept.js API login ID provided by A.Net', '5EH3UMTd5jT', 'string', NULL, 'Gateway', 0, 0, GETDATE())
END
ELSE
BEGIN
	UPDATE AppConfig
	SET ConfigValue = '5EH3UMTd5jT'
	WHERE Name = 'AcceptJs.Test.ApiLoginId'
END


IF NOT EXISTS(SELECT NULL FROM AppConfig WHERE NAME = 'AcceptJs.Live.TransactionKey')
BEGIN
	INSERT INTO AppConfig(StoreID, Name, Description, ConfigValue, ValueType, AllowableValues, GroupName, SuperOnly, Hidden, CreatedOn)
	VALUES(0, 'AcceptJs.Live.TransactionKey', 'Live Accept.js transaction key provided by A.Net', '', 'string', NULL, 'Gateway', 0, 0, GETDATE())
END
ELSE
BEGIN
	UPDATE AppConfig
	SET ConfigValue = ''
	WHERE Name = 'AcceptJs.Live.TransactionKey'
END


IF NOT EXISTS(SELECT NULL FROM AppConfig WHERE NAME = 'AcceptJs.Test.TransactionKey')
BEGIN
	INSERT INTO AppConfig(StoreID, Name, Description, ConfigValue, ValueType, AllowableValues, GroupName, SuperOnly, Hidden, CreatedOn)
	VALUES(0, 'AcceptJs.Test.TransactionKey', 'Test Accept.js transaction key provided by A.Net', '2t9j5DkMD35N4Q2c', 'string', NULL, 'Gateway', 0, 0, GETDATE())
END
ELSE
BEGIN
	UPDATE AppConfig
	SET ConfigValue = '2t9j5DkMD35N4Q2c'
	WHERE Name = 'AcceptJs.Test.TransactionKey'
END


IF NOT EXISTS(SELECT NULL FROM AppConfig WHERE NAME = 'AcceptJs.Live.ClientKey')
BEGIN
	INSERT INTO AppConfig(StoreID, Name, Description, ConfigValue, ValueType, AllowableValues, GroupName, SuperOnly, Hidden, CreatedOn)
	VALUES(0, 'AcceptJs.Live.ClientKey', 'Live Accept.js client key provided by A.Net', '', 'string', NULL, 'Gateway', 0, 0, GETDATE())
END
ELSE
BEGIN
	UPDATE AppConfig
	SET ConfigValue = ''
	WHERE Name = 'AcceptJs.Live.ClientKey'
END


IF NOT EXISTS(SELECT NULL FROM AppConfig WHERE NAME = 'AcceptJs.Test.ClientKey')
BEGIN
	INSERT INTO AppConfig(StoreID, Name, Description, ConfigValue, ValueType, AllowableValues, GroupName, SuperOnly, Hidden, CreatedOn)
	VALUES(0, 'AcceptJs.Test.ClientKey', 'Test Accept.js client key provided by A.Net', '5uJw8vB665upG626Td7vzby735KAPjV7rMGck3sdTe6x9ZpZ7vM6P8qGHfgRBJTL', 'string', NULL, 'Gateway', 0, 0, GETDATE())
END
ELSE
BEGIN
	UPDATE AppConfig
	SET ConfigValue = '5uJw8vB665upG626Td7vzby735KAPjV7rMGck3sdTe6x9ZpZ7vM6P8qGHfgRBJTL'
	WHERE Name = 'AcceptJs.Test.ClientKey'
END


IF NOT EXISTS(SELECT NULL FROM AppConfig WHERE NAME = 'AcceptJs.Form.Hosted.Live.Url')
BEGIN
	INSERT INTO AppConfig(StoreID, Name, Description, ConfigValue, ValueType, AllowableValues, GroupName, SuperOnly, Hidden, CreatedOn)
	VALUES(0, 'AcceptJs.Form.Hosted.Live.Url', 'A.Net live Accept.js URL for A.Net hosted form.  Do not change this unless told to by support!', 'https://js.authorize.net/v3/AcceptUI.js', 'string', NULL, 'Gateway', 0, 0, GETDATE())
END
ELSE
BEGIN
	UPDATE AppConfig
	SET ConfigValue = 'https://js.authorize.net/v3/AcceptUI.js'
	WHERE Name = 'AcceptJs.Form.Hosted.Live.Url'
END

IF NOT EXISTS(SELECT NULL FROM AppConfig WHERE NAME = 'AcceptJs.Form.Hosted.Test.Url')
BEGIN
	INSERT INTO AppConfig(StoreID, Name, Description, ConfigValue, ValueType, AllowableValues, GroupName, SuperOnly, Hidden, CreatedOn)
	VALUES(0, 'AcceptJs.Form.Hosted.Test.Url', 'A.Net test Accept.js URL for A.Net hosted form.  Do not change this unless told to by support!', 'https://jstest.authorize.net/v3/AcceptUI.js', 'string', NULL, 'Gateway', 0, 0, GETDATE())
END
ELSE
BEGIN
	UPDATE AppConfig
	SET ConfigValue = 'https://jstest.authorize.net/v3/AcceptUI.js'
	WHERE Name = 'AcceptJs.Form.Hosted.Test.Url'
END


IF NOT EXISTS(SELECT NULL FROM AppConfig WHERE NAME = 'AcceptJs.Form.Own.Live.Url')
BEGIN
	INSERT INTO AppConfig(StoreID, Name, Description, ConfigValue, ValueType, AllowableValues, GroupName, SuperOnly, Hidden, CreatedOn)
	VALUES(0, 'AcceptJs.Form.Own.Live.Url', 'A.Net live Accept.js URL.  Do not change this unless told to by support!', 'https://js.authorize.net/v1/Accept.js', 'string', NULL, 'Gateway', 0, 0, GETDATE())
END
ELSE
BEGIN
	UPDATE AppConfig
	SET ConfigValue = 'https://js.authorize.net/v1/Accept.js'
	WHERE Name = 'AcceptJs.Form.Own.Live.Url'
END


IF NOT EXISTS(SELECT NULL FROM AppConfig WHERE NAME = 'AcceptJs.Form.Own.Test.Url')
BEGIN
	INSERT INTO AppConfig(StoreID, Name, Description, ConfigValue, ValueType, AllowableValues, GroupName, SuperOnly, Hidden, CreatedOn)
	VALUES(0, 'AcceptJs.Form.Own.Test.Url', 'A.Net test Accept.js URL.  Do not change this unless told to by support!', 'https://jstest.authorize.net/v1/Accept.js', 'string', NULL, 'Gateway', 0, 0, GETDATE())
END
ELSE
BEGIN
	UPDATE AppConfig
	SET ConfigValue = 'https://jstest.authorize.net/v1/Accept.js'
	WHERE Name = 'AcceptJs.Form.Own.Test.Url'
END


IF NOT EXISTS(SELECT NULL FROM AppConfig WHERE NAME = 'AcceptJs.CIM.Enabled')
BEGIN
	INSERT INTO AppConfig(StoreID, Name, Description, ConfigValue, ValueType, AllowableValues, GroupName, SuperOnly, Hidden, CreatedOn)
	VALUES(0, 'AcceptJs.CIM.Enabled', 'if true then enables customers to create wallets', 'true', 'boolean', NULL, 'Gateway', 0, 0, GETDATE())
END
ELSE
BEGIN
	UPDATE AppConfig
	SET ConfigValue = 'true'
	WHERE Name = 'AcceptJs.CIM.Enabled'
END


IF NOT EXISTS(SELECT NULL FROM AppConfig WHERE NAME = 'AcceptJs.CIM.UseSandbox')
BEGIN
	INSERT INTO AppConfig(StoreID, Name, Description, ConfigValue, ValueType, AllowableValues, GroupName, SuperOnly, Hidden, CreatedOn)
	VALUES(0, 'AcceptJs.CIM.UseSandbox', '', 'true', 'boolean', NULL, 'Gateway', 0, 0, GETDATE())
END
ELSE
BEGIN
	UPDATE AppConfig
	SET ConfigValue = 'true'
	WHERE Name = 'AcceptJs.CIM.UseSandbox'
END

IF NOT EXISTS(SELECT NULL FROM StringResource WHERE Name = 'acceptjs.creditcard.header')
BEGIN
	INSERT INTO StringResource(StoreID, Name, LocaleSetting, ConfigValue, CreatedOn)
	VALUES(1, 'acceptjs.creditcard.header', 'en-US', 'Credit Card', GetDate())
END
ELSE
BEGIN
    UPDATE StringResource
	SET ConfigValue = 'Credit Card'
	WHERE Name = 'acceptjs.creditcard.header'
END

IF NOT EXISTS(SELECT NULL FROM StringResource WHERE Name = 'acceptjs.submit')
BEGIN
	INSERT INTO StringResource(StoreID, Name, LocaleSetting, ConfigValue, CreatedOn)
	VALUES(1, 'acceptjs.submit', 'en-US', 'Submit', GetDate())
END
ELSE
BEGIN
    UPDATE StringResource
	SET ConfigValue = 'Submit'
	WHERE Name = 'acceptjs.submit'
END


IF NOT EXISTS(SELECT NULL FROM StringResource WHERE Name = 'acceptjs.filloutform')
BEGIN
	INSERT INTO StringResource(StoreID, Name, LocaleSetting, ConfigValue, CreatedOn)
	VALUES(1, 'acceptjs.filloutform', 'en-US', 'Please fill out the fields below', GetDate())
END
ELSE
BEGIN
    UPDATE StringResource
	SET ConfigValue = 'Please fill out the fields below'
	WHERE Name = 'acceptjs.filloutform'
END



IF NOT EXISTS(SELECT NULL FROM StringResource WHERE Name = 'acceptjs.enterpaymentdetails')
BEGIN
	INSERT INTO StringResource(StoreID, Name, LocaleSetting, ConfigValue, CreatedOn)
	VALUES(1, 'acceptjs.enterpaymentdetails', 'en-US', 'Provide your payment details', GetDate())
END
ELSE
BEGIN
    UPDATE StringResource
	SET ConfigValue = 'Provide your payment details'
	WHERE Name = 'acceptjs.enterpaymentdetails'
END


IF NOT EXISTS(SELECT NULL FROM StringResource WHERE Name = 'Global.CancelButtonText')
BEGIN
	INSERT INTO StringResource(StoreID, Name, LocaleSetting, ConfigValue, CreatedOn)
	VALUES(1, 'Global.CancelButtonText', 'en-US', 'Cancel', GetDate())
END
ELSE
BEGIN
    UPDATE StringResource
	SET ConfigValue = 'Cancel'
	WHERE Name = 'Global.CancelButtonText'
END


IF NOT EXISTS(SELECT NULL FROM StringResource WHERE Name = 'admin.orderdetails.echeck.payment.status.warning')
BEGIN
	INSERT INTO StringResource(StoreID, Name, LocaleSetting, ConfigValue, CreatedOn)
	VALUES(1, 'admin.orderdetails.echeck.payment.status.warning', 'en-US', 'eCheck: Please confirm settlement status in Authorize.net console before shipping. eCheck funding may not complete for up to 6 business days.', GetDate())
END
ELSE
BEGIN
    UPDATE StringResource
	SET ConfigValue = 'eCheck: Please confirm settlement status in Authorize.net console before shipping. eCheck funding may not complete for up to 6 business days.'
	WHERE Name = 'admin.orderdetails.echeck.payment.status.warning'
END


IF NOT EXISTS(SELECT NULL FROM StringResource WHERE Name = 'acceptjs.submit.authorize')
BEGIN
	INSERT INTO StringResource(StoreID, Name, LocaleSetting, ConfigValue, CreatedOn)
	VALUES(1, 'acceptjs.submit.authorize', 'en-US', 'Authorize', GetDate())
END
ELSE
BEGIN
    UPDATE StringResource
	SET ConfigValue = 'Authorize'
	WHERE Name = 'acceptjs.submit.authorize'
END


IF NOT EXISTS(SELECT NULL FROM StringResource WHERE Name = 'echeck.accountnumber.label')
BEGIN
	INSERT INTO StringResource(StoreID, Name, LocaleSetting, ConfigValue, CreatedOn)
	VALUES(1, 'echeck.accountnumber.label', 'en-US', 'Bank Account Number', GetDate())
END
ELSE
BEGIN
    UPDATE StringResource
	SET ConfigValue = 'Bank Account Number'
	WHERE Name = 'echeck.accountnumber.label'
END


IF NOT EXISTS(SELECT NULL FROM StringResource WHERE Name = 'echeck.accountnumber.example')
BEGIN
	INSERT INTO StringResource(StoreID, Name, LocaleSetting, ConfigValue, CreatedOn)
	VALUES(1, 'echeck.accountnumber.example', 'en-US', '123456789', GetDate())
END
ELSE
BEGIN
    UPDATE StringResource
	SET ConfigValue = '123456789'
	WHERE Name = 'echeck.accountnumber.example'
END



IF NOT EXISTS(SELECT NULL FROM StringResource WHERE Name = 'echeck.accountnumber.required')
BEGIN
	INSERT INTO StringResource(StoreID, Name, LocaleSetting, ConfigValue, CreatedOn)
	VALUES(1, 'echeck.accountnumber.required', 'en-US', 'Account number is required', GetDate())
END
ELSE
BEGIN
    UPDATE StringResource
	SET ConfigValue = 'Account number is required'
	WHERE Name = 'echeck.accountnumber.required'
END


IF NOT EXISTS(SELECT NULL FROM StringResource WHERE Name = 'echeck.accountnumber.length')
BEGIN
	INSERT INTO StringResource(StoreID, Name, LocaleSetting, ConfigValue, CreatedOn)
	VALUES(1, 'echeck.accountnumber.length', 'en-US', 'Account number must be 17 characters or less', GetDate())
END
ELSE
BEGIN
    UPDATE StringResource
	SET ConfigValue = 'Account number must be 17 characters or less'
	WHERE Name = 'echeck.accountnumber.length'
END



IF NOT EXISTS(SELECT NULL FROM StringResource WHERE Name = 'echeck.routingnumber.label')
BEGIN
	INSERT INTO StringResource(StoreID, Name, LocaleSetting, ConfigValue, CreatedOn)
	VALUES(1, 'echeck.routingnumber.label', 'en-US', 'ABA Routing Number', GetDate())
END
ELSE
BEGIN
    UPDATE StringResource
	SET ConfigValue = 'ABA Routing Number'
	WHERE Name = 'echeck.routingnumber.label'
END


IF NOT EXISTS(SELECT NULL FROM StringResource WHERE Name = 'echeck.routingnumber.example')
BEGIN
	INSERT INTO StringResource(StoreID, Name, LocaleSetting, ConfigValue, CreatedOn)
	VALUES(1, 'echeck.routingnumber.example', 'en-US', '123456789', GetDate())
END
ELSE
BEGIN
    UPDATE StringResource
	SET ConfigValue = '123456789'
	WHERE Name = 'echeck.routingnumber.example'
END


IF NOT EXISTS(SELECT NULL FROM StringResource WHERE Name = 'echeck.routingnumber.required')
BEGIN
	INSERT INTO StringResource(StoreID, Name, LocaleSetting, ConfigValue, CreatedOn)
	VALUES(1, 'echeck.routingnumber.required', 'en-US', 'Your bank''s routing number is required', GetDate())
END
ELSE
BEGIN
    UPDATE StringResource
	SET ConfigValue = 'Your bank''s routing number is required'
	WHERE Name = 'echeck.routingnumber.required'
END


IF NOT EXISTS(SELECT NULL FROM StringResource WHERE Name = 'echeck.routingnumber.length')
BEGIN
	INSERT INTO StringResource(StoreID, Name, LocaleSetting, ConfigValue, CreatedOn)
	VALUES(1, 'echeck.routingnumber.length', 'en-US', 'Routing number must be 9 characters or less', GetDate())
END
ELSE
BEGIN
    UPDATE StringResource
	SET ConfigValue = 'Routing number must be 9 characters or less'
	WHERE Name = 'echeck.routingnumber.length'
END



IF NOT EXISTS(SELECT NULL FROM StringResource WHERE Name = 'echeck.nameonaccount.label')
BEGIN
	INSERT INTO StringResource(StoreID, Name, LocaleSetting, ConfigValue, CreatedOn)
	VALUES(1, 'echeck.nameonaccount.label', 'en-US', 'Account Holder Name', GetDate())
END
ELSE
BEGIN
    UPDATE StringResource
	SET ConfigValue = 'Account Holder Name'
	WHERE Name = 'echeck.nameonaccount.label'
END

IF NOT EXISTS(SELECT NULL FROM StringResource WHERE Name = 'echeck.nameonaccount.example')
BEGIN
	INSERT INTO StringResource(StoreID, Name, LocaleSetting, ConfigValue, CreatedOn)
	VALUES(1, 'echeck.nameonaccount.example', 'en-US', 'John Smith', GetDate())
END
ELSE
BEGIN
    UPDATE StringResource
	SET ConfigValue = 'John Smith'
	WHERE Name = 'echeck.nameonaccount.example'
END

IF NOT EXISTS(SELECT NULL FROM StringResource WHERE Name = 'echeck.nameonaccount.required')
BEGIN
	INSERT INTO StringResource(StoreID, Name, LocaleSetting, ConfigValue, CreatedOn)
	VALUES(1, 'echeck.nameonaccount.required', 'en-US', 'Account holder name is required', GetDate())
END
ELSE
BEGIN
    UPDATE StringResource
	SET ConfigValue = 'Account holder name is required'
	WHERE Name = 'echeck.nameonaccount.required'
END

IF NOT EXISTS(SELECT NULL FROM StringResource WHERE Name = 'echeck.nameonaccount.length')
BEGIN
	INSERT INTO StringResource(StoreID, Name, LocaleSetting, ConfigValue, CreatedOn)
	VALUES(1, 'echeck.nameonaccount.length', 'en-US', 'Name must be 22 characters or less', GetDate())
END
ELSE
BEGIN
    UPDATE StringResource
	SET ConfigValue = 'Name must be 22 characters or less'
	WHERE Name = 'echeck.nameonaccount.length'
END



IF NOT EXISTS(SELECT NULL FROM StringResource WHERE Name = 'echeck.accounttype.label')
BEGIN
	INSERT INTO StringResource(StoreID, Name, LocaleSetting, ConfigValue, CreatedOn)
	VALUES(1, 'echeck.accounttype.label', 'en-US', 'Account Type', GetDate())
END
ELSE
BEGIN
    UPDATE StringResource
	SET ConfigValue = 'Account Type'
	WHERE Name = 'echeck.accounttype.label'
END

IF NOT EXISTS(SELECT NULL FROM StringResource WHERE Name = 'echeck.accounttype.example')
BEGIN
	INSERT INTO StringResource(StoreID, Name, LocaleSetting, ConfigValue, CreatedOn)
	VALUES(1, 'echeck.accounttype.example', 'en-US', 'checking, savings, businessChecking', GetDate())
END
ELSE
BEGIN
    UPDATE StringResource
	SET ConfigValue = 'checking, savings, businessChecking'
	WHERE Name = 'echeck.accounttype.example'
END

IF NOT EXISTS(SELECT NULL FROM StringResource WHERE Name = 'echeck.accounttype.required')
BEGIN
	INSERT INTO StringResource(StoreID, Name, LocaleSetting, ConfigValue, CreatedOn)
	VALUES(1, 'echeck.accounttype.required', 'en-US', 'Please select an account type', GetDate())
END
ELSE
BEGIN
    UPDATE StringResource
	SET ConfigValue = 'Please select an account type'
	WHERE Name = 'echeck.accounttype.required'
END


IF NOT EXISTS(SELECT NULL FROM StringResource WHERE Name = 'adhoccharge.aspx.30')
BEGIN
	INSERT INTO StringResource(StoreID, Name, LocaleSetting, ConfigValue, CreatedOn)
	VALUES(1, 'adhoccharge.aspx.30', 'en-US', 'Accept.js does not support ad-hoc charges.', GetDate())
END
ELSE
BEGIN
    UPDATE StringResource
	SET ConfigValue = 'Accept.js does not support ad-hoc charges.'
	WHERE Name = 'adhoccharge.aspx.30'
END

IF NOT EXISTS(SELECT NULL FROM StringResource WHERE Name = 'acceptjs.wallet.add.btn.addcard')
BEGIN
	INSERT INTO StringResource(StoreID, Name, LocaleSetting, ConfigValue, CreatedOn)
	VALUES(1, 'acceptjs.wallet.add.btn.addcard', 'en-US', 'Add Card Details', GetDate())
END
ELSE
BEGIN
    UPDATE StringResource
	SET ConfigValue = 'Add Card Details'
	WHERE Name = 'acceptjs.wallet.add.btn.addcard'
END



update StringResource
set ConfigValue = 
'<div style="font-size:18px;font-weight:bold;margin-top:20px;margin-bottom:10px">Or select a payment type from your wallet.</div>'
where Name = 'checkout.wallet.instruction'

update StringResource
set ConfigValue = 'View/Edit Wallet'
where Name = 'account.aspx.104'

update StringResource
set ConfigValue = 'Card Number (first 6):'
where Name = 'admin.orderframe.CardNumber'

IF NOT EXISTS(SELECT NULL FROM Topic WHERE Name = 'AcceptJsECheckFormInfo')
BEGIN
	INSERT INTO Topic(Name, Title, SETitle, SEDescription, SEKeywords, ShowInSiteMap, SkinID, HTMLOk, StoreID, CreatedOn, Published, IsFrequent, Description)
	VALUES('AcceptJsECheckFormInfo', 'AcceptJsECheckFormInfo', NULL, NULL, NULL, 0, 0, 1, 0, GETDATE(), 1, 1, 'Please enter your eCheck details.  Please note that shipping may be delayed for eCheck processing.')
END
ELSE
BEGIN
    UPDATE Topic
	SET Description = 'Please enter your eCheck details.  Please note that shipping may be delayed for eCheck processing.'
	WHERE Name = 'AcceptJsECheckFormInfo'
END


IF NOT EXISTS(SELECT NULL FROM Topic WHERE Name = 'AcceptJsECheckFormAuthorizationText')
BEGIN
	INSERT INTO Topic(Name, Title, SETitle, SEDescription, SEKeywords, ShowInSiteMap, SkinID, HTMLOk, StoreID, CreatedOn, Published, IsFrequent, Description)
	VALUES('AcceptJsECheckFormAuthorizationText', 'AcceptJsECheckFormAuthorizationText', NULL, NULL, NULL, 0, 0, 1, 0, GETDATE(), 1, 1, 'By clicking the button below, I authorize (!AppConfig Name=''storename''!) to charge this account for the checkout amount.')
END
ELSE
BEGIN
    UPDATE Topic
	SET Description = 'By clicking the button below, I authorize (!AppConfig Name=''storename''!) to charge this account for the checkout amount.'
	WHERE Name = 'AcceptJsECheckFormAuthorizationText'
END

IF NOT EXISTS(SELECT NULL FROM Topic WHERE Name = 'AcceptJsCCFormInfo')
BEGIN
	INSERT INTO Topic(Name, Title, SETitle, SEDescription, SEKeywords, ShowInSiteMap, SkinID, HTMLOk, StoreID, CreatedOn, Published, IsFrequent, Description)
	VALUES('AcceptJsCCFormInfo', 'AcceptJsCCFormInfo', NULL, NULL, NULL, 0, 0, 1, 0, GETDATE(), 1, 1, '  Clicking the button below will open a payment form for you to securely add your credit card details.  ')
END
ELSE
BEGIN
    UPDATE Topic
	SET Description = '  Clicking the button below will open a payment form for you to securely add your credit card details.  '
	WHERE Name = 'AcceptJsCCFormInfo'
END