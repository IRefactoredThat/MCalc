using _Microsoft.Android.Resource.Designer;
using Android.Content;
using Android.Views;
using Android.Widget;
using CalculatorApp.Pages.Settings.Appearance;
using CalculatorApp.Pages.Settings.Typography;
using CalculatorApp.Platforms.Android.Common;
using Microsoft.Maui.Platform;
using AView = Android.Views.View;

namespace CalculatorApp.Platforms.Android.Popups.ChangeLog;

public sealed class ReleaseNoteAdapter(
    Context context,
    string[] items,
    TypographySettings typographySettings,
    AppearanceSettings appearanceSettings,
    IFontManager fontManager)
    : ArrayAdapter<string>(context, ResourceConstant.Layout.mtrl_alert_select_dialog_item, items)
{
    public override AView GetView(int position, AView? convertView, ViewGroup parent)
    {
        var view = base.GetView(position, convertView, parent);
        if (view is TextView textView)
        {
            var startInset = Context.ToPixels(24) + 0.5f;
            textView.SetPaddingRelative(
                (int)startInset,
                textView.PaddingTop,
                textView.PaddingEnd,
                textView.PaddingBottom);
            textView.SetTextColor(appearanceSettings
                .GetColorByName(nameof(MaterialScheme.OnSurface))
                .ToPlatform());
        }
        DialogFontApplier.Apply(view, fontManager, typographySettings);
        return view;
    }
}
