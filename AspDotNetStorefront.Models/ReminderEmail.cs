using System;
using System.Collections.Generic;

namespace AspDotNetStorefront.Models
{
    public class ReminderEmail
    {
        public string Email { get; set; }
        public string FullName { get; set; }
        public DateTime NextRecurringShipDate { get; set; }
        public int OriginalRecurringOrderNumber { get; set; }
        public decimal OrderSubTotal { get; set; }
        public decimal OrderTax { get; set; }
        public decimal OrderTotal { get; set; }
        public decimal RecurringDiscount { get; set; }
        public decimal ShippingCost { get; set; }
        public List<ReminderEmailItem> Items { get; set; }

        public ReminderEmail()
        {
            Items = new List<ReminderEmailItem>();
        }
    }

    public class ReminderEmailItem
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }
}
