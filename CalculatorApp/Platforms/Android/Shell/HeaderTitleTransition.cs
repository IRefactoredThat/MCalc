using Android.Widget;
using AndroidX.CoordinatorLayout.Widget;
using CalculatorApp.Pages.Settings.Animations;
using Google.Android.Material.AppBar;
using Microsoft.Maui.Platform;
using AView = Android.Views.View;
using AViewGroup = Android.Views.ViewGroup;
using ARect = Android.Graphics.Rect;
using ScrollView = Microsoft.Maui.Controls.ScrollView;

namespace CalculatorApp.Platforms.Android.Shell;

public sealed class HeaderTitleTransition
{
    private readonly Label _title;
    private readonly Label _header;
    private readonly ScrollView _scrollView;
    private readonly int[] _location = new int[2];

    public HeaderTitleTransition(Label title, Label header, ScrollView scrollView)
    {
        _title = title;
        _header = header;
        _scrollView = scrollView;

        // Scale around the corner, so the translation alone places the text.
        _title.AnchorX = 0;
        _title.AnchorY = 0;

        TrackLayout(_title);
        TrackLayout(_header);
        _scrollView.Scrolled += OnScrolled;
        ShowHeader();
    }

    public TitleAnimation Animation
    {
        get;
        set
        {
            field = value;
            Update();
        }
    }

    private void TrackLayout(Label label)
    {
        label.HandlerChanging += OnHandlerChanging;
        label.HandlerChanged += OnHandlerChanged;
    }

    private void OnHandlerChanging(object? sender, HandlerChangingEventArgs e)
    {
        if (e.OldHandler?.PlatformView is AView platformView)
        {
            platformView.LayoutChange -= OnLayoutChange;
        }
    }

    private void OnHandlerChanged(object? sender, EventArgs e)
    {
        if (sender is Label { Handler.PlatformView: AView platformView })
        {
            platformView.LayoutChange += OnLayoutChange;
        }
    }

    private void OnLayoutChange(object? sender, AView.LayoutChangeEventArgs e)
    {
        if (_title.Handler?.PlatformView is AView title)
        {
            LetTitleLeaveAppBar(title);
        }

        Update();
    }

    private void OnScrolled(object? sender, ScrolledEventArgs e) => Update();

    private void Update()
    {
        if (_title.Handler?.PlatformView is not TextView { Layout: { } titleLayout, Parent: AView titleParent } title ||
            _header.Handler?.PlatformView is not TextView { Layout: { } headerLayout } header ||
            _scrollView.Handler?.PlatformView is not AView { IsAttachedToWindow: true } scrollView ||
            !title.IsAttachedToWindow || !header.IsAttachedToWindow)
        {
            ShowHeader();
            return;
        }

        var (_, contentTop) = GetLocation(scrollView);
        var (headerLeft, headerTop) = GetLocation(header);
        var hiddenHeight = contentTop - headerTop;

        if (hiddenHeight <= 0 || header.Height == 0)
        {
            ShowHeader();
            return;
        }

        var (titleParentLeft, titleParentTop) = GetLocation(titleParent);
        var titleLeft = titleParentLeft + title.Left;
        var titleTop = titleParentTop + title.Top;

        var canMorph = titleLayout.LineCount == 1 && headerLayout.LineCount == 1;

        switch (Animation)
        {
            case TitleAnimation.Morph when canMorph:
                Morph();
                break;
            case TitleAnimation.Morph or TitleAnimation.Fade:
                Fade();
                break;
            case TitleAnimation.None:
                Switch();
                break;
        }

        return;

        void Morph()
        {
            var headerBaseline = headerTop + header.Baseline;
            var restBaseline = titleTop + title.Baseline;
            var travel = contentTop + header.Baseline - restBaseline;
            var remainingShare = travel > 0
                ? Math.Clamp((headerBaseline - restBaseline) / (float)travel, 0, 1)
                : 0;

            var titleTextLeft = title.TotalPaddingLeft + titleLayout.GetLineLeft(0);
            var headerTextLeft = headerLeft + header.TotalPaddingLeft + headerLayout.GetLineLeft(0);
            var restTextLeft = titleLeft + titleTextLeft;

            var scale = float.Lerp(1, header.TextSize / title.TextSize, remainingShare);
            var textLeft = float.Lerp(restTextLeft, headerTextLeft, remainingShare);
            var baseline = Math.Max(headerBaseline, restBaseline);

            ShowTitle(
                textLeft - titleLeft - titleTextLeft * scale,
                baseline - titleTop - title.Baseline * scale,
                scale,
                1);
        }

        void Fade() =>
            ShowTitle(0, 0, 1, Math.Min(hiddenHeight / (float)GetInkBottom(header, headerLayout), 1));

        void Switch()
        {
            if (hiddenHeight < GetInkBottom(header, headerLayout))
            {
                ShowHeader();
                return;
            }

            ShowTitle(0, 0, 1, 1);
        }

        void ShowTitle(float translationX, float translationY, float scale, float opacity)
        {
            _title.TranslationX = title.Context!.FromPixels(translationX);
            _title.TranslationY = title.Context!.FromPixels(translationY);
            _title.Scale = scale;
            _title.Opacity = opacity;
            _header.Opacity = Animation is TitleAnimation.Morph && canMorph ? 0 : 1;
        }
    }

    private void ShowHeader()
    {
        _title.Opacity = 0;
        _header.Opacity = 1;
    }

    private (int Left, int Top) GetLocation(AView view)
    {
        view.GetLocationInWindow(_location);
        return (_location[0], _location[1]);
    }

    // The last row the text draws to, which is above the descent of a text without descenders.
    private static int GetInkBottom(TextView textView, global::Android.Text.Layout layout)
    {
        var lastLine = layout.LineCount - 1;
        var text = textView.Text ?? string.Empty;
        var inkBounds = new ARect();
        textView.Paint!.GetTextBounds(text, layout.GetLineStart(lastLine), layout.GetLineEnd(lastLine), inkBounds);
        return textView.TotalPaddingTop + layout.GetLineBaseline(lastLine) + inkBounds.Bottom;
    }

    private static void LetTitleLeaveAppBar(AView title)
    {
        for (var parent = title.Parent; parent is AViewGroup group; parent = group.Parent)
        {
            if (group.ClipChildren || group.ClipToPadding)
            {
                group.SetClipChildren(false);
                group.SetClipToPadding(false);
                group.Invalidate();
            }

            if (group is AppBarLayout appBar)
            {
                appBar.OutlineProvider = null;
                appBar.TranslationZ = 1;
            }

            if (group is CoordinatorLayout)
            {
                return;
            }
        }
    }
}
