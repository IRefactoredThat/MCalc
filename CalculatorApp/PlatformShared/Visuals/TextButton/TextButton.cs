using System.Windows.Input;
using CalculatorApp.Pages.Settings.Animations;
using CalculatorApp.PlatformShared.Visuals.ContentButton;

namespace CalculatorApp.PlatformShared.Visuals.TextButton;

public enum IconMotion { None, Spin, SpinBack, Wiggle, Pop }

/// <summary>
/// Lightweight button that draws one line of centered text on a rounded,
/// rippled background. Use it instead of <see cref="ContentButton.ContentButton"/>
/// when the content would only be a single <see cref="Label"/>.
/// </summary>
public class TextButton : View, IPressableButton
{
    /// <summary>
    /// Whether the button's size follows its text. A button that fills a fixed cell and
    /// sizes its text from that cell returns <c>false</c>, otherwise <c>true</c>.
    /// </summary>
    public virtual bool IsSizedByText => true;

    private void InvalidateTextMeasure()
    {
        if (IsSizedByText)
        {
            InvalidateMeasure();
        }
    }

    public static readonly BindableProperty TextProperty =
        BindableProperty.Create(
            nameof(Text),
            typeof(string),
            typeof(TextButton),
            defaultValue: string.Empty,
            propertyChanged: OnTextChanged);

    public string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    private static void OnTextChanged(BindableObject bindable,
        object? oldValue, object? newValue)
    {
        if (bindable is not TextButton button)
        {
            return;
        }

        button.UpdateDisplayText(oldValue as string, newValue as string ?? string.Empty);
    }

    private static readonly BindablePropertyKey DisplayTextPropertyKey =
        BindableProperty.CreateReadOnly(
            nameof(DisplayText),
            typeof(string),
            typeof(TextButton),
            defaultValue: string.Empty,
            propertyChanged: OnDisplayTextChanged);

    public static readonly BindableProperty DisplayTextProperty =
        DisplayTextPropertyKey.BindableProperty;

    /// <summary>
    /// The text that is drawn. It follows <see cref="Text"/>, unless a derived
    /// button delays it (e.g. for a transition).
    /// </summary>
    public string DisplayText
    {
        get => (string)GetValue(DisplayTextProperty);
        protected set => SetValue(DisplayTextPropertyKey, value);
    }

    private static void OnDisplayTextChanged(BindableObject bindable,
        object oldValue, object newValue) => ((TextButton)bindable).InvalidateTextMeasure();

    protected virtual void UpdateDisplayText(string? oldText, string newText) =>
        DisplayText = newText;

    public static readonly BindableProperty TextColorProperty =
        BindableProperty.Create(
            nameof(TextColor),
            typeof(Color),
            typeof(TextButton),
            defaultValue: Colors.Black);

    public Color TextColor
    {
        get => (Color)GetValue(TextColorProperty);
        set => SetValue(TextColorProperty, value);
    }

    public static readonly BindableProperty TextOpacityProperty =
        BindableProperty.Create(
            nameof(TextOpacity),
            typeof(double),
            typeof(TextButton),
            defaultValue: 1d);

    public double TextOpacity
    {
        get => (double)GetValue(TextOpacityProperty);
        set => SetValue(TextOpacityProperty, value);
    }

    public static readonly BindableProperty FontFamilyProperty =
        BindableProperty.Create(
            nameof(FontFamily),
            typeof(string),
            typeof(TextButton),
            propertyChanged: OnFontFamilyChanged);

    public string? FontFamily
    {
        get => (string?)GetValue(FontFamilyProperty);
        set => SetValue(FontFamilyProperty, value);
    }

    private static void OnFontFamilyChanged(BindableObject bindable,
        object? oldValue, object? newValue) => ((TextButton)bindable).InvalidateTextMeasure();

    public static readonly BindableProperty FontSizeProperty =
        BindableProperty.Create(
            nameof(FontSize),
            typeof(double),
            typeof(TextButton),
            defaultValue: 14d,
            propertyChanged: OnFontSizeChanged);

    public double FontSize
    {
        get => (double)GetValue(FontSizeProperty);
        set => SetValue(FontSizeProperty, value);
    }

    private static void OnFontSizeChanged(BindableObject bindable,
        object oldValue, object newValue) => ((TextButton)bindable).InvalidateTextMeasure();

    public static readonly BindableProperty PaddingProperty =
        BindableProperty.Create(
            nameof(Padding),
            typeof(Thickness),
            typeof(TextButton),
            defaultValue: Thickness.Zero,
            propertyChanged: OnPaddingChanged);

    public Thickness Padding
    {
        get => (Thickness)GetValue(PaddingProperty);
        set => SetValue(PaddingProperty, value);
    }

    private static void OnPaddingChanged(BindableObject bindable,
        object oldValue, object newValue) => ((TextButton)bindable).InvalidateMeasure();

    public static readonly BindableProperty CornerRadiusProperty =
        BindableProperty.Create(
            nameof(CornerRadius),
            typeof(CornerRadius),
            typeof(TextButton));

    public CornerRadius CornerRadius
    {
        get => (CornerRadius)GetValue(CornerRadiusProperty);
        set => SetValue(CornerRadiusProperty, value);
    }

    public static readonly BindableProperty StrokeThicknessProperty =
        BindableProperty.Create(
            nameof(StrokeThickness),
            typeof(double),
            typeof(TextButton),
            defaultValue: 0d);

    public double StrokeThickness
    {
        get => (double)GetValue(StrokeThicknessProperty);
        set => SetValue(StrokeThicknessProperty, value);
    }

    public static readonly BindableProperty StrokeProperty =
        BindableProperty.Create(
            nameof(Stroke),
            typeof(Color),
            typeof(TextButton),
            defaultValue: Colors.Transparent);

    public Color Stroke
    {
        get => (Color)GetValue(StrokeProperty);
        set => SetValue(StrokeProperty, value);
    }

    public static readonly BindableProperty IsCheckedProperty =
        BindableProperty.Create(
            nameof(IsChecked),
            typeof(bool),
            typeof(TextButton),
            defaultValue: false);

    /// <summary>
    /// Checked/selected state for styles to trigger on (option chips). It changes no
    /// visuals by itself.
    /// </summary>
    public bool IsChecked
    {
        get => (bool)GetValue(IsCheckedProperty);
        set => SetValue(IsCheckedProperty, value);
    }

    public static readonly BindableProperty CommandProperty =
        BindableProperty.Create(
            nameof(Command),
            typeof(ICommand),
            typeof(TextButton));

    public ICommand? Command
    {
        get => (ICommand?)GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    public static readonly BindableProperty CommandParameterProperty =
        BindableProperty.Create(
            nameof(CommandParameter),
            typeof(object),
            typeof(TextButton));

    public object? CommandParameter
    {
        get => GetValue(CommandParameterProperty);
        set => SetValue(CommandParameterProperty, value);
    }

    public static readonly BindableProperty LongCommandProperty =
        BindableProperty.Create(
            nameof(LongCommand),
            typeof(ICommand),
            typeof(TextButton));

    public ICommand? LongCommand
    {
        get => (ICommand?)GetValue(LongCommandProperty);
        set => SetValue(LongCommandProperty, value);
    }

    public static readonly BindableProperty LongCommandParameterProperty =
        BindableProperty.Create(
            nameof(LongCommandParameter),
            typeof(object),
            typeof(TextButton));

    public object? LongCommandParameter
    {
        get => GetValue(LongCommandParameterProperty);
        set => SetValue(LongCommandParameterProperty, value);
    }

    private EventHandler? _clicked;

    public static readonly BindableProperty HasClickSubscribersProperty =
        BindableProperty.Create(
            nameof(HasClickSubscribers),
            typeof(bool),
            typeof(TextButton));

    public bool HasClickSubscribers => (bool)GetValue(HasClickSubscribersProperty);

    public event EventHandler? Clicked
    {
        add
        {
            _clicked += value;
            SetValue(HasClickSubscribersProperty, _clicked is not null);
        }
        remove
        {
            _clicked -= value;
            SetValue(HasClickSubscribersProperty, _clicked is not null);
        }
    }

    private ScaleBehavior? _scaleBehavior;

    public static readonly BindableProperty ClickAnimationProperty =
        BindableProperty.Create(
            nameof(ClickAnimation),
            typeof(ClickAnimation),
            typeof(TextButton),
            defaultValue: ClickAnimation.None,
            propertyChanged: OnClickAnimationChanged);

    public ClickAnimation ClickAnimation
    {
        get => (ClickAnimation)GetValue(ClickAnimationProperty);
        set => SetValue(ClickAnimationProperty, value);
    }

    private static void OnClickAnimationChanged(BindableObject bindable,
        object oldValue, object newValue)
    {
        if (bindable is not TextButton button ||
            newValue is not ClickAnimation clickAnimation)
        {
            return;
        }

        button._scaleBehavior = ScaleBehavior.Apply(button,
            button._scaleBehavior, clickAnimation);
    }

    public static readonly BindableProperty IconMotionProperty =
        BindableProperty.Create(
            nameof(IconMotion),
            typeof(IconMotion),
            typeof(TextButton),
            defaultValue: IconMotion.None);

    public IconMotion IconMotion
    {
        get => (IconMotion)GetValue(IconMotionProperty);
        set => SetValue(IconMotionProperty, value);
    }

    public static readonly BindableProperty IconAnimationProperty =
        BindableProperty.Create(
            nameof(IconAnimation),
            typeof(IconAnimation),
            typeof(TextButton),
            defaultValue: IconAnimation.None);

    public IconAnimation IconAnimation
    {
        get => (IconAnimation)GetValue(IconAnimationProperty);
        set => SetValue(IconAnimationProperty, value);
    }

    public Task<bool> FadeTextToAsync(double opacity, uint length = 250,
        Easing? easing = null)
    {
        var completion = new TaskCompletionSource<bool>();
        var animation = new Animation(
            value => TextOpacity = value,
            TextOpacity,
            opacity,
            easing);

        animation.Commit(this, nameof(FadeTextToAsync), length: length,
            finished: (_, cancelled) => completion.TrySetResult(cancelled));

        return completion.Task;
    }

    public event EventHandler? Released;
    public event EventHandler? Pressed;

    public void SendPressed() => Pressed?.Invoke(this, EventArgs.Empty);
    public void SendReleased() => Released?.Invoke(this, EventArgs.Empty);

    public void SendClicked()
    {
        if (Command?.CanExecute(CommandParameter) == true)
        {
            Command.Execute(CommandParameter);
        }
        _clicked?.Invoke(this, EventArgs.Empty);
    }

    public bool SendLongClicked()
    {
        if (LongCommand?.CanExecute(LongCommandParameter) != true)
        {
            return false;
        }

        LongCommand.Execute(LongCommandParameter);

        return true;
    }
}
