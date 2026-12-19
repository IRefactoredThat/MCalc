using _Microsoft.Android.Resource.Designer;
using AndroidX.Core.Graphics;
using AndroidX.Core.View;
using CalculatorApp.Pages.Shared.Display;
using Google.Android.Material.AppBar;
using Google.Android.Material.Shape;
using Microsoft.Maui.Controls.Handlers;
using Microsoft.Maui.Controls.Platform.Compatibility;
using Microsoft.Maui.Platform;
using AColor = Android.Graphics.Color;
using AToolbar = AndroidX.AppCompat.Widget.Toolbar;
using AView = Android.Views.View;

namespace CalculatorApp.Platforms.Android.Shell;

public class AppShellHandler : ShellHandler
{
    protected override IShellToolbarAppearanceTracker CreateToolbarAppearanceTracker() =>
        new AppBarSyncedToolbarAppearanceTracker(base.CreateToolbarAppearanceTracker());

    protected override IShellToolbarTracker CreateTrackerForToolbar(AToolbar toolbar) =>
        new AppShellToolbarTracker(this, toolbar, ((IShellContext)this).CurrentDrawerLayout);

    protected override IShellFlyoutContentRenderer CreateShellFlyoutContentRenderer()
    {
        var renderer = base.CreateShellFlyoutContentRenderer();

        if (renderer.AndroidView.FindViewById<AppBarLayout>(ResourceConstant.Id.flyoutcontent_appbar) is { } appBar)
        {
            appBar.LiftOnScroll = false;
        }

        return renderer;
    }

