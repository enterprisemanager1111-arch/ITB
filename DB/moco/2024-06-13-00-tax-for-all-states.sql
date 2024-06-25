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

-- set tax rate for all US states and territories
UPDATE StateTaxRate SET TaxRate = 5.50 
WHERE StateID IN (SELECT StateID FROM State WHERE CountryID = 1)
AND (TaxClassID = 1 OR TaxClassID = 3)