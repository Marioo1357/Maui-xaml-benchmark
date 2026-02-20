# Maui-xaml-benchmark

A **.NET 10 MAUI** benchmarking app that measures XAML rendering performance across compilation modes and page types.

## Benchmark Pages

| Page | Description |
|------|-------------|
| **Static XAML Page** | ScrollView with **200 static elements** (Labels, Entries, BoxViews, Buttons, ProgressBars, Sliders, Switches, CheckBoxes, DatePickers, TimePickers) — no bindings |
| **Heavy Binding Page** | **55+ compiled bindings** (`x:DataType`) across strings, integers, doubles, booleans, and dates |
| **CollectionView Page** | `CollectionView` with **100 items**, compiled `DataTemplate` bindings, single-selection detail panel |
| **Results Page** | Displays all collected timing measurements with colour-coded slow metrics |

## Timing Measurements

Each benchmark page records four timing points (using `Environment.TickCount64`):

| Metric | Description |
|--------|-------------|
| **Nav → InitializeComponent** | From navigation button press to the first line of the page constructor |
| **InitializeComponent duration** | Time spent inside `InitializeComponent()` itself |
| **Nav → Appearing** | From navigation button press to `OnAppearing` |
| **Nav → Loaded** | From navigation button press to the `Loaded` event (final render) |

## Compilation Modes

Build with one of the four project configurations to switch between **XamlC** (traditional IL-injection) and **SourceGen** (C# source-generator backend):

| Configuration | Mode | Defines |
|---------------|------|---------|
| `Debug-XamlC` | XamlC | `DEBUG;TRACE;XAMLC` |
| `Release-XamlC` | XamlC | `TRACE;XAMLC` |
| `Debug-SourceGen` | Source Generator | `DEBUG;TRACE;SOURCEGEN` |
| `Release-SourceGen` | Source Generator | `TRACE;SOURCEGEN` |

### Build Commands

```bash
# Android – XamlC
dotnet build src/MauiXamlBenchmark -f net10.0-android -c Release-XamlC

# Android – SourceGen
dotnet build src/MauiXamlBenchmark -f net10.0-android -c Release-SourceGen

# iOS
dotnet build src/MauiXamlBenchmark -f net10.0-ios -c Release-XamlC

# Windows
dotnet build src/MauiXamlBenchmark -f net10.0-windows10.0.19041.0 -c Release-XamlC
```

## NativeAOT Compatibility

The project is configured for NativeAOT publishing:

- `<PublishAot>true</PublishAot>` — enables ahead-of-time compilation
- `<EnableTrimAnalyzer>true</EnableTrimAnalyzer>` — surfaces trimming warnings at build time
- All bindings use `x:DataType` — no reflection required at runtime
- `TrimmerRoots.xml` — ILLink descriptor to preserve the assembly

### Publish for NativeAOT (Android example)

```bash
dotnet publish src/MauiXamlBenchmark -f net10.0-android -c Release-XamlC
```

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- MAUI workloads installed:

```bash
dotnet workload install maui
```

## Project Structure

```
src/MauiXamlBenchmark/
├── Pages/
│   ├── MainPage          – Navigation hub, shows compilation mode
│   ├── StaticXamlPage    – 200 static XAML elements in ScrollView
│   ├── HeavyBindingPage  – 55+ compiled bindings
│   ├── CollectionViewPage– CollectionView with 100 items
│   └── ResultsPage       – Timing results display
├── ViewModels/
│   ├── HeavyBindingViewModel – 55+ INotifyPropertyChanged properties
│   └── CollectionViewModel   – 100-item ObservableCollection
├── Models/
│   ├── DataItem          – CollectionView row model
│   └── BenchmarkResult   – Timing result record
├── Services/
│   └── BenchmarkService  – Singleton timing recorder
└── Resources/
    └── Styles/           – Colors.xaml, Styles.xaml
```