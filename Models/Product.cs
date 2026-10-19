using System;
using System.Collections.Generic;
using System.Text;

namespace PolishPriceHistory.Models
{
    public class Product
    {
        public Product()
        {
            Name = string.Empty;
        }

        public Product(string[] csvLine)
        {
            Name = GetProductNameFromCsvLine(csvLine);
            Prices.Add(new ProductPrice(csvLine));
        }

        public string Name { get; set; }

        public List<ProductPrice> Prices { get; set; } = new List<ProductPrice>();

        public ProductPrice? LatestPrice
        {
            get => Prices.Count > 0 ? Prices[Prices.Count - 1] : null;
        }

        public static string GetProductNameFromCsvLine(string[] line)
        {
            return line[3];
        }
    }
}
