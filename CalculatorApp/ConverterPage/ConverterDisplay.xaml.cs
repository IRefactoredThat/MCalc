using CalculatorApp.CalculatorPage.Input;
using CalculatorApp.SharedElements.ContentButton;
using Essentials.Numerics;

namespace CalculatorApp.ConverterPage;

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
        UpdateSelection(ActiveBase);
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
        _viewModel = BindingContext as ConverterPageViewModel;
        UpdateSelection(ActiveBase);
    }

    private void OnLoaded(object? sender, EventArgs e)
    {
        FocusActiveInput(ActiveBase);
    }

    private void OnHexadecimalFocused(object? sender, FocusEventArgs e) =>
        SelectBaseFromFocus(NumeralSystem.Hexadecimal, HexadecimalValueInput);

    private void OnDecimalFocused(object? sender, FocusEventArgs e) =>
        SelectBaseFromFocus(NumeralSystem.Decimal, DecimalValueInput);

    private void OnOctalFocused(object? sender, FocusEventArgs e) =>
        SelectBaseFromFocus(NumeralSystem.Octal, OctalValueInput);

    private void OnBinaryFocused(object? sender, FocusEventArgs e) =>
        SelectBaseFromFocus(NumeralSystem.Binary, BinaryValueInput);

    private void SelectBaseFromFocus(NumeralSystem numberBase, CalculatorInput input)
    {
        if (_viewModel is not { } viewModel || numberBase == viewModel.ActiveBase)
        {
            return;
        }

        Dispatcher.Dispatch(() =>
        {
            if (_viewModel is { } current && current.ActiveBase != numberBase)
            {
                current.SelectBase(numberBase, input.CursorPosition);
            }
        });
    }

    private void UpdateSelection(NumeralSystem numberBase)
    {
        SetSelectedState(HexadecimalRow, HexadecimalBaseLabel, HexadecimalValueInput,
            nameof(ConverterPageViewModel.Hexadecimal),
            numberBase is NumeralSystem.Hexadecimal);
        SetSelectedState(DecimalRow, DecimalBaseLabel, DecimalValueInput,
            nameof(ConverterPageViewModel.Decimal),
            numberBase is NumeralSystem.Decimal);
        SetSelectedState(OctalRow, OctalBaseLabel, OctalValueInput,
            nameof(ConverterPageViewModel.Octal),
            numberBase is NumeralSystem.Octal);
        SetSelectedState(BinaryRow, BinaryBaseLabel, BinaryValueInput,
            nameof(ConverterPageViewModel.Binary),
            numberBase is NumeralSystem.Binary);

        if (IsLoaded)
        {
            FocusActiveInput(numberBase);
        }
    }

    private void FocusActiveInput(NumeralSystem numberBase)
    {
        var input = GetInput(numberBase);

        Dispatcher.Dispatch(() => input.Focus());
    }

    private CalculatorInput GetInput(NumeralSystem numberBase) => numberBase switch
    {
        NumeralSystem.Hexadecimal => HexadecimalValueInput,
        NumeralSystem.Decimal => DecimalValueInput,
        NumeralSystem.Octal => OctalValueInput,
        NumeralSystem.Binary => BinaryValueInput,
        _ => throw new ArgumentOutOfRangeException(nameof(numberBase), numberBase, null)
    };

    private void SetSelectedState(ContentButton row, Label baseLabel,
        CalculatorInput valueInput, string displayProperty, bool isSelected)
    {
        var state = isSelected ? "Selected" : "Normal";
        VisualStateManager.GoToState(row, state);
        VisualStateManager.GoToState(baseLabel, state);

        // Replacing a TwoWay binding (handler specificity) with a OneWay binding
        // (binding specificity) leaves the old binding live in MAUI, which makes every
        // entry that was ever active keep mirroring InputText. Remove it explicitly.
        valueInput.RemoveBinding(Entry.TextProperty);

        if (isSelected)
        {
            // The active entry edits the live input. Binding Text before CursorPosition
            // keeps the caret from jumping to the end after a value update.
            valueInput.SetBinding(Entry.TextProperty,
                new Binding(nameof(ConverterPageViewModel.InputText),
                    BindingMode.TwoWay));
            valueInput.SetBinding(Entry.CursorPositionProperty,
                new Binding(nameof(ConverterPageViewModel.CursorPosition),
                    BindingMode.TwoWay));
            valueInput.NormalizePosition = _viewModel?.NormalizePosition;
        }
        else
        {
            valueInput.SetBinding(Entry.TextProperty,
                new Binding(displayProperty, BindingMode.OneWay));
            valueInput.RemoveBinding(Entry.CursorPositionProperty);
            valueInput.NormalizePosition = null;
        }
    }
}
