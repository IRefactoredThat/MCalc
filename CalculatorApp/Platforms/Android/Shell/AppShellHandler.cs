using CalculatorApp.Pages.Shared.Display;
using Google.Android.Material.AppBar;
using Microsoft.Maui.Controls.Handlers;
using Microsoft.Maui.Controls.Platform.Compatibility;
using Microsoft.Maui.Platform;
using AToolbar = AndroidX.AppCompat.Widget.Toolbar;
using AView = Android.Views.View;

namespace CalculatorApp.Platforms.Android.Shell;

public class AppShellHandler : ShellHandler
{
    protected override IShellToolbarAppearanceTracker CreateToolbarAppearanceTracker() =>
        new AppBarSyncedToolbarAppearanceTracker(base.CreateToolbarAppearanceTracker());

    private sealed class AppBarSyncedToolbarAppearanceTracker(IShellToolbarAppearanceTracker inner)
        : IShellToolbarAppearanceTracker
    {
        private AppBarLayout? _appBar;
        private Page? _page;
        private View? _display;
        private AView? _displayPlatformView;

        public void SetAppearance(AToolbar toolbar, IShellToolbarTracker toolbarTracker, ShellAppearance appearance)
        {
            inner.SetAppearance(toolbar, toolbarTracker, appearance);
            var appBar = FindAppBarLayout(toolbar);

            if (appBar == null)
            {
                return;
            }

            var background = appearance.BackgroundColor;
            appBar.SetLiftOnScrollColor(background.ToDefaultColorStateList());

            if (toolbarTracker.Page is IDisplayKeypadPage displayKeypadPage)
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
            inner.Dispose();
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

            if (_displayPlatformView is not null)
            {
                _displayPlatformView.LayoutChange -= OnDisplayLayoutChange;
            }

            _appBar = null;
            _page = null;
            _display = null;
            _displayPlatformView = null;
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
