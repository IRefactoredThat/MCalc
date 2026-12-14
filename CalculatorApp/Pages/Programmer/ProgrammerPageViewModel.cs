using System.Windows.Input;
using Calculator.ExpressionComposition;
using Calculator.ExpressionParsing;
using CalculatorApp.Pages.Calculator.History;
using CalculatorApp.Pages.Calculator.Input;
using CalculatorApp.Pages.Calculator.Output;
using CalculatorApp.Pages.Calculator.Page;
using CalculatorApp.Pages.Settings.Animations;
using CalculatorApp.Pages.Settings.Formatting;
using CalculatorApp.Pages.Settings.History;
using CalculatorApp.Pages.Settings.Layout;
using CalculatorApp.PlatformShared.Services;
using Essentials.Numerics;

namespace CalculatorApp.Pages.Programmer;

public class ProgrammerPageViewModel : CalculatorPageViewModelBase
{
    public override ProgrammerGridViewModel GridViewModel { get; }

    public NumeralSystem ActiveBase
    {
        get;
        private set
        {
            if (field == value)
            {
                return;
            }

            field = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(ActiveBaseText));
            ApplyNumeralSystem(value);
        }
    } = NumeralSystem.Decimal;

    public string ActiveBaseText => ActiveBase switch
    {
        NumeralSystem.Binary => "BIN",
        NumeralSystem.Octal => "OCT",
        NumeralSystem.Decimal => "DEC",
        NumeralSystem.Hexadecimal => "HEX",
        _ => string.Empty
    };

    public ICommand CycleBaseCommand { get; }

    public ProgrammerPageViewModel(
        FormattingSettings formattingSettings,
        AnimationSettings animationSettings,
        CalculatorInputViewModel inputViewModel,
        CalculatorOutputViewModel outputViewModel,
        HistoryViewModel historyViewModel,
        HistorySettings historySettings,
        LayoutSettings layoutSettings,
        ProgrammerGridViewModel gridViewModel,
        IUserMessageDisplayer userMessageDisplayer,
        ProgrammerTokens tokens,
        ExpressionEngine engine)
        : base(tokens, engine, userMessageDisplayer, formattingSettings, animationSettings,
            inputViewModel, outputViewModel, historyViewModel, historySettings, layoutSettings)
    {
        GridViewModel = gridViewModel;
        CycleBaseCommand = new Command(CycleBase);
        ApplyNumeralSystem(ActiveBase);
    }

    private void CycleBase()
    {
        ActiveBase = ActiveBase switch
        {
            NumeralSystem.Binary => NumeralSystem.Octal,
            NumeralSystem.Octal => NumeralSystem.Decimal,
            NumeralSystem.Decimal => NumeralSystem.Hexadecimal,
            _ => NumeralSystem.Binary
        };
    }

    private void ApplyNumeralSystem(NumeralSystem numeralSystem)
    {
        foreach (var model in GridViewModel.Parts.Values.SelectMany(part => part))
        {
            model.NumeralSystemChange(numeralSystem);
        }
    }
}
