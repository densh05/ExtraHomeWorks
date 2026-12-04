using System.Xml;
using System.Xml.Linq;

namespace XML
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string folderPath = $@"C:\Rates";
            string fileName = $"{DateTime.Now:yyyyMMdd}.xml";
            
            if (!Directory.Exists(folderPath))
            {
                try
                {
                    Directory.CreateDirectory(folderPath);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Source);
                    Console.WriteLine(ex.Message);
                }
            }

            string xmlFilePath = Path.Combine(folderPath, fileName);

            const string usdName = "USD";
            const string eurName = "EUR";
            const string gbpName = "GBP";

            Console.WriteLine("Hi Admin, please enter the current currency values.");
            Console.WriteLine("USD Rate:");
            decimal usdRate = decimal.Parse(Console.ReadLine()!);
            Console.WriteLine("EUR Rate:");
            decimal eurRate = decimal.Parse(Console.ReadLine()!);
            Console.WriteLine("GBP Rate:");
            decimal gbpRate = decimal.Parse(Console.ReadLine()!);

            CurrencyInfo usdInfo = new (usdName, "$", usdRate, DateOnly.FromDateTime(DateTime.Now));
            CurrencyInfo eurInfo = new (eurName, "€", eurRate, DateOnly.FromDateTime(DateTime.Now));
            CurrencyInfo gbpInfo = new (gbpName, "£", gbpRate, DateOnly.FromDateTime(DateTime.Now));

            var stream = new FileStream(xmlFilePath, FileMode.OpenOrCreate);
            var xmlWriter = new XmlTextWriter(stream, System.Text.Encoding.UTF8)
            {
                Formatting = Formatting.Indented
            };


            XmlWriteCurrency(xmlWriter, usdInfo);
            XmlWriteCurrency(xmlWriter, eurInfo);
            XmlWriteCurrency(xmlWriter, gbpInfo);

        }

        static void XmlWriteCurrency(XmlTextWriter xmlWriter, CurrencyInfo currency)
        {

            xmlWriter.WriteStartDocument();
            xmlWriter.WriteStartElement("ListOfCurrenciesRates");
            xmlWriter.WriteStartElement("Currency");
            xmlWriter.WriteStartAttribute("Name");
            xmlWriter.WriteValue(currency.Name);
            xmlWriter.WriteEndAttribute();
            xmlWriter.WriteStartAttribute("Symbol");
            xmlWriter.WriteValue(currency.Symbol);
            xmlWriter.WriteEndAttribute();
            xmlWriter.WriteValue(currency.Rate);
            xmlWriter.WriteEndElement();
            xmlWriter.WriteEndElement();
            xmlWriter.WriteEndDocument();
            xmlWriter.Close();
        }
    }
}
