using System.Collections;
using System.Text;
using Essentials.Calculator;
using Essentials.Numerics;

namespace Calculator.ExpressionParsing;

public class Tokens : IReadOnlyList<IToken>
{
    private readonly List<IToken> _tokens = [];
    private readonly List<IToken> _replacement = [];

    private int _tokenIndex, _tokenOffset;
    private DecimalSeparator _decimalSeparator = DecimalSeparator.Period;
    public int DisplayPosition { get; private set; }

    public NumeralSystem NumeralSystem { get; set; } = NumeralSystem.Decimal;

    public void Clear()
    {
        _tokens.Clear();
        _tokenIndex = _tokenOffset = DisplayPosition = 0;
    }

    private const int MaxTokenHeadroom = 96;

    private static int MaxTokenLength =>
        Number.MaxWholeDigits + Number.Precision + MaxTokenHeadroom;

    private static int WholeDigitCount(string value, DecimalSeparator separator)
    {
        var separatorIndex = value.AsSpan().IndexOfAny((char)separator, 'E');

        var wholePartLength = separatorIndex < 0 ? value.Length : separatorIndex;

        return value.StartsWith('-') ? wholePartLength - 1 : wholePartLength;
    }

    private static bool CanAccept(string value, DecimalSeparator separator) =>
        WholeDigitCount(value, separator) <= Number.MaxWholeDigits &&
        value.Length <= MaxTokenLength;

    private static int MapNumberDisplayToTokenOffset(int displayOffset, int wholePartLength)
    {
        var integerDisplayOffset = Math.Min(displayOffset, wholePartLength + (wholePartLength - 1) / 3);
        var firstGroup = (wholePartLength - 1) % 3 + 1;

        var separatorCount = integerDisplayOffset <= firstGroup ?
            0 : (integerDisplayOffset - firstGroup + 3) / 4;

        return displayOffset - separatorCount;
    }

    private int GetIntegerLength(NumberToken number)
    {
        if (NumeralSystem == NumeralSystem.Decimal)
        {
            return number.IntegerLength;
        }

        var separatorIndex = number.Value.IndexOf((char)_decimalSeparator);

        return separatorIndex < 0 ? number.Value.Length : separatorIndex;
    }

    private int GetLogicalPosition() => _tokens
        .Take(_tokenIndex)
        .Sum(token => token.Value.Length) + _tokenOffset;

    public int ConvertNumbers(Func<NumberToken, NumberToken> convert)
    {
        if (_tokens.Count == 0)
        {
            _tokenIndex = _tokenOffset = 0;
            return 0;
        }

        _tokenIndex = Math.Clamp(_tokenIndex, 0, _tokens.Count - 1);
        var isCursorAtTokenEnd = _tokenOffset >= _tokens[_tokenIndex].Value.Length;

        for (var i = 0; i < _tokens.Count; i++)
        {
            if (_tokens[i] is NumberToken number)
            {
                _tokens[i] = convert(number);
            }
        }

        var cursorTokenLength = _tokens[_tokenIndex].Value.Length;
        _tokenOffset = isCursorAtTokenEnd
            ? cursorTokenLength
            : Math.Min(_tokenOffset, cursorTokenLength);

        return GetLogicalPosition();
    }

    public void UpdateTokenPosition(int cursorPosition, ThousandSeparator thousandSeparator,
        bool afterThousandSeparator)
    {
        if (_tokens.Count == 0)
        {
            _tokenIndex = _tokenOffset = DisplayPosition = 0;
            return;
        }
        var displayIndex = 0;

        for (var tokenIndex = 0; tokenIndex < _tokens.Count; tokenIndex++)
        {
            var token = _tokens[tokenIndex];
            var number = token as NumberToken;
            var signLength = number?.SignLength ?? 0;
            var wholePartLength = (number is null ? 0 : GetIntegerLength(number)) - signLength;
            var isGrouped = thousandSeparator.Character is not null;
            var totalSeparators = isGrouped ? (wholePartLength - 1) / 3 : 0;
            var displayLength = token.Value.Length + totalSeparators;

            if (cursorPosition < displayIndex + displayLength)
            {
                var displayOffset = cursorPosition - displayIndex;
                var tokenOffset = token switch
                {
                    OperatorToken op => displayOffset <= op.Value.Length / 2
                        ? 0 : op.Value.Length,
                    NumberToken when isGrouped =>
                        signLength + MapNumberDisplayToTokenOffset(
                            displayOffset - signLength, wholePartLength),
                    _ => displayOffset
                };

                if (token is OperatorToken)
                {
                    DisplayPosition = cursorPosition + tokenOffset - displayOffset;
                }
                else if (token is NumberToken && afterThousandSeparator)
                {
                    DisplayPosition = cursorPosition - 1;
                }
                else
                {
                    DisplayPosition = cursorPosition;
                }

                _tokenIndex = tokenIndex;
                _tokenOffset = tokenOffset;
                return;
            }

            displayIndex += displayLength;
        }

        _tokenIndex = _tokens.Count - 1;
        _tokenOffset = _tokens[^1].Value.Length;
        DisplayPosition = cursorPosition;
    }

