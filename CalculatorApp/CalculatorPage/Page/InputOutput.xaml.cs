using System.ComponentModel;
using CalculatorApp.CalculatorPage.Input;
using CalculatorApp.Platforms.Android.Extensions;
using CalculatorApp.SettingsPage.Animations;
using CalculatorApp.SettingsPage.Typography;

namespace CalculatorApp.CalculatorPage.Page;

public interface IInputOutput
{
    Task AnimateResultPreTransition(AnimationSettings animationSettings);
    Task AnimateResultPostTransition(AnimationSettings animationSettings);
}

public partial class InputOutput : IInputOutput
{
    private TypographySettings _typographySettings = null!;
    private TextExtensions _textExtensions = null!;

    public InputOutput()
    {
        InitializeComponent();
        Loaded += OnLoaded;
    }

    private void OnLoaded(object? sender, EventArgs e)
    {
        InputField.InputEntry.Focus();
    }

    public void Initialize(TypographySettings typographySettings, TextExtensions textExtensions)
    {
        _typographySettings = typographySettings;
        _textExtensions = textExtensions;
        ApplyDynamicTextScaling();
    }

    private void ApplyDynamicTextScaling()
    {
        var behaviors = InputField.InputEntry.Behaviors;

        if (_typographySettings.DynamicTextScaling)
        {
            behaviors.Add(new AutoFontSizeBehavior(_textExtensions));
        }
    }

    private double GetBestFontScale() => _typographySettings.DynamicTextScaling
        ? _textExtensions.BestFontSize(Overlay.Text, Overlay.FontFamily,
            InputField.Width * TypographySettings.InputWidthFactor) / Overlay.FontSize
        : InputField.InputEntry.FontSize / Overlay.FontSize;

    private Rect GetRelativeBounds(VisualElement element)
    {
        var x = element.X;
        var y = element.Y;

        var parent = element.Parent as VisualElement;

        while (parent != null && parent != this)
        {
            x += parent.X;
            y += parent.Y;
            parent = parent.Parent as VisualElement;
        }

        return new Rect(x, y, element.Width, element.Height);
    }

    public async Task AnimateResultPreTransition(AnimationSettings animationSettings)
    {
        if (animationSettings.OutputToInputAnimation == OutputToInputAnimation.None)
        {
            OutputField.OutputLabel.Text = string.Empty;
            return;
        }

        if (animationSettings.OutputToInputAnimation is not
            (OutputToInputAnimation.Morph or OutputToInputAnimation.Push))
        {
            return;
        }

        var startBounds = GetRelativeBounds(OutputField);
        var endBounds = GetRelativeBounds(InputField);

        Overlay.Text = OutputField.OutputLabel.Text;
        Overlay.FontSize = OutputField.OutputLabel.FontSize;
        OutputField.OutputLabel.Text = string.Empty;

        Overlay.Scale = 1;
        Overlay.TextColor = OutputField.OutputLabel.TextColor;
        Overlay.TranslationY = startBounds.Bottom - endBounds.Bottom;
        Overlay.TranslationX = startBounds.Right - endBounds.Right;
        Overlay.Opacity = 1;
        InputField.InputEntry.Unfocus();

        var inputAnimation = animationSettings.OutputToInputAnimation is OutputToInputAnimation.Morph
            ? InputField.FadeToAsync(0, length: 300, easing: Easing.Linear)
            : InputField.TranslateToAsync(0, -InputField.Height, length: 300, easing: Easing.Linear);

        await Task.WhenAll(
            Overlay.TranslateToAsync(0, 0, length: 350, easing: Easing.SinOut),
            Overlay.ScaleToAsync(GetBestFontScale(), length: 350, easing: Easing.SinOut),
            Overlay.TextColorTo(InputField.InputEntry.TextColor, length: 350, easing: Easing.Linear),
            inputAnimation);
    }

    public Task AnimateResultPostTransition(AnimationSettings animationSettings)
    {
        if (animationSettings.OutputToInputAnimation is OutputToInputAnimation.Morph)
        {
            InputField.Opacity = 1;
        }
        else if (animationSettings.OutputToInputAnimation is OutputToInputAnimation.Push)
        {
            InputField.TranslationY = 0;
            InputField.InputEntry.Text = ((CalculatorInputViewModel)InputField.BindingContext).Text;
        }

        ResetOverlay();
        InputField.InputEntry.Focus();

        return Task.CompletedTask;
    }

    private void ResetOverlay()
    {
        Overlay.Opacity = 0;
        Overlay.Scale = 1;
        Overlay.TranslationX = 0;
        Overlay.TranslationY = 0;
        Overlay.Text = string.Empty;
    }
}
