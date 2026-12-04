using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace XML
{
    struct CurrencyInfo(string name, string symbol, decimal rate, DateOnly date)
    {
        public string Name { get; init; } = name;
        public string Symbol { get; init; } = symbol;
        public decimal Rate { get; set; } = rate;
        public DateOnly Date { get; set; } = date;
    }
}
