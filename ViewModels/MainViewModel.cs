using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PolishPriceHistory.Models;
using PolishPriceHistory.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Linq;

namespace PolishPriceHistory.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly PricesProvider _pricesProvider;

        [ObservableProperty]
        private string _searchText = string.Empty;

        public ObservableCollection<Product> FilteredProducts { get; }

        public MainViewModel(PricesProvider pricesProvider)
        {
            _pricesProvider = pricesProvider;
            FilteredProducts = new ObservableCollection<Product>(pricesProvider.Products);
        }

        partial void OnSearchTextChanged(string value)
        {
            FilterProducts(value);
        }

        private void FilterProducts(string searchText)
        {
            FilteredProducts.Clear();

            var filtered = string.IsNullOrWhiteSpace(searchText)
                ? _pricesProvider.Products
                : _pricesProvider.Products.Where(p => 
                    p.Name.Contains(searchText, StringComparison.OrdinalIgnoreCase)).ToList();

            foreach (var product in filtered)
            {
                FilteredProducts.Add(product);
            }
        }

        [RelayCommand]
        public async Task SelectProduct(Product product)
        {
            if (product == null)
                return;

            await Shell.Current.GoToAsync($"productdetails?id={Uri.EscapeDataString(product.Name)}");
        }
    }
}
