using System.ComponentModel;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using CalculatorApp.SettingsPage.Animations;
using CalculatorApp.SettingsPage.Converter;
using CalculatorApp.SettingsPage.Layout;
using Essentials.Numerics;

namespace CalculatorApp.ConverterPage;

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
        get => _input;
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
            CursorPosition = ClampCursorPosition(_cursorPosition);
            OnValueChanged();
        }
    }

    public int CursorPosition
    {
        get => _cursorPosition;
        set
        {
            var clamped = ClampCursorPosition(value);

            if (_cursorPosition == clamped)
            {
                return;
            }

            _cursorPosition = clamped;
            OnPropertyChanged();
        }
    }

    public Func<int, int> NormalizePosition => NormalizeCursorPosition;

    public string Binary => FormatForDisplay(NumeralSystem.Binary);
    public string Octal => FormatForDisplay(NumeralSystem.Octal);
    public string Decimal => FormatForDisplay(NumeralSystem.Decimal);
    public string Hexadecimal => FormatForDisplay(NumeralSystem.Hexadecimal);

    public ICommand AppendDigitCommand { get; }
    public ICommand DeleteDigitCommand { get; }
    public ICommand ClearInputCommand { get; }
    public ICommand ToggleSignCommand { get; }
    public ICommand SelectBaseCommand { get; }
    public ICommand AppendDecimalSeparatorCommand { get; }

    public ConverterPageViewModel(AnimationSettings animationSettings,
        LayoutSettings layoutSettings, ConverterSettings converterSettings)
    {
        AnimationSettings = animationSettings;
        LayoutSettings = layoutSettings;
        ConverterSettings = converterSettings;

        AppendDigitCommand = new Command<string>(AppendDigit);
        DeleteDigitCommand = new Command(DeleteDigit);
        ClearInputCommand = new Command(ClearInput);
        ToggleSignCommand = new Command(ToggleSign);
        SelectBaseCommand = new Command<NumeralSystem>(SelectBase);
        AppendDecimalSeparatorCommand = new Command(AppendDecimalSeparator);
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

    private string FormatForDisplay(NumeralSystem targetBase)
    {
        if (targetBase == ActiveBase)
        {
            return _input;
        }

        return NumeralSystemConverter.FormatRational(
            _numerator, _denominator, targetBase,
            ConverterSettings.UseTwoComplement);
    }

    private void AppendDigit(string? digitText)
    {
        if (digitText is not { Length: > 0 } ||
            !NumeralSystemConverter.TryGetDigit(digitText[0], ActiveBase, out _))
        {
            return;
        }

        if (CountDigits(_input) >= NumeralSystemConverter.MaxDigits)
        {
            return;
        }

        var digit = char.ToUpperInvariant(digitText[0]).ToString();
        var cursorPosition = NormalizeCursorPosition(_cursorPosition);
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

        var cursorPosition = NormalizeCursorPosition(_cursorPosition);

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
        var cursorPosition = NormalizeCursorPosition(_cursorPosition);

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
        var cursorPosition = NormalizeCursorPosition(_cursorPosition);

        if (_input.StartsWith('-'))
        {
            SetInput(_input[1..], Math.Max(0, cursorPosition - 1));
            return;
        }

        SetInput("-" + _input, cursorPosition + 1);
    }

    private void SelectBase(NumeralSystem numberBase) => SelectBase(numberBase, _cursorPosition);

    public void SelectBase(NumeralSystem numberBase, int cursorPosition)
    {
        if (numberBase != ActiveBase)
        {
            var converted = NumeralSystemConverter.FormatRational(
                _numerator, _denominator, numberBase,
                useTwosComplement: false);

            _input = converted;
            OnPropertyChanged(nameof(InputText));
            ActiveBase = numberBase;
        }

        CursorPosition = ClampCursorPosition(cursorPosition);
    }

    private void SetInput(string value, int cursorPosition)
    {
        _input = value.Length == 0 ? "0" : value;
        UpdateCanonicalValue();
        OnPropertyChanged(nameof(InputText));
        CursorPosition = ClampCursorPosition(cursorPosition);
        OnPropertyChanged(nameof(CursorPosition));
        OnValueChanged();
    }

    private void UpdateCanonicalValue()
    {
        NumeralSystemConverter.TryParseRational(
            _input, ActiveBase, out _numerator, out _denominator);
    }

    private int NormalizeCursorPosition(int cursorPosition)
    {
        var clamped = ClampCursorPosition(cursorPosition);
        CursorPosition = clamped;

        return clamped;
    }

    private int ClampCursorPosition(int cursorPosition)
    {
        var clamped = Math.Clamp(cursorPosition, 0, _input.Length);

        return _input.StartsWith('-') && clamped == 0 ? 1 : clamped;
    }

    private static string NormalizeInputText(string? value) =>
        string.IsNullOrEmpty(value) ? "0" : value.ToUpperInvariant();

    private static int CountDigits(string value) =>
        value.Count(character => character != '.' && character != '-');
}
