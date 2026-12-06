using System.Runtime.CompilerServices;
using System.Xml;
using System.Xml.Linq;

namespace RateReader
{
    internal class Program
    {
        private const string usdName = "USD";
        private const string eurName = "EUR";
        private const string gbpName = "GBP";

        static decimal ParseStringToDecimal(string? input)
        {
            if (decimal.TryParse(input, out decimal result))
            {
                return result;
            }

            return 0;
        }

        static Rates GetRatesFromXml(string filePath)
        {
            Rates ratesFromXml = new();
            FileStream stream = new(filePath, FileMode.Open);
            XmlTextReader xmlReader = new(stream);

            while (xmlReader.Read())
            {
                if (xmlReader.NodeType == XmlNodeType.Element && xmlReader.Name == "Currency")
                {
                    string? symbolAttribute = xmlReader.GetAttribute("Symbol");
                    string? currencyName = xmlReader.GetAttribute("Name");
                    xmlReader.Read();
                    decimal value = ParseStringToDecimal(xmlReader.Value); /*xmlReader.Value;*/
                    char symbol = string.IsNullOrEmpty(symbolAttribute) ? '*' : symbolAttribute[0];

                    switch (currencyName)
                    {
                        case usdName:
                            ratesFromXml.UsdRate = value;
                            ratesFromXml.UsdSymbol = symbol;
                            ratesFromXml.UsdName = usdName;
                            break;
                        case eurName:
                            ratesFromXml.EurRate = value;
                            ratesFromXml.EurSymbol = symbol;
                            ratesFromXml.EurName = eurName;
                            break;
                        case gbpName:
                            ratesFromXml.GbpRate = value;
                            ratesFromXml.GbpSymbol = symbol;
                            ratesFromXml.GbpName = gbpName;
                            break;
                    }
                }
            }
            xmlReader.Close();
            stream.Close();

            return ratesFromXml;
        }

        static List<(string Name, char Symbol, decimal Value)> GetRatesFromXmlByLinq(string filePath)
        {
            XDocument document = XDocument.Load(filePath);
            XElement root = document.Root ?? throw new Exception("Invalid XML structure: Root element is missing.");

            return root.Elements("Currency")
                       .Select(currency =>
                       (
                           currency.Attribute("Name")?.Value ?? string.Empty,
                           string.IsNullOrEmpty(currency.Attribute("Symbol")?.Value) ? '*' : currency.Attribute("Symbol")!.Value[0],
                           ParseStringToDecimal(currency.Value)
                       ))
                       .ToList();            
        }

        static void DisplayTable(Dictionary<DateOnly, List<(string Name, char Symbol, decimal Value)>> rates, string? choose)
        {
            Random rand = new();
            Console.ForegroundColor = (ConsoleColor)rand.Next(1, 16);

            switch (choose)
            {
                case "ALL":
                    foreach (var item in rates)
                    {
                        Console.WriteLine($"Date: {item.Key}");
                        Console.WriteLine(new string('-', 50));
                        foreach (var rate in item.Value)
                        {
                            Console.WriteLine($"{rate.Name}: {rate.Value} {rate.Symbol}");
                        }
                        Console.WriteLine();
                    }
                    break;

                case usdName or eurName or gbpName:
                    foreach (var item in rates) 
                    {
                        Console.WriteLine($"Date: {item.Key}");
                        Console.WriteLine(new string('-', 50));
                        var currencyResult = item.Value.SingleOrDefault(rate => rate.Name == choose);

                        if (!string.IsNullOrEmpty(currencyResult.Name))
                        {
                            Console.WriteLine($"{currencyResult.Name}: {currencyResult.Value} {currencyResult.Symbol}");
                        }
                        else
                        {
                            throw new Exception($"Currency with name \"{choose}\" not found in the rates list.");
                        }
                        Console.WriteLine();
                    }
                    break;
            }

            Console.ResetColor();
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            var list = new Dictionary<DateOnly, List<(string Name, char Symbol, decimal Value)>>();
            string folderPath = $@"C:\Rates";
            const string greeting = "Please write which currency would you like to check.All currencies available: USD, EUR, GBP or All";

            DirectoryInfo directoryInfo = new (folderPath);

            if (directoryInfo.Exists)
            {
                FileInfo[] files = directoryInfo.GetFiles();

                foreach (FileInfo file in files)
                {
                    if (Path.GetExtension(file.FullName) == ".xml")
                    {
                        try
                        {
                            var currentDate = DateOnly.ParseExact(Path.GetFileNameWithoutExtension(file.Name), "yyyyMMdd");
                            var res = GetRatesFromXmlByLinq(file.FullName);
                            list.Add(currentDate, res);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                    }
                }
            }

            Console.WriteLine(greeting);
            string? choose = Console.ReadLine()?.ToUpper();
            Console.WriteLine();
            DisplayTable(list, choose);
        }
    }
}
