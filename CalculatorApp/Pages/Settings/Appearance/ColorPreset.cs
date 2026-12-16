using Google.Android.Material.Color.Utilities;

namespace CalculatorApp.Pages.Settings.Appearance;

public static class ColorPresets
{
    private const int Black = unchecked((int)0xFF000000);
    private const int White = unchecked((int)0xFFFFFFFF);
    private const double DarkContainerMix = 0.72;
    private const double LightContainerMix = 0.82;
    private const double TextContrast = 4.5;
    private const double OutlineContrast = 3.0;

    private sealed record SurfaceTones(
        double Lowest,
        double Dim,
        double Low,
        double Container,
        double High,
        double Highest,
        double Bright,
        double OutlineVariant);

    private static readonly SurfaceTones DarkSurfaceTones = new(
        Lowest: -2, Dim: 0, Low: 4, Container: 6, High: 11, Highest: 16,
        Bright: 18, OutlineVariant: 24);

    private static readonly SurfaceTones LightSurfaceTones = new(
        Lowest: -2, Dim: 11, Low: 2, Container: 4, High: 6, Highest: 8,
        Bright: 0, OutlineVariant: 18);

    public static bool TryGetColors(ColorPreset preset, bool isDark,
        out Dictionary<string, int> colors)
    {
        if (preset == ColorPreset.Custom)
        {
            colors = [];
            return false;
        }

        var palette = PaletteCreator.GetPalette(preset, isDark);
        if (palette is null)
        {
            colors = [];
            return false;
        }

        colors = Colors(palette, isDark);
        return true;
    }

    public static bool Matches(ColorPreset preset, bool isDark,
        IReadOnlyList<ColorRole> roles)
    {
        if (!TryGetColors(preset, isDark, out var colors))
        {
            return false;
        }

        foreach (var role in roles)
        {
            if (!colors.TryGetValue(role.Key, out var value) ||
                role.Color.ToInt() != value)
            {
                return false;
            }
        }

        return true;
    }

    private static Dictionary<string, int> Colors(ThemePalette palette, bool isDark)
    {
        var base16 = palette.Base16;
        var background = base16[0x00];
        var selection = base16[0x02];
        var comment = base16[0x03];
        var muted = base16[0x04];
        var foreground = base16[0x05];

        var surfaceTones = isDark ? DarkSurfaceTones : LightSurfaceTones;
        var backgroundTone = Hct.FromInt(background)!.Tone;
        var direction = isDark ? 1 : -1;

        var surfaceContainerHigh = GetSurface(background, surfaceTones.High);
        var surfaceContainerHighest = GetSurface(background, surfaceTones.Highest);

        var onSurface = GetReadable(foreground, surfaceContainerHighest,
            TextContrast, isDark);
        var onSurfaceVariant = GetReadable(
            Mix(muted, foreground, isDark ? 0.30 : 0.55),
            surfaceContainerHighest, TextContrast, isDark);
        var outline = GetReadable(comment, surfaceContainerHighest,
            OutlineContrast, isDark);

        var colors = new Dictionary<string, int>
        {
            [nameof(MaterialScheme.Background)] = background,
            [nameof(MaterialScheme.OnBackground)] = onSurface,
            [nameof(MaterialScheme.Surface)] = background,
            [nameof(MaterialScheme.OnSurface)] = onSurface,
            [nameof(MaterialScheme.SurfaceVariant)] =
                GetSurface(selection, surfaceTones.Highest),
            [nameof(MaterialScheme.OnSurfaceVariant)] = onSurfaceVariant,
            [nameof(MaterialScheme.SurfaceDim)] =
                GetSurface(background, surfaceTones.Dim),
            [nameof(MaterialScheme.SurfaceBright)] =
                GetSurface(background, surfaceTones.Bright),
            [nameof(MaterialScheme.SurfaceContainerLowest)] =
                GetSurface(background, surfaceTones.Lowest),
            [nameof(MaterialScheme.SurfaceContainerLow)] =
                GetSurface(background, surfaceTones.Low),
            [nameof(MaterialScheme.SurfaceContainer)] =
                GetSurface(background, surfaceTones.Container),
            [nameof(MaterialScheme.SurfaceContainerHigh)] = surfaceContainerHigh,
            [nameof(MaterialScheme.SurfaceContainerHighest)] = surfaceContainerHighest,
            [nameof(MaterialScheme.Outline)] = outline,
            [nameof(MaterialScheme.OutlineVariant)] =
                GetSurface(comment, surfaceTones.OutlineVariant),
            [nameof(MaterialScheme.Shadow)] = Black,
            [nameof(MaterialScheme.InverseSurface)] = onSurface,
            [nameof(MaterialScheme.InverseOnSurface)] = background,
        };

        AddAccent(base16[palette.Primary],
            nameof(MaterialScheme.Primary),
            nameof(MaterialScheme.OnPrimary),
            nameof(MaterialScheme.PrimaryContainer),
            nameof(MaterialScheme.OnPrimaryContainer));
        AddAccent(base16[palette.Secondary],
            nameof(MaterialScheme.Secondary),
            nameof(MaterialScheme.OnSecondary),
            nameof(MaterialScheme.SecondaryContainer),
            nameof(MaterialScheme.OnSecondaryContainer));
        AddAccent(base16[palette.Tertiary],
            nameof(MaterialScheme.Tertiary),
            nameof(MaterialScheme.OnTertiary),
            nameof(MaterialScheme.TertiaryContainer),
            nameof(MaterialScheme.OnTertiaryContainer));
        AddAccent(base16[palette.Error],
            nameof(MaterialScheme.Error),
            nameof(MaterialScheme.OnError),
            nameof(MaterialScheme.ErrorContainer),
            nameof(MaterialScheme.OnErrorContainer));

        colors[nameof(MaterialScheme.InversePrimary)] = GetReadable(
            colors[nameof(MaterialScheme.Primary)], onSurface, TextContrast, !isDark);

        return colors;

        int GetSurface(int color, double toneOffset) =>
            WithTone(color, backgroundTone + direction * toneOffset);

        void AddAccent(int source, string accentRole, string onAccentRole,
            string containerRole, string onContainerRole)
        {
            var accent = GetReadable(source, surfaceContainerHigh, TextContrast, isDark);
            var container = Mix(accent, background,
                isDark ? DarkContainerMix : LightContainerMix);

            colors[accentRole] = accent;
            colors[onAccentRole] = GetReadable(background, accent, TextContrast, !isDark);
            colors[containerRole] = container;
            colors[onContainerRole] = GetReadable(accent, container, TextContrast, isDark);
        }
    }

