using CalculatorApp.Pages.Calculator.Input;
using Microsoft.Maui.Handlers;
using Microsoft.Maui.Platform;

namespace CalculatorApp.Platforms.Android.Handlers;

public class CalculatorInputHandler() : EntryHandler(InputMapper)
{
    private static readonly
        IPropertyMapper<CalculatorInput, CalculatorInputHandler> InputMapper =
        new PropertyMapper<CalculatorInput, CalculatorInputHandler>(Mapper)
        {
            [nameof(CalculatorInput.CursorColor)] = MapCursorColor,
            [nameof(InputView.CursorPosition)] = MapCursorPosition,
            [nameof(CalculatorInput.NormalizePosition)] = MapNormalizePosition
        };

    protected override MauiAppCompatEditText CreatePlatformView() =>
        new CursorAwareEditText(Context);

    protected override void ConnectHandler(MauiAppCompatEditText platformView)
    {
        base.ConnectHandler(platformView);
        platformView.SetPadding(0, 0, 0, 0);
        platformView.SetCursorVisible(true);
        platformView.Background = null;
    }

    private static void MapCursorColor(CalculatorInputHandler handler, CalculatorInput view)
    {
        if (handler.PlatformView is CursorAwareEditText editText)
        {
            editText.SetCursorColor(view.CursorColor);
        }
    }

    private static void MapCursorPosition(CalculatorInputHandler handler, CalculatorInput view)
    {
        var textLength = handler.PlatformView.Text?.Length ?? 0;
        var cursorPosition = int.Clamp(view.CursorPosition, 0, textLength);
        handler.PlatformView.SetSelection(cursorPosition);
    }

    private static void MapNormalizePosition(CalculatorInputHandler handler,
        CalculatorInput view)
    {
        if (handler.PlatformView is CursorAwareEditText editText)
        {
            editText.NormalizeCursorPosition = view.NormalizePosition;
        }
    }
}
