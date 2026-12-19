using Essentials.Dates;

namespace CalculatorApp.Pages.Settings.Date;

/// <summary>
/// A setting with a check box for each date unit, of which at least one stays checked.
/// </summary>
public partial class DateUnitsSetting
{
    private const int RowCount = 3;

    private static readonly DateUnits[] Units =
    [
        DateUnits.Years,
        DateUnits.Months,
        DateUnits.Weeks,
        DateUnits.Days,
        DateUnits.Hours,
        DateUnits.Minutes,
    ];

    public DateUnitsSetting()
    {
        InitializeComponent();
        BindableLayout.SetItemsSource(Options, Units);

        for (var i = 0; i < Units.Length; i++)
        {
            Options.SetRow(Options[i], i % RowCount);
            Options.SetColumn(Options[i], i / RowCount);
        }
    }

    public static readonly BindableProperty SelectedUnitsProperty =
        BindableProperty.Create(
            nameof(SelectedUnits),
            typeof(DateUnits),
            typeof(DateUnitsSetting),
            defaultValue: DateUnits.None,
            defaultBindingMode: BindingMode.TwoWay,
            propertyChanged: OnSelectedUnitsChanged);

    public DateUnits SelectedUnits
    {
        get => (DateUnits)GetValue(SelectedUnitsProperty);
        set => SetValue(SelectedUnitsProperty, value);
    }

    private static void OnSelectedUnitsChanged(BindableObject bindable,
        object oldValue, object newValue) => ((DateUnitsSetting)bindable).SyncOptionStates();

    private void SyncOptionStates()
    {
        foreach (var checkBox in GetCheckBoxes())
        {
            if (checkBox.BindingContext is DateUnits unit)
            {
                checkBox.IsChecked = SelectedUnits.HasFlag(unit);
                checkBox.IsEnabled = SelectedUnits != unit;
            }
        }
    }

    private IEnumerable<CheckBox> GetCheckBoxes() =>
        Options.Children.OfType<Grid>().SelectMany(option => option.Children.OfType<CheckBox>());

    private void OnCheckedChanged(object? sender, CheckedChangedEventArgs e)
    {
        if (sender is BindableObject { BindingContext: DateUnits unit })
        {
            // Select or deselect bit
            SelectedUnits = e.Value ? SelectedUnits | unit : SelectedUnits & ~unit;
        }
    }

    private void OnTapped(object? sender, TappedEventArgs e)
    {
        if (sender is BindableObject { BindingContext: DateUnits unit } && SelectedUnits != unit)
        {
            // Flip bit
            SelectedUnits ^= unit;
        }
    }

    public static readonly BindableProperty IconProperty =
        BindableProperty.Create(
            nameof(Icon),
            typeof(string),
            typeof(DateUnitsSetting));

    public string Icon
    {
        get => (string)GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    public static readonly BindableProperty NameProperty =
        BindableProperty.Create(
            nameof(Name),
            typeof(string),
            typeof(DateUnitsSetting));

    public string Name
    {
        get => (string)GetValue(NameProperty);
        set => SetValue(NameProperty, value);
    }

    public static readonly BindableProperty DescriptionProperty =
        BindableProperty.Create(
            nameof(Description),
            typeof(string),
            typeof(DateUnitsSetting));

    public string Description
    {
        get => (string)GetValue(DescriptionProperty);
        set => SetValue(DescriptionProperty, value);
    }
}