    private sealed class AppBarSyncedToolbarAppearanceTracker(IShellToolbarAppearanceTracker inner)
        : IShellToolbarAppearanceTracker
    {
        private AppBarLayout? _appBar;
        private Page? _page;
        private View? _display;
        private AView? _displayPlatformView;
        private AppBarLayout? _liftedAppBar;
        private Color? _appBarColor;

        public void SetAppearance(AToolbar toolbar, IShellToolbarTracker toolbarTracker, ShellAppearance appearance)
        {
            inner.SetAppearance(toolbar, toolbarTracker, appearance);
            UpdateNavigationBar(toolbar, toolbarTracker.Page);
            var appBar = FindAppBarLayout(toolbar);

            if (appBar == null)
            {
                return;
            }

            var background = appearance.BackgroundColor;
            TrackLift(appBar, background);

            if (toolbarTracker.Page is DisplayKeypadPage displayKeypadPage)
            {
                // The app bar draws the split; the toolbar on top of it stays clear.
                toolbar.Background = null;
                toolbar.BackgroundTintList = null;
                TrackDisplay(appBar, toolbarTracker.Page, displayKeypadPage.DisplayView);
                return;
            }

            StopTrackingDisplay();
            appBar.SetBackgroundColor(background.ToPlatform());
        }

        public void ResetAppearance(AToolbar toolbar, IShellToolbarTracker toolbarTracker)
        {
            inner.ResetAppearance(toolbar, toolbarTracker);
        }

        public void Dispose()
        {
            StopTrackingDisplay();
            StopTrackingLift();
            inner.Dispose();
        }

        private void TrackLift(AppBarLayout appBar, Color background)
        {
            _appBarColor = background;
            if (ReferenceEquals(_liftedAppBar, appBar))
            {
                return;
            }

            StopTrackingLift();
            _liftedAppBar = appBar;
            appBar.LiftOnScrollEvent += OnAppBarLiftOnScroll;
        }

        private void StopTrackingLift()
        {
            _liftedAppBar?.LiftOnScrollEvent -= OnAppBarLiftOnScroll;
            _liftedAppBar = null;
        }

        // MAUI lifts the bar over every scrolled page and keeps replacing the lift color with
        // a darker one, so the color is undone on each frame of the lift animation instead.
        private void OnAppBarLiftOnScroll(object? sender, AppBarLayout.LiftOnScrollEventArgs e)
        {
            if (_liftedAppBar?.Background is MaterialShapeDrawable background && _appBarColor is not null)
            {
                background.FillColor = _appBarColor.ToDefaultColorStateList();
            }
        }

        private void TrackDisplay(AppBarLayout appBar, Page page, View display)
        {
            if (!ReferenceEquals(_display, display))
            {
                StopTrackingDisplay();
                _display = display;
                display.HandlerChanged += OnDisplayHandlerChanged;
            }

            _appBar = appBar;
            _page = page;
            AttachDisplayPlatformView();
            UpdateSplitBackground();
        }

        private void StopTrackingDisplay()
        {
            if (_display is not null)
            {
                _display.HandlerChanged -= OnDisplayHandlerChanged;
            }

            _appBar = null;
            _page = null;
            _display = null;
            AttachDisplayPlatformView();
        }

        private void AttachDisplayPlatformView()
        {
            var platformView = _display?.Handler?.PlatformView as AView;
            if (ReferenceEquals(_displayPlatformView, platformView))
            {
                return;
            }

            if (_displayPlatformView is not null)
            {
                _displayPlatformView.LayoutChange -= OnDisplayLayoutChange;
            }

            _displayPlatformView = platformView;
            if (platformView is not null)
            {
                platformView.LayoutChange += OnDisplayLayoutChange;
            }
        }

        private void OnDisplayHandlerChanged(object? sender, EventArgs e)
        {
            AttachDisplayPlatformView();
            UpdateSplitBackground();
        }

        private void OnDisplayLayoutChange(object? sender, AView.LayoutChangeEventArgs e) =>
            UpdateSplitBackground();

        private void UpdateSplitBackground()
        {
            if (_appBar is null || _page is null || _display is null)
            {
                return;
            }

            if (_appBar.Background is not SplitBarDrawable drawable)
            {
                drawable = new SplitBarDrawable();
                _appBar.BackgroundTintList = null;
                _appBar.Background = drawable;
            }

            drawable.SetColors(
                _display.BackgroundColor.ToPlatform(),
                _page.BackgroundColor.ToPlatform());

            // The parent is used instead of the display itself so the click
            // animation's scale does not move the split.
            if (_displayPlatformView is not { IsLaidOut: true, Parent: AView displayParent } displayView)
            {
                drawable.ClearDisplayEdges();
                return;
            }

            var parentLocation = new int[2];
            var appBarLocation = new int[2];
            displayParent.GetLocationInWindow(parentLocation);
            _appBar.GetLocationInWindow(appBarLocation);

            var offset = parentLocation[0] - appBarLocation[0];
            drawable.SetDisplayEdges(offset + displayView.Left, offset + displayView.Right);
        }

        // MAUI colors the navigation bar only behind bottom tabs and leaves its buttons
        // white, so the bar follows the page background here. Modal windows take it
        // from the activity window.
        private static void UpdateNavigationBar(AView view, Page? page)
        {
            if (page?.BackgroundColor is not { } background
                || view.Context?.GetActivity()?.Window is not { } window)
            {
                return;
            }

            var color = background.ToPlatform();
            var isLight = ColorUtils.CalculateLuminance(color) > 0.5;

            if (!OperatingSystem.IsAndroidVersionAtLeast(35))
            {
                window.SetNavigationBarColor(GetNavigationBarColor(color, isLight));
            }
            else
            {
                //Achieves the same effect for API >= 35
                window.NavigationBarContrastEnforced = false;
            }

            if (WindowCompat.GetInsetsController(window, window.DecorView) is { } insetsController)
            {
                insetsController.AppearanceLightNavigationBars = isLight;
            }
        }

        private static AColor GetNavigationBarColor(AColor pageColor, bool isLight) =>
            isLight && !OperatingSystem.IsAndroidVersionAtLeast(26) ? AColor.Black : pageColor;

        private static AppBarLayout? FindAppBarLayout(AToolbar toolbar)
        {
            var parent = toolbar.Parent;
            while (parent is not null)
            {
                if (parent is AppBarLayout appBar)
                {
                    return appBar;
                }

                parent = parent.Parent;
            }

            return null;
        }
    }
}
