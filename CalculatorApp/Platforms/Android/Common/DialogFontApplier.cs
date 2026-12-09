using _Microsoft.Android.Resource.Designer;
using Android.App;
using Android.Util;
using Android.Views;
using Android.Widget;
using CalculatorApp.Pages.Settings.Typography;
using Font = Microsoft.Maui.Font;
using TypefaceStyle = Android.Graphics.TypefaceStyle;
using View = Android.Views.View;

namespace CalculatorApp.Platforms.Android.Common;

public static class DialogFontApplier
{
    public static void Apply(
        Dialog? dialog,
        IFontManager fontManager,
        TypographySettings typographySettings)
    {
        if (dialog?.Window?.DecorView is not { } decorView)
        {
            return;
        }

        Apply(decorView, fontManager, typographySettings);
    }

    public static void Apply(
        View view,
        IFontManager fontManager,
        TypographySettings typographySettings)
    {
        if (view is TextView textView)
        {
            var isTitle = textView.Id == ResourceConstant.Id.alertTitle;
            var fontFamily = typographySettings.AppFont;
            var fontSize = isTitle ? typographySettings.DialogTitleScale * TypographySettings.DialogTitleSize
                : typographySettings.DialogTextScale * TypographySettings.DialogTextSize;

            var typeface = fontManager.GetTypeface(Font.OfSize(fontFamily, fontSize));
            var style = textView.Typeface?.Style ?? TypefaceStyle.Normal;

            textView.SetTypeface(typeface, style);
            textView.SetTextSize(ComplexUnitType.Sp, (float)fontSize);
        }

        if (view is not ViewGroup viewGroup)
        {
            return;
        }

        for (var i = 0; i < viewGroup.ChildCount; i++)
        {
            if (viewGroup.GetChildAt(i) is { } child)
            {
                Apply(child, fontManager, typographySettings);
            }
        }
    }
}
