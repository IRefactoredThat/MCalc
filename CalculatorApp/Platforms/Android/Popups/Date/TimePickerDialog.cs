using _Microsoft.Android.Resource.Designer;
using Android.Content.Res;
using Android.Graphics;
using Android.Views;
using Android.Widget;
using AndroidX.Fragment.App;
using CalculatorApp.Pages.Settings.Appearance;
using CalculatorApp.Pages.Settings.Typography;
using CalculatorApp.Platforms.Android.Common;
using CalculatorApp.PlatformShared.Services;
using Google.Android.Material.Chip;
using Google.Android.Material.Shape;
using Google.Android.Material.TimePicker;
using Microsoft.Maui.Platform;
using Attribute = Android.Resource.Attribute;
using Button = Android.Widget.Button;
using Color = Microsoft.Maui.Graphics.Color;
using Paint = Android.Graphics.Paint;
using View = Android.Views.View;

namespace CalculatorApp.Platforms.Android.Popups.Date;

/// <summary>
/// The stock Material clock dialog in the colors of the app. It picks hours and minutes.
/// </summary>
public class TimePickerDialog(AppearanceSettings appearanceSettings, TypographySettings typographySettings,
    IFontManager fontManager) : ITimePickerDialog
{
    // The space around the buttons of an alert dialog, such as the date picker.
    private const double ButtonEndMargin = 24;
    private const double ContentBottomPadding = 16;

    public void ShowTimePicker(TimeOnly initialTime, Action<TimeOnly> onTimeSelected)
    {
        if (Platform.CurrentActivity is not FragmentActivity activity)
        {
            return;
        }

        var picker = new MaterialTimePicker.Builder()
            .SetTimeFormat(TimeFormat.Clock24h)
            .SetInputMode(MaterialTimePicker.InputModeClock)
            .SetHour(initialTime.Hour)
            .SetMinute(initialTime.Minute)
            .SetTheme(ResourceConstant.Style.ThemeOverlay_Material3_MaterialTimePicker)
            .SetPositiveButtonText("Select")
            .SetNegativeButtonText("Cancel")
            .Build();

        picker.AddOnPositiveButtonClickListener(new ClickListener(() =>
            onTimeSelected(new TimeOnly(picker.Hour, picker.Minute))));
        picker.ShowNow(activity.SupportFragmentManager, nameof(TimePickerDialog));

        ApplyColors(picker);
    }

    // The picker takes its colors from the Android theme, which doesn't know the app's own
    // color scheme.
    private void ApplyColors(MaterialTimePicker picker)
    {
        if (picker.Dialog?.Window is not { } window || picker.View is not { } view)
        {
            return;
        }

        var primary = appearanceSettings.GetColorByName(nameof(MaterialScheme.Primary));
        var onSurface = appearanceSettings.GetColorByName(nameof(MaterialScheme.OnSurface));

        var shape = new ShapeAppearanceModel.Builder()
            .SetAllCorners(CornerFamily.Rounded, window.Context.ToPixels(28))
            .Build();
        var background = new MaterialShapeDrawable(shape);
        background.FillColor = ColorStateList.ValueOf(appearanceSettings
            .GetColorByName(nameof(MaterialScheme.SurfaceContainerHigh)).ToPlatform());
        window.SetBackgroundDrawable(background);

        // The time is typed on the keypad, so the dialog doesn't need its own text input.
        if (view.FindViewById(ResourceConstant.Id.material_timepicker_mode_button) is { } modeButton)
        {
            modeButton.Visibility = ViewStates.Invisible;
        }

        if (view.FindViewById(ResourceConstant.Id.header_title) is TextView title)
        {
            DialogFontApplier.Apply(title, fontManager, typographySettings);
            title.SetTextColor(onSurface.ToPlatform());
        }

        if (view.FindViewById(ResourceConstant.Id.material_clock_display) is ViewGroup display)
        {
            ApplyDisplayColors(display, onSurface);
        }

        if (view.FindViewById(ResourceConstant.Id.material_clock_face) is { } clockFace)
        {
            clockFace.SetBackgroundColor(appearanceSettings
                .GetColorByName(nameof(MaterialScheme.SurfaceContainerHighest)).ToPlatform());
        }

        if (view.FindViewById(ResourceConstant.Id.material_clock_hand) is { } clockHand)
        {
            // The hand draws itself in a color that can't be changed, so its layer is tinted.
            var paint = new Paint();
            paint.SetColorFilter(new PorterDuffColorFilter(
                primary.ToPlatform(), PorterDuff.Mode.SrcIn!));
            clockHand.SetLayerType(LayerType.Hardware, paint);
        }

        ApplyButtonSpacing(view);
        ApplyButton(view, ResourceConstant.Id.material_timepicker_ok_button, primary);
        ApplyButton(view, ResourceConstant.Id.material_timepicker_cancel_button, onSurface);
    }

    // The stock dialog puts its buttons much closer to the corner than an alert dialog does.
    private static void ApplyButtonSpacing(View view)
    {
        view.SetPaddingRelative(view.PaddingStart, view.PaddingTop, view.PaddingEnd,
            (int)view.Context.ToPixels(ContentBottomPadding));

        if (view.FindViewById(ResourceConstant.Id.material_timepicker_ok_button) is
            { LayoutParameters: ViewGroup.MarginLayoutParams layoutParameters } button)
        {
            layoutParameters.MarginEnd = (int)view.Context.ToPixels(ButtonEndMargin);
            button.LayoutParameters = layoutParameters;
        }
    }

    // The hour and minute, of which the checked one is being picked, and the colon.
    private void ApplyDisplayColors(ViewGroup display, Color onSurface)
    {
        for (var i = 0; i < display.ChildCount; i++)
        {
            if (display.GetChildAt(i) is Chip chip)
            {
                chip.ChipBackgroundColor = GetCheckedColors(
                    nameof(MaterialScheme.Primary), nameof(MaterialScheme.SurfaceContainerHighest));
                chip.SetTextColor(GetCheckedColors(
                    nameof(MaterialScheme.OnPrimary), nameof(MaterialScheme.OnSurface)));
            }
            else if (display.GetChildAt(i) is TextView colon)
            {
                colon.SetTextColor(onSurface.ToPlatform());
            }
        }
    }

    private ColorStateList GetCheckedColors(string checkedRole, string uncheckedRole) => new(
        [[Attribute.StateChecked], []],
        [
            appearanceSettings.GetColorByName(checkedRole).ToPlatform(),
            appearanceSettings.GetColorByName(uncheckedRole).ToPlatform(),
        ]);

    private void ApplyButton(View view, int buttonId, Color color)
    {
        if (view.FindViewById(buttonId) is Button button)
        {
            DialogFontApplier.Apply(button, fontManager, typographySettings);
            button.SetTextColor(color.ToPlatform());
            button.SetAllCaps(false);
        }
    }

    private sealed class ClickListener(Action onClick) : Java.Lang.Object, View.IOnClickListener
    {
        public void OnClick(View? view) => onClick();
    }
}
