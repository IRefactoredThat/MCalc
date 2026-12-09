using Android.Text;
using Android.Text.Style;
using CalculatorApp.Pages.Settings.Appearance;
using Microsoft.Maui.Platform;
using TypefaceStyle = Android.Graphics.TypefaceStyle;

namespace CalculatorApp.Platforms.Android.Popups.ChangeLog;

public static class ReleaseNotesFormatter
{
    public static SpannableStringBuilder Format(string markdown, AppearanceSettings appearanceSettings)
    {
        var result = new SpannableStringBuilder();
        var isFirstLine = true;
        var lineStart = 0;
        var primaryColor = appearanceSettings
            .GetColorByName(nameof(MaterialScheme.Primary)).ToPlatform();
        while (lineStart <= markdown.Length)
        {
            var lineEnd = markdown.IndexOf('\n', lineStart);
            if (lineEnd < 0)
            {
                lineEnd = markdown.Length;
            }

            if (lineEnd > lineStart && markdown[lineEnd - 1] == '\r')
            {
                lineEnd--;
            }

            var isWhitespace = true;
            for (var i = lineStart; i < lineEnd; i++)
            {
                if (!char.IsWhiteSpace(markdown[i]))
                {
                    isWhitespace = false;
                    break;
                }
            }

            if (isWhitespace)
            {
                if (result.Length() > 0 && result.CharAt(result.Length() - 1) != '\n')
                {
                    result.Append('\n');
                }

                result.Append('\n');
            }
            else
            {
                var isSection = IsSection(markdown, lineStart, lineEnd);
                var spanStart = result.Length();
                if (lineEnd - lineStart >= 2 && markdown[lineStart] == '-' && markdown[lineStart + 1] == ' ')
                {
                    result.Append("• ");
                    lineStart += 2;
                }

                AppendInline(result, markdown, lineStart, lineEnd);
                var spanEnd = result.Length();
                result.Append('\n');

                if (isFirstLine || isSection)
                {
                    result.SetSpan(new StyleSpan(TypefaceStyle.Bold), spanStart, spanEnd,
                        SpanTypes.ExclusiveExclusive);
                    result.SetSpan(new RelativeSizeSpan(isFirstLine ? 1.2f : 1.1f), spanStart, spanEnd,
                        SpanTypes.ExclusiveExclusive);
                    if (isSection)
                    {
                        result.SetSpan(new ForegroundColorSpan(primaryColor), spanStart, spanEnd,
                            SpanTypes.ExclusiveExclusive);
                    }
                }

                isFirstLine = false;
            }

            if (lineEnd == markdown.Length)
            {
                break;
            }

            lineStart = lineEnd + 1;
        }

        return result;
    }

    private static bool IsSection(string text, int start, int end) =>
        Equals(text, start, end, "New") ||
        Equals(text, start, end, "Fixes") ||
        Equals(text, start, end, "Under the hood") ||
        Equals(text, start, end, "Note");

    private static bool Equals(string text, int start, int end, string value)
    {
        if (end - start != value.Length)
        {
            return false;
        }

        return string.Compare(text, start, value, 0, value.Length, StringComparison.Ordinal) == 0;
    }

    private static void AppendInline(SpannableStringBuilder target, string text, int start, int end)
    {
        for (var index = start; index < end;)
        {
            var isBold = index + 1 < end &&
                text[index] == '*' && text[index + 1] == '*';
            var isCode = !isBold && text[index] == '`';
            var delimiterLength = isBold ? 2 : isCode ? 1 : 0;
            if (delimiterLength == 0)
            {
                target.Append(text[index]);
                index++;
                continue;
            }

            var contentStart = index + delimiterLength;
            var closingIndex = isBold
                ? text.IndexOf("**", contentStart, end - contentStart, StringComparison.Ordinal)
                : text.IndexOf('`', contentStart, end - contentStart);
            if (closingIndex < 0)
            {
                target.Append(text[index]);
                index++;
                continue;
            }

            var spanStart = target.Length();
            for (var i = contentStart; i < closingIndex; i++)
            {
                target.Append(text[i]);
            }

            var spanEnd = target.Length();
            if (isBold)
            {
                target.SetSpan(new StyleSpan(TypefaceStyle.Bold), spanStart, spanEnd,
                    SpanTypes.ExclusiveExclusive);
            }
            else
            {
                target.SetSpan(new TypefaceSpan("monospace"), spanStart, spanEnd,
                    SpanTypes.ExclusiveExclusive);
            }

            index = closingIndex + delimiterLength;
        }
    }
}