    public int AddToken(IToken newToken, DecimalSeparator separator)
    {
        var isInsideToken = _tokens.Count > 0 && _tokenOffset > 0 &&
            _tokenOffset < _tokens[_tokenIndex].Value.Length;

        if (newToken is NumberToken || isInsideToken)
        {
            return InsertAtCursor([newToken], separator);
        }

        // An operator between tokens leaves the numbers around it unchanged.
        ApplyDecimalSeparator(separator);

        var logicalPosition = GetLogicalPosition();
        var insertIndex = _tokens.Count == 0 || _tokenOffset == 0 ? _tokenIndex : _tokenIndex + 1;
        _tokens.Insert(Math.Min(insertIndex, _tokens.Count), newToken);

        return logicalPosition + newToken.Value.Length;
    }

    public int RemoveToken(DecimalSeparator separator)
    {
        ApplyDecimalSeparator(separator);

        if (_tokenIndex == 0 && _tokenOffset == 0)
        {
            return 0;
        }

        var token = _tokens[_tokenIndex];
        var logicalPosition = GetLogicalPosition();

        if (_tokenOffset == 0 && _tokenIndex > 1 &&
            token is NumberToken right &&
            _tokens[_tokenIndex - 1] is OperatorToken op &&
            _tokens[_tokenIndex - 2] is NumberToken left)
        {
            _replacement.Clear();
            var value = left.Value;

            if (!TryJoinNumber(ref value, right.Value, separator))
            {
                return logicalPosition;
            }

            AppendNumber(value, separator);
            ReplaceTokens(_tokenIndex - 2, 3);
            return logicalPosition - op.Value.Length;
        }

        if (token is NumberToken num)
        {
            if (_tokenOffset == 0 && _tokenIndex > 0)
            {
                var removedLength = _tokens[_tokenIndex - 1].Value.Length;
                _tokens.RemoveAt(_tokenIndex - 1);
                return logicalPosition - removedLength;
            }

            if (num.Value.Length == 1)
            {
                _tokens.RemoveAt(_tokenIndex);
                return logicalPosition - 1;
            }

            // Only a decimal exponent has a sign; a hexadecimal E is a digit like any other.
            if (num.Value[_tokenOffset - 1] == 'E' &&
                _tokenOffset < num.Value.Length &&
                num.Value[_tokenOffset] is '+' or '-')
            {
                _replacement.Clear();
                AppendNumber(num.Value[..(_tokenOffset - 1)], separator);
                _replacement.Add(num.Value[_tokenOffset] == '+'
                    ? PlusToken.Instance
                    : MinusToken.Instance);
                AppendNumber(num.Value[(_tokenOffset + 1)..], separator);
                ReplaceTokens(_tokenIndex, 1);

                return logicalPosition - 1;
            }

            _tokens[_tokenIndex] = CreateNumber(num.Value.Remove(_tokenOffset - 1, 1), separator);
            return logicalPosition - 1;
        }

        if (_tokenOffset == 0)
        {
            var previousToken = _tokens[_tokenIndex - 1];

            if (previousToken is NumberToken previousNumber)
            {
                if (previousNumber.Value.Length == 1)
                {
                    _tokens.RemoveAt(_tokenIndex - 1);
                }
                else
                {
                    _tokens[_tokenIndex - 1] = CreateNumber(previousNumber.Value[..^1], separator);
                }

                return logicalPosition - 1;
            }

            var removedLength = previousToken.Value.Length;
            _tokens.RemoveAt(_tokenIndex - 1);

            return logicalPosition - removedLength;
        }

        var currentTokenLength = _tokens[_tokenIndex].Value.Length;
        _tokens.RemoveAt(_tokenIndex);
        return logicalPosition - currentTokenLength;
    }

    public int AddTokens(IReadOnlyList<IToken> sequence, DecimalSeparator separator) =>
        sequence.OfType<NumberToken>().All(number => CanAccept(number.Value, separator))
            ? InsertAtCursor(sequence, separator)
            : GetLogicalPosition();

    private int InsertAtCursor(IReadOnlyList<IToken> sequence, DecimalSeparator separator)
    {
        ApplyDecimalSeparator(separator);

        var logicalPosition = GetLogicalPosition();
        var (startIndex, replacedCount, leftPart, rightPart) = GetNumberPartsAtCursor();
        _replacement.Clear();
        var value = leftPart;

        foreach (var token in sequence)
        {
            if (token is not NumberToken)
            {
                AppendNumber(value, separator);
                _replacement.Add(token);
                value = string.Empty;
            }
            else if (!TryJoinNumber(ref value, token.Value, separator))
            {
                return logicalPosition;
            }
        }

        if (!TryJoinNumber(ref value, rightPart, separator))
        {
            return logicalPosition;
        }

        AppendNumber(value, separator);
        ReplaceTokens(startIndex, replacedCount);

        return logicalPosition + sequence.Sum(token => token.Value.Length);
    }

