using MauiXamlBenchmark.Pages;

namespace MauiXamlBenchmark;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Register routes for navigation
        Routing.RegisterRoute(nameof(StaticXamlPage), typeof(StaticXamlPage));
        Routing.RegisterRoute(nameof(HeavyBindingPage), typeof(HeavyBindingPage));
        Routing.RegisterRoute(nameof(CollectionViewPage), typeof(CollectionViewPage));
        Routing.RegisterRoute(nameof(ResultsPage), typeof(ResultsPage));
    }
}
