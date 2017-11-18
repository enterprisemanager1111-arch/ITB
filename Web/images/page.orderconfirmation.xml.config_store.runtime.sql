/************************************  SQL Statement and parameters for query Orders  ************************************/

declare @OrderNumber Int

set @OrderNumber = 168392


select * from Orders with (NOLOCK) where OrderNumber=@OrderNumber

/************************************  SQL Statement and parameters for query Downloads  ************************************/

declare @OrderNumber Int

set @OrderNumber = 168392


SELECT OrderNumber, CustomerId, OrderedProductVariantName, OrderedProductName, DownloadStatus, DownloadLocation, DownloadValidDays, DownloadCategory, DownloadReleasedOn, CreatedOn 
								FROM Orders_ShoppingCart with (NOLOCK) WHERE IsDownload=1 and OrderNumber=@OrderNumber

