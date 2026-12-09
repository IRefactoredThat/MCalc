using Android.Content;
using Android.Graphics.Drawables;
using Android.Util;
using Android.Views;
using Android.Widget;
using CalculatorApp.Pages.Settings.Appearance;
using CalculatorApp.Pages.Settings.Typography;
using CalculatorApp.PlatformShared.Services;
using Microsoft.Maui.Platform;
using AColor = Android.Graphics.Color;
using ATypeface = Android.Graphics.Typeface;
using AView = Android.Views.View;
using AListView = Android.Widget.ListView;
using Font = Microsoft.Maui.Font;
using ResourceLayout = Android.Resource.Layout;
using TypefaceStyle = Android.Graphics.TypefaceStyle;

namespace CalculatorApp.Platforms.Android.Menus;

public sealed class AndroidPopupMenu(
    AppearanceSettings appearanceSettings,
    TypographySettings typographySettings,
    IFontManager fontManager) : IPopupMenu
{
    public bool TryShow(VisualElement anchor, IReadOnlyList<int> options, Action<int> onSelect)
    {
        if (Platform.CurrentActivity is not { } context ||
            anchor.Handler?.PlatformView is not AView platformAnchor)
        {
            return false;
        }

        var background = appearanceSettings.GetColorByName(nameof(MaterialScheme.SurfaceContainerHighest)).ToPlatform();
        var foreground = appearanceSettings.GetColorByName(nameof(MaterialScheme.OnSurface)).ToPlatform();

        var textSize = (float)(typographySettings.DialogTextScale * TypographySettings.DialogTextSize);
        var typeface = fontManager.GetTypeface(Font.OfSize(typographySettings.AppFont, textSize));

        var drawable = new GradientDrawable();
        drawable.SetColor(background);
        drawable.SetCornerRadius(30);

        var width = Math.Max(platformAnchor.Width, (int)context.ToPixels(140));
        var adapter = new ThemedAdapter(context, [.. options.Select(option => option.ToString())],
            background, foreground, typeface, textSize);
        var listView = new AListView(context)
        {
            Adapter = adapter,
            Background = drawable,
            Divider = null,
            DividerHeight = 0,
        };

        var sample = adapter.GetView(0, null, listView);
        sample.Measure(
            AView.MeasureSpec.MakeMeasureSpec(width, MeasureSpecMode.Exactly),
            AView.MeasureSpec.MakeMeasureSpec(0, MeasureSpecMode.Unspecified));

        var rowHeight = Math.Max(sample.MeasuredHeight, (int)context.ToPixels(48));
        var height = rowHeight * options.Count + listView.PaddingTop + listView.PaddingBottom;
        listView.LayoutParameters = new ViewGroup.LayoutParams(width, height);

        var popup = new PopupWindow(context)
        {
            ContentView = listView,
            Width = width,
            Height = height,
            OutsideTouchable = true,
            Focusable = true,
            Elevation = context.ToPixels(3)
        };
        popup.SetBackgroundDrawable(drawable);

        listView.ItemClick += (_, args) =>
        {
            if (args.Position >= 0 && args.Position < options.Count)
            {
                onSelect(options[args.Position]);
            }
            popup.Dismiss();
        };

        popup.ShowAsDropDown(platformAnchor);
        return true;
    }

    private sealed class ThemedAdapter(
        Context context, string[] items, AColor background,
        AColor foreground, ATypeface? typeface, float textSize)
        : ArrayAdapter<string>(context, ResourceLayout.SimpleListItem1, items)
    {
        public override AView GetView(int position, AView? convertView, ViewGroup parent)
        {
            var view = base.GetView(position, convertView, parent);
            if (view is not TextView textView)
            {
                return view;
            }

            textView.SetTextColor(foreground);
            textView.SetBackgroundColor(background);
            textView.Gravity = GravityFlags.Center;
            textView.SetPadding(16, 12, 16, 12);

            if (typeface is not null)
            {
                textView.SetTypeface(typeface, TypefaceStyle.Normal);
            }

            textView.SetTextSize(ComplexUnitType.Sp, textSize);
            return view;
        }
    }
}
