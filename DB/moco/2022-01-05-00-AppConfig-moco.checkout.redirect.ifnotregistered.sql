
IF NOT EXISTS (SELECT NULL FROM dbo.AppConfig WHERE Name ='moco.checkout.redirect.ifnotregistered') 
	INSERT INTO dbo.AppConfig (StoreID, Name, Description, ConfigValue, ValueType, AllowableValues, GroupName, SuperOnly, Hidden, CreatedOn, UpdatedOn) VALUES 
	(0, 'moco.checkout.redirect.ifnotregistered', 'Redirect Checkout to signin page if customer is not registered.', 'false', 'boolean', NULL, 'CHECKOUT', 0, 0, GETDATE(), GETDATE()) ;
ELSE
	UPDATE dbo.AppConfig SET ConfigValue = 'false' WHERE name = 'moco.checkout.redirect.ifnotregistered'; 

	 