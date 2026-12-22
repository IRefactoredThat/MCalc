using Android.Animation;
using Android.Provider;
using Android.Util;
using AndroidX.DrawerLayout.Widget;
using CalculatorApp.Pages.Settings.Animations;
using CalculatorApp.Pages.Settings.Typography;
using CalculatorApp.Resources.Fonts;
using Microsoft.Maui.Controls.Platform.Compatibility;
using Microsoft.Maui.Platform;
using AToolbar = AndroidX.AppCompat.Widget.Toolbar;
using Font = Microsoft.Maui.Font;
using MauiShell = Microsoft.Maui.Controls.Shell;
using Runnable = Java.Lang.Runnable;

namespace CalculatorApp.Platforms.Android.Shell;

public class AppShellToolbarTracker : ShellToolbarTracker
{
    private readonly MauiShell _shell;
    private GlyphDrawable? _navigationIcon;

    public AppShellToolbarTracker(IShellContext shellContext, AToolbar toolbar,
        DrawerLayout drawerLayout) : base(shellContext, toolbar, drawerLayout)
    {
        // The arrow comes in from outside its button.
        toolbar.SetClipChildren(false);
        _shell = shellContext.Shell;
        _shell.Navigating += OnNavigating;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _shell.Navigating -= OnNavigating;
        }

        base.Dispose(disposing);
    }

    private void OnNavigating(object? sender, ShellNavigatingEventArgs e)
    {
        if (e.Cancelled ||
            e.Source is not (ShellNavigationSource.Pop or ShellNavigationSource.PopToRoot) ||
            _navigationIcon is not { Glyph: MaterialSymbols.Back } arrow ||
            MauiContext is not { } mauiContext)
        {
            return;
        }

        var iconAnimation = GetShellIconAnimation(mauiContext);
        var isBackToTopPage = e.Source is ShellNavigationSource.PopToRoot ||
            _shell.Navigation.NavigationStack.Count <= 2;

        if (isBackToTopPage)
        {
            arrow.MorphTo(MaterialSymbols.Menu, iconAnimation);
        }
        else
        {
            arrow.SlideThrough(iconAnimation);
        }
    }

    //Arrow remains off-screen with system animations turned off, so don't animate it
    private static IconAnimation GetShellIconAnimation(IMauiContext mauiContext) =>
        AreSystemAnimationsEnabled(mauiContext)
            ? mauiContext.Services.GetRequiredService<AnimationSettings>().ShellIconAnimation
            : IconAnimation.None;

    private static bool AreSystemAnimationsEnabled(IMauiContext mauiContext) =>
        OperatingSystem.IsAndroidVersionAtLeast(26)
            ? ValueAnimator.AreAnimatorsEnabled()
            : Settings.Global.GetFloat(mauiContext.Context?.ContentResolver,
                Settings.Global.AnimatorDurationScale, 1) > 0;

    protected override void UpdateToolbarIconAccessibilityText(AToolbar toolbar, MauiShell shell)
    {
        base.UpdateToolbarIconAccessibilityText(toolbar, shell);

        if (toolbar.NavigationIcon is null || MauiContext is not { } mauiContext)
        {
            return;
        }

        var glyph = CanNavigateBack ? MaterialSymbols.Back : MaterialSymbols.Menu;
        var fontSize = TypographySettings.GetCurrentSize(nameof(TypographySettings.IconSize),
            TypographySettings.IconSize);
        var typeface = mauiContext.Services.GetRequiredService<IFontManager>()
            .GetTypeface(Font.OfSize(TypographySettings.Icons, fontSize));
        var size = TypedValue.ApplyDimension(ComplexUnitType.Sp, (float)fontSize,
            toolbar.Resources!.DisplayMetrics);
        var color = MauiShell.GetForegroundColor(shell).ToPlatform();

        if (_navigationIcon is { } currentIcon &&
            currentIcon.LooksLike(glyph, typeface, size, color))
        {
            toolbar.NavigationIcon = currentIcon;
            return;
        }

        var icon = new GlyphDrawable(glyph, typeface, size, color);
        var iconAnimation = GetShellIconAnimation(mauiContext);

        if (iconAnimation is not IconAnimation.None &&
            _navigationIcon is { } previousIcon && previousIcon.Glyph != glyph)
        {
            icon.TakeOverLines(previousIcon);

            if (glyph is MaterialSymbols.Back)
            {
                toolbar.PostOnAnimation(new Runnable(() => icon.MorphTo(glyph, iconAnimation)));
            }
            else
            {
                icon.MorphTo(glyph, iconAnimation);
            }
        }

        toolbar.NavigationIcon = icon;
        _navigationIcon = icon;
    }
}
