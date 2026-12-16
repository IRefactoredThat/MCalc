using CalculatorApp.Pages.Shared.Input;
using CalculatorApp.PlatformShared.Visuals.ContentButton;
using Essentials.Numerics;

namespace CalculatorApp.Pages.Converter;

public partial class ConverterDisplay
{
    private ConverterPageViewModel? _viewModel;

    public ConverterDisplay()
    {
        InitializeComponent();
        Loaded += OnLoaded;
        HexadecimalValueInput.Focused += OnHexadecimalFocused;
        DecimalValueInput.Focused += OnDecimalFocused;
        OctalValueInput.Focused += OnOctalFocused;
        BinaryValueInput.Focused += OnBinaryFocused;
    }

    private void OnLoaded(object? sender, EventArgs e)
    {
        var input = ActiveBase switch
        {
            NumeralSystem.Binary => BinaryValueInput,
            NumeralSystem.Octal => OctalValueInput,
            NumeralSystem.Decimal => DecimalValueInput,
            NumeralSystem.Hexadecimal => HexadecimalValueInput,
            _ => throw new ArgumentException("Invalid active base", nameof(ActiveBase))
        };

        input.Focus();
    }

    public static readonly BindableProperty ActiveBaseProperty =
        BindableProperty.Create(
            nameof(ActiveBase),
            typeof(NumeralSystem),
            typeof(ConverterDisplay),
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
        if (bindable is not ConverterDisplay display ||
            newValue is not NumeralSystem numberBase)
        {
            return;
        }

        display.UpdateSelection(numberBase);
    }

    protected override void OnBindingContextChanged()
    {
        base.OnBindingContextChanged();
        _viewModel = (ConverterPageViewModel)BindingContext;
        UpdateSelection(_viewModel.ActiveBase);
    }

    private void OnHexadecimalClicked(object? sender, EventArgs e) =>
        HexadecimalValueInput.Focus();

    private void OnDecimalClicked(object? sender, EventArgs e) =>
        DecimalValueInput.Focus();

    private void OnOctalClicked(object? sender, EventArgs e) =>
        OctalValueInput.Focus();

    private void OnBinaryClicked(object? sender, EventArgs e) =>
        BinaryValueInput.Focus();

    private void OnHexadecimalFocused(object? sender, FocusEventArgs e) =>
        SelectBase(NumeralSystem.Hexadecimal, HexadecimalValueInput);

    private void OnDecimalFocused(object? sender, FocusEventArgs e) =>
        SelectBase(NumeralSystem.Decimal, DecimalValueInput);

    private void OnOctalFocused(object? sender, FocusEventArgs e) =>
        SelectBase(NumeralSystem.Octal, OctalValueInput);

    private void OnBinaryFocused(object? sender, FocusEventArgs e) =>
        SelectBase(NumeralSystem.Binary, BinaryValueInput);

    private void SelectBase(NumeralSystem numberBase, CalculatorInput input)
    {
        _viewModel?.SelectBase(numberBase, input.CursorPosition);
        ActiveBase = numberBase;
    }

    private void UpdateSelection(NumeralSystem numberBase)
    {
        SetSelectedState(HexadecimalRow, HexadecimalValueInput,
            Binding.Create(static (ConverterPageViewModel viewModel) => viewModel.Hexadecimal,
                BindingMode.OneWay),
            numberBase is NumeralSystem.Hexadecimal);
        SetSelectedState(DecimalRow, DecimalValueInput,
            Binding.Create(static (ConverterPageViewModel viewModel) => viewModel.Decimal,
                BindingMode.OneWay),
            numberBase is NumeralSystem.Decimal);
        SetSelectedState(OctalRow, OctalValueInput,
            Binding.Create(static (ConverterPageViewModel viewModel) => viewModel.Octal,
                BindingMode.OneWay),
            numberBase is NumeralSystem.Octal);
        SetSelectedState(BinaryRow, BinaryValueInput,
            Binding.Create(static (ConverterPageViewModel viewModel) => viewModel.Binary,
                BindingMode.OneWay),
            numberBase is NumeralSystem.Binary);
    }

    private void SetSelectedState(ContentButton row, CalculatorInput valueInput,
        BindingBase displayBinding, bool isSelected)
    {
        row.IsChecked = isSelected;

        // Replacing a TwoWay binding with a OneWay binding leaves the old binding, which makes every
        // entry mirror InputText. Remove it explicitly.
        valueInput.RemoveBinding(Entry.TextProperty);

        if (isSelected)
        {
            valueInput.SetBinding(Entry.TextProperty,
                static (ConverterPageViewModel viewModel) => viewModel.InputText,
                BindingMode.TwoWay);
            valueInput.SetBinding(Entry.CursorPositionProperty,
                static (ConverterPageViewModel viewModel) => viewModel.CursorPosition,
                BindingMode.TwoWay);
            valueInput.NormalizePosition = _viewModel?.NormalizePosition;
        }
        else
        {
            valueInput.SetBinding(Entry.TextProperty, displayBinding);
            valueInput.RemoveBinding(Entry.CursorPositionProperty);
            valueInput.NormalizePosition = null;
        }
    }
}
