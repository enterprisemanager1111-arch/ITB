using System.Collections.Generic;
using AspDotNetStorefrontCore;

namespace AspDotNetStorefront.Controllers
{
    public class ProductFeedResponse
    {
        public string Status { get; set; }
        public List<ProductDTO> Products { get; set; }
    }
}