    /// <summary>
    /// Finds the number text on both sides of the cursor and the tokens that hold it.
    /// </summary>
    private (int StartIndex, int Count, string LeftPart, string RightPart) GetNumberPartsAtCursor()
    {
        if (_tokens.Count == 0)
        {
            return (0, 0, string.Empty, string.Empty);
        }

        if (_tokens[_tokenIndex] is NumberToken number)
        {
            return (_tokenIndex, 1, number.Value[.._tokenOffset], number.Value[_tokenOffset..]);
        }

        var insertIndex = _tokenOffset == 0 ? _tokenIndex : _tokenIndex + 1;
        var left = insertIndex > 0 ? _tokens[insertIndex - 1] as NumberToken : null;
        var right = insertIndex < _tokens.Count ? _tokens[insertIndex] as NumberToken : null;

        return (left is null ? insertIndex : insertIndex - 1,
            (left is null ? 0 : 1) + (right is null ? 0 : 1),
            left?.Value ?? string.Empty,
            right?.Value ?? string.Empty);
    }

    private bool TryJoinNumber(ref string value, string part, DecimalSeparator separator)
    {
        // A sign is always its own token, so a negative result is read like a typed one.
        if (part.StartsWith('-'))
        {
            AppendNumber(value, separator);
            _replacement.Add(MinusToken.Instance);
            value = part[1..];
            return true;
        }

        if (value.Length == 0 || part.Length == 0)
        {
            value += part;
            return true;
        }

        value += part;
        return CanAccept(value, separator);
    }

    private void AppendNumber(string value, DecimalSeparator separator)
    {
        if (value.Length > 0)
        {
            _replacement.Add(CreateNumber(value, separator));
        }
    }

    private static IToken CreateNumber(string value, DecimalSeparator separator) =>
        value == MinusToken.Instance.Value
            ? MinusToken.Instance
            : new NumberToken(value, separator);

    private void ReplaceTokens(int startIndex, int count)
    {
        _tokens.RemoveRange(startIndex, count);
        _tokens.InsertRange(startIndex, _replacement);
    }

    /// <summary>
    /// Rewrites the numbers typed before the decimal separator setting was changed.
    /// </summary>
    private void ApplyDecimalSeparator(DecimalSeparator separator)
    {
        if (separator == _decimalSeparator)
        {
            return;
        }

        for (var i = 0; i < _tokens.Count; i++)
        {
            if (_tokens[i] is NumberToken number &&
                number.Value.Contains((char)_decimalSeparator))
            {
                _tokens[i] = new NumberToken(
                    number.Value.Replace((char)_decimalSeparator, (char)separator), separator);
            }
        }

        _decimalSeparator = separator;
    }

    private readonly StringBuilder _buffer = new();

    public (string Text, int Position) GetTextInfo(int logicalPosition,
        ThousandSeparator thousandSeparator, DecimalSeparator decimalSeparator)
    {
        ApplyDecimalSeparator(decimalSeparator);

        var groupSeparator = thousandSeparator.Character;
        var (logicalIndex, displayIndex) = (0, 0);
        int? selection = null;

        void EmitRaw(char c)
        {
            if (logicalIndex == logicalPosition)
            {
                selection = displayIndex;
            }

            _buffer.Append(c);

            logicalIndex++;
            displayIndex++;
        }

        void EmitInserted(char c)
        {
            _buffer.Append(c);
            displayIndex++;
        }

        foreach (var token in _tokens)
        {
            if (token is NumberToken number)
            {
                var integerLength = GetIntegerLength(number);

                for (var offset = 0; offset < integerLength; offset++)
                {
                    EmitRaw(number.Value[offset]);

                    var remainingDigitCount = integerLength - offset - 1;
                    var isGroupEnd =
                        offset >= number.SignLength &&
                        remainingDigitCount > 0 &&
                        remainingDigitCount % 3 == 0;

                    if (isGroupEnd && groupSeparator is { } separator)
                    {
                        EmitInserted(separator);
                    }
                }

                if (logicalIndex == logicalPosition)
                {
                    selection = displayIndex;
                }

                if (integerLength < number.Value.Length)
                {
                    EmitRaw(number.Value[integerLength] == 'E' ? 'E' : (char)decimalSeparator);
                }

                for (var i = integerLength + 1; i < number.Value.Length; i++)
                {
                    EmitRaw(number.Value[i]);
                }

                if (logicalIndex == logicalPosition)
                {
                    selection = displayIndex;
                }
            }
            else
            {
                foreach (var character in token.Value)
                {
                    EmitRaw(character);
                }

                if (logicalIndex == logicalPosition)
                {
                    selection = displayIndex;
                }
            }
        }

        var text = _buffer.ToString();
        _buffer.Clear();
        return (text, selection ?? displayIndex);
    }

    public IEnumerator<IToken> GetEnumerator() => _tokens.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public int Count => _tokens.Count;
    public IToken this[int index] => _tokens[index];
}
