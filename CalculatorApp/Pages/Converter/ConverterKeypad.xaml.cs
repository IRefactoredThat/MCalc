using CalculatorApp.Pages.Calculator.Buttons;
using Essentials.Numerics;

namespace CalculatorApp.Pages.Converter;

public partial class ConverterKeypad
{
    private const double DisabledOpacity = 0.3;

    public ConverterKeypad()
    {
        InitializeComponent();
        UpdateDigitStates(ActiveBase);
    }

    public static readonly BindableProperty ButtonSpacingProperty =
        BindableProperty.Create(
            nameof(ButtonSpacing),
            typeof(double),
            typeof(ConverterKeypad),
            propertyChanged: OnButtonSpacingChanged);

    public double ButtonSpacing
    {
        get => (double)GetValue(ButtonSpacingProperty);
        set => SetValue(ButtonSpacingProperty, value);
    }

    private static void OnButtonSpacingChanged(BindableObject bindable,
        object? oldValue, object? newValue)
    {
        if (bindable is not ConverterKeypad keypad ||
            newValue is not double spacing)
        {
            return;
        }

        keypad.Padding = new Thickness(spacing);
        keypad.ColumnSpacing = spacing;
        keypad.RowSpacing = spacing;
    }

    public static readonly BindableProperty ActiveBaseProperty =
        BindableProperty.Create(
            nameof(ActiveBase),
            typeof(NumeralSystem),
            typeof(ConverterKeypad),
            defaultValue: NumeralSystem.Decimal,
            propertyChanged: OnActiveBaseChanged);

    public NumeralSystem ActiveBase
    {
        get => (NumeralSystem)GetValue(ActiveBaseProperty);
        set => SetValue(ActiveBaseProperty, value);
    }

    private static void OnActiveBaseChanged(BindableObject bindable,
        object? oldValue, object? newValue)
    {
        if (bindable is not ConverterKeypad keypad ||
            newValue is not NumeralSystem numberBase)
        {
            return;
        }

        keypad.UpdateDigitStates(numberBase);
    }

    private void UpdateDigitStates(NumeralSystem numberBase)
    {
        var radix = NumeralSystemConverter.GetRadix(numberBase);

        UpdateDigitState(Digit0, 0, radix);
        UpdateDigitState(Digit1, 1, radix);
        UpdateDigitState(Digit2, 2, radix);
        UpdateDigitState(Digit3, 3, radix);
        UpdateDigitState(Digit4, 4, radix);
        UpdateDigitState(Digit5, 5, radix);
        UpdateDigitState(Digit6, 6, radix);
        UpdateDigitState(Digit7, 7, radix);
        UpdateDigitState(Digit8, 8, radix);
        UpdateDigitState(Digit9, 9, radix);
        UpdateDigitState(DigitA, 10, radix);
        UpdateDigitState(DigitB, 11, radix);
        UpdateDigitState(DigitC, 12, radix);
        UpdateDigitState(DigitD, 13, radix);
        UpdateDigitState(DigitE, 14, radix);
        UpdateDigitState(DigitF, 15, radix);

        var canToggleSign = numberBase is NumeralSystem.Decimal;
        SignButton.IsEnabled = canToggleSign;
        SignButton.Opacity = canToggleSign ? 1 : DisabledOpacity;
    }

    private static void UpdateDigitState(CalculatorButton button,
        int digit, int radix)
    {
        var isEnabled = digit < radix;
        button.IsEnabled = isEnabled;
        button.Opacity = isEnabled ? 1 : DisabledOpacity;
    }
}
