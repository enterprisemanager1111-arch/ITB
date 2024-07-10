INSERT INTO [dbo].[AppConfig] ([StoreID], [Name], [Description], [ConfigValue], [ValueType], [AllowableValues], [GroupName], [SuperOnly], [Hidden], [CreatedOn], [UpdatedOn]) VALUES (0, N'reCAPTCHA.RequiredOnStoreLogin', N'If TRUE, reCAPTCHA appear on the login page.', N'false', N'boolean', NULL, N'SECURITY', 1, 0, GETDATE(), GETDATE())
INSERT INTO [dbo].[AppConfig] ([StoreID], [Name], [Description], [ConfigValue], [ValueType], [AllowableValues], [GroupName], [SuperOnly], [Hidden], [CreatedOn], [UpdatedOn]) VALUES (0, N'reCAPTCHA.RequiredOnContactForm', N'Whether or not the contact us control protects against scripts with reCAPTCHA.', N'true', N'boolean', N'', N'SECURITY', 1, 0, GETDATE(), GETDATE())
INSERT INTO [dbo].[AppConfig] ([StoreID], [Name], [Description], [ConfigValue], [ValueType], [AllowableValues], [GroupName], [SuperOnly], [Hidden], [CreatedOn], [UpdatedOn]) VALUES (0, N'reCAPTCHA.RequiredOnCheckout', N'If TRUE, the checkout process requires shoppers to verify they are not a robot to login or to create an account.', N'false', N'boolean', NULL, N'SECURITY', 1, 0, GETDATE(), GETDATE())
INSERT INTO [dbo].[AppConfig] ([StoreID], [Name], [Description], [ConfigValue], [ValueType], [AllowableValues], [GroupName], [SuperOnly], [Hidden], [CreatedOn], [UpdatedOn]) VALUES (0, N'reCAPTCHA.SiteKey', 'The ''Site Key'' value from your Google reCAPTCHA account.', '', N'string', NULL, N'SECURITY', 0, 0, GETDATE(), GETDATE())
INSERT INTO [dbo].[AppConfig] ([StoreID], [Name], [Description], [ConfigValue], [ValueType], [AllowableValues], [GroupName], [SuperOnly], [Hidden], [CreatedOn], [UpdatedOn]) VALUES (0, N'reCAPTCHA.SecretKey', 'The ''Secret Key'' value from your Google reCAPTCHA account.', '', N'string', NULL, N'SECURITY', 0, 0, GETDATE(), GETDATE())
INSERT INTO [dbo].[AppConfig] ([StoreID], [Name], [Description], [ConfigValue], [ValueType], [AllowableValues], [GroupName], [SuperOnly], [Hidden], [CreatedOn], [UpdatedOn]) VALUES (0, N'reCAPTCHA.VerifyURL', 'Do not change this unless instructed to by support.', 'https://www.google.com/recaptcha/api/siteverify', N'string', NULL, N'SECURITY', 0, 0, GETDATE(), GETDATE())



IF NOT EXISTS(SELECT NULL FROM StringResource WHERE Name = 'Global.CaptchaInvalid')
BEGIN
	INSERT INTO StringResource(StoreID, Name, LocaleSetting, ConfigValue, CreatedOn)
	VALUES(1, 'Global.CaptchaInvalid', 'en-US', 'Confirm You Are Not A Robot', GetDate())
END
ELSE
BEGIN
    UPDATE StringResource
	SET ConfigValue = 'Confirm You Are Not A Robot'
	WHERE Name = 'Global.CaptchaInvalid'
END