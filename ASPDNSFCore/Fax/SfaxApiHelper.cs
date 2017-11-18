using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace AspDotNetStorefrontCore.Fax
{
    public class SfaxApiHelper
    {
        public static XmlElement GetResponseData(ref System.Net.HttpWebResponse response)
        {
            // Read the service response xml data if you need the ResponseData, 
            // or want to inspect the error trace in case of an error.
            XmlDocument responseXml = new XmlDocument();
            // Get the response XML payload if you care about it
            using (Stream responseStream = response.GetResponseStream())
            {
                using (StreamReader reader = new StreamReader(responseStream))
                {
                    responseXml.Load(reader);
                }
            }
            XmlElement responseNode = (XmlElement)responseXml.SelectSingleNode("//ServiceResponse//ResponseData");
            return responseNode;
        }
        public static void WriteResponseToFile(ref HttpWebResponse response, string localFileName)
        {
            // Save the stream to file
            Stream responseStream = response.GetResponseStream();
            StreamReader reader = new StreamReader(responseStream, Encoding.Default);
            Stream fileStream = File.OpenWrite(localFileName);
            using (StreamWriter sw = new StreamWriter(fileStream, Encoding.Default))
            {
                sw.Write(reader.ReadToEnd());
                sw.Flush();
                sw.Close();
            }
        }
    }
}
