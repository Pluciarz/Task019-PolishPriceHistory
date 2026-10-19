using System;
using System.Collections.Generic;
using System.Text;

namespace PolishPriceHistory.Models
{
    public class ProductPrice
    {
        public ProductPrice(string[] csvLine)
        {
            Price = GetProductPriceFromCsvLine(csvLine);
            Date = GetProductDateFromCsvLine(csvLine); // Dla ułatwienia możemy przyjąć, że cena pochodzi z pierwszego dnia danego miesiąca
        }

        public double Price { get; set; }

        public DateTime Date { get; set; }

        private static int MonthToInt(string month)
        {
            month = month.Trim().ToLowerInvariant();

            return month switch
            {
                "styczeń" => 1,
                "luty" => 2,
                "marzec" => 3,
                "kwiecień" => 4,
                "maj" => 5,
                "czerwiec" => 6,
                "lipiec" => 7,
                "sierpień" => 8,
                "wrzesień" => 9,
                "październik" => 10,
                "listopad" => 11,
                "grudzień" => 12,
                _ => throw new Exception($"Nieznana nazwa miesiąca: {month}")
            };
        }

        public static double GetProductPriceFromCsvLine(string[] line)
        {
            string priceStr = line[6].Trim().Replace(",", ".");
            return double.Parse(priceStr, System.Globalization.CultureInfo.InvariantCulture);
        }

        public static DateTime GetProductDateFromCsvLine(string[] line)
        {
            int day = 1;
            int month = MonthToInt(line[2]);
            int year = Convert.ToInt32(line[5].Trim());
            return new DateTime(year, month, day);
        }
    }
}
