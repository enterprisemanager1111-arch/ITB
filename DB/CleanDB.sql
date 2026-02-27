
truncate table [CIM_AddressPaymentProfileMap]
delete [Address]
truncate table [Address_Backup]
truncate table [CustomerSession]
truncate table [FailedTransaction]
truncate table [Orders_ShoppingCart]
truncate table [OrderFax]
delete  [Orders]
truncate table [Profile]
delete customer where IsAdmin<> 3 or email not like '%@morrisonconsulting-llc.com%'
delete Affiliate
delete aspdnsf_SysLog
delete AuditLog
delete ErrorMessage
delete FailedTransaction
delete FaxLog
delete HistoryEmailReminder
delete PasswordLog
delete PetDetails
delete PetDetails_Legacy
delete petdetailsdump$
delete PrescriptionToFax
delete PrescriptionToFaxHistory

update AppConfig set ConfigValue = '' where name = 'hvrx.srfax.accountnumber'
update AppConfig set ConfigValue = '' where name = 'hvrx.srfax.accountpassword'
update AppConfig set ConfigValue = '' where name = 'hvrx.srfax.senderemail'
update AppConfig set ConfigValue = '' where name = 'KlaviyoPrivateApiKey'