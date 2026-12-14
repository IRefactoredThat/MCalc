using CalculatorApp.Pages.Settings.Animations;

namespace CalculatorApp.Pages.Calculator.Page;

public interface IInputOutput
{
    Task AnimateResultPreTransition(AnimationSettings animationSettings);
    Task AnimateResultPostTransition(AnimationSettings animationSettings);
}
