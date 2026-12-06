using Google.Android.Material.AppBar;
using Microsoft.Maui.Controls.Handlers;
using Microsoft.Maui.Controls.Platform.Compatibility;
using Microsoft.Maui.Platform;
using AToolbar = AndroidX.AppCompat.Widget.Toolbar;
using Activity = Android.App.Activity;
using Drawables = Android.Graphics.Drawables;

namespace CalculatorApp.Platforms.Android.Shell;

public class AppShellHandler : ShellHandler
{
    protected override IShellToolbarAppearanceTracker CreateToolbarAppearanceTracker() =>
        new AppBarSyncedToolbarAppearanceTracker(base.CreateToolbarAppearanceTracker());

    private sealed class AppBarSyncedToolbarAppearanceTracker(IShellToolbarAppearanceTracker inner)
        : IShellToolbarAppearanceTracker
    {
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
            appBar.SetBackgroundColor(background.ToPlatform());
        }

        public void ResetAppearance(AToolbar toolbar, IShellToolbarTracker toolbarTracker)
        {
            inner.ResetAppearance(toolbar, toolbarTracker);
        }

        public void Dispose() => inner.Dispose();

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
