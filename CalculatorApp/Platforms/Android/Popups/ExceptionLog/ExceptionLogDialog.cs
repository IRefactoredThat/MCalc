using _Microsoft.Android.Resource.Designer;
using Android.App;
using Android.Content.Res;
using Android.Views;
using Android.Widget;
using AndroidX.RecyclerView.Widget;
using CalculatorApp.Pages.Settings.App;
using CalculatorApp.Pages.Settings.Appearance;
using CalculatorApp.Pages.Settings.Typography;
using CalculatorApp.Platforms.Android.Common;
using CalculatorApp.PlatformShared.Services;
using Google.Android.Material.Dialog;
using Google.Android.Material.Shape;
using Microsoft.Maui.Platform;
using Color = Microsoft.Maui.Graphics.Color;
using DialogButtonType = Android.Content.DialogButtonType;
using Orientation = Android.Widget.Orientation;
using ResourceStyle = Android.Resource.Style;

namespace CalculatorApp.Platforms.Android.Popups.ExceptionLog;

public class ExceptionLogDialog(
    AppSettings appSettings,
    AppearanceSettings appearanceSettings,
    TypographySettings typographySettings,
    IFontManager fontManager) : IExceptionLogDialog
{
    public void ShowExceptionLog()
    {
        var activity = Platform.CurrentActivity;
        if (activity is null)
        {
            return;
        }

        var primary = appearanceSettings.GetColorByName(nameof(MaterialScheme.Primary));
        var surface = appearanceSettings.GetColorByName(nameof(MaterialScheme.SurfaceContainerHigh));
        var onSurface = appearanceSettings.GetColorByName(nameof(MaterialScheme.OnSurface));
        var onSurfaceVariant = appearanceSettings.GetColorByName(nameof(MaterialScheme.OnSurfaceVariant));
        var error = appearanceSettings.GetColorByName(nameof(MaterialScheme.Error));
        var entrySurface = appearanceSettings.GetColorByName(nameof(MaterialScheme.SurfaceContainer));

        var container = new LinearLayout(activity)
        {
            Orientation = Orientation.Vertical
        };
        container.SetPadding(
            (int)activity.ToPixels(24),
            (int)activity.ToPixels(8),
            (int)activity.ToPixels(24),
            (int)activity.ToPixels(8));

        var exceptions = appSettings.Exceptions;
        var builder = new MaterialAlertDialogBuilder(activity);
        builder.SetTitle("Error log");
        builder.SetView(container);
        builder.SetNegativeButton("Close", (_, _) => { });

        if (exceptions.Count == 0)
        {
            container.AddView(CreateEmptyView(activity, onSurfaceVariant));
        }
        else
        {
            var recycler = new RecyclerView(activity)
            {
                VerticalScrollBarEnabled = false,
                OverScrollMode = OverScrollMode.IfContentScrolls
            };
            recycler.SetLayoutManager(new LinearLayoutManager(activity));
            var adapter = new ExceptionAdapter(
                activity,
                exceptions,
                CopyException,
                typographySettings,
                fontManager,
                entrySurface,
                error,
                onSurfaceVariant);
            container.AddView(recycler);
            recycler.SetAdapter(adapter);
            recycler.ScrollToPosition(exceptions.Count - 1);

            builder.SetPositiveButton("Copy", (_, _) =>
                appSettings.CopyErrorsCommand.Execute(null));
            builder.SetNeutralButton("Clear", (_, _) =>
            {
                appSettings.ClearErrorsCommand.Execute(null);
                adapter.NotifyDataSetChanged();
            });
        }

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

        var positive = dialog.GetButton((int)DialogButtonType.Positive);
        var negative = dialog.GetButton((int)DialogButtonType.Negative);
        var neutral = dialog.GetButton((int)DialogButtonType.Neutral);

        if (positive is not null)
        {
            positive.SetTextColor(primary.ToPlatform());
            positive.SetAllCaps(false);
        }
        if (negative is not null)
        {
            negative.SetTextColor(onSurface.ToPlatform());
            negative.SetAllCaps(false);
        }
        if (neutral is not null)
        {
            neutral.SetTextColor(error.ToPlatform());
            neutral.SetAllCaps(false);
        }

        if (dialog.FindViewById<TextView>(ResourceConstant.Id.alertTitle) is { } title)
        {
            title.SetTextColor(onSurface.ToPlatform());
        }
    }

    private static TextView CreateEmptyView(Activity activity, Color onSurfaceVariant)
    {
        var empty = new TextView(activity)
        {
            Text = "No exceptions were thrown",
            Gravity = GravityFlags.Center
        };
        empty.SetTextColor(onSurfaceVariant.ToPlatform());
        empty.SetPadding(0, (int)activity.ToPixels(24), 0, (int)activity.ToPixels(24));
        return empty;
    }

    private static void CopyException(CapturedException exception)
    {
        var text = $"{exception.Time:yyyy-MM-dd HH:mm:ss}" +
            $"{Environment.NewLine}{exception.Message}" +
            $"{Environment.NewLine}{exception.StackTrace}";
        _ = Clipboard.SetTextAsync(text);
    }
}
