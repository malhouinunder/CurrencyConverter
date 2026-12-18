
using CurrencyConverter.App.Services;
using CurrencyConverter.App.Views;
using CurrencyConverter.Core.Interfaces;
using CurrencyConverter.Core.ViewModels;
using Microsoft.Extensions.Logging;

namespace CurrencyConverter.App;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        builder.Services.AddSingleton<HttpClient>(sp =>
        {
            return new HttpClient
            {
                BaseAddress = new Uri("http://127.0.0.1:5070/")
            };
        });

        builder.Services.AddSingleton<ICurrencyRatesService, CurrencyApiService>();

        builder.Services.AddSingleton<ConverterViewModel>();

        builder.Services.AddSingleton<MainPage>();

        builder.Services.AddSingleton<ApiProcessService>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
