using Android.Graphics.Drawables;
using Microsoft.Maui.Platform;
using Android.Views;
using AndroidX.CoordinatorLayout.Widget;
using AndroidX.Core.View;
using CalculatorApp.PlatformShared.Visuals.BottomSheet;
using Google.Android.Material.BottomSheet;
using Microsoft.Maui.Handlers;
using View = Android.Views.View;

namespace CalculatorApp.Platforms.Android.Handlers;

internal sealed class BottomSheetStateCallback(BottomSheetHandler handler)
    : BottomSheetBehavior.BottomSheetCallback
{
    public override void OnStateChanged(View bottomSheet, int newState)
    {
        switch (newState)
        {
            case BottomSheetBehavior.StateHidden:
                if (!handler.IsAwaitingLayout && handler.VirtualView.IsOpen)
                {
                    handler.VirtualView.IsOpen = false;
                }
                break;

            case BottomSheetBehavior.StateExpanded:
                if (!handler.VirtualView.IsOpen)
                {
                    handler.VirtualView.IsOpen = true;
                }
                break;
        }
    }

    public override void OnSlide(View bottomSheet, float slideOffset) { }
}

internal sealed class ContentLayoutListener(BottomSheetHandler handler)
    : Java.Lang.Object, ViewTreeObserver.IOnGlobalLayoutListener
{
    public void OnGlobalLayout() => handler.OnContentGlobalLayout();
}

public class BottomSheetHandler()
    : ViewHandler<BottomSheet, CoordinatorLayout>(Mapper)
{
    private BottomSheetBehavior? _behavior;
    private GradientDrawable? _drawable;
    private BottomSheetBehavior.BottomSheetCallback? _callback;
    private ContentLayoutListener? _layoutListener;

    internal bool IsAwaitingLayout => _layoutListener is not null;

    private static readonly IPropertyMapper<BottomSheet, BottomSheetHandler> Mapper =
        new PropertyMapper<BottomSheet, BottomSheetHandler>(ViewMapper)
        {
            [nameof(BottomSheet.Content)] = MapContent,
            [nameof(BottomSheet.CornerRadius)] = MapCorners,
            [nameof(BottomSheet.IsOpen)] = MapIsOpen,
            [nameof(BottomSheet.Background)] = MapBackground
        };

    protected override CoordinatorLayout CreatePlatformView()
    {
        var coordinator = new CoordinatorLayout(Context);
        coordinator.LayoutChange += OnContainerLayoutChange;

        _behavior = new BottomSheetBehavior
        {
            Hideable = true,
            SkipCollapsed = true
        };
        _callback = new BottomSheetStateCallback(this);
        _behavior.AddBottomSheetCallback(_callback);

        return coordinator;
    }

    protected override void DisconnectHandler(CoordinatorLayout platformView)
    {
        platformView.LayoutChange -= OnContainerLayoutChange;
        StopAwaitingLayout();

        if (_behavior != null && _callback != null)
        {
            _behavior.RemoveBottomSheetCallback(_callback);
        }

        base.DisconnectHandler(platformView);
    }

    private void OnContainerLayoutChange(object? sender, View.LayoutChangeEventArgs e)
    {
        var width = e.Right - e.Left;
        var height = e.Bottom - e.Top;

        if (_content?.LayoutParameters is not { } lp ||
            (lp.Width == width && lp.Height == height))
        {
            return;
        }

        lp.Width = width;
        lp.Height = height;
        _content.LayoutParameters = lp;
    }

    private View? _content;

    private static void MapContent(BottomSheetHandler handler, BottomSheet view)
    {
        var virtualContent = view.Content;
        if (virtualContent.Handler is null)
        {
            virtualContent.ToHandler(handler.MauiContext!);
        }

        if (virtualContent.Handler?.PlatformView is not View content)
        {
            return;
        }

        (content.Parent as ViewGroup)?.RemoveView(content);

        var coordinator = handler.PlatformView;
        coordinator.RemoveAllViews();
        handler._content = content;

        var lp = new CoordinatorLayout.LayoutParams(
            Math.Max(coordinator.Width, 0), Math.Max(coordinator.Height, 0))
        {
            Behavior = handler._behavior
        };

        coordinator.AddView(content, lp);

        content.Background = handler._drawable;
        MapCorners(handler, view);
        MapIsOpen(handler, view);
    }

    private static void MapBackground(BottomSheetHandler handler, BottomSheet view)
    {
        handler._drawable = new GradientDrawable();
        handler._drawable.SetColor(view.BackgroundColor.ToPlatform());
    }

    private static void MapCorners(BottomSheetHandler handler, BottomSheet view)
    {
        var context = handler.Context;
        var radius = view.CornerRadius;

        handler._drawable?.SetCornerRadii(
        [
            context.ToPixels(radius.TopLeft),
            context.ToPixels(radius.TopLeft),

            context.ToPixels(radius.TopRight),
            context.ToPixels(radius.TopRight),

            context.ToPixels(radius.BottomRight),
            context.ToPixels(radius.BottomRight),

            context.ToPixels(radius.BottomLeft),
            context.ToPixels(radius.BottomLeft)
        ]);
    }

    private static void MapIsOpen(BottomSheetHandler handler, BottomSheet view)
    {
        if (handler._behavior is null || handler._content is null)
        {
            return;
        }

        var desiredState = GetNextState(view);

        if (desiredState is BottomSheetBehavior.StateExpanded &&
            !IsReadyToExpand(handler._content))
        {
            handler.AwaitLayout();
            return;
        }

        if (handler._behavior.State != desiredState)
        {
            handler._behavior.State = desiredState;
        }

        if (desiredState is not BottomSheetBehavior.StateExpanded)
        {
            return;
        }

        var content = handler._content;
        var inset = ViewCompat.GetRootWindowInsets(handler.PlatformView)?
            .GetInsets(WindowInsetsCompat.Type.SystemBars())?.Bottom ?? 0;
        if (handler.PlatformView.PaddingBottom != inset)
        {
            content.SetPadding(
                content.PaddingLeft, content.PaddingTop,
                content.PaddingRight, inset);
        }
    }

    private static bool IsReadyToExpand(View content) =>
        content.IsLaidOut && content.Height > 0;

    private void AwaitLayout()
    {
        if (_layoutListener is not null || _behavior is null ||
            _content?.ViewTreeObserver is not { } observer)
        {
            return;
        }

        _layoutListener = new ContentLayoutListener(this);
        _behavior.State = BottomSheetBehavior.StateHidden;
        observer.AddOnGlobalLayoutListener(_layoutListener);
    }

    private void StopAwaitingLayout()
    {
        if (_layoutListener is not { } listener)
        {
            return;
        }

        _layoutListener = null;
        _content?.ViewTreeObserver?.RemoveOnGlobalLayoutListener(listener);
    }

    internal void OnContentGlobalLayout()
    {
        if (_layoutListener is null || _content is not { } content ||
            !IsReadyToExpand(content))
        {
            return;
        }

        StopAwaitingLayout();
        content.Post(() =>
        {
            if (VirtualView is { } view)
            {
                MapIsOpen(this, view);
            }
        });
    }

    private static int GetNextState(BottomSheet view) => view.IsOpen
        ? BottomSheetBehavior.StateExpanded
        : BottomSheetBehavior.StateHidden;
}
