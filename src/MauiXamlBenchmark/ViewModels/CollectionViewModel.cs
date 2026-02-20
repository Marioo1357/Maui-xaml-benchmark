using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using MauiXamlBenchmark.Models;

namespace MauiXamlBenchmark.ViewModels;

public sealed class CollectionViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    public ObservableCollection<DataItem> Items { get; } = GenerateItems();

    private DataItem? _selectedItem;
    public DataItem? SelectedItem
    {
        get => _selectedItem;
        set
        {
            _selectedItem = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(SelectedName));
            OnPropertyChanged(nameof(SelectedDescription));
            OnPropertyChanged(nameof(HasSelection));
        }
    }

    public string SelectedName => _selectedItem?.Name ?? "(none)";
    public string SelectedDescription => _selectedItem?.Description ?? "Select an item above";
    public bool HasSelection => _selectedItem is not null;

    private static ObservableCollection<DataItem> GenerateItems()
    {
        string[] colors =
        [
            "#512BD4", "#FF6B6B", "#4ECDC4", "#45B7D1", "#96CEB4",
            "#FFEAA7", "#DDA0DD", "#98D8C8", "#F7DC6F", "#BB8FCE"
        ];

        var items = new ObservableCollection<DataItem>();
        for (int i = 1; i <= 100; i++)
        {
            items.Add(new DataItem
            {
                Id = i,
                Name = $"Item {i:D3}",
                Description = $"This is the description for item number {i}. It contains some extra text to fill space.",
                Value = Math.Round(i * 1.5, 2),
                IsActive = i % 2 == 0,
                Color = colors[(i - 1) % colors.Length],
            });
        }
        return items;
    }
}
