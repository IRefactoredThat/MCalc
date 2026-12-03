using _Microsoft.Android.Resource.Designer;
using Android.Util;
using Android.Widget;
using CalculatorApp.SettingsPage.Appearance;
using CalculatorApp.SettingsPage.Typography;
using Google.Android.Material.Snackbar;
using Microsoft.Maui.Platform;
using Font = Microsoft.Maui.Font;
using View = Android.Views.View;
using TypefaceStyle = Android.Graphics.TypefaceStyle;
using Id = Android.Resource.Id;

namespace CalculatorApp.Platforms.Android.Alerts;

public static class UserMessageDisplayer
{
    private sealed class SnackbarActionClickListener(Action? action) : Java.Lang.Object, View.IOnClickListener
    {
        public void OnClick(View? v) => action?.Invoke();
    }

    // Relying on snackbar tinting since Material Flag in project in combination
    // with MAUI's way of coloring (the MaterialDrawable) doesn't allow for customization
    private static Snackbar? _platformSnackbar;

    public static void ShowAndroidMessage(IFontManager fontManager, AppearanceSettings appearanceSettings,
        TypographySettings typographySettings, string message, Action? action, int duration)
    {
        _platformSnackbar?.Dismiss();

        var backgroundColor = appearanceSettings.GetColorByName(nameof(MaterialScheme.SurfaceVariant));
        var textColor = appearanceSettings.GetColorByName(nameof(MaterialScheme.OnSurfaceVariant));
        var actionTextColor = appearanceSettings.GetColorByName(nameof(MaterialScheme.OnSurface));

        var parentView = Application.Current?.Windows[0]
            .Page?.Handler?.PlatformView as View ??
                Platform.CurrentActivity?.Window?
                    .DecorView.FindViewById(Id.Content)
             ?? throw new InvalidOperationException("Unable to create snackbar");

        _platformSnackbar = Snackbar.Make(parentView, message, duration);

        _platformSnackbar.SetBackgroundTint(backgroundColor.ToPlatform());
        _platformSnackbar.SetTextColor(textColor.ToPlatform());
        _platformSnackbar.SetActionTextColor(actionTextColor.ToPlatform());
        _platformSnackbar.SetAction("OK", new SnackbarActionClickListener(action));

        var fontSize = (float)TypographySettings.GetCurrentSize(
            nameof(TypographySettings.SnackbarSize), TypographySettings.SnackbarSize);
        var platformFont = fontManager.GetTypeface(Font.OfSize(typographySettings.AppFont, fontSize));

        var messageView = _platformSnackbar.View.FindViewById<TextView>(ResourceConstant.Id.snackbar_text);
        if (messageView is not null)
        {
            messageView.SetMaxLines(10);
            messageView.SetTextSize(ComplexUnitType.Dip, fontSize);
            messageView.SetTypeface(platformFont, TypefaceStyle.Normal);
        }

        var actionView = _platformSnackbar.View.FindViewById<TextView>(ResourceConstant.Id.snackbar_action);
        if (actionView is not null)
        {
            actionView.SetTextSize(ComplexUnitType.Dip, fontSize);
            actionView.SetTypeface(platformFont, TypefaceStyle.Normal);
        }

        SetLayoutParametersForView(_platformSnackbar.View);

        _platformSnackbar.Show();
    }

    private static void SetLayoutParametersForView(View snackbarView)
    {
        if (Application.Current?.Windows[0].Page is not { } mainPage
            || mainPage.Navigation.ModalStack.Count == 0
            || snackbarView.Context?.Resources is null)
        {
            return;
        }

        var resourceId = snackbarView.Context.Resources.GetIdentifier(
            "navigation_bar_height", "dimen", "android");
        var navBarHeight = snackbarView.Context.Resources.GetDimensionPixelSize(resourceId);
        if (snackbarView.LayoutParameters is FrameLayout.LayoutParams layoutParameters)
        {
            layoutParameters.SetMargins(layoutParameters.LeftMargin, layoutParameters.TopMargin,
                layoutParameters.RightMargin, layoutParameters.BottomMargin + navBarHeight);
            snackbarView.LayoutParameters = layoutParameters;
        }
    }
}
