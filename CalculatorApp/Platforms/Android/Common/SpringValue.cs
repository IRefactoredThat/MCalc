using AndroidX.DynamicAnimation;
using Object = Java.Lang.Object;

namespace CalculatorApp.Platforms.Android.Common;

internal sealed class SpringValue(float minVisibleChange, Action onUpdate) : Object,
    DynamicAnimation.IOnAnimationUpdateListener
{
    private readonly SpringForce _spring = new();

    // Created on the first animation
    private SpringAnimation? _animation;

    public float Value { get; private set; }

    public float Velocity { get; private set; }

    public bool IsRunning => _animation is { IsRunning: true };

    public void Set(float value, float velocity = 0)
    {
        if (IsRunning)
        {
            _animation?.Cancel();
        }

        Value = value;
        Velocity = velocity;
        onUpdate();
    }

    public void AnimateTo(float finalValue, float stiffness, float dampingRatio)
    {
        _spring.SetStiffness(stiffness);
        _spring.SetDampingRatio(dampingRatio);
        _animation ??= CreateAnimation();

        if (!_animation.IsRunning)
        {
            _animation.SetStartValue(Value);
            _animation.SetStartVelocity(Velocity);
        }

        _animation.AnimateToFinalPosition(finalValue);
    }

    private SpringAnimation CreateAnimation()
    {
        var animation = new SpringAnimation(new FloatValueHolder());
        animation.SetSpring(_spring);
        animation.SetMinimumVisibleChange(minVisibleChange);
        animation.AddUpdateListener(this);
        return animation;
    }

    public void OnAnimationUpdate(DynamicAnimation? animation, float value, float velocity)
    {
        Value = value;
        Velocity = velocity;
        onUpdate();
    }
}
