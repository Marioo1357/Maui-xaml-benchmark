using MauiXamlBenchmark.Services;
using MauiXamlBenchmark.ViewModels;

namespace MauiXamlBenchmark.Pages;

public partial class CollectionViewPage : ContentPage
{
    private readonly CollectionViewModel _viewModel;

    public CollectionViewPage()
    {
        BenchmarkService.Instance.RecordBeforeInitializeComponent(nameof(CollectionViewPage));
        InitializeComponent();
        BenchmarkService.Instance.RecordAfterInitializeComponent(nameof(CollectionViewPage));

        _viewModel = new CollectionViewModel();
        BindingContext = _viewModel;

        Loaded += OnLoaded;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        BenchmarkService.Instance.RecordAppearing(nameof(CollectionViewPage));
    }

    private void OnLoaded(object? sender, EventArgs e)
    {
        BenchmarkService.Instance.RecordLoaded(nameof(CollectionViewPage));
    }
}
