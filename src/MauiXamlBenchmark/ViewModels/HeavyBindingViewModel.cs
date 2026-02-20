using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace MauiXamlBenchmark.ViewModels;

/// <summary>
/// ViewModel with 55+ properties exercising compiled bindings on HeavyBindingPage.
/// </summary>
public sealed class HeavyBindingViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    // --- String properties (18) ---
    private string _title = "Heavy Binding Demo";
    public string Title { get => _title; set { _title = value; OnPropertyChanged(); } }

    private string _subtitle = "Testing compiled bindings";
    public string Subtitle { get => _subtitle; set { _subtitle = value; OnPropertyChanged(); } }

    private string _field1 = "Field 1 Value";
    public string Field1 { get => _field1; set { _field1 = value; OnPropertyChanged(); } }

    private string _field2 = "Field 2 Value";
    public string Field2 { get => _field2; set { _field2 = value; OnPropertyChanged(); } }

    private string _field3 = "Field 3 Value";
    public string Field3 { get => _field3; set { _field3 = value; OnPropertyChanged(); } }

    private string _field4 = "Field 4 Value";
    public string Field4 { get => _field4; set { _field4 = value; OnPropertyChanged(); } }

    private string _field5 = "Field 5 Value";
    public string Field5 { get => _field5; set { _field5 = value; OnPropertyChanged(); } }

    private string _field6 = "Field 6 Value";
    public string Field6 { get => _field6; set { _field6 = value; OnPropertyChanged(); } }

    private string _field7 = "Field 7 Value";
    public string Field7 { get => _field7; set { _field7 = value; OnPropertyChanged(); } }

    private string _field8 = "Field 8 Value";
    public string Field8 { get => _field8; set { _field8 = value; OnPropertyChanged(); } }

    private string _field9 = "Field 9 Value";
    public string Field9 { get => _field9; set { _field9 = value; OnPropertyChanged(); } }

    private string _field10 = "Field 10 Value";
    public string Field10 { get => _field10; set { _field10 = value; OnPropertyChanged(); } }

    private string _field11 = "Field 11 Value";
    public string Field11 { get => _field11; set { _field11 = value; OnPropertyChanged(); } }

    private string _field12 = "Field 12 Value";
    public string Field12 { get => _field12; set { _field12 = value; OnPropertyChanged(); } }

    private string _field13 = "Field 13 Value";
    public string Field13 { get => _field13; set { _field13 = value; OnPropertyChanged(); } }

    private string _field14 = "Field 14 Value";
    public string Field14 { get => _field14; set { _field14 = value; OnPropertyChanged(); } }

    private string _field15 = "Field 15 Value";
    public string Field15 { get => _field15; set { _field15 = value; OnPropertyChanged(); } }

    private string _field16 = "Field 16 Value";
    public string Field16 { get => _field16; set { _field16 = value; OnPropertyChanged(); } }

    private string _field17 = "Field 17 Value";
    public string Field17 { get => _field17; set { _field17 = value; OnPropertyChanged(); } }

    private string _field18 = "Field 18 Value";
    public string Field18 { get => _field18; set { _field18 = value; OnPropertyChanged(); } }

    // --- Integer properties (10) ---
    private int _count1 = 100;
    public int Count1 { get => _count1; set { _count1 = value; OnPropertyChanged(); } }

    private int _count2 = 200;
    public int Count2 { get => _count2; set { _count2 = value; OnPropertyChanged(); } }

    private int _count3 = 300;
    public int Count3 { get => _count3; set { _count3 = value; OnPropertyChanged(); } }

    private int _count4 = 400;
    public int Count4 { get => _count4; set { _count4 = value; OnPropertyChanged(); } }

    private int _count5 = 500;
    public int Count5 { get => _count5; set { _count5 = value; OnPropertyChanged(); } }

    private int _count6 = 600;
    public int Count6 { get => _count6; set { _count6 = value; OnPropertyChanged(); } }

    private int _count7 = 700;
    public int Count7 { get => _count7; set { _count7 = value; OnPropertyChanged(); } }

    private int _count8 = 800;
    public int Count8 { get => _count8; set { _count8 = value; OnPropertyChanged(); } }

    private int _count9 = 900;
    public int Count9 { get => _count9; set { _count9 = value; OnPropertyChanged(); } }

    private int _count10 = 1000;
    public int Count10 { get => _count10; set { _count10 = value; OnPropertyChanged(); } }

    // --- Double properties (10) ---
    private double _progress1 = 0.1;
    public double Progress1 { get => _progress1; set { _progress1 = value; OnPropertyChanged(); } }

    private double _progress2 = 0.2;
    public double Progress2 { get => _progress2; set { _progress2 = value; OnPropertyChanged(); } }

    private double _progress3 = 0.3;
    public double Progress3 { get => _progress3; set { _progress3 = value; OnPropertyChanged(); } }

    private double _progress4 = 0.4;
    public double Progress4 { get => _progress4; set { _progress4 = value; OnPropertyChanged(); } }

    private double _progress5 = 0.5;
    public double Progress5 { get => _progress5; set { _progress5 = value; OnPropertyChanged(); } }

    private double _progress6 = 0.6;
    public double Progress6 { get => _progress6; set { _progress6 = value; OnPropertyChanged(); } }

    private double _progress7 = 0.7;
    public double Progress7 { get => _progress7; set { _progress7 = value; OnPropertyChanged(); } }

    private double _progress8 = 0.8;
    public double Progress8 { get => _progress8; set { _progress8 = value; OnPropertyChanged(); } }

    private double _progress9 = 0.9;
    public double Progress9 { get => _progress9; set { _progress9 = value; OnPropertyChanged(); } }

    private double _progress10 = 1.0;
    public double Progress10 { get => _progress10; set { _progress10 = value; OnPropertyChanged(); } }

    // --- Bool properties (10) ---
    private bool _flag1 = true;
    public bool Flag1 { get => _flag1; set { _flag1 = value; OnPropertyChanged(); } }

    private bool _flag2 = false;
    public bool Flag2 { get => _flag2; set { _flag2 = value; OnPropertyChanged(); } }

    private bool _flag3 = true;
    public bool Flag3 { get => _flag3; set { _flag3 = value; OnPropertyChanged(); } }

    private bool _flag4 = false;
    public bool Flag4 { get => _flag4; set { _flag4 = value; OnPropertyChanged(); } }

    private bool _flag5 = true;
    public bool Flag5 { get => _flag5; set { _flag5 = value; OnPropertyChanged(); } }

    private bool _flag6 = false;
    public bool Flag6 { get => _flag6; set { _flag6 = value; OnPropertyChanged(); } }

    private bool _flag7 = true;
    public bool Flag7 { get => _flag7; set { _flag7 = value; OnPropertyChanged(); } }

    private bool _flag8 = false;
    public bool Flag8 { get => _flag8; set { _flag8 = value; OnPropertyChanged(); } }

    private bool _flag9 = true;
    public bool Flag9 { get => _flag9; set { _flag9 = value; OnPropertyChanged(); } }

    private bool _flag10 = false;
    public bool Flag10 { get => _flag10; set { _flag10 = value; OnPropertyChanged(); } }

    // --- DateTime properties (5) ---
    private DateTime _date1 = DateTime.Today;
    public DateTime Date1 { get => _date1; set { _date1 = value; OnPropertyChanged(); } }

    private DateTime _date2 = DateTime.Today.AddDays(1);
    public DateTime Date2 { get => _date2; set { _date2 = value; OnPropertyChanged(); } }

    private DateTime _date3 = DateTime.Today.AddDays(2);
    public DateTime Date3 { get => _date3; set { _date3 = value; OnPropertyChanged(); } }

    private DateTime _date4 = DateTime.Today.AddDays(3);
    public DateTime Date4 { get => _date4; set { _date4 = value; OnPropertyChanged(); } }

    private DateTime _date5 = DateTime.Today.AddDays(4);
    public DateTime Date5 { get => _date5; set { _date5 = value; OnPropertyChanged(); } }

    // Computed summary
    public string Summary => $"Counts: {Count1}-{Count10} | Flags: {Flag1},{Flag5},{Flag10}";
}
