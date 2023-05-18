

CREATE TABLE RecurringOrderProcessorLog(
Id int not null primary key identity(1,1),
Result nvarchar(max),
UtcCreatedOn datetime not null default(GETUTCDATE())
)

go

insert into CustomReport(Name, SQLCommand)
values('Last Year Of Recurring Order Processor', '
select *
from RecurringOrderProcessorLog
where UtcCreatedOn > (GETUTCDATE() - 365)
order by UtcCreatedOn desc
')

go

IF NOT EXISTS(SELECT NULL FROM AppConfig WHERE NAME = 'hvrx.recurringorderprocessor.sharedkey')
BEGIN
	INSERT INTO AppConfig(StoreID, Name, Description, ConfigValue, ValueType, AllowableValues, GroupName, SuperOnly, Hidden, CreatedOn)
	VALUES(0, 'hvrx.recurringorderprocessor.sharedkey', 'shared key used for automating the processing of recurring orders', 'test', 'string', NULL, 'MOCO', 0, 0, GETDATE())
END
ELSE
BEGIN
	UPDATE AppConfig
	SET ConfigValue = 'test'
	WHERE Name = 'hvrx.recurringorderprocessor.sharedkey'
END


IF NOT EXISTS(SELECT NULL FROM AppConfig WHERE NAME = 'hvrx.recurringorderprocessor.debug.enabled')
BEGIN
	INSERT INTO AppConfig(StoreID, Name, Description, ConfigValue, ValueType, AllowableValues, GroupName, SuperOnly, Hidden, CreatedOn)
	VALUES(0, 'hvrx.recurringorderprocessor.debug.enabled', 'if true then logs to syslog', 'true', 'boolean', NULL, 'MOCO', 0, 0, GETDATE())
END
ELSE
BEGIN
	UPDATE AppConfig
	SET ConfigValue = 'true'
	WHERE Name = 'hvrx.recurringorderprocessor.debug.enabled'
END