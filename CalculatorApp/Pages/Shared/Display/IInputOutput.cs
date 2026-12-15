using CalculatorApp.Pages.Settings.Animations;

namespace CalculatorApp.Pages.Shared.Display;

public interface IInputOutput
{
    Task AnimateResultPreTransition(AnimationSettings animationSettings);
    Task AnimateResultPostTransition(AnimationSettings animationSettings);
}
