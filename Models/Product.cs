using System;
using System.Collections.Generic;
using System.Text;

namespace PolishPriceHistory.Models
{
    public class Product
    {
        public Product(string[] csvLine)
        {
            Name = GetProductNameFromCsvLine(csvLine); // <-- prawdopodobnie jest to metoda statyczna
            Prices.Add(new ProductPrice(csvLine));
        }

        public string Name { get; set; }

        public List<ProductPrice> Prices { get; set; } = new List<ProductPrice>();

        public static string GetProductNameFromCsvLine(string[] line)
        {
            return line[3];
        }
    }
}
