using System;
using System.Collections.Generic;
using System.Text;

namespace RateReader
{
    [Obsolete]
    struct Rates
    {
        public string UsdName { get; set; }
        public string EurName { get; set; }
        public string GbpName{ get; set; }
        public decimal UsdRate { get; set; }
        public decimal EurRate { get; set; }
        public decimal GbpRate { get; set; }
        public char UsdSymbol { get; set; }
        public char EurSymbol { get; set; }
        public char GbpSymbol { get; set; }
    }
}