using System.Collections;
using System.Text;
using Essentials.Calculator;
using Essentials.Numerics;

namespace Calculator.ExpressionParsing;

public class Tokens : IReadOnlyList<IToken>
{
    private readonly List<IToken> _tokens = [];

    private int _tokenIndex, _tokenOffset;
    public int DisplayPosition { get; private set; }

    public void Clear() => _tokens.Clear();

    private const int MaxTokenHeadroom = 96;

    private static int MaxTokenLength =>
        Number.MaxWholeDigits + Number.Precision + MaxTokenHeadroom;

    private static int WholeDigitCount(string value, DecimalSeparator separator)
    {
        var separatorIndex = value.AsSpan().IndexOfAny((char)separator, 'E');

        return separatorIndex < 0 ? value.Length : separatorIndex;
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
            var wholePartLength = (number?.IntegerLength ?? 0) - signLength;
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
        if (_tokens.Count == 0)
        {
            _tokens.Add(newToken);
            return newToken.Value.Length;
        }

        var token = _tokens[_tokenIndex];
        var logicalPosition = GetLogicalPosition();

        if (token is NumberToken current && newToken is NumberToken)
        {
            var newValue = current.Value.Insert(_tokenOffset, newToken.Value);

            if (!CanAccept(newValue, separator))
            {
                return logicalPosition;
            }

            _tokens[_tokenIndex] = new NumberToken(newValue, separator);
        }
        else if (token is NumberToken && newToken is OperatorToken)
        {
            if (_tokenOffset == 0)
            {
                _tokens.Insert(_tokenIndex, newToken);
            }
            else if (_tokenOffset == token.Value.Length)
            {
                _tokens.Insert(_tokenIndex + 1, newToken);
            }
            else
            {
                var value = token.Value;
                var left = value[.._tokenOffset];
                var right = value[_tokenOffset..];

                _tokens[_tokenIndex] = new NumberToken(left, separator);
                _tokens.Insert(_tokenIndex + 1, newToken);
                _tokens.Insert(_tokenIndex + 2, new NumberToken(right, separator));
            }
        }
        else if (token is OperatorToken && newToken is NumberToken)
        {
            if (_tokenOffset == 0)
            {
                if (_tokenIndex == 0)
                {
                    _tokens.Insert(0, newToken);
                }
                else if (_tokens[_tokenIndex - 1] is NumberToken num)
                {
                    var newValue = num.Value + newToken.Value;

                    if (!CanAccept(newValue, separator))
                    {
                        return logicalPosition;
                    }

                    _tokens[_tokenIndex - 1] = new NumberToken(newValue, separator);
                }
                else if (_tokens[_tokenIndex - 1] is OperatorToken)
                {
                    _tokens.Insert(_tokenIndex, newToken);
                }
            }
            else if (_tokenOffset == token.Value.Length)
            {
                if (_tokenIndex == _tokens.Count - 1)
                {
                    _tokens.Add(newToken);
                }
                else if (_tokens[_tokenIndex + 1] is NumberToken num)
                {
                    var newValue = newToken.Value + num.Value;

                    if (!CanAccept(newValue, separator))
                    {
                        return logicalPosition;
                    }

                    _tokens[_tokenIndex + 1] = new NumberToken(newValue, separator);
                }
                else if (_tokens[_tokenIndex + 1] is OperatorToken)
                {
                    _tokens.Insert(_tokenIndex + 1, newToken);
                }
            }
        }
        else if (token is OperatorToken && newToken is OperatorToken)
        {
            if (_tokenOffset == 0)
            {
                _tokens.Insert(_tokenIndex, newToken);
            }
            else if (_tokenOffset == _tokens[_tokenIndex].Value.Length)
            {
                _tokens.Insert(_tokenIndex + 1, newToken);
            }
        }

        return logicalPosition + newToken.Value.Length;
    }

    public int RemoveToken(DecimalSeparator separator)
    {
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
            var newValue = left.Value + right.Value;

            if (!CanAccept(newValue, separator))
            {
                return logicalPosition;
            }

            var newNumber = new NumberToken(newValue, separator);
            _tokens[_tokenIndex - 2] = newNumber;
            _tokens.RemoveRange(_tokenIndex - 1, 2);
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

            if (num.Value[_tokenOffset - 1] == 'E')
            {
                var mantissa = num.Value[..(_tokenOffset - 1)];

                _tokens[_tokenIndex] = new NumberToken(mantissa, separator);

                if (_tokenOffset < num.Value.Length)
                {
                    var exponentSign = num.Value[_tokenOffset];

                    if (exponentSign == '+')
                    {
                        _tokens.Insert(_tokenIndex + 1, PlusToken.Instance);
                        var exponentPart = num.Value[(_tokenOffset + 1)..];
                        _tokens.Insert(_tokenIndex + 2, new NumberToken(exponentPart, separator));
                    }
                    else if (exponentSign == '-')
                    {
                        _tokens.Insert(_tokenIndex + 1, MinusToken.Instance);
                        var exponentPart = num.Value[(_tokenOffset + 1)..];
                        _tokens.Insert(_tokenIndex + 2, new NumberToken(exponentPart, separator));
                    }
                    else
                    {
                        var exponentPart = num.Value[_tokenOffset..];
                        _tokens.Insert(_tokenIndex + 1, new NumberToken(exponentPart, separator));
                    }
                }

                return logicalPosition - 1;
            }

            var newValue = num.Value.Remove(_tokenOffset - 1, 1);
            _tokens[_tokenIndex] = new NumberToken(newValue, separator);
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
                    _tokens[_tokenIndex - 1] = new NumberToken(previousNumber.Value[..^1], separator);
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

    public int AddTokens(IReadOnlyList<IToken> sequence, DecimalSeparator separator)
    {
        if (sequence.Count == 0)
        {
            return GetLogicalPosition();
        }

        var logicalPosition = GetLogicalPosition();
        var insertIndex = Math.Clamp(_tokenIndex + 1, 0, _tokens.Count);

        NumberToken? left = null;
        NumberToken? right = null;
        var firstToken = sequence[0] as NumberToken;
        var lastToken = sequence[^1] as NumberToken;

        var mergeLeft =
            firstToken != null &&
            _tokenIndex >= 0 &&
            _tokenIndex < _tokens.Count &&
            (left = _tokens[_tokenIndex] as NumberToken) != null;

        var mergeRight =
            lastToken != null &&
            insertIndex < _tokens.Count &&
            (right = _tokens[insertIndex] as NumberToken) != null;

        if (sequence.Count == 1 && mergeLeft && mergeRight)
        {
            var newValue = left!.Value + firstToken!.Value + right!.Value;

            if (!CanAccept(newValue, separator))
            {
                return logicalPosition;
            }

            _tokens[_tokenIndex] = new NumberToken(newValue, separator);
            _tokens.RemoveAt(insertIndex);

            return logicalPosition + firstToken.Value.Length;
        }

        var startIndex = mergeLeft ? 1 : 0;
        var insertCount = sequence.Count - (mergeLeft ? 1 : 0) - (mergeRight ? 1 : 0);

        var addedLength = 0;

        if (insertCount > 0)
        {
            for (var i = startIndex; i < startIndex + insertCount; i++)
            {
                var value = sequence[i].Value;
                addedLength += value.Length;

                if (!CanAccept(value, separator))
                {
                    return logicalPosition;
                }
            }

            _tokens.InsertRange(insertIndex, sequence.Skip(startIndex).Take(insertCount));
        }

        if (mergeLeft)
        {
            var newValue = left!.Value + firstToken!.Value;

            if (!CanAccept(newValue, separator))
            {
                return logicalPosition;
            }

            _tokens[_tokenIndex] = new NumberToken(newValue, separator);
            addedLength += firstToken.Value.Length;
        }

        if (mergeRight)
        {
            var newValue = lastToken!.Value + right!.Value;

            if (!CanAccept(newValue, separator))
            {
                return logicalPosition;
            }

            _tokens[insertIndex + insertCount] = new NumberToken(newValue, separator);
            addedLength += lastToken.Value.Length;
        }

        return logicalPosition + addedLength;
    }

    private readonly StringBuilder _buffer = new();

    public (string Text, int Position) GetTextInfo(int logicalPosition,
        ThousandSeparator thousandSeparator, DecimalSeparator decimalSeparator)
    {
        var groupSeparator = thousandSeparator.Character;
        var (logicalIndex, displayIndex) = (0, 0);
        int? selection = null;

        void EmitRaw(char c)
        {
            if (logicalIndex == logicalPosition)
                selection = displayIndex;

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
                for (var offset = 0; offset < number.IntegerLength; offset++)
                {
                    EmitRaw(number.Value[offset]);

                    var remainingDigitCount = number.IntegerLength - offset - 1;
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
                    selection = displayIndex;

                if (number.IntegerLength < number.Value.Length)
                {
                    EmitRaw(number.Value[number.IntegerLength] == 'E' ? 'E' : (char)decimalSeparator);
                }

                for (var i = number.IntegerLength + 1; i < number.Value.Length; i++)
                {
                    EmitRaw(number.Value[i]);
                }

                if (logicalIndex == logicalPosition)
                    selection = displayIndex;
            }
            else
            {
                foreach (var character in token.Value)
                {
                    EmitRaw(character);
                }

                if (logicalIndex == logicalPosition)
                    selection = displayIndex;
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
