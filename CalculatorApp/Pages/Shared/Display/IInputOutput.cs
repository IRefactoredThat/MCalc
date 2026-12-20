using CalculatorApp.Pages.Settings.Animations;

namespace CalculatorApp.Pages.Shared.Display;

public interface IInputOutput
{
    Task AnimateResultTransition(AnimationSettings animationSettings);
    void FinishResultTransition(AnimationSettings animationSettings);
}
