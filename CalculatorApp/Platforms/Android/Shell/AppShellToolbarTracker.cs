using Android.Util;
using AndroidX.DrawerLayout.Widget;
using CalculatorApp.Pages.Settings.Typography;
using CalculatorApp.Resources.Fonts;
using Microsoft.Maui.Controls.Platform.Compatibility;
using Microsoft.Maui.Platform;
using AToolbar = AndroidX.AppCompat.Widget.Toolbar;
using Font = Microsoft.Maui.Font;
using MauiShell = Microsoft.Maui.Controls.Shell;

namespace CalculatorApp.Platforms.Android.Shell;

public class AppShellToolbarTracker(IShellContext shellContext, AToolbar toolbar, DrawerLayout drawerLayout)
    : ShellToolbarTracker(shellContext, toolbar, drawerLayout)
{
    // Drop menu icon by a bit due to size differences
    private const float MenuDrop = 0.25f;

    protected override void UpdateToolbarIconAccessibilityText(AToolbar toolbar, MauiShell shell)
    {
        base.UpdateToolbarIconAccessibilityText(toolbar, shell);

        if (toolbar.NavigationIcon is not null && MauiContext is { } mauiContext)
        {
            toolbar.NavigationIcon = CreateIcon(toolbar, shell, mauiContext);
        }
    }

    private GlyphDrawable CreateIcon(AToolbar toolbar, MauiShell shell, IMauiContext mauiContext)
    {
        var fontManager = mauiContext.Services.GetRequiredService<IFontManager>();
        var fontSize = TypographySettings.GetCurrentSize(nameof(TypographySettings.IconSize),
            TypographySettings.IconSize);
        var size = TypedValue.ApplyDimension(ComplexUnitType.Sp, (float)fontSize,
            toolbar.Resources!.DisplayMetrics);

        return new GlyphDrawable(
            CanNavigateBack ? MaterialSymbols.Back : MaterialSymbols.Menu,
            fontManager.GetTypeface(Font.OfSize(TypographySettings.Icons, fontSize)),
            size,
            MauiShell.GetForegroundColor(shell).ToPlatform(),
            verticalOffset: CanNavigateBack ? 0 : MenuDrop * size);
    }
}
