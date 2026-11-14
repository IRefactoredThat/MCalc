using System.Runtime.CompilerServices;
using AndroidX.AppCompat.Widget;
using Microsoft.Maui.Handlers;

namespace CalculatorApp.Platforms.Android.Handlers;

public static class FontReapplyMapping
{
    private const string Key = "FontReapply";

    private static readonly ConditionalWeakTable<AppCompatTextView, object> Hooked = new();

    public static void Register(IFontManager fontManager)
    {
        LabelHandler.Mapper.AppendToMapping(Key, (handler, view) =>
        {
            if (handler.PlatformView is not { } textView ||
                Hooked.TryGetValue(textView, out _))
            {
                return;
            }

            Hooked.Add(textView, new object());

            textView.LayoutChange += (_, _) =>
            {
                var requested = fontManager.GetTypeface(handler.VirtualView.Font);

                if (requested is not null && textView.Typeface?.Equals(requested) != true)
                {
                    textView.Typeface = requested;
                }
            };
        });
    }
}
