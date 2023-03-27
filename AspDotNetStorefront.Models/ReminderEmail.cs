

namespace AspDotNetStorefront.Models
{
    public class ReminderEmail
    {
        public int CustomerId { get; set; }       
        public int OriginalRecurringOrderNumber { get; set; }

        public ReminderEmail()
        {
            
        }
    }
}