    private static int WithTone(int color, double tone)
    {
        var hct = Hct.FromInt(color)!;
        return Hct.From(hct.Hue, hct.Chroma, Math.Clamp(tone, 0, 100))!.ToInt();
    }

    // Moves the tone of a color away from the background (keeping hue and
    // chroma) until it reaches the given contrast ratio.
    private static int GetReadable(int color, int background,
        double minContrast, bool lighter)
    {
        if (GetContrastRatio(color, background) >= minContrast)
        {
            return color;
        }

        var hct = Hct.FromInt(color)!;
        var step = lighter ? 1 : -1;

        for (var tone = Math.Round(hct.Tone) + step; tone is >= 0 and <= 100; tone += step)
        {
            var candidate = Hct.From(hct.Hue, hct.Chroma, tone)!.ToInt();

            if (GetContrastRatio(candidate, background) >= minContrast)
            {
                return candidate;
            }
        }

        return lighter ? White : Black;
    }

    private static double GetContrastRatio(int first, int second)
    {
        var firstLuminance = GetRelativeLuminance(first);
        var secondLuminance = GetRelativeLuminance(second);

        return (Math.Max(firstLuminance, secondLuminance) + 0.05) /
               (Math.Min(firstLuminance, secondLuminance) + 0.05);
    }

    private static double GetRelativeLuminance(int color)
    {
        return 0.2126 * Linear(16) + 0.7152 * Linear(8) + 0.0722 * Linear(0);

        double Linear(int shift)
        {
            var channel = ((color >> shift) & 0xFF) / 255.0;
            return channel <= 0.04045
                ? channel / 12.92
                : Math.Pow((channel + 0.055) / 1.055, 2.4);
        }
    }

    private static int Mix(int first, int second, double amount)
    {
        return unchecked((int)0xFF000000) |
               (Blend(16) << 16) |
               (Blend(8) << 8) |
               Blend(0);

        int Blend(int shift) => (int)Math.Round(
            Channel(first, shift) * (1 - amount) +
            Channel(second, shift) * amount);

        static int Channel(int color, int shift) => (color >> shift) & 0xFF;
    }
}
