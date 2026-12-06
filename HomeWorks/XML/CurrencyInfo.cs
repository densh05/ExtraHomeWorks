using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace XML
{
    readonly struct CurrencyInfo(string name, string symbol, decimal rate, DateOnly date)
    {
        public string Name { get; } = name;
        public string Symbol { get;} = symbol;
        public decimal Rate { get; } = rate;
        public DateOnly Date { get; } = date;
    }
}
