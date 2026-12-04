using Android.Content;
using Android.Views;
using Android.Widget;
using CalculatorApp.SettingsPage.Typography;
using Microsoft.Maui.Platform;
using AView = Android.Views.View;
using ResourceLayout = Android.Resource.Layout;

namespace CalculatorApp.Platforms.Android.Alerts;

public sealed class ReleaseNoteAdapter(
    Context context,
    string[] items,
    TypographySettings typographySettings,
    IFontManager fontManager)
    : ArrayAdapter<string>(context, GetItemLayout(context), items)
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
        }
        DialogFontApplier.Apply(view, fontManager, typographySettings);
        return view;
    }

    private static int GetItemLayout(Context context)
    {
        var layoutId = context.Resources?.GetIdentifier(
            "mtrl_alert_select_dialog_item", "layout", context.PackageName) ?? 0;
        return layoutId != 0 ? layoutId : ResourceLayout.SimpleListItem1;
    }
}
