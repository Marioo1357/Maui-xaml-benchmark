using MauiXamlBenchmark.Models;

namespace MauiXamlBenchmark.Services;

/// <summary>
/// Singleton service that records navigation-to-render timings for benchmark pages.
/// All timing uses <see cref="Environment.TickCount64"/> (milliseconds).
/// </summary>
public sealed class BenchmarkService
{
    public static BenchmarkService Instance { get; } = new();

    private BenchmarkService() { }

    // Per-page state stored between RecordNavigationStart and RecordLoaded
    private readonly Dictionary<string, long> _navStart = new();
    private readonly Dictionary<string, long> _initStart = new();
    private readonly Dictionary<string, long> _initEnd = new();
    private readonly Dictionary<string, long> _appearingTime = new();

    private readonly List<BenchmarkResult> _results = new();
    private readonly object _lock = new();

#if SOURCEGEN
    private const string Mode = "SourceGen";
#else
    private const string Mode = "XamlC";
#endif

    /// <summary>Call this immediately before triggering navigation (e.g., button click handler).</summary>
    public void RecordNavigationStart(string pageName)
    {
        lock (_lock)
            _navStart[pageName] = Environment.TickCount64;
    }

    /// <summary>Call this as the very first line inside the page constructor, before InitializeComponent.</summary>
    public void RecordBeforeInitializeComponent(string pageName)
    {
        lock (_lock)
            _initStart[pageName] = Environment.TickCount64;
    }

    /// <summary>Call this immediately after InitializeComponent returns.</summary>
    public void RecordAfterInitializeComponent(string pageName)
    {
        lock (_lock)
            _initEnd[pageName] = Environment.TickCount64;
    }

    /// <summary>Call this from OnAppearing.</summary>
    public void RecordAppearing(string pageName)
    {
        lock (_lock)
            _appearingTime[pageName] = Environment.TickCount64;
    }

    /// <summary>Call this from the Loaded event handler — this completes the result.</summary>
    public void RecordLoaded(string pageName)
    {
        long loadedTime = Environment.TickCount64;

        lock (_lock)
        {
            if (!_navStart.TryGetValue(pageName, out long navStart))
                return; // navigation start was never recorded — skip

            _initStart.TryGetValue(pageName, out long initStart);
            _initEnd.TryGetValue(pageName, out long initEnd);
            _appearingTime.TryGetValue(pageName, out long appearingTime);

            var result = new BenchmarkResult
            {
                PageName = pageName,
                CompilationMode = Mode,
                NavigationToInitializeComponent = initStart > 0 ? initStart - navStart : -1,
                InitializeComponentDuration = initEnd > 0 && initStart > 0 ? initEnd - initStart : -1,
                NavigationToAppearing = appearingTime > 0 ? appearingTime - navStart : -1,
                NavigationToLoaded = loadedTime - navStart,
            };

            _results.Add(result);

            // Clean up transient state
            _navStart.Remove(pageName);
            _initStart.Remove(pageName);
            _initEnd.Remove(pageName);
            _appearingTime.Remove(pageName);
        }
    }

    public IReadOnlyList<BenchmarkResult> GetResults()
    {
        lock (_lock)
            return _results.AsReadOnly();
    }

    public void ClearResults()
    {
        lock (_lock)
            _results.Clear();
    }
}
