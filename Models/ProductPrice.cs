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
            => month switch
            {
                "Styczeń" => 1,
                "Luty" => 2,
                "Marzec" => 3,
                "Kwiecień" => 4,
                "Maj" => 5,
                "Czerwiec" => 6,
                "Lipiec" => 7,
                "Sierpień" => 8,
                "Wrzesień" => 9,
                "Październik" => 10,
                "Listopad" => 11,
                "Grudzień" => 12,
                _ => throw new Exception($"Nieznana nazwa miesiąca: {month}")
            };

        public static double GetProductPriceFromCsvLine(string[] line)
        {
            return Convert.ToDouble(line[6]);
        }

        public static DateTime GetProductDateFromCsvLine(string[] line)
        {
            int day = 1;
            int month = MonthToInt(line[2]);
            int year = Convert.ToInt32(line[5]);
            return new DateTime(year, month, day);
        }
    }
}
