

declare @rxTaxClassId int = (select top 1 TaxClassID from TaxClass where Name = 'RX')

update Product
set TaxClassID = @rxTaxClassId
where ProductId in (
select pv.ProductID
from ProductVariant pv
where pv.SkuSuffix like '%-RX%'
and pv.ProductID not in (
2313,
3074,
4476,
4522,
4732,
4781,
4855,
5072,
5894,
6482,
6483,
6534
)
)