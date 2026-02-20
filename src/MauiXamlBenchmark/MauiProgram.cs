using Microsoft.Extensions.Logging;
using MauiXamlBenchmark.Pages;
using MauiXamlBenchmark.Services;

namespace MauiXamlBenchmark;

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

        // Register pages for dependency injection / navigation
        builder.Services.AddTransient<MainPage>();
        builder.Services.AddTransient<StaticXamlPage>();
        builder.Services.AddTransient<HeavyBindingPage>();
        builder.Services.AddTransient<CollectionViewPage>();
        builder.Services.AddTransient<ResultsPage>();

        // Register the singleton benchmark service
        builder.Services.AddSingleton(BenchmarkService.Instance);

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
