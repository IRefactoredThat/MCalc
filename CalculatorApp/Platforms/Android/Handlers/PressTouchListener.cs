using Android.Views;
using CalculatorApp.PlatformShared.Visuals.ContentButton;
using View = Android.Views.View;
using Object = Java.Lang.Object;

namespace CalculatorApp.Platforms.Android.Handlers;

internal sealed class PressTouchListener(IPressableButton button) :
    Object, View.IOnTouchListener
{
    public bool OnTouch(View? v, MotionEvent? e)
    {
        if (v?.Clickable != true)
        {
            return false;
        }

        switch (e?.ActionMasked)
        {
            case MotionEventActions.Down:
                button.SendPressed();
                break;

            case MotionEventActions.Up:
            case MotionEventActions.Cancel:
                button.SendReleased();
                break;
        }

        return false;
    }
}
