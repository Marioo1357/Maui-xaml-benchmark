using MauiXamlBenchmark.Models;
using MauiXamlBenchmark.Services;

namespace MauiXamlBenchmark.Pages;

public partial class ResultsPage : ContentPage
{
    public ResultsPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        PopulateResults();
    }

    private void PopulateResults()
    {
        var results = BenchmarkService.Instance.GetResults();

#if SOURCEGEN
        ModeLabel.Text = "Compilation Mode: Source Generator (SourceGen)";
#else
        ModeLabel.Text = "Compilation Mode: XamlC (Traditional)";
#endif
        CountLabel.Text = $"Total measurements: {results.Count}";

        ResultsContainer.Children.Clear();

        if (results.Count == 0)
        {
            ResultsContainer.Children.Add(new Label
            {
                Text = "No results yet. Navigate to benchmark pages first.",
                TextColor = Colors.Gray,
                HorizontalOptions = LayoutOptions.Center,
                Margin = new Thickness(0, 32),
            });
            return;
        }

        foreach (var result in results)
        {
            ResultsContainer.Children.Add(BuildResultCard(result));
        }
    }

    private static View BuildResultCard(BenchmarkResult result)
    {
        var border = new Border
        {
            Padding = new Thickness(12),
            StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = new CornerRadius(8) },
            Stroke = Application.Current?.Resources["Primary"] as Color ?? Colors.Purple,
        };

        var stack = new VerticalStackLayout { Spacing = 4 };

        stack.Children.Add(new Label
        {
            Text = result.PageName,
            FontAttributes = FontAttributes.Bold,
            FontSize = 15,
        });

        stack.Children.Add(new Label
        {
            Text = $"Mode: {result.CompilationMode}  |  {result.Timestamp:HH:mm:ss}",
            FontSize = 11,
            TextColor = Colors.Gray,
        });

        stack.Children.Add(BuildMetricRow(
            "Nav → InitializeComponent",
            result.NavigationToInitializeComponent));

        stack.Children.Add(BuildMetricRow(
            "InitializeComponent duration",
            result.InitializeComponentDuration));

        stack.Children.Add(BuildMetricRow(
            "Nav → Appearing",
            result.NavigationToAppearing));

        stack.Children.Add(BuildMetricRow(
            "Nav → Loaded",
            result.NavigationToLoaded));

        border.Content = stack;
        return border;
    }

    private static View BuildMetricRow(string label, long ms)
    {
        string value = ms < 0 ? "n/a" : $"{ms} ms";
        return new Grid
        {
            ColumnDefinitions = [new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto)],
            Children =
            {
                new Label { Text = label, FontSize = 12, TextColor = Colors.DimGray },
                new Label
                {
                    Text = value,
                    FontSize = 12,
                    FontAttributes = FontAttributes.Bold,
                    HorizontalOptions = LayoutOptions.End,
                    TextColor = ms > 500 ? Colors.OrangeRed : Colors.ForestGreen,
                }.WithColumn(1),
            },
        };
    }
}

// Small helper to set Grid.Column without inline syntax
file static class ViewExtensions
{
    public static T WithColumn<T>(this T view, int column) where T : View
    {
        Grid.SetColumn(view, column);
        return view;
    }
}
