namespace MauiXamlBenchmark.Models;

public sealed class DataItem
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public double Value { get; set; }
    public bool IsActive { get; set; }
    public string Color { get; set; } = "#512BD4";
}
