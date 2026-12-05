using Android.Content;
using Android.Views.Animations;
using Microsoft.Maui.Controls.Handlers;
using Animation = Android.Views.Animations.Animation;

namespace CalculatorApp.Platforms.Android.Shell;

public class AppShellSectionHandler : ShellSectionHandler
{
    private const long Duration = 400;
    private const float Parallax = 0.25f;

    protected override Animation OnCreateNavigationAnimation(Context context, bool isPopping, bool enter)
    {
        float fromX, toX;
        if (!isPopping)
        {
            if (enter)
            {
                fromX = 1f;
                toX = 0f;
            }
            else
            {
                fromX = 0f;
                toX = -Parallax;
            }
        }
        else
        {
            if (enter)
            {
                fromX = -Parallax;
                toX = 0f;
            }
            else
            {
                fromX = 0f;
                toX = 1f;
            }
        }

        return new TranslateAnimation(
            Dimension.RelativeToSelf, fromX,
            Dimension.RelativeToSelf, toX,
            Dimension.RelativeToSelf, 0f,
            Dimension.RelativeToSelf, 0f)
        {
            Duration = Duration,
            Interpolator = new DecelerateInterpolator(1.5f)
        };
    }
}
