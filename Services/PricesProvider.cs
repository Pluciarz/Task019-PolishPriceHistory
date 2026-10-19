using PolishPriceHistory.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace PolishPriceHistory.Services
{
    public class PricesProvider
    {
        public List<Product> Products { get; set; } = new();

        public PricesProvider()
        {
            InitializeAsync().GetAwaiter().GetResult();
        }

        public async Task InitializeAsync()
        {
            // Propozycja - w jaki sposób można wczytać dane z wszystkich plików
            var productsDict = new Dictionary<string, Product>();
            var files = await LoadFilesAsync(2006, 2019);
            foreach (var e in files)
            {
                foreach (var line in e.Skip(1))
                {
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    // Tutaj elegancko przetwarzamy sobie linię po linii pliku CSV
                    string[] csvline = line.Split(';').Select(s => s.Trim('"')).ToArray();

                    // Dodajemy walidację - sprawdzamy czy linia ma wystarczającą ilość elementów
                    if (csvline.Length < 7)
                        continue;

                    string productName = csvline[3].Trim();

                    if (string.IsNullOrWhiteSpace(productName))
                        continue;

                    if (!productsDict.ContainsKey(productName))
                    {
                        productsDict[productName] = new Product(csvline);
                    }
                    else if (ProductPrice.GetProductPriceFromCsvLine(csvline) != 0.0)
                    {
                        productsDict[productName].Prices.Add(new ProductPrice(csvline));
                    }
                }
            }

            Products = productsDict.Values.OrderBy(p => p.Name).ToList(); // Do listy dodajemy wszystkie zebrane towary i usługi. Warto je od razu posortować.
        }

        private async Task<List<string[]>> LoadFilesAsync(int startYear, int endYear)
        {
            // W tej metodzie możemy po prostu w pętli zbierać dane z kolejnych plików
            List <string[]> FileData = new List<string[]>();

            for (int year = startYear; year <= endYear; year++)
            {
                FileData.Add(await LoadFileAsync(year));
            }

            return FileData;
        }

        private async Task<string[]> LoadFileAsync(int year)
        {
            using var stream = await FileSystem.OpenAppPackageFileAsync($"csv/{year}.csv");
            using var reader = new StreamReader(stream);

            var contents = reader.ReadToEnd();

            return contents.Split("\n"); // Zwracanie wyniku jako tablica z wierszami, \n to znak nowej linii (Linux)
        }
    }
}
