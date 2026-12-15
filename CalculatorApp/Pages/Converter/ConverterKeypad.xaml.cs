using CalculatorApp.Pages.Shared.Buttons;
using Essentials.Numerics;

namespace CalculatorApp.Pages.Converter;

public partial class ConverterKeypad
{
    public ConverterKeypad()
    {
        InitializeComponent();
        UpdateDigitStates(ActiveBase);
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
        object? oldValue, object? newValue) =>
        ((ConverterKeypad)bindable).UpdateDigitStates((NumeralSystem)newValue!);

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

        SignButton.IsEnabled = numberBase is NumeralSystem.Decimal;
    }

    private static void UpdateDigitState(CalculatorButton button, int digit, int radix) =>
        button.IsEnabled = digit < radix;
}
