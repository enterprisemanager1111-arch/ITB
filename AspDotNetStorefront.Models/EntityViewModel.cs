// --------------------------------------------------------------------------------
// Copyright AspDotNetStorefront.com. All Rights Reserved.
// http://www.aspdotnetstorefront.com
// For details on this license please visit the product homepage at the URL above.
// THE ABOVE NOTICE MUST REMAIN INTACT. 
// --------------------------------------------------------------------------------
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AspDotNetStorefront.Models
{
	public class EntityViewModel
	{
		public string Name { get; set; }
		public string MetaTitle { get; set; }
		public string MetaDescription { get; set; }
		public string MetaKeywords { get; set; }
		public string PageTitle { get; set; }
		public string PageContent { get; set; }
		public string PayPalAd { get; set; }
		public string XmlPackageName { get; set; }
        /*by citytech*/
        public string leftmenu { get; set; }
        public string CategoryId { get; set; }
	}
}
