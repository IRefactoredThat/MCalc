using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Views;

namespace CalculatorApp.Platforms.Android;

[Activity(
    Theme = "@style/Maui.SplashTheme",
    MainLauncher = true,
    LaunchMode = LaunchMode.SingleTop,
    ConfigurationChanges = ConfigChanges.ScreenSize
                           | ConfigChanges.Orientation
                           | ConfigChanges.UiMode
                           | ConfigChanges.ScreenLayout
                           | ConfigChanges.SmallestScreenSize)]
public class MainActivity : MauiAppCompatActivity
{
    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);
        // Disable soft keyboard globally since it's not needed by any entry
        // and gets in way of calculator keypads
        Window?.AddFlags(WindowManagerFlags.AltFocusableIm);
    }
}
