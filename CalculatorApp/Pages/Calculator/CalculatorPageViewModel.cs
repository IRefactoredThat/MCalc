using System.Windows.Input;
using Calculator.ExpressionComposition;
using Calculator.ExpressionParsing;
using CalculatorApp.Pages.Shared.Buttons;
using CalculatorApp.Pages.Shared.Display;
using CalculatorApp.Pages.Shared.Events;
using CalculatorApp.Pages.Shared.History;
using CalculatorApp.Pages.Shared.Input;
using CalculatorApp.Pages.Shared.Keypad.Models;
using CalculatorApp.Pages.Shared.Output;
using CalculatorApp.Pages.Settings.Animations;
using CalculatorApp.Pages.Settings.Formatting;
using CalculatorApp.Pages.Settings.History;
using CalculatorApp.Pages.Settings.Layout;
using CalculatorApp.PlatformShared.Services;
using Essentials.Calculator;

namespace CalculatorApp.Pages.Calculator;

public class CalculatorPageViewModel : CalculatorPageViewModelBase
{
    private readonly Calculation _calculation;

    public override IGridViewModel GridViewModel => LayoutSettings.GridViewModel;

    public AngleMode AngleMode
    {
        get => _calculation.AngleMode;
        private set
        {
            _calculation.AngleMode = value;
            OnPropertyChanged();
        }
    }

    public string InverseMode => _calculation.IsInverseMode ? "2/2" : "1/2";

    public ICommand ToggleAngleModeCommand { get; }
    public ICommand ToggleInverseModeCommand { get; }

    protected override AngleMode CurrentAngleMode => AngleMode;

    public CalculatorPageViewModel(
        [FromKeyedServices(nameof(CalculatorPageViewModel))] CalculatorInputViewModel inputViewModel,
        [FromKeyedServices(nameof(CalculatorPageViewModel))] CalculatorOutputViewModel outputViewModel,
        FormattingSettings formattingSettings,
        [FromKeyedServices(nameof(CalculatorPageViewModel))] HistoryViewModel historyViewModel,
        HistorySettings historySettings,
        AnimationSettings animationSettings,
        LayoutSettings layoutSettings,
        IUserMessageDisplayer userMessageDisplayer,
        [FromKeyedServices(nameof(CalculatorPageViewModel))] Tokens tokens,
        [FromKeyedServices(nameof(CalculatorPageViewModel))] ExpressionEngine engine,
        [FromKeyedServices(nameof(CalculatorPageViewModel))] Calculation calculation)
        : base(tokens, engine, userMessageDisplayer, formattingSettings, animationSettings,
            inputViewModel, outputViewModel, historyViewModel, historySettings, layoutSettings)
    {
        _calculation = calculation;
        ToggleAngleModeCommand = new Command(ToggleAngleMode);
        ToggleInverseModeCommand = new Command(ToggleInverseMode);
        ApplyInverseMode();
        layoutSettings.SubscribeWeakly(this,
            static (viewModel, propertyName) => viewModel.OnLayoutChanged(propertyName));

        if (tokens.Count > 0)
        {
            UpdateOutput();
        }
    }

    private void OnLayoutChanged(string? propertyName)
    {
        if (propertyName is nameof(LayoutSettings.GridViewModel))
        {
            OnPropertyChanged(nameof(GridViewModel));
        }

        if (propertyName is nameof(LayoutSettings.GridViewModel) or nameof(LayoutSettings.IncludeACButton))
        {
            ApplyInverseMode();
        }
    }

    private void ToggleAngleMode()
    {
        FinishResultTransition();
        AngleMode = AngleMode == AngleMode.RAD ? AngleMode.DEG : AngleMode.RAD;
        UpdateOutput();
    }

    private void ToggleInverseMode()
    {
        _calculation.IsInverseMode = !_calculation.IsInverseMode;
        OnPropertyChanged(nameof(InverseMode));
        ApplyInverseMode();
    }

    private void ApplyInverseMode()
    {
        var isInverse = GridViewModel.IsInvertible && _calculation.IsInverseMode;

        foreach (var button in GridViewModel.Parts.Values.SelectMany(part => part)
            .OfType<AlternateButtonViewModel>())
        {
            button.SetAlternate(isInverse);
        }
    }
}
