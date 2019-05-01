using System.Collections.Generic;

namespace AspDotNetStorefront.Controllers
{
    public class AutomatedFaxesResponse
    {
        public string Result { get; set; }
        public List<string> FaxNumbersSent { get; set; } //Fax numbers where it was successfully sent
    }
}