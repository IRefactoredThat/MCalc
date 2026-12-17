using CalculatorApp.Pages.Settings.Animations;
using CalculatorApp.Pages.Settings.Layout;
using CalculatorApp.Pages.Settings.Typography;
using CalculatorApp.PlatformShared.Visuals.TextButton;

namespace CalculatorApp.Pages.Shared.Buttons;

public class CalculatorButton : TextButton
{
    // Fills its keypad cell and sizes its text from it (UpdateFontSize).
    public override bool IsSizedByText => false;

    private static double GetFontSize(double width, double height) =>
        Math.Min(width, height) * 0.6d;

    public static double GetFontSize(double width, double height, string text) =>
        Math.Max(
            TypographySettings.GetCurrentSize(
                nameof(TypographySettings.ButtonMinFontSize),
                TypographySettings.ButtonMinFontSize),
            GetFontSize(width, height) * GetTextScale(text));

    private static double GetTextScale(string text) =>
        text.Length < 2 ? 1 : Math.Sqrt(2) / Math.Sqrt(text.Length);

    public static readonly BindableProperty TransitionAnimationProperty =
        BindableProperty.Create(
            nameof(TransitionAnimation),
            typeof(TransitionAnimation),
            typeof(CalculatorButton),
            defaultValue: TransitionAnimation.None);

    public TransitionAnimation TransitionAnimation
    {
        get => (TransitionAnimation)GetValue(TransitionAnimationProperty);
        set => SetValue(TransitionAnimationProperty, value);
    }

    public static readonly BindableProperty RoundnessProperty =
        BindableProperty.Create(
            nameof(Roundness),
            typeof(double),
            typeof(CalculatorButton),
            defaultValue: LayoutSettings.DefaultRoundness,
            propertyChanged: OnRoundnessChanged);

    public double Roundness
    {
        get => (double)GetValue(RoundnessProperty);
        set => SetValue(RoundnessProperty, value);
    }

    private static void OnRoundnessChanged(BindableObject bindable, object oldValue, object newValue)
    {
        if (bindable is not CalculatorButton button)
        {
            return;
        }

        button.UpdateCornerRadius();
    }

    protected override async void UpdateDisplayText(string? oldText, string newText)
    {
        if (string.IsNullOrEmpty(oldText) || Handler is null ||
            TransitionAnimation is TransitionAnimation.None)
        {
            DisplayText = newText;
            UpdateFontSize();
            return;
        }

        await FadeTextToAsync(0, length: 200, easing: Easing.CubicIn);
        DisplayText = newText;
        UpdateFontSize();
        await FadeTextToAsync(1, length: 200, easing: Easing.CubicOut);
    }

    protected override void OnSizeAllocated(double width, double height)
    {
        base.OnSizeAllocated(width, height);
        UpdateCornerRadius();
        UpdateFontSize();
    }

    private void UpdateFontSize()
    {
        if (DisplayText.Length == 0 || Width <= 0 || Height <= 0)
        {
            return;
        }

        FontSize = GetFontSize(Width, Height, DisplayText);
    }

    private void UpdateCornerRadius()
    {
        var maxRadius = Math.Min(Width, Height) / 2;
        CornerRadius = new CornerRadius(
            Math.Clamp(Roundness, LayoutSettings.MinRoundness, LayoutSettings.MaxRoundness) *
            maxRadius);
    }
}
