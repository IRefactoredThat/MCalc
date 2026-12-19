using System.Windows.Input;
using Calculator.ExpressionComposition;
using Calculator.ExpressionParsing;
using CalculatorApp.Pages.Shared.Buttons;
using CalculatorApp.Pages.Shared.Display;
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
    public override IGridViewModel GridViewModel => LayoutSettings.GridViewModel;

    public AngleMode AngleMode
    {
        get;
        private set
        {
            field = value;
            OnPropertyChanged();
        }
    } = AngleMode.RAD;

    public string InverseMode
    {
        get;
        private set
        {
            field = value;
            OnPropertyChanged();
        }
    } = "1/2";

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
        [FromKeyedServices(nameof(CalculatorPageViewModel))] ExpressionEngine engine)
        : base(tokens, engine, userMessageDisplayer, formattingSettings, animationSettings,
            inputViewModel, outputViewModel, historyViewModel, historySettings, layoutSettings)
    {
        ToggleAngleModeCommand = new Command(ToggleAngleMode);
        ToggleInverseModeCommand = new Command(ToggleInverseMode);

        if (tokens.Count > 0)
        {
            UpdateOutput();
        }
    }

    private void ToggleAngleMode()
    {
        AngleMode = AngleMode == AngleMode.RAD ? AngleMode.DEG : AngleMode.RAD;
        UpdateOutput();
    }

    private void ToggleInverseMode()
    {
        InverseMode = InverseMode == "1/2" ? "2/2" : "1/2";

        foreach (var button in LayoutSettings.GridViewModel.Parts.Values.SelectMany(x => x))
        {
            if (button is AlternateButtonViewModel alteringButton)
            {
                alteringButton.ToAlternate();
            }
        }
    }
}
