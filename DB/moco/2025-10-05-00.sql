


IF NOT EXISTS(SELECT NULL FROM StringResource WHERE Name = 'hvrx.banner.impersonation')
BEGIN
	INSERT INTO StringResource(StoreID, Name, LocaleSetting, ConfigValue, CreatedOn)
	VALUES(1, 'hvrx.banner.impersonation', 'en-US', '<div style="text-align:center;padding:10px;background-color:beige;font-weight:bold;">Impersonating User {0}. To end this session <a href="/account/endimpersonatedsession" style="margin-left:10px;" class="btn btn-primary">click here</a></div>', GetDate())
END
ELSE
BEGIN
    UPDATE StringResource
	SET ConfigValue = '<div style="text-align:center;padding:10px;background-color:beige;font-weight:bold;">Impersonating User {0}. To end this session <a href="/account/endimpersonatedsession" style="margin-left:10px;" class="btn btn-primary">click here</a></div>'
	WHERE Name = 'hvrx.banner.impersonation'
END