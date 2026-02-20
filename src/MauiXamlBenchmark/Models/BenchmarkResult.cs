namespace MauiXamlBenchmark.Models;

public sealed class BenchmarkResult
{
    public required string PageName { get; init; }

    /// <summary>Time in ms from navigation button press to before InitializeComponent.</summary>
    public long NavigationToInitializeComponent { get; init; }

    /// <summary>Time in ms spent inside InitializeComponent (end - start).</summary>
    public long InitializeComponentDuration { get; init; }

    /// <summary>Time in ms from navigation button press to OnAppearing.</summary>
    public long NavigationToAppearing { get; init; }

    /// <summary>Time in ms from navigation button press to Loaded event.</summary>
    public long NavigationToLoaded { get; init; }

    /// <summary>"XamlC" or "SourceGen"</summary>
    public required string CompilationMode { get; init; }

    public DateTime Timestamp { get; init; } = DateTime.UtcNow;
}
