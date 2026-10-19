using PolishPriceHistory.ViewModels;

namespace PolishPriceHistory.Views;

public partial class ProductDetailsPage : ContentPage
{
	public ProductDetailsPage(ProductDetailsViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}
}