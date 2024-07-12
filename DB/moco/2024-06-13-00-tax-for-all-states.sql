IF NOT EXISTS (SELECT NULL FROM dbo.AppConfig WHERE Name ='hvrx.tax.tooltip.on') 
	INSERT INTO dbo.AppConfig (StoreID, Name, Description, ConfigValue, ValueType, AllowableValues, GroupName, SuperOnly, Hidden, CreatedOn, UpdatedOn) VALUES 
	(0, 'hvrx.tax.tooltip.on', 'If true, then the tax tooltip for estimated tax will appear in checkout.', 'true', 'boolean', NULL, 'CHECKOUT', 0, 0, GETDATE(), GETDATE()) ;
ELSE
	UPDATE dbo.AppConfig SET ConfigValue = 'true' WHERE name = 'hvrx.tax.tooltip.on'; 


IF NOT EXISTS(SELECT NULL FROM StringResource WHERE Name = 'hvrx.checkout.tax.tooltip')
BEGIN
	INSERT INTO StringResource(StoreID, Name, LocaleSetting, ConfigValue, CreatedOn)
	VALUES(1, 'hvrx.checkout.tax.tooltip', 'en-US', 'Sales tax is an estimated percentage fee applied to the purchase price, mandated by law, and collected by the seller to be remitted to the government.', GetDate())
END
ELSE
BEGIN
    UPDATE StringResource
	SET ConfigValue = 'Sales tax is an estimated percentage fee applied to the purchase price, mandated by law, and collected by the seller to be remitted to the government.'
	WHERE Name = 'hvrx.checkout.tax.tooltip'
END

UPDATE StringResource SET ConfigValue = 'Sales Tax:' WHERE Name = 'shoppingcart.aspx.14'

IF NOT EXISTS (SELECT NULL FROM dbo.AppConfig WHERE Name ='hvrx.tax.promo.on') 
	INSERT INTO dbo.AppConfig (StoreID, Name, Description, ConfigValue, ValueType, AllowableValues, GroupName, SuperOnly, Hidden, CreatedOn, UpdatedOn) VALUES 
	(0, 'hvrx.tax.promo.on', 'If true, then a ''dynamic'' promo usage entry will be inserted for the GP integration to pick up.', 'true', 'boolean', NULL, 'CHECKOUT', 0, 0, GETDATE(), GETDATE()) ;
ELSE
	UPDATE dbo.AppConfig SET ConfigValue = 'true' WHERE name = 'hvrx.tax.promo.on'; 

IF NOT EXISTS (SELECT NULL FROM dbo.AppConfig WHERE Name ='hvrx.tax.promo.id') 
	INSERT INTO dbo.AppConfig (StoreID, Name, Description, ConfigValue, ValueType, AllowableValues, GroupName, SuperOnly, Hidden, CreatedOn, UpdatedOn) VALUES 
	(0, 'hvrx.tax.promo.id', 'The promo code ID that will be used to insert a ''dynamic'' promotion for sales tax purpoes in GP.', '1163', 'integer', NULL, 'CHECKOUT', 0, 0, GETDATE(), GETDATE()) ;
ELSE
	UPDATE dbo.AppConfig SET ConfigValue = '1163' WHERE name = 'hvrx.tax.promo.id'; 

IF NOT EXISTS (SELECT NULL FROM dbo.AppConfig WHERE Name ='hvrx.tax.exclude.states') 
	INSERT INTO dbo.AppConfig (StoreID, Name, Description, ConfigValue, ValueType, AllowableValues, GroupName, SuperOnly, Hidden, CreatedOn, UpdatedOn) VALUES 
	(0, 'hvrx.tax.exclude.states', 'States listing (by abbreviation) seperated by commas that will pass tax information to GP if listed here.', 'NE', 'string', NULL, 'CHECKOUT', 0, 0, GETDATE(), GETDATE()) ;
ELSE
	UPDATE dbo.AppConfig SET ConfigValue = 'NE' WHERE name = 'hvrx.tax.exclude.states'; 


-- set tax rate for 39 US states
MERGE INTO StateTaxRate AS target
USING (
    SELECT StateID, TaxClassID, 5.50 AS TaxRate
    FROM State
    CROSS JOIN (VALUES (1), (3)) AS TaxClasses(TaxClassID)
    WHERE Abbreviation IN ('AZ','CA','CO','CT','DC','FL','GA','HI','IL','IN','KS','KY','LA','ME','MA','MD','MI','MN','MO','NE','NC','NV','NJ','NY','OH','OK','PA','RI','SC','SD','TN','TX','UT','VT','VA','WA','WV','WI','WY')
) AS source
ON target.StateID = source.StateID AND target.TaxClassID = source.TaxClassID
WHEN MATCHED THEN 
    UPDATE SET target.TaxRate = source.TaxRate
WHEN NOT MATCHED THEN 
    INSERT (StateID, TaxClassID, TaxRate)
    VALUES (source.StateID, source.TaxClassID, source.TaxRate);
