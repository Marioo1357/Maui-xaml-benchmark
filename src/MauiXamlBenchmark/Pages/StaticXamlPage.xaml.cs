using MauiXamlBenchmark.Services;

namespace MauiXamlBenchmark.Pages;

public partial class StaticXamlPage : ContentPage
{
    public StaticXamlPage()
    {
        BenchmarkService.Instance.RecordBeforeInitializeComponent(nameof(StaticXamlPage));
        InitializeComponent();
        BenchmarkService.Instance.RecordAfterInitializeComponent(nameof(StaticXamlPage));

        Loaded += OnLoaded;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        BenchmarkService.Instance.RecordAppearing(nameof(StaticXamlPage));
    }

    private void OnLoaded(object? sender, EventArgs e)
    {
        BenchmarkService.Instance.RecordLoaded(nameof(StaticXamlPage));
    }
}
