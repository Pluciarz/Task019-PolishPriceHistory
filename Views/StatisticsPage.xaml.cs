using PolishPriceHistory.ViewModels;

namespace PolishPriceHistory.Views;

public partial class StatisticsPage : ContentPage
{
	public StatisticsPage(StatisticsViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}
}