using System.ComponentModel;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using CalculatorApp.Pages.Settings.Animations;
using CalculatorApp.Pages.Settings.Converter;
using CalculatorApp.Pages.Settings.Formatting;
using CalculatorApp.Pages.Settings.Layout;
using Essentials.Calculator;
using Essentials.Numerics;

namespace CalculatorApp.Pages.Converter;

public class ConverterPageViewModel : INotifyPropertyChanged
{
    private string _input = "0";
    private int _cursorPosition = 1;
    private BigInteger _numerator = BigInteger.Zero;
    private BigInteger _denominator = BigInteger.One;

    public event PropertyChangedEventHandler? PropertyChanged;

    public AnimationSettings AnimationSettings { get; }
    public LayoutSettings LayoutSettings { get; }
    public ConverterSettings ConverterSettings { get; }
    public FormattingSettings FormattingSettings { get; }

    public NumeralSystem ActiveBase
    {
        get;
        private set
        {
            if (field == value)
            {
                return;
            }

            field = value;
            OnPropertyChanged();
            OnValueChanged();
        }
    } = NumeralSystem.Decimal;

    public string InputText
    {
        get => FormatDisplay(_input);
        set
        {
            var normalized = NormalizeInputText(value);

            if (_input == normalized)
            {
                return;
            }

            _input = normalized;
            UpdateCanonicalValue();
            OnPropertyChanged();
            SetCursorPosition(_cursorPosition);
            OnValueChanged();
        }
    }

    public int CursorPosition
    {
        get => ConverterTextFormatter.ToDisplayPosition(
            InputText, _cursorPosition, ThousandSeparator);
        set => SetCursorPosition(ConverterTextFormatter.ToCanonicalPosition(
            InputText, value, ThousandSeparator));
    }

    public Func<int, int> NormalizePosition => NormalizeCursorPosition;

    public string DecimalSeparatorText => DecimalSeparator.ToString();

    public string Binary => FormatForDisplay(NumeralSystem.Binary);
    public string Octal => FormatForDisplay(NumeralSystem.Octal);
    public string Decimal => FormatForDisplay(NumeralSystem.Decimal);
    public string Hexadecimal => FormatForDisplay(NumeralSystem.Hexadecimal);

    public ICommand AppendDigitCommand { get; }
    public ICommand DeleteDigitCommand { get; }
    public ICommand ClearInputCommand { get; }
    public ICommand ToggleSignCommand { get; }
    public ICommand AppendDecimalSeparatorCommand { get; }

    private char DecimalSeparator => (char)FormattingSettings.DecimalSeparator;
    private char? ThousandSeparator => FormattingSettings.ThousandSeparator.Character;

    public ConverterPageViewModel(AnimationSettings animationSettings,
        LayoutSettings layoutSettings, ConverterSettings converterSettings,
        FormattingSettings formattingSettings)
    {
        AnimationSettings = animationSettings;
        LayoutSettings = layoutSettings;
        ConverterSettings = converterSettings;
        FormattingSettings = formattingSettings;

        AppendDigitCommand = new Command<string>(AppendDigit);
        DeleteDigitCommand = new Command(DeleteDigit);
        ClearInputCommand = new Command(ClearInput);
        ToggleSignCommand = new Command(ToggleSign);
        AppendDecimalSeparatorCommand = new Command(AppendDecimalSeparator);

        formattingSettings.PropertyChanged += OnFormattingChanged;
        converterSettings.PropertyChanged += OnFormattingChanged;
    }

