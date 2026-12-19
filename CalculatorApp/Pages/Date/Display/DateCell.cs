using CalculatorApp.Pages.Date.Fields;
using CalculatorApp.PlatformShared.Visuals.TextButton;

namespace CalculatorApp.Pages.Date.Display;

/// <summary>
/// A part of a date or an amount of the period. The checked cell is the one the keypad types
/// into.
/// </summary>
public class DateCell : TextButton
{
    public DateCell() => UpdateField();

    public override bool IsSizedByText => false;

    public static readonly BindableProperty FieldProperty =
        BindableProperty.Create(
            nameof(Field),
            typeof(DateField),
            typeof(DateCell),
            defaultValue: DateField.StartYear,
            propertyChanged: OnFieldChanged);

    public DateField Field
    {
        get => (DateField)GetValue(FieldProperty);
        set => SetValue(FieldProperty, value);
    }

    private static void OnFieldChanged(BindableObject bindable,
        object oldValue, object newValue) => ((DateCell)bindable).UpdateField();

    public static readonly BindableProperty SelectedFieldProperty =
        BindableProperty.Create(
            nameof(SelectedField),
            typeof(DateField),
            typeof(DateCell),
            defaultValue: DateField.StartYear,
            propertyChanged: OnSelectedFieldChanged);

    public DateField SelectedField
    {
        get => (DateField)GetValue(SelectedFieldProperty);
        set => SetValue(SelectedFieldProperty, value);
    }

    private static void OnSelectedFieldChanged(BindableObject bindable,
        object oldValue, object newValue) => ((DateCell)bindable).UpdateField();

    private void UpdateField()
    {
        CommandParameter = Field;
        IsChecked = Field == SelectedField;
    }
}
