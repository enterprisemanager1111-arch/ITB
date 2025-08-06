
alter table Orders
add AuthorizeNetProfileId bigint

alter table CIM_AddressPaymentProfileMap
add Last4 nvarchar(4)