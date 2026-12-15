using CalculatorApp.Pages.Settings.Animations;
using CalculatorApp.Pages.Settings.Layout;
using CalculatorApp.Pages.Shared.Buttons;

namespace CalculatorApp.Pages.Shared.Keypad.Display;

/// <summary>
/// A keypad grid that applies the calculator button settings (click and transition
/// animation, roundness) and the button spacing to every <see cref="CalculatorButton"/>
/// it contains, so the buttons need no bindings of their own.
/// </summary>
public class KeypadLayout : Grid
{
    public static readonly BindableProperty ButtonSpacingProperty =
        BindableProperty.Create(
            nameof(ButtonSpacing),
            typeof(double),
            typeof(KeypadLayout),
            propertyChanged: OnButtonSpacingChanged);

    public double ButtonSpacing
    {
        get => (double)GetValue(ButtonSpacingProperty);
        set => SetValue(ButtonSpacingProperty, value);
    }

    private static void OnButtonSpacingChanged(BindableObject bindable,
        object oldValue, object newValue)
    {
        var layout = (KeypadLayout)bindable;
        var spacing = (double)newValue;

        layout.Padding = new Thickness(spacing);
        layout.ColumnSpacing = spacing;
        layout.RowSpacing = spacing;
    }

    public static readonly BindableProperty ClickAnimationProperty =
        BindableProperty.Create(
            nameof(ClickAnimation),
            typeof(ClickAnimation),
            typeof(KeypadLayout),
            defaultValue: ClickAnimation.None,
            propertyChanged: OnClickAnimationChanged);

    public ClickAnimation ClickAnimation
    {
        get => (ClickAnimation)GetValue(ClickAnimationProperty);
        set => SetValue(ClickAnimationProperty, value);
    }

    private static void OnClickAnimationChanged(BindableObject bindable,
        object oldValue, object newValue) => ((KeypadLayout)bindable).ApplyButtonSettings();

    public static readonly BindableProperty TransitionAnimationProperty =
        BindableProperty.Create(
            nameof(TransitionAnimation),
            typeof(TransitionAnimation),
            typeof(KeypadLayout),
            defaultValue: TransitionAnimation.None,
            propertyChanged: OnTransitionAnimationChanged);

    public TransitionAnimation TransitionAnimation
    {
        get => (TransitionAnimation)GetValue(TransitionAnimationProperty);
        set => SetValue(TransitionAnimationProperty, value);
    }

    private static void OnTransitionAnimationChanged(BindableObject bindable,
        object oldValue, object newValue) => ((KeypadLayout)bindable).ApplyButtonSettings();

    public static readonly BindableProperty RoundnessProperty =
        BindableProperty.Create(
            nameof(Roundness),
            typeof(double),
            typeof(KeypadLayout),
            defaultValue: LayoutSettings.DefaultRoundness,
            propertyChanged: OnRoundnessChanged);

    public double Roundness
    {
        get => (double)GetValue(RoundnessProperty);
        set => SetValue(RoundnessProperty, value);
    }

    private static void OnRoundnessChanged(BindableObject bindable,
        object oldValue, object newValue) => ((KeypadLayout)bindable).ApplyButtonSettings();

    protected override void OnChildAdded(Element child)
    {
        base.OnChildAdded(child);

        if (child is CalculatorButton button)
        {
            ApplyButtonSettings(button);
        }
    }

    protected void ApplyButtonSettings(CalculatorButton button)
    {
        button.ClickAnimation = ClickAnimation;
        button.TransitionAnimation = TransitionAnimation;
        button.Roundness = Roundness;
    }

    private void ApplyButtonSettings()
    {
        foreach (var button in this.GetVisualTreeDescendants().OfType<CalculatorButton>())
        {
            ApplyButtonSettings(button);
        }
    }
}
