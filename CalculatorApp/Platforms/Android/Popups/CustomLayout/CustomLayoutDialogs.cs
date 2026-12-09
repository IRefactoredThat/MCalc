using _Microsoft.Android.Resource.Designer;
using Android.Content.Res;
using Android.Views;
using Android.Widget;
using CalculatorApp.Pages.Settings.Appearance;
using CalculatorApp.Pages.Settings.CustomLayout;
using CalculatorApp.Pages.Settings.Typography;
using CalculatorApp.Platforms.Android.Common;
using CalculatorApp.PlatformShared.Services;
using Google.Android.Material.Dialog;
using Google.Android.Material.Shape;
using Microsoft.Maui.Platform;
using Application = Microsoft.Maui.Controls.Application;
using DialogButtonType = Android.Content.DialogButtonType;
using ResourceStyle = Android.Resource.Style;

namespace CalculatorApp.Platforms.Android.Popups.CustomLayout;

public sealed class CustomLayoutDialogs(
    AppearanceSettings appearanceSettings,
    TypographySettings typographySettings,
    IFontManager fontManager) : ICustomLayoutDialog
{
    public void ShowPreview(CustomLayoutViewModel viewModel)
    {
        var activity = Platform.CurrentActivity;
        var mauiContext = Application.Current?.Windows[0].Handler?.MauiContext ??
            Application.Current?.Handler?.MauiContext;
        if (activity is null || mauiContext is null)
        {
            return;
        }

        var surface = appearanceSettings.GetColorByName(nameof(MaterialScheme.SurfaceContainerHigh));
        var onSurface = appearanceSettings.GetColorByName(nameof(MaterialScheme.OnSurface));
        var primary = appearanceSettings.GetColorByName(nameof(MaterialScheme.Primary));

        var content = new CustomLayoutPreviewView
        {
            BindingContext = viewModel,
            BackgroundColor = surface
        };
        var platformView = content.ToPlatform(mauiContext);
        var height = (int)(activity.Resources!.DisplayMetrics!.HeightPixels * 0.6);

        var container = new FrameLayout(activity);
        container.SetBackgroundColor(surface.ToPlatform());
        container.AddView(platformView, new FrameLayout.LayoutParams(
            ViewGroup.LayoutParams.MatchParent, height));
        container.SetPadding((int)activity.ToPixels(12), (int)activity.ToPixels(12),
            (int)activity.ToPixels(12), (int)activity.ToPixels(12));

        var builder = new MaterialAlertDialogBuilder(activity);
        builder.SetTitle("Preview");
        builder.SetView(container);
        builder.SetNegativeButton("Close", (_, _) => { });

        var dialog = builder.Create();
        if (dialog.Window is not null)
        {
            dialog.Window.SetWindowAnimations(ResourceStyle.AnimationDialog);
            var radius = activity.ToPixels(28);
            var shape = new ShapeAppearanceModel.Builder()
                .SetAllCorners(CornerFamily.Rounded, radius)
                .Build();
            var drawable = new MaterialShapeDrawable(shape);
            drawable.FillColor = ColorStateList.ValueOf(surface.ToPlatform());
            dialog.Window.SetBackgroundDrawable(drawable);
        }

        dialog.Show();
        DialogFontApplier.Apply(dialog, fontManager, typographySettings);

        if (dialog.FindViewById<TextView>(ResourceConstant.Id.alertTitle) is { } title)
        {
            title.SetTextColor(onSurface.ToPlatform());
        }

        var negative = dialog.GetButton((int)DialogButtonType.Negative);
        if (negative is null)
        {
            return;
        }

        negative.SetTextColor(primary.ToPlatform());
        negative.SetAllCaps(false);
    }
}
