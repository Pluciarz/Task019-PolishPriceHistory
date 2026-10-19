using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using PolishPriceHistory.Services;
using PolishPriceHistory.ViewModels;
using PolishPriceHistory.Views;

namespace PolishPriceHistory
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            builder.Services.AddSingleton<PricesProvider>();
            builder.Services.AddSingleton<MainViewModel>();
            builder.Services.AddTransient<ProductDetailsViewModel>();
            builder.Services.AddSingleton<StatisticsViewModel>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
