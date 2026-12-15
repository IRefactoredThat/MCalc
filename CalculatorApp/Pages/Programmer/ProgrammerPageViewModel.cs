using System.Windows.Input;
using Calculator.ExpressionComposition;
using Calculator.ExpressionParsing;
using CalculatorApp.Pages.Shared.History;
using CalculatorApp.Pages.Shared.Input;
using CalculatorApp.Pages.Shared.Output;
using CalculatorApp.Pages.Shared.Display;
using CalculatorApp.Pages.Settings.Animations;
using CalculatorApp.Pages.Settings.Formatting;
using CalculatorApp.Pages.Settings.History;
using CalculatorApp.Pages.Settings.Layout;
using CalculatorApp.PlatformShared.Services;
using Essentials.Numerics;
using Microsoft.Extensions.DependencyInjection;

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
            ClearInput();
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
        [FromKeyedServices(nameof(ProgrammerPageViewModel))] CalculatorInputViewModel inputViewModel,
        [FromKeyedServices(nameof(ProgrammerPageViewModel))] CalculatorOutputViewModel outputViewModel,
        [FromKeyedServices(nameof(ProgrammerPageViewModel))] HistoryViewModel historyViewModel,
        HistorySettings historySettings,
        LayoutSettings layoutSettings,
        ProgrammerGridViewModel gridViewModel,
        IUserMessageDisplayer userMessageDisplayer,
        [FromKeyedServices(nameof(ProgrammerPageViewModel))] Tokens tokens,
        [FromKeyedServices(nameof(ProgrammerPageViewModel))] ExpressionEngine engine)
        : base(tokens, engine, userMessageDisplayer, formattingSettings, animationSettings,
            inputViewModel, outputViewModel, historyViewModel, historySettings, layoutSettings)
    {
        GridViewModel = gridViewModel;
        CycleBaseCommand = new Command(CycleBase);
        ApplyNumeralSystem(ActiveBase);
    }

    protected override NumeralSystem CurrentNumeralSystem => ActiveBase;

    protected override string FormatResult(Number value, bool useGrouping)
    {
        if (ActiveBase == NumeralSystem.Decimal)
        {
            return FormattingSettings.Format(value, useGrouping);
        }

        return value.ToString(
            ActiveBase,
            useTwosComplement: true,
            useRepeatingParentheses: true,
            decimalSeparator: (char)FormattingSettings.DecimalSeparator,
            thousandSeparator: useGrouping ? (char)FormattingSettings.ThousandSeparator : '\0');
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
