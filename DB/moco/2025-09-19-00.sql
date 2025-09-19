

CREATE TABLE gaEventLog (
    ID INT NOT NULL IDENTITY(1,1) PRIMARY KEY,
    EventName NVARCHAR(100) NOT NULL,
    EventPayload NVARCHAR(MAX) NULL,
    CustomerID INT NULL,
	OrderNumber INT NULL,
    CreatedOn DATETIME NOT NULL DEFAULT GETDATE()
);


IF NOT EXISTS(SELECT NULL FROM AppConfig WHERE NAME = 'moco.checkoutconfirmation.gaeventdebug.enabled')
BEGIN
	INSERT INTO AppConfig(StoreID, Name, Description, ConfigValue, ValueType, AllowableValues, GroupName, SuperOnly, Hidden, CreatedOn)
	VALUES(0, 'moco.checkoutconfirmation.gaeventdebug.enabled', '', 'true', 'boolean', NULL, 'MOCO', 0, 0, GETDATE())
END
ELSE
BEGIN
	UPDATE AppConfig
	SET ConfigValue = 'true'
	WHERE Name = 'moco.checkoutconfirmation.gaeventdebug.enabled'
END