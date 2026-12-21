using System.ComponentModel;
using Calculator.ExpressionParsing;
using CalculatorApp.Pages.Settings.Formatting;
using Essentials.Calculator;
using Essentials.Numerics;

namespace CalculatorApp.Pages.Shared.Input;

public class CalculatorInputViewModel : INotifyPropertyChanged
{
    private readonly Tokens _tokens;
    private readonly FormattingSettings _formattingSettings;

    public CalculatorInputViewModel(Tokens tokens, FormattingSettings formattingSettings)
    {
        _tokens = tokens;
        _formattingSettings = formattingSettings;
        UpdateText();
    }

    // Writes the input again with the current separators.
    public void UpdateText()
    {
        Text = _tokens.GetTextInfo(_tokens.DisplayPosition,
            _formattingSettings.ThousandSeparator, _formattingSettings.DecimalSeparator).Text;
        Position = _tokens.DisplayPosition;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public int Position
    {
        get;
        set
        {
            field = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Position)));
        }
    }

    public string Text
    {
        get;
        set
        {
            field = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Text)));
        }
    } = string.Empty;

    public void SetResult(NumberToken resultToken)
    {
        _tokens.Clear();
        AddTokenAtCursor(resultToken);
    }

    public void Clear()
    {
        _tokens.Clear();
        Text = string.Empty;
        Position = 0;
    }

    public void AddTokenAtCursor(IToken token)
    {
        var logicalPosition = _tokens.AddToken(token, _formattingSettings.DecimalSeparator);
        UpdateInput(logicalPosition);
    }

    public void RemoveTokenAtCursor()
    {
        var logicalPosition = _tokens.RemoveToken(_formattingSettings.DecimalSeparator);
        UpdateInput(logicalPosition);
    }

    public void AddTokensAtCursor(IReadOnlyList<IToken> sequence)
    {
        var logicalPosition = _tokens.AddTokens(sequence, _formattingSettings.DecimalSeparator);
        UpdateInput(logicalPosition);
    }

    public void UpdateNumbers(NumeralSystem targetBase, Func<NumberToken, NumberToken> convert)
    {
        _tokens.NumeralSystem = targetBase;
        UpdateInput(_tokens.ConvertNumbers(convert));
    }

    private void UpdateInput(int logicalPosition)
    {
        var info = _tokens.GetTextInfo(logicalPosition,
            _formattingSettings.ThousandSeparator, _formattingSettings.DecimalSeparator);
        Text = info.Text;
        Position = info.Position;
    }

    public Func<int, int> NormalizePosition => NormalizeCursorPosition;

    private int NormalizeCursorPosition(int cursorPosition)
    {
        var thousandSeparator = _formattingSettings.ThousandSeparator;
        var afterThousandSeparator = cursorPosition > 0 &&
                                     Text[cursorPosition - 1] == thousandSeparator.Character;
        _tokens.UpdateTokenPosition(cursorPosition, thousandSeparator, afterThousandSeparator);
        return _tokens.DisplayPosition;
    }
}
