/************************************  SQL Statement and parameters for query RecentlyViewedProducts  ************************************/

declare @productid Int
declare @customerGUID NVarChar
declare @invFilter Int
declare @recentlyViewedProductsNumToDisplay Int

set @productid = 2742
set @customerGUID = '490795'
set @invFilter = -1
set @recentlyViewedProductsNumToDisplay = 4


exec dbo.aspdnsf_GetRecentlyViewedProducts
			    @productID,
				  @customerGUID,
				  @invFilter,
				  @recentlyViewedProductsNumToDisplay

