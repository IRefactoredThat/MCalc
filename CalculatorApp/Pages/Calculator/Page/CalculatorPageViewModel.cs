using System.Windows.Input;
using Calculator.ExpressionComposition;
using Calculator.ExpressionParsing;
using CalculatorApp.Pages.Calculator.Buttons;
using CalculatorApp.Pages.Calculator.History;
using CalculatorApp.Pages.Calculator.Input;
using CalculatorApp.Pages.Calculator.MainGrid.Models;
using CalculatorApp.Pages.Calculator.Output;
using CalculatorApp.Pages.Settings.Animations;
using CalculatorApp.Pages.Settings.Formatting;
using CalculatorApp.Pages.Settings.History;
using CalculatorApp.Pages.Settings.Layout;
using CalculatorApp.PlatformShared.Services;
using Essentials.Calculator;

namespace CalculatorApp.Pages.Calculator.Page;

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
        CalculatorInputViewModel inputViewModel,
        CalculatorOutputViewModel outputViewModel,
        FormattingSettings formattingSettings,
        HistoryViewModel historyViewModel,
        HistorySettings historySettings,
        AnimationSettings animationSettings,
        LayoutSettings layoutSettings,
        IUserMessageDisplayer userMessageDisplayer,
        Tokens tokens,
        ExpressionEngine engine)
        : base(tokens, engine, userMessageDisplayer, formattingSettings, animationSettings,
            inputViewModel, outputViewModel, historyViewModel, historySettings, layoutSettings)
    {
        ToggleAngleModeCommand = new Command(ToggleAngleMode);
        ToggleInverseModeCommand = new Command(ToggleInverseMode);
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
