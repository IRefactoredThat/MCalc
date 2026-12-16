using System.Reflection;
using CalculatorApp.Resources.Fonts;
using SkiaSharp;

namespace Tests.Fonts;

[TestFixture]
public class IconFontTests
{
    private const string FontDirectory = "IconFonts";
    private const string UpdateHint =
        "Run 'dotnet run Tools/UpdateIconFonts.cs' from the repository root to update the icon fonts.";

    [Test]
    public void EveryIconIsInTheRegularFont()
    {
        var missingIcons = GetMissingIcons("MaterialSymbols.ttf", GetIcons());

        Assert.That(missingIcons, Is.Empty, UpdateHint);
    }

    [Test]
    public void EveryFilledIconIsInTheFilledFont()
    {
        var filledIcons = GetIcons()
            .Where(icon => icon.IsDefined(typeof(FilledIconAttribute)));

        var missingIcons = GetMissingIcons("MaterialSymbolsFilled.ttf", filledIcons);

        Assert.That(missingIcons, Is.Empty, UpdateHint);
    }

    private static IEnumerable<FieldInfo> GetIcons() =>
        typeof(MaterialSymbols)
            .GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(field => field.IsLiteral);

    private static List<string> GetMissingIcons(string fontFileName, IEnumerable<FieldInfo> icons)
    {
        var fontPath = Path.Combine(TestContext.CurrentContext.TestDirectory, FontDirectory, fontFileName);
        using var font = new SKFont(SKTypeface.FromFile(fontPath));

        return icons
            .Where(icon => !font.ContainsGlyph(char.ConvertToUtf32((string)icon.GetRawConstantValue()!, 0)))
            .Select(icon => icon.Name)
            .ToList();
    }
}
