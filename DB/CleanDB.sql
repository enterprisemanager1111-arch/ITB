
truncate table [CIM_AddressPaymentProfileMap]
delete [Address]
truncate table [Address_Backup]
truncate table [CustomerSession]
truncate table [FailedTransaction]
truncate table [Orders_ShoppingCart]
truncate table [OrderFax]
delete  [Orders]
truncate table [Profile]

update AppConfig set ConfigValue = '' where name = 'hvrx.srfax.accountnumber'
update AppConfig set ConfigValue = '' where name = 'hvrx.srfax.accountpassword'
update AppConfig set ConfigValue = '' where name = 'hvrx.srfax.senderemail'