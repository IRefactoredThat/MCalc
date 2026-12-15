using System.Collections.Frozen;
using Essentials.Calculator;

namespace CalculatorApp.Pages.Calculator.History.Converters;

public static class TokenTextExtensions
{
    public const char TokenSeparator = ' ';

    private static readonly FrozenDictionary<string, OperatorToken> OperatorTokens =
        new OperatorToken[]
        {
            PiToken.Instance,
            EToken.Instance,
            PlusToken.Instance,
            MinusToken.Instance,
            TimesToken.Instance,
            DivToken.Instance,
            CaretToken.Instance,
            PercentToken.Instance,
            ExclamationMarkToken.Instance,
            OpenBracketToken.Instance,
            ClosedBracketToken.Instance,
            SinToken.Instance,
            CosToken.Instance,
            TanToken.Instance,
            CotToken.Instance,
            SecToken.Instance,
            CscToken.Instance,
            AsinToken.Instance,
            AcosToken.Instance,
            AtanToken.Instance,
            AcotToken.Instance,
            AsecToken.Instance,
            AcscToken.Instance,
            SinhToken.Instance,
            CoshToken.Instance,
            TanhToken.Instance,
            CothToken.Instance,
            SechToken.Instance,
            CschToken.Instance,
            AsinhToken.Instance,
            AcoshToken.Instance,
            AtanhToken.Instance,
            AcothToken.Instance,
            AsechToken.Instance,
            AcschToken.Instance,
            SqrtToken.Instance,
            CbrtToken.Instance,
            LogToken.Instance,
            LnToken.Instance,
            AndToken.Instance,
            OrToken.Instance,
            XorToken.Instance,
            NotToken.Instance,
            NandToken.Instance,
            NorToken.Instance,
            XnorToken.Instance,
            LshToken.Instance,
            RshToken.Instance,
        }.ToFrozenDictionary(token => token.Value, StringComparer.Ordinal);

    private static readonly
        FrozenDictionary<string, OperatorToken>.AlternateLookup<ReadOnlySpan<char>>
        OperatorTokensBySpan = OperatorTokens.GetAlternateLookup<ReadOnlySpan<char>>();

    public static bool IsOperatorToken(ReadOnlySpan<char> tokenValue) =>
        OperatorTokensBySpan.ContainsKey(tokenValue);

    extension(IEnumerable<IToken> tokens)
    {
        public string ToTokenText() =>
            string.Join(TokenSeparator, tokens.Select(token => token.Value));
    }

    extension(string tokenText)
    {
        public IEnumerable<IToken> ToTokens(DecimalSeparator separator) =>
            EnumerateTokens(tokenText, separator);

        public NumberToken ToNumberToken(DecimalSeparator separator)
        {
            var value = string.Create(
                tokenText.Length,
                (tokenText, separator),
                static (destination, state) =>
                {
                    for (var i = 0; i < state.tokenText.Length; i++)
                    {
                        destination[i] = state.tokenText[i] switch
                        {
                            (char)DecimalSeparator.Period or (char)DecimalSeparator.Comma
                                => (char)state.separator,
                            var character => character
                        };
                    }
                });

            return new NumberToken(value, separator);
        }
    }

    private static IEnumerable<IToken> EnumerateTokens(string tokenText,
        DecimalSeparator separator)
    {
        foreach (var tokenValue in tokenText.Split(TokenSeparator,
                     StringSplitOptions.RemoveEmptyEntries))
        {
            yield return OperatorTokens.TryGetValue(tokenValue, out var operatorToken)
                ? operatorToken
                : tokenValue.ToNumberToken(separator);
        }
    }
}
