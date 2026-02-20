using MauiXamlBenchmark.Services;
using MauiXamlBenchmark.ViewModels;

namespace MauiXamlBenchmark.Pages;

public partial class HeavyBindingPage : ContentPage
{
    private readonly HeavyBindingViewModel _viewModel;

    public HeavyBindingPage()
    {
        BenchmarkService.Instance.RecordBeforeInitializeComponent(nameof(HeavyBindingPage));
        InitializeComponent();
        BenchmarkService.Instance.RecordAfterInitializeComponent(nameof(HeavyBindingPage));

        _viewModel = new HeavyBindingViewModel();
        BindingContext = _viewModel;

        Loaded += OnLoaded;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        BenchmarkService.Instance.RecordAppearing(nameof(HeavyBindingPage));
    }

    private void OnLoaded(object? sender, EventArgs e)
    {
        BenchmarkService.Instance.RecordLoaded(nameof(HeavyBindingPage));
    }
}
