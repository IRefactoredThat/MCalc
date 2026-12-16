using System.Text;

namespace CalculatorApp.Pages.Shared.Formatting;

public static class StringBuilderExtensions
{
    private const int DigitGroupLength = 3;

    extension(StringBuilder builder)
    {
        /// <summary>
        /// Appends an integer part, keeping a leading minus sign and putting
        /// <paramref name="thousandSeparator"/> between groups of three digits; a <c>null</c>
        /// separator appends the digits ungrouped.
        /// </summary>
        public StringBuilder AppendGroupedInteger(ReadOnlySpan<char> integerPart,
            char? thousandSeparator)
        {
            if (thousandSeparator is not { } separator)
            {
                return builder.Append(integerPart);
            }

            if (integerPart is ['-', .. var digits])
            {
                builder.Append('-');
                integerPart = digits;
            }

            var firstGroupLength = integerPart.Length % DigitGroupLength;

            if (firstGroupLength == 0)
            {
                firstGroupLength = Math.Min(DigitGroupLength, integerPart.Length);
            }

            builder.Append(integerPart[..firstGroupLength]);

            for (var groupIndex = firstGroupLength; groupIndex < integerPart.Length;
                 groupIndex += DigitGroupLength)
            {
                builder.Append(separator)
                    .Append(integerPart.Slice(groupIndex, DigitGroupLength));
            }

            return builder;
        }
    }
}
