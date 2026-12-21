using Android.Graphics;
using AndroidX.DynamicAnimation;
using CalculatorApp.Pages.Settings.Animations;
using CalculatorApp.Platforms.Android.Common;
using CalculatorApp.PlatformShared.Visuals.TextButton;

namespace CalculatorApp.Platforms.Android.Handlers;

/// <summary>
/// Plays an <see cref="IconMotion"/> on a spring: a turn or wiggle in degrees, or a pop
/// as a scale offset. Bouncy springs overshoot, smooth springs do not.
/// </summary>
internal sealed class IconMotionAnimation(IconMotion motion, Action onUpdate)
{
    private const float FullTurn = 360;
    private const float SpinStiffness = 200;
    private const float BouncySpinDampingRatio = 0.6f;
    private const float WiggleStiffness = 1000;
    private const float WiggleVelocity = 600;
    private const float BouncyWiggleDampingRatio = 0.2f;
    private const float PopStiffness = 800;
    private const float PopVelocity = -6;
    private const float BouncyPopDampingRatio = 0.35f;
    private const float SmoothDampingRatio = 1;

    private readonly SpringValue _spring = new(
        motion is IconMotion.Pop
            ? DynamicAnimation.MinVisibleChangeScale
            : DynamicAnimation.MinVisibleChangeRotationDegrees,
        onUpdate);
    private float _finalValue;

    public void Play(IconAnimation iconAnimation)
    {
        switch (motion)
        {
            case IconMotion.Spin:
            case IconMotion.SpinBack:
                // Another click while spinning adds a turn to the running spring.
                if (!_spring.IsRunning)
                {
                    Reset();
                }

                _finalValue += motion is IconMotion.SpinBack ? -FullTurn : FullTurn;
                _spring.AnimateTo(_finalValue, SpinStiffness,
                    GetDampingRatio(iconAnimation, BouncySpinDampingRatio));
                break;
            case IconMotion.Wiggle:
                _spring.Set(_spring.Value, WiggleVelocity);
                _spring.AnimateTo(0, WiggleStiffness,
                    GetDampingRatio(iconAnimation, BouncyWiggleDampingRatio));
                break;
            case IconMotion.Pop:
                _spring.Set(_spring.Value, PopVelocity);
                _spring.AnimateTo(0, PopStiffness,
                    GetDampingRatio(iconAnimation, BouncyPopDampingRatio));
                break;
        }
    }

    /// <summary>
    /// Stops the motion and puts the icon back.
    /// </summary>
    public void Reset()
    {
        _finalValue = 0;
        _spring.Set(0);
    }

    /// <summary>
    /// Moves the canvas so text drawn next turns or scales around the center.
    /// </summary>
    public void ApplyTo(Canvas canvas, float centerX, float centerY)
    {
        if (motion is IconMotion.Pop)
        {
            var scale = 1 + _spring.Value;
            canvas.Scale(scale, scale, centerX, centerY);
        }
        else
        {
            canvas.Rotate(_spring.Value, centerX, centerY);
        }
    }

    private static float GetDampingRatio(IconAnimation iconAnimation, float bouncyRatio) =>
        iconAnimation is IconAnimation.Smooth ? SmoothDampingRatio : bouncyRatio;
}
