using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Calculator.ExpressionComposition;
using Calculator.ExpressionParsing;
using CalculatorApp.Pages.Shared.History;
using CalculatorApp.Pages.Shared.History.Converters;
using CalculatorApp.Pages.Shared.Input;
using CalculatorApp.Pages.Shared.Keypad.Models;
using CalculatorApp.Pages.Shared.Output;
using CalculatorApp.Pages.Settings.Animations;
using CalculatorApp.Pages.Settings.Formatting;
using CalculatorApp.Pages.Settings.History;
using CalculatorApp.Pages.Settings.Layout;
using CalculatorApp.PlatformShared.Services;
using Essentials.Calculator;
using Essentials.Numerics;

namespace CalculatorApp.Pages.Shared.Display;

public abstract class CalculatorPageViewModelBase : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    private readonly Tokens _tokens;
    private readonly ExpressionEngine _engine;
    private readonly IUserMessageDisplayer _userMessageDisplayer;
    private bool _isAnimating;
    private int _outputVersion;

    public AnimationSettings AnimationSettings { get; }
    public FormattingSettings FormattingSettings { get; }
    public HistorySettings HistorySettings { get; }
    public HistoryViewModel HistoryViewModel { get; }
    public CalculatorInputViewModel InputViewModel { get; }
    public CalculatorOutputViewModel OutputViewModel { get; }
    public LayoutSettings LayoutSettings { get; }
    public abstract IGridViewModel GridViewModel { get; }

    public ICommand ClearInputCommand { get; }
    public ICommand DeleteTokenCommand { get; }
    public ICommand EvaluateCommand { get; }
    public ICommand AppendTokenCommand { get; }
    public ICommand AppendExpressionCommand { get; }
    public ICommand AppendResultCommand { get; }

    protected CalculatorPageViewModelBase(
        Tokens tokens,
        ExpressionEngine engine,
        IUserMessageDisplayer userMessageDisplayer,
        FormattingSettings formattingSettings,
        AnimationSettings animationSettings,
        CalculatorInputViewModel inputViewModel,
        CalculatorOutputViewModel outputViewModel,
        HistoryViewModel historyViewModel,
        HistorySettings historySettings,
        LayoutSettings layoutSettings)
    {
        _tokens = tokens;
        _engine = engine;
        _userMessageDisplayer = userMessageDisplayer;
        FormattingSettings = formattingSettings;
        AnimationSettings = animationSettings;
        InputViewModel = inputViewModel;
        OutputViewModel = outputViewModel;
        HistoryViewModel = historyViewModel;
        HistorySettings = historySettings;
        LayoutSettings = layoutSettings;

        ClearInputCommand = new Command(ClearInput);
        DeleteTokenCommand = new Command(DeleteToken);
        EvaluateCommand = new Command<IInputOutput>(Evaluate);
        AppendTokenCommand = new Command<IToken>(AppendTokenToInput);
        AppendExpressionCommand = new Command<HistoryItem>(AppendExpression);
        AppendResultCommand = new Command<HistoryItem>(AppendResult);
    }

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    protected virtual AngleMode CurrentAngleMode => AngleMode.RAD;
    protected virtual NumeralSystem CurrentNumeralSystem => NumeralSystem.Decimal;
    public virtual bool HasNumeralSystems => false;

    private string FormatResult(Number value, bool useGrouping) =>
        FormattingSettings.Format(value, CurrentNumeralSystem, useGrouping);

    protected void ClearInput()
    {
        if (_isAnimating)
        {
            return;
        }

        InputViewModel.Clear();
        _engine.Clear();
        UpdateOutput();
    }

    protected async void UpdateOutput()
    {
        var numberFormat = FormattingSettings.NumberFormatInfo;
        var angleMode = CurrentAngleMode;
        var numeralSystem = CurrentNumeralSystem;
        var version = ++_outputVersion;

        var result = await Task.Run(() =>
            _engine.ParseAndEvaluate(_tokens, numberFormat, angleMode, numeralSystem));

        if (version != _outputVersion)
        {
            return;
        }

        OutputViewModel.Update(result, value => FormatResult(value, useGrouping: true));
    }

    private void Evaluate(IInputOutput inputOutput)
    {
        if (_isAnimating)
        {
            return;
        }

        OutputViewModel.ConsumeResult(async result =>
        {
            _isAnimating = true;
            var resultToken = new NumberToken(
                FormatResult(result, useGrouping: false),
                FormattingSettings.DecimalSeparator);

            if (HistorySettings.HistoryEnabled)
            {
                HistoryViewModel.InsertCommand.Execute(
                    new HistoryItem(_tokens.ToTokenText(), resultToken.Value, CurrentNumeralSystem));
            }

            await inputOutput.AnimateResultPreTransition(AnimationSettings);
            InputViewModel.SetResult(resultToken);
            await inputOutput.AnimateResultPostTransition(AnimationSettings);
            _isAnimating = false;
        }, error => _userMessageDisplayer.ShowMessage(error.Message, null));
    }

    private void AppendTokenToInput(IToken token)
    {
        if (_isAnimating)
        {
            return;
        }

        InputViewModel.AddTokenAtCursor(token);
        UpdateOutput();
    }

    private void AppendExpression(HistoryItem item)
    {
        if (_isAnimating)
        {
            return;
        }

        IToken[] tokens =
        [
            .. item.Expression.ToTokens(FormattingSettings.DecimalSeparator)
                .Select(token => token is NumberToken number
                    ? ConvertNumber(number, item.NumeralSystem, CurrentNumeralSystem)
                    : token)
        ];
        InputViewModel.AddTokensAtCursor(tokens);
        UpdateOutput();
    }

    private void AppendResult(HistoryItem item) =>
        AppendTokenToInput(ConvertNumber(
            item.Result.ToNumberToken(FormattingSettings.DecimalSeparator),
            item.NumeralSystem, CurrentNumeralSystem));

    // A token that cannot be read in sourceBase is kept as it is.
    protected NumberToken ConvertNumber(NumberToken number,
        NumeralSystem sourceBase, NumeralSystem targetBase) =>
        sourceBase != targetBase &&
        Number.TryParse(number.Value, sourceBase, FormattingSettings.NumberFormatInfo,
            out var value)
            ? new NumberToken(FormattingSettings.Format(value, targetBase, useGrouping: false),
                FormattingSettings.DecimalSeparator)
            : number;

    private void DeleteToken()
    {
        if (_isAnimating)
        {
            return;
        }

        InputViewModel.RemoveTokenAtCursor();
        UpdateOutput();
    }
}
