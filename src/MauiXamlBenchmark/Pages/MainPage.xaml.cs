using MauiXamlBenchmark.Services;

namespace MauiXamlBenchmark.Pages;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

#if SOURCEGEN
        CompilationModeLabel.Text = "Mode: Source Generator (SourceGen)";
#else
        CompilationModeLabel.Text = "Mode: XamlC (Traditional)";
#endif

        DotNetVersionLabel.Text = $".NET {Environment.Version}  |  {DeviceInfo.Platform} {DeviceInfo.VersionString}";
    }

    private async void OnStaticXamlClicked(object sender, EventArgs e)
    {
        BenchmarkService.Instance.RecordNavigationStart(nameof(StaticXamlPage));
        await Shell.Current.GoToAsync(nameof(StaticXamlPage));
    }

    private async void OnHeavyBindingClicked(object sender, EventArgs e)
    {
        BenchmarkService.Instance.RecordNavigationStart(nameof(HeavyBindingPage));
        await Shell.Current.GoToAsync(nameof(HeavyBindingPage));
    }

    private async void OnCollectionViewClicked(object sender, EventArgs e)
    {
        BenchmarkService.Instance.RecordNavigationStart(nameof(CollectionViewPage));
        await Shell.Current.GoToAsync(nameof(CollectionViewPage));
    }

    private async void OnViewResultsClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ResultsPage));
    }

    private async void OnClearResultsClicked(object sender, EventArgs e)
    {
        BenchmarkService.Instance.ClearResults();
        await DisplayAlertAsync("Cleared", "All benchmark results have been cleared.", "OK");
    }
}
