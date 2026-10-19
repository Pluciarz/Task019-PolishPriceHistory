using CommunityToolkit.Mvvm.ComponentModel;
using PolishPriceHistory.Models;
using PolishPriceHistory.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Linq;

namespace PolishPriceHistory.ViewModels
{
    [QueryProperty(nameof(ProductName), "id")]
    public partial class ProductDetailsViewModel : ObservableObject
    {
        private readonly PricesProvider _pricesProvider;

        [ObservableProperty]
        private Product _selectedProduct = new();

        [ObservableProperty]
        private ObservableCollection<PriceGroup> _groupedPrices = new();

        [ObservableProperty]
        private string _productName = string.Empty;

        public ProductDetailsViewModel(PricesProvider pricesProvider)
        {
            _pricesProvider = pricesProvider;
        }

        partial void OnProductNameChanged(string value)
        {
            if (string.IsNullOrEmpty(value))
                return;

            SelectedProduct = _pricesProvider.Products.FirstOrDefault(p => p.Name == value);

            if (SelectedProduct != null)
            {
                LoadGroupedPrices();
            }
        }

        private void LoadGroupedPrices()
        {
            GroupedPrices.Clear();

            var pricesByYear = SelectedProduct.Prices
                .OrderBy(p => p.Date)
                .GroupBy(p => p.Date.Year)
                .OrderBy(g => g.Key)
                .ToList();

            foreach (var yearGroup in pricesByYear)
            {
                var group = new PriceGroup(yearGroup.Key.ToString())
                {
                    new PriceItem { Price = yearGroup.First().Price, Date = yearGroup.First().Date }
                };

                foreach (var price in yearGroup.Skip(1))
                {
                    group.Add(new PriceItem { Price = price.Price, Date = price.Date });
                }

                GroupedPrices.Add(group);
            }
        }
    }

    public class PriceGroup : List<PriceItem>
    {
        public string Year { get; set; }

        public PriceGroup(string year)
        {
            Year = year;
        }
    }

    public class PriceItem
    {
        public double Price { get; set; }
        public DateTime Date { get; set; }
    }
}
