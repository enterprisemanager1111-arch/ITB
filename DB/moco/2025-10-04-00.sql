


IF NOT EXISTS(SELECT NULL FROM StringResource WHERE Name = 'admin.hvrx_createorder.label.referral')
BEGIN
	INSERT INTO StringResource(StoreID, Name, LocaleSetting, ConfigValue, CreatedOn)
	VALUES(1, 'admin.hvrx_createorder.label.referral', 'en-US', 'Where did they hear about us?', GetDate())
END
ELSE
BEGIN
    UPDATE StringResource
	SET ConfigValue = 'Where did they hear about us?'
	WHERE Name = 'admin.hvrx_createorder.label.referral'
END

IF NOT EXISTS(SELECT NULL FROM StringResource WHERE Name = 'admin.hvrx_createorder.label.medium')
BEGIN
	INSERT INTO StringResource(StoreID, Name, LocaleSetting, ConfigValue, CreatedOn)
	VALUES(1, 'admin.hvrx_createorder.label.medium', 'en-US', 'How did they come to us?', GetDate())
END
ELSE
BEGIN
    UPDATE StringResource
	SET ConfigValue = 'How did they come to us?'
	WHERE Name = 'admin.hvrx_createorder.label.medium'
END

IF NOT EXISTS(SELECT NULL FROM StringResource WHERE Name = 'admin.hvrx_createorder.summary')
BEGIN
	INSERT INTO StringResource(StoreID, Name, LocaleSetting, ConfigValue, CreatedOn)
	VALUES(1, 'admin.hvrx_createorder.summary', 'en-US', 'We need to collect additional info about the customer. Please select options below:', GetDate())
END
ELSE
BEGIN
    UPDATE StringResource
	SET ConfigValue = 'We need to collect additional info about the customer. Please select options below:'
	WHERE Name = 'admin.hvrx_createorder.summary'
END


IF NOT EXISTS(SELECT NULL FROM Topic WHERE Name = 'hvrxcreateorder')
BEGIN
	INSERT INTO Topic(Name, Title, SETitle, SEDescription, SEKeywords, ShowInSiteMap, SkinID, HTMLOk, StoreID, CreatedOn, Published, IsFrequent, Description)
	VALUES('hvrxcreateorder', 'hvrxcreateorder', NULL, NULL, NULL, 0, 0, 1, 0, GETDATE(), 1, 1, '')
END
ELSE
BEGIN
    UPDATE Topic
	SET Description = '	
[
	{ "Id": 1, "Name": "Google Ads" },
    { "Id": 2, "Name": "Google Organic" },
    { "Id": 3, "Name": "Microsoft Ads" },
	{ "Id": 4, "Name": "Facebook" },
	{ "Id": 5, "Name": "Instagram" },
	{ "Id": 6, "Name": "Email (ActiveCampaign)" },
	{ "Id": 7, "Name": "Text Message (Attentive)" },
	{ "Id": 8, "Name": "Catalog" },
	{ "Id": 9, "Name": "Postcard" },
	{ "Id": 10, "Name": "Word of Mouth (Friend/Family/Vet)" },
	{ "Id": 11, "Name": "Returning Customer" },
	{ "Id": 12, "Name": "AI (ChatGPT)" },
]	
	'
	WHERE Name = 'hvrxcreateorder'
END