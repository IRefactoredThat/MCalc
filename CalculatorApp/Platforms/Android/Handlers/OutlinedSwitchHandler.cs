using Android.Content.Res;
using CalculatorApp.PlatformShared.Visuals.OutlinedSwitch;
using Google.Android.Material.MaterialSwitch;
using Microsoft.Maui.Handlers;
using Microsoft.Maui.Platform;
using AndroidAttribute = Android.Resource.Attribute;
using AndroidColor = Android.Graphics.Color;

namespace CalculatorApp.Platforms.Android.Handlers;

// MAUI's Material 3 switch handler creates a MaterialSwitch but never tints its track
// outline, so this fixes that
public class OutlinedSwitchHandler : SwitchHandler2
{
    public override void SetVirtualView(IView view)
    {
        base.SetVirtualView(view);
        UpdateTrackOutline();
    }

    public override void UpdateValue(string property)
    {
        base.UpdateValue(property);
        if (property == nameof(OutlinedSwitch.TrackOutlineColor))
        {
            UpdateTrackOutline();
        }
    }

    private void UpdateTrackOutline()
    {
        if (VirtualView is not OutlinedSwitch outlinedSwitch
            || PlatformView is not MaterialSwitch materialSwitch)
        {
            return;
        }

        materialSwitch.TrackDecorationTintList = new ColorStateList(
            [
                [AndroidAttribute.StateChecked],
                [],
            ],
            [
                AndroidColor.Transparent.ToArgb(),
                outlinedSwitch.TrackOutlineColor.ToPlatform().ToArgb(),
            ]);
    }
}
