using System.Xml.Serialization;

namespace AspDotNetStorefront.Controllers
{
    [XmlRoot(ElementName = "slider")]
    public class Slider
    {
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }
        [XmlElement(ElementName = "contentimage")]
        public string Contentimage { get; set; }
        [XmlElement(ElementName = "contentlink")]
        public string Contentlink { get; set; }
        [XmlElement(ElementName = "backgroundimage")]
        public string Backgroundimage { get; set; }
        [XmlElement(ElementName = "mobile")]
        public string Mobile { get; set; }
    }
}