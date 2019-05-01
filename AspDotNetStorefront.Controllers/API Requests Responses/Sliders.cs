using System.Collections.Generic;
using System.Xml.Serialization;

namespace AspDotNetStorefront.Controllers
{
    [XmlRoot(ElementName = "sliders")]
    public class Sliders
    {
        [XmlElement(ElementName = "slider")]
        public List<Slider> Slider { get; set; }
    }
}