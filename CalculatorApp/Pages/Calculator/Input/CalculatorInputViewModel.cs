using System.ComponentModel;
using Calculator.ExpressionParsing;
using CalculatorApp.Pages.Settings.Formatting;
using Essentials.Calculator;

namespace CalculatorApp.Pages.Calculator.Input;

public class CalculatorInputViewModel : INotifyPropertyChanged
{
    private Tokens _tokens = null!;
    private readonly FormattingSettings _formattingSettings;

    public CalculatorInputViewModel(FormattingSettings formattingSettings)
    {
        _formattingSettings = formattingSettings;
        Text = string.Empty;
    }

    public void Bind(Tokens tokens)
    {
        _tokens = tokens;
        Position = _tokens.DisplayPosition;
        Text = _tokens.GetTextInfo(Position,
            _formattingSettings.ThousandSeparator, _formattingSettings.DecimalSeparator).Text;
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
    }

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
        var afterThousandSeparator = cursorPosition > 0 &&
                                     Text[cursorPosition - 1] == (char)_formattingSettings.ThousandSeparator;
        _tokens.UpdateTokenPosition(cursorPosition, afterThousandSeparator);
        return _tokens.DisplayPosition;
    }
}
