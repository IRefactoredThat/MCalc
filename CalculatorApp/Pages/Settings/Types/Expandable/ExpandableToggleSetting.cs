using System.ComponentModel;
using CalculatorApp.Pages.Settings.Animations;
using CalculatorApp.Pages.Settings.Types.Toggle;

namespace CalculatorApp.Pages.Settings.Types.Expandable;

public enum OnToggledBehavior
{
    ShowContentWhenToggledOn,
    ShowContentWhenToggledOff
}

public class ExpandableToggleSetting : ToggleSetting
{
    public ExpandableToggleSetting() => PropertyChanged += OnPropertyChanged;

    private async void OnPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(IsToggled) or nameof(ToggledBehavior)
            or nameof(ExpandableView) or nameof(NonExpandableView))
        {
            var shouldShowContent = ShouldShowContent;
            ExpandableView?.InputTransparent = !shouldShowContent;
            NonExpandableView?.InputTransparent = shouldShowContent;

            if (TransitionAnimation is TransitionAnimation.Fade)
            {
                await Task.WhenAll(
                    ExpandableView?.FadeToAsync(
                        shouldShowContent ? 1d : 0.3d,
                        250,
                        shouldShowContent ? Easing.SinIn : Easing.SinOut
                    ) ?? Task.CompletedTask,

                    NonExpandableView?.FadeToAsync(
                        !shouldShowContent ? 1d : 0.3d,
                        250,
                        !shouldShowContent ? Easing.SinIn : Easing.SinOut
                    ) ?? Task.CompletedTask
                );
            }
            else if (TransitionAnimation is TransitionAnimation.None)
            {
                ExpandableView?.Opacity = shouldShowContent ? 1d : 0.3d;
                NonExpandableView?.Opacity = !shouldShowContent ? 1d : 0.3d;
            }
        }
    }

    private bool ShouldShowContent =>
        IsToggled == (ToggledBehavior == OnToggledBehavior.ShowContentWhenToggledOn);

    public static readonly BindableProperty ToggledBehaviorProperty =
        BindableProperty.Create(
            nameof(ToggledBehavior),
            typeof(OnToggledBehavior),
            typeof(ExpandableToggleSetting),
            defaultValue: OnToggledBehavior.ShowContentWhenToggledOn);

    public OnToggledBehavior ToggledBehavior
    {
        get => (OnToggledBehavior)GetValue(ToggledBehaviorProperty);
        set => SetValue(ToggledBehaviorProperty, value);
    }

    public static readonly BindableProperty ExpandableViewProperty =
        BindableProperty.Create(
            nameof(ExpandableView),
            typeof(VisualElement),
            typeof(ExpandableToggleSetting));

    public VisualElement ExpandableView
    {
        get => (VisualElement)GetValue(ExpandableViewProperty);
        set => SetValue(ExpandableViewProperty, value);
    }

    public static readonly BindableProperty NonExpandableViewProperty =
        BindableProperty.Create(
            nameof(NonExpandableView),
            typeof(VisualElement),
            typeof(ExpandableToggleSetting));

    public VisualElement? NonExpandableView
    {
        get => (VisualElement?)GetValue(NonExpandableViewProperty);
        set => SetValue(NonExpandableViewProperty, value);
    }

    public static readonly BindableProperty TransitionAnimationProperty =
        BindableProperty.Create(
            nameof(TransitionAnimation),
            typeof(TransitionAnimation),
            typeof(ExpandableOptionsSetting));

    public TransitionAnimation TransitionAnimation
    {
        get => (TransitionAnimation)GetValue(TransitionAnimationProperty);
        set => SetValue(TransitionAnimationProperty, value);
    }
}
