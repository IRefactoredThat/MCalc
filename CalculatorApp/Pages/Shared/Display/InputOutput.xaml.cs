using CalculatorApp.Pages.Shared.Events;
using CalculatorApp.Pages.Shared.Input;
using CalculatorApp.Pages.Settings.Animations;
using CalculatorApp.Pages.Settings.Typography;
using CalculatorApp.PlatformShared.Services;

namespace CalculatorApp.Pages.Shared.Display;

public partial class InputOutput : IInputOutput
{
    private const string TextColorAnimationName = "TextColorTo";

    private TypographySettings _typographySettings = null!;
    private ITextExtensions _textExtensions = null!;
    private AutoFontSizeBehavior? _autoFontSizeBehavior;

    public InputOutput()
    {
        InitializeComponent();
        Loaded += OnLoaded;
    }

    private void OnLoaded(object? sender, EventArgs e)
    {
        InputField.InputEntry.Focus();
    }

    public void Initialize(TypographySettings typographySettings, ITextExtensions textExtensions)
    {
        _typographySettings = typographySettings;
        _textExtensions = textExtensions;
        ApplyDynamicTextScaling();
        typographySettings.SubscribeWeakly(this,
            static (inputOutput, propertyName) => inputOutput.OnTypographyChanged(propertyName));
    }

    private void OnTypographyChanged(string? propertyName)
    {
        if (propertyName is nameof(TypographySettings.DynamicTextScaling))
        {
            ApplyDynamicTextScaling();
        }
        else if (propertyName is nameof(TypographySettings.InputScale)
                 or nameof(TypographySettings.FontSource)
                 or nameof(TypographySettings.ImportedFont))
        {
            // The text is fitted between the scaled input sizes, in the app font.
            _autoFontSizeBehavior?.UpdateFontSize();
        }
    }

    private void ApplyDynamicTextScaling()
    {
        var entry = InputField.InputEntry;

        if (_typographySettings.DynamicTextScaling && _autoFontSizeBehavior is null)
        {
            _autoFontSizeBehavior = new AutoFontSizeBehavior(_textExtensions);
            entry.Behaviors.Add(_autoFontSizeBehavior);
        }
        else if (!_typographySettings.DynamicTextScaling && _autoFontSizeBehavior is not null)
        {
            entry.Behaviors.Remove(_autoFontSizeBehavior);
            _autoFontSizeBehavior = null;
            entry.ClearValue(Entry.FontSizeProperty);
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

    public async Task AnimateResultTransition(AnimationSettings animationSettings)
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

    public void FinishResultTransition(AnimationSettings animationSettings)
    {
        Overlay.CancelAnimations();
        Overlay.AbortAnimation(TextColorAnimationName);
        InputField.CancelAnimations();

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
