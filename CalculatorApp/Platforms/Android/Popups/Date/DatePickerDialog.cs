using Android.Content.Res;
using Android.Views;
using Android.Widget;
using CalculatorApp.Pages.Date.Calendar;
using CalculatorApp.Pages.Settings.Appearance;
using CalculatorApp.Pages.Settings.Typography;
using CalculatorApp.Platforms.Android.Common;
using CalculatorApp.PlatformShared.Services;
using Google.Android.Material.Dialog;
using Google.Android.Material.Shape;
using Microsoft.Maui.Platform;
using Application = Microsoft.Maui.Controls.Application;
using DialogButtonType = Android.Content.DialogButtonType;
using ResourceStyle = Android.Resource.Style;

namespace CalculatorApp.Platforms.Android.Popups.Date;

public class DatePickerDialog(AppearanceSettings appearanceSettings, TypographySettings typographySettings,
    IFontManager fontManager) : IDatePickerDialog
{
    private const double CalendarHeight = 336;
    private const double MaxScreenHeightFraction = 0.6;

    public void ShowDatePicker(DateOnly initialDate, Action<DateOnly> onDateSelected)
    {
        var activity = Platform.CurrentActivity;
        var mauiContext = Application.Current?.Windows[0].Handler?.MauiContext;
        if (activity is null || mauiContext is null)
        {
            return;
        }

        var primary = appearanceSettings.GetColorByName(nameof(MaterialScheme.Primary));
        var surface = appearanceSettings.GetColorByName(nameof(MaterialScheme.SurfaceContainerHigh));
        var onSurface = appearanceSettings.GetColorByName(nameof(MaterialScheme.OnSurface));

        var calendar = new DateCalendar(initialDate);
        var height = Math.Min(activity.ToPixels(CalendarHeight),
            activity.Resources!.DisplayMetrics!.HeightPixels * MaxScreenHeightFraction);
        var padding = (int)activity.ToPixels(12);

        var container = new FrameLayout(activity);
        container.SetPadding(padding, padding, padding, 0);
        container.AddView(calendar.ToPlatform(mauiContext), new FrameLayout.LayoutParams(
            ViewGroup.LayoutParams.MatchParent, (int)height));

        var builder = new MaterialAlertDialogBuilder(activity);
        builder.SetView(container);
        builder.SetNegativeButton("Cancel", (_, _) => { });
        builder.SetPositiveButton("Select", (_, _) => onDateSelected(calendar.SelectedDate));

        var dialog = builder.Create();
        if (dialog.Window is not null)
        {
            dialog.Window.SetWindowAnimations(ResourceStyle.AnimationDialog);

            var radius = activity.ToPixels(28);
            var shape = new ShapeAppearanceModel.Builder()
                .SetAllCorners(CornerFamily.Rounded, radius)
                .Build();

            var drawable = new MaterialShapeDrawable(shape)
            {
                FillColor = ColorStateList.ValueOf(surface.ToPlatform())
            };
            dialog.Window.SetBackgroundDrawable(drawable);
        }

        dialog.Show();

        var positive = dialog.GetButton((int)DialogButtonType.Positive);
        var negative = dialog.GetButton((int)DialogButtonType.Negative);

        if (positive is not null)
        {
            DialogFontApplier.Apply(positive, fontManager, typographySettings);
            positive.SetTextColor(primary.ToPlatform());
            positive.SetAllCaps(false);
        }
        if (negative is not null)
        {
            DialogFontApplier.Apply(negative, fontManager, typographySettings);
            negative.SetTextColor(onSurface.ToPlatform());
            negative.SetAllCaps(false);
        }
    }
}
