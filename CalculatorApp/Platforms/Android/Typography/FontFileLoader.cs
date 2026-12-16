using Android.Graphics;
using CalculatorApp.PlatformShared.Services;

namespace CalculatorApp.Platforms.Android.Typography;

public sealed class FontFileLoader : IFontFileLoader
{
    public bool IsFont(string path)
    {
        try
        {
            var typeface = Typeface.CreateFromFile(path);
            return typeface is not null && !typeface.Equals(Typeface.Default);
        }
        catch (Java.Lang.Exception)
        {
            return false;
        }
    }

    // MAUI's Android font manager draws a font family that is the path of an
    // existing file with Typeface.CreateFromFile, so the path is the family.
    public string LoadFontFamily(string path) => path;
}
