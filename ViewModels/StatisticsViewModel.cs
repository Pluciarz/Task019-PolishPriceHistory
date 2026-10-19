using CommunityToolkit.Mvvm.ComponentModel;
using PolishPriceHistory.Models;
using PolishPriceHistory.Services;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace PolishPriceHistory.ViewModels
{
    public partial class StatisticsViewModel : ObservableObject
    {
        private readonly PricesProvider _pricesProvider;

        [ObservableProperty]
        private StatisticCard _mostExpensiveProduct;

        [ObservableProperty]
        private StatisticCard _cheapestProduct;

        [ObservableProperty]
        private StatisticCard _largestPriceIncrease;

        [ObservableProperty]
        private StatisticCard _largestPriceDecrease;

        public StatisticsViewModel(PricesProvider pricesProvider)
        {
            _pricesProvider = pricesProvider;

            MostExpensiveProduct = new StatisticCard();
            CheapestProduct = new StatisticCard();
            LargestPriceIncrease = new StatisticCard();
            LargestPriceDecrease = new StatisticCard();
            CalculateStatistics();
        }

        private void CalculateStatistics()
        {
            var mostExpensive = _pricesProvider.Products
                .OrderByDescending(p => p.Prices.Last().Price)
                .FirstOrDefault();

            MostExpensiveProduct = new StatisticCard
            {
                Title = mostExpensive?.Name ?? "N/A",
                Value = mostExpensive != null ? $"{FormatPrice(mostExpensive.Prices.Last().Price)} zł" : "N/A"
            };

            var cheapest = _pricesProvider.Products
                .OrderBy(p => p.Prices.Last().Price)
                .FirstOrDefault();

            CheapestProduct = new StatisticCard
            {
                Title = cheapest?.Name ?? "N/A",
                Value = cheapest != null ? $"{FormatPrice(cheapest.Prices.Last().Price)} zł" : "N/A"
            };

            var largestIncrease = CalculatePriceChange()
                .OrderByDescending(x => x.PercentageChange)
                .FirstOrDefault();

            LargestPriceIncrease = new StatisticCard
            {
                Title = largestIncrease?.ProductName ?? "N/A",
                Value = largestIncrease != null ? $"{largestIncrease.PercentageChange:F2} %" : "N/A"
            };

            var largestDecrease = CalculatePriceChange()
                .OrderBy(x => x.PercentageChange)
                .FirstOrDefault();

            LargestPriceDecrease = new StatisticCard
            {
                Title = largestDecrease?.ProductName ?? "N/A",
                Value = largestDecrease != null ? $"{largestDecrease.PercentageChange:F2} %" : "N/A"
            };
        }

        private List<PriceChangeData> CalculatePriceChange()
        {
            var result = new List<PriceChangeData>();

            foreach (var product in _pricesProvider.Products)
            {
                if (product.Prices.Count < 2)
                    continue;

                var oldestPrice = product.Prices.OrderBy(p => p.Date).First();
                var newestPrice = product.Prices.OrderByDescending(p => p.Date).First();

                double percentageChange = ((newestPrice.Price - oldestPrice.Price) / oldestPrice.Price) * 100;

                result.Add(new PriceChangeData
                {
                    ProductName = product.Name,
                    PercentageChange = percentageChange
                });
            }

            return result;
        }

        private string FormatPrice(double price)
        {
            return price.ToString("F2", System.Globalization.CultureInfo.CreateSpecificCulture("pl-PL"));
        }
    }

    public class StatisticCard
    {
        public string Title { get; set; }
        public string Value { get; set; }
    }

    internal class PriceChangeData
    {
        public string ProductName { get; set; }
        public double PercentageChange { get; set; }
    }
}
