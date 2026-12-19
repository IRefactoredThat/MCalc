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
using Essentials.Calculator;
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
            field = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(ActiveBaseText));
        }
    }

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
        ActiveBase = tokens.NumeralSystem;
        ApplyNumeralSystem(ActiveBase);

        if (tokens.Count > 0)
        {
            UpdateOutput();
        }
    }

    protected override NumeralSystem CurrentNumeralSystem => ActiveBase;

    // A token that cannot be read in sourceBase is kept as it is.
    private NumberToken ConvertNumber(NumberToken number,
        NumeralSystem sourceBase, NumeralSystem targetBase) =>
        Number.TryParse(number.Value, sourceBase, FormattingSettings.NumberFormatInfo,
            out var value)
            ? new NumberToken(FormattingSettings.Format(value, targetBase, useGrouping: false),
                FormattingSettings.DecimalSeparator)
            : number;

    private void CycleBase()
    {
        var previousBase = ActiveBase;
        ActiveBase = ActiveBase switch
        {
            NumeralSystem.Binary => NumeralSystem.Octal,
            NumeralSystem.Octal => NumeralSystem.Decimal,
            NumeralSystem.Decimal => NumeralSystem.Hexadecimal,
            _ => NumeralSystem.Binary
        };

        ApplyNumeralSystem(ActiveBase);
        InputViewModel.UpdateNumbers(ActiveBase,
            number => ConvertNumber(number, previousBase, ActiveBase));
        UpdateOutput();
    }

    private void ApplyNumeralSystem(NumeralSystem numeralSystem)
    {
        foreach (var model in GridViewModel.Parts.Values.SelectMany(part => part))
        {
            model.NumeralSystemChange(numeralSystem);
        }
    }
}