    private void OnFormattingChanged(object? sender, PropertyChangedEventArgs e)
    {
        OnPropertyChanged(nameof(InputText));
        OnPropertyChanged(nameof(CursorPosition));
        OnPropertyChanged(nameof(DecimalSeparatorText));
        OnValueChanged();
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    private void OnValueChanged()
    {
        OnPropertyChanged(nameof(Binary));
        OnPropertyChanged(nameof(Octal));
        OnPropertyChanged(nameof(Decimal));
        OnPropertyChanged(nameof(Hexadecimal));
    }

    private string FormatForDisplay(NumeralSystem targetBase) =>
        targetBase == ActiveBase
            ? FormatDisplay(_input)
            : NumeralSystemConverter.FormatRational(
                _numerator, _denominator, targetBase,
                ConverterSettings.UseTwoComplement,
                ConverterSettings.UseRepeatingParentheses,
                DecimalSeparator, ThousandSeparator);

    private string FormatDisplay(string value) =>
        ConverterTextFormatter.Format(value, DecimalSeparator, ThousandSeparator);

    private void AppendDigit(string? digitText)
    {
        if (digitText is not { Length: > 0 } ||
            !NumeralSystemConverter.TryGetDigit(digitText[0], ActiveBase, out _))
        {
            return;
        }

        if (CountDigits(_input) >= Number.MaxPrecision)
        {
            return;
        }

        var digit = char.ToUpperInvariant(digitText[0]).ToString();
        var cursorPosition = ClampCanonicalPosition(_cursorPosition);
        var unsignedInput = _input.StartsWith('-') ? _input[1..] : _input;

        if (unsignedInput == "0" && !_input.Contains('.'))
        {
            var sign = _input.StartsWith('-') ? "-" : string.Empty;

            SetInput(sign + digit, sign.Length + 1);
            return;
        }

        SetInput(_input.Insert(cursorPosition, digit), cursorPosition + 1);
    }

    private void AppendDecimalSeparator()
    {
        if (_input.Contains('.'))
        {
            return;
        }

        var cursorPosition = ClampCanonicalPosition(_cursorPosition);

        if (cursorPosition == 0)
        {
            SetInput("0." + _input, 2);
            return;
        }

        if (_input.StartsWith('-') && cursorPosition == 1)
        {
            SetInput("-0." + _input[1..], 3);
            return;
        }

        SetInput(_input.Insert(cursorPosition, "."), cursorPosition + 1);
    }

    private void DeleteDigit()
    {
        var cursorPosition = ClampCanonicalPosition(_cursorPosition);

        if (cursorPosition == 0)
        {
            return;
        }

        if (_input.StartsWith('-') && cursorPosition == 1)
        {
            SetInput(_input[1..], 0);
            return;
        }

        var next = _input.Remove(cursorPosition - 1, 1);

        if (next.Length == 0 || next == "-")
        {
            SetInput("0", 1);
            return;
        }

        SetInput(next, cursorPosition - 1);
    }

    private void ClearInput() => SetInput("0", 1);

    private void ToggleSign()
    {
        var cursorPosition = ClampCanonicalPosition(_cursorPosition);

        if (_input.StartsWith('-'))
        {
            SetInput(_input[1..], Math.Max(0, cursorPosition - 1));
            return;
        }

        SetInput("-" + _input, cursorPosition + 1);
    }

    public void SelectBase(NumeralSystem numberBase, int displayCursorPosition)
    {
        var cursorPosition = ConverterTextFormatter.ToCanonicalPosition(
            InputText, displayCursorPosition, ThousandSeparator);

        if (numberBase != ActiveBase)
        {
            var converted = NumeralSystemConverter.FormatRational(
                _numerator, _denominator, numberBase,
                ConverterSettings.UseTwoComplement,
                ConverterSettings.UseRepeatingParentheses,
                ConverterTextFormatter.CanonicalDecimalSeparator,
                thousandSeparator: null);

            _input = converted;
            OnPropertyChanged(nameof(InputText));
            ActiveBase = numberBase;
        }

        SetCursorPosition(cursorPosition);
    }

    private void SetInput(string value, int cursorPosition)
    {
        _input = value.Length == 0 ? "0" : value;
        UpdateCanonicalValue();
        OnPropertyChanged(nameof(InputText));
        SetCursorPosition(cursorPosition);
        OnValueChanged();
    }

    private void UpdateCanonicalValue()
    {
        NumeralSystemConverter.TryParseRational(
            _input, ActiveBase, out _numerator, out _denominator);
    }

    private void SetCursorPosition(int cursorPosition)
    {
        _cursorPosition = ClampCanonicalPosition(cursorPosition);
        OnPropertyChanged(nameof(CursorPosition));
    }

    private int NormalizeCursorPosition(int displayPosition)
    {
        var text = InputText;
        var cursorPosition = ConverterTextFormatter.ToCanonicalPosition(
            text, displayPosition, ThousandSeparator);
        var clamped = ClampCanonicalPosition(cursorPosition);

        return ConverterTextFormatter.ToDisplayPosition(
            text, clamped, ThousandSeparator);
    }

    private int ClampCanonicalPosition(int cursorPosition)
    {
        var clamped = Math.Clamp(cursorPosition, 0, _input.Length);

        return _input.StartsWith('-') && clamped == 0 ? 1 : clamped;
    }

    private string NormalizeInputText(string? value) =>
        string.IsNullOrEmpty(value)
            ? "0"
            : ConverterTextFormatter.ToCanonical(
                value, DecimalSeparator, ThousandSeparator).ToUpperInvariant();

    private static int CountDigits(string value) =>
        value.Count(character =>
            character != '.' && character != '-' &&
            character != '(' && character != ')');
}
