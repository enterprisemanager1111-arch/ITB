select
   --Products
   p.productid as ProductID,
   p.name as ProductName,
   p.Summary as ProductSummary, --
   case when p.MiscText is null then '' else p.MiscText end as ProductMiscText,--
   p.SETitle as ProductSETitle,--
   p.SEAltText as ProductSEAltText,--
   case when p.RelatedProducts is null then '' else p.RelatedProducts end as ProductRelatedProductIDs,--
   case when p.UpsellProducts is null then '' else p.UpsellProducts end as ProductUpsellProductIds,--
   replace(replace(replace(replace(replace(CAST(p.SEDescription AS nvarchar(MAX)), char(9), ' '), char(10), ' '), char(11), ' '), char(12), ' '), char(13), ' ') AS ProductDescription,
   p.ImageFileNameOverride as ProductImageFileNameOverride,
   (
      ISNULL(p.SKU, '') + ISNULL(pv.SkuSuffix, '')
   )
   AS ProductSKU,
   isnull(p.FroogleDescription, '') ProductFroogleDescription,
   p.SEKeywords as ProductSEKeywords,
   m.Name AS ProductManufacturerBrand,
   case when p.ExtensionData5 is null then '' else p.ExtensionData5 end AS ProductLabel,
   p.ExtensionData3 as ProductExtensionData3,

   --Product Variants
   pv.VariantID as ProductVariantID,
   isnull(pv.name, '') ProductVariantName,
   case when pv.ManufacturerPartNumber is null then '' else pv.ManufacturerPartNumber end as ProductVariantManufacturerPartNumber,
   pv.price as ProductVariantPrice,
   isnull(pv.saleprice, 0) as ProductVariantSalePrice,
   isnull(pv.FroogleDescription, '') as ProductVariantFroogleDescription,
   isnull(pv.description, '') as ProductVariantDescription,
   case when pv.ExtensionData is null then'' else pv.ExtensionData end AS ProductVariantUPC,
   case when pv.Weight is null then '' else pv.Weight end as ProductVariantWeight,
   pv.Inventory as ProductVariantInventory,
   pv.IsImport AS ProductVariantVaccine,
   pv.FreeShipping as ProductVariantFreeShipping
from
   dbo.product p 
   join
      dbo.productvariant pv 
      on p.productid = pv.productid 
   left join
      (
         select
            variantid,
            sum(quan) inventory 
         from
            dbo.inventory 
         group by
            variantid
      )
      i 
      on pv.variantid = i.variantid 
   left join
      (
         select
            Name,
            ProductID 
         from
            dbo.Manufacturer 
            JOIN
               dbo.ProductManufacturer 
               ON Manufacturer.ManufacturerID = ProductManufacturer.ManufacturerID
      )
      m 
      on pv.productid = m.ProductID 
where
   p.IsSystem = 0 
   and p.deleted = 0 
   and p.published = 1 
   and p.ExcludeFromPriceFeeds = 0 
   and pv.IsDefault = 1
   and pv.Published = 1