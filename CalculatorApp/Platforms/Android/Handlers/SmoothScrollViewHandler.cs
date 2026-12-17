using Android.Animation;
using Android.Views.Animations;
using Microsoft.Maui.Handlers;
using Microsoft.Maui.Platform;

namespace CalculatorApp.Platforms.Android.Handlers;

public class SmoothScrollViewHandler() : ScrollViewHandler(Mapper, SmoothCommandMapper)
{
    private const long ScrollDuration = 300;

    private static readonly Action NoFinishedAction = () => { };

    private static readonly CommandMapper<IScrollView, IScrollViewHandler> SmoothCommandMapper =
        new(CommandMapper)
        {
            [nameof(IScrollView.RequestScrollTo)] = MapAnimatedRequestScrollTo
        };

    private ValueAnimator? _scrollAnimator;

    private static void MapAnimatedRequestScrollTo(IScrollViewHandler handler, IScrollView scrollView, object? args)
    {
        if (handler is not SmoothScrollViewHandler smoothHandler ||
            args is not ScrollToRequest { Instant: false } request)
        {
            MapRequestScrollTo(handler, scrollView, args);
            return;
        }

        smoothHandler.AnimateScrollTo(scrollView, request);
    }

    protected override void DisconnectHandler(MauiScrollView platformView)
    {
        CancelScrollAnimation();
        base.DisconnectHandler(platformView);
    }

    private void AnimateScrollTo(IScrollView scrollView, ScrollToRequest request)
    {
        CancelScrollAnimation();

        var maxX = Math.Max(0, scrollView.ContentSize.Width - scrollView.Frame.Width);
        var maxY = Math.Max(0, scrollView.ContentSize.Height - scrollView.Frame.Height);
        var listener = new ScrollAnimationListener(this,
            scrollView.HorizontalOffset, scrollView.VerticalOffset,
            Math.Clamp(request.HorizontalOffset, 0, maxX), Math.Clamp(request.VerticalOffset, 0, maxY));

        var animator = ValueAnimator.OfFloat(0f, 1f)!;
        animator.SetDuration(ScrollDuration);
        animator.SetInterpolator(new DecelerateInterpolator());
        animator.AddUpdateListener(listener);
        animator.AddListener(listener);
        _scrollAnimator = animator;
        animator.Start();
    }

    private void CancelScrollAnimation()
    {
        _scrollAnimator?.Cancel();
        _scrollAnimator = null;
    }

    private void JumpTo(double x, double y) =>
        PlatformView.ScrollTo((int)Context.ToPixels(x), (int)Context.ToPixels(y), true, NoFinishedAction);

    private void FinishScroll(ValueAnimator animator)
    {
        if (_scrollAnimator == animator)
        {
            _scrollAnimator = null;
        }

        VirtualView?.ScrollFinished();
    }

    private sealed class ScrollAnimationListener(
        SmoothScrollViewHandler handler,
        double startX,
        double startY,
        double endX,
        double endY)
        : AnimatorListenerAdapter, ValueAnimator.IAnimatorUpdateListener
    {
        private bool _isCanceled;

        public void OnAnimationUpdate(ValueAnimator animation)
        {
            var fraction = animation.AnimatedFraction;
            handler.JumpTo(startX + (endX - startX) * fraction, startY + (endY - startY) * fraction);
        }

        public override void OnAnimationCancel(Animator? animation) => _isCanceled = true;

        public override void OnAnimationEnd(Animator? animation)
        {
            if (!_isCanceled && animation is ValueAnimator animator)
            {
                handler.FinishScroll(animator);
            }
        }
    }
}
