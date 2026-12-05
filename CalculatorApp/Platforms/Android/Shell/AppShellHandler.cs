using Google.Android.Material.AppBar;
using Microsoft.Maui.Controls.Handlers;
using Microsoft.Maui.Controls.Platform.Compatibility;
using Microsoft.Maui.Platform;
using AToolbar = AndroidX.AppCompat.Widget.Toolbar;

namespace CalculatorApp.Platforms.Android.Shell;

public class AppShellHandler : ShellHandler
{
    protected override void ConnectHandler(MauiDrawerLayout platformView)
    {
        platformView.SetBackgroundColor(Colors.Transparent.ToPlatform());
        base.ConnectHandler(platformView);
    }

    protected override IShellToolbarAppearanceTracker CreateToolbarAppearanceTracker() =>
        new AppBarSyncedToolbarAppearanceTracker(base.CreateToolbarAppearanceTracker());

    sealed class AppBarSyncedToolbarAppearanceTracker(IShellToolbarAppearanceTracker inner)
        : IShellToolbarAppearanceTracker
    {
        public void SetAppearance(AToolbar toolbar, IShellToolbarTracker toolbarTracker, ShellAppearance appearance)
        {
            inner.SetAppearance(toolbar, toolbarTracker, appearance);
            FindAppBarLayout(toolbar)?.SetLiftable(false);
        }

        public void ResetAppearance(AToolbar toolbar, IShellToolbarTracker toolbarTracker) =>
            inner.ResetAppearance(toolbar, toolbarTracker);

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
