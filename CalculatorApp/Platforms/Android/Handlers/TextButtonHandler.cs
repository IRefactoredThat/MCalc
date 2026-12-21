using Android.Util;
using CalculatorApp.PlatformShared.Visuals.TextButton;
using Microsoft.Maui.Handlers;
using Microsoft.Maui.Platform;
using Font = Microsoft.Maui.Font;
using View = Android.Views.View;

namespace CalculatorApp.Platforms.Android.Handlers;

public class TextButtonHandler() :
    ViewHandler<TextButton, TextButtonView>(Mapper)
{
    private static readonly
        IPropertyMapper<TextButton, TextButtonHandler> Mapper =
        new PropertyMapper<TextButton, TextButtonHandler>(ViewMapper)
        {
            [nameof(TextButton.DisplayText)] = MapDisplayText,
            [nameof(TextButton.TextColor)] = MapTextColor,
            [nameof(TextButton.TextOpacity)] = MapTextOpacity,
            [nameof(TextButton.FontFamily)] = MapFont,
            [nameof(TextButton.FontSize)] = MapFont,
            [nameof(TextButton.Padding)] = MapPadding,
            [nameof(TextButton.CornerRadius)] = MapCornerRadius,
            [nameof(TextButton.Stroke)] = MapStroke,
            [nameof(TextButton.StrokeThickness)] = MapStroke,
            [nameof(VisualElement.Background)] = MapBackground,
            [nameof(TextButton.Command)] = MapClickable,
            [nameof(TextButton.HasClickSubscribers)] = MapClickable,
            [nameof(TextButton.LongCommand)] = MapLongClickable,
            [nameof(TextButton.IconMotion)] = MapIconMotion,
            [nameof(TextButton.IconAnimation)] = MapIconAnimation
        };

    protected override TextButtonView CreatePlatformView()
    {
        var button = new TextButtonView(Context)
        {
            IsSizedByText = VirtualView.IsSizedByText
        };
        button.Click += OnButtonClick;
        button.LongClick += OnButtonLongClick;
        button.SetOnTouchListener(new PressTouchListener(VirtualView));
        return button;
    }

    protected override void DisconnectHandler(TextButtonView platformView)
    {
        platformView.Click -= OnButtonClick;
        platformView.LongClick -= OnButtonLongClick;
        platformView.SetOnTouchListener(null);
        base.DisconnectHandler(platformView);
    }

    private void OnButtonClick(object? sender, EventArgs e)
    {
        PlatformView.PlayIconMotion();
        VirtualView.SendClicked();
    }

    private void OnButtonLongClick(object? sender, View.LongClickEventArgs e)
    {
        if (!VirtualView.SendLongClicked())
        {
            VirtualView.SendClicked();
        }
    }

    private static void MapClickable(TextButtonHandler handler, TextButton view)
    {
        handler.PlatformView.Clickable =
            view.Command is not null || view.HasClickSubscribers;
    }

    private static void MapLongClickable(TextButtonHandler handler, TextButton view)
    {
        handler.PlatformView.LongClickable = view.LongCommand is not null;
    }

    private static void MapIconMotion(TextButtonHandler handler, TextButton view)
    {
        handler.PlatformView.IconMotion = view.IconMotion;
    }

    private static void MapIconAnimation(TextButtonHandler handler, TextButton view)
    {
        handler.PlatformView.IconAnimation = view.IconAnimation;
    }

    private static void MapDisplayText(TextButtonHandler handler, TextButton view)
    {
        handler.PlatformView.Text = view.DisplayText;
    }

    private static void MapTextColor(TextButtonHandler handler, TextButton view)
    {
        handler.PlatformView.SetTextColor(view.TextColor.ToPlatform());
    }

    private static void MapTextOpacity(TextButtonHandler handler, TextButton view)
    {
        handler.PlatformView.SetTextOpacity((float)view.TextOpacity);
    }

    private static void MapFont(TextButtonHandler handler, TextButton view)
    {
        var fontManager = handler.MauiContext!.Services.GetRequiredService<IFontManager>();
        var typeface = fontManager.GetTypeface(Font.OfSize(view.FontFamily, view.FontSize));
        var textSize = TypedValue.ApplyDimension(ComplexUnitType.Sp,
            (float)view.FontSize, handler.Context.Resources?.DisplayMetrics);

        handler.PlatformView.SetFont(typeface, textSize);
    }

    private static void MapPadding(TextButtonHandler handler, TextButton view)
    {
        var context = handler.Context;
        var padding = view.Padding;

        handler.PlatformView.SetPadding(
            (int)context.ToPixels(padding.Left),
            (int)context.ToPixels(padding.Top),
            (int)context.ToPixels(padding.Right),
            (int)context.ToPixels(padding.Bottom));
    }

    private static void MapCornerRadius(TextButtonHandler handler, TextButton view)
    {
        var context = handler.Context;
        var (topLeft, topRight, bottomLeft, bottomRight) = view.CornerRadius;

        handler.PlatformView.SetCornerRadii(
            context.ToPixels(topLeft),
            context.ToPixels(topRight),
            context.ToPixels(bottomRight),
            context.ToPixels(bottomLeft));
    }

    private static void MapStroke(TextButtonHandler handler, TextButton view)
    {
        var strokeWidth = (int)Math.Round(handler.Context.ToPixels(view.StrokeThickness));
        var strokeColor = (view.Stroke ?? Colors.Transparent).ToPlatform();
        handler.PlatformView.SetStroke(strokeWidth, strokeColor);
    }

    private static void MapBackground(TextButtonHandler handler, TextButton view)
    {
        var color = (view.BackgroundColor ?? Colors.Transparent).ToPlatform();
        handler.PlatformView.SetFillColor(color);
    }
}
