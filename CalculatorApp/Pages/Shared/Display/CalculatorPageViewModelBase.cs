using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Calculator.ExpressionComposition;
using Calculator.ExpressionModel;
using Calculator.ExpressionParsing;
using CalculatorApp.Pages.Shared.Events;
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
using Essentials.ErrorType;
using Essentials.Numerics;
using Essentials.ResultType;

namespace CalculatorApp.Pages.Shared.Display;

public abstract class CalculatorPageViewModelBase : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    private readonly Tokens _tokens;
    private readonly ExpressionEngine _engine;
    private readonly IUserMessageDisplayer _userMessageDisplayer;
    private bool _isEvaluating;
    private bool _isOutputOutdated;
    private Task _outputUpdate = Task.CompletedTask;
    private (NumberToken Result, IInputOutput Display)? _transition;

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

        formattingSettings.SubscribeWeakly(this,
            static (viewModel, _) => viewModel.ApplyFormatting());
    }

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    protected virtual AngleMode CurrentAngleMode => AngleMode.RAD;
    protected virtual NumeralSystem CurrentNumeralSystem => NumeralSystem.Decimal;
    public virtual bool HasNumeralSystems => false;

    private string FormatResult(Number value, bool useGrouping) =>
        FormattingSettings.Format(value, CurrentNumeralSystem, useGrouping);

    private void ApplyFormatting()
    {
        InputViewModel.UpdateText();

        if (_tokens.Count > 0)
        {
            UpdateOutput();
        }
    }

    protected void ClearInput()
    {
        if (!TryStartEdit())
        {
            return;
        }

        InputViewModel.Clear();
        _engine.Clear();
        UpdateOutput();
    }

    protected async void UpdateOutput()
    {
        _isOutputOutdated = true;

        if (!_outputUpdate.IsCompleted)
        {
            return;
        }

        _outputUpdate = UpdateOutputAsync();
        await _outputUpdate;
    }

    private async Task UpdateOutputAsync()
    {
        Result<Number> result;

        do
        {
            _isOutputOutdated = false;
            // Parse here, as the input can change while the evaluation runs in the background.
            var expression = _engine.Parse(
                _tokens, FormattingSettings.NumberFormatInfo, CurrentNumeralSystem);
            var context = new EvaluationContext(CurrentAngleMode, Number.Precision);
            result = await Task.Run<Result<Number>>(() => expression switch
            {
                Error error => error,
                ExpressionNode node => node.Evaluate(context),
            });
        }
        while (_isOutputOutdated);

        OutputViewModel.Update(result, value => FormatResult(value, useGrouping: true));
    }

    private async void Evaluate(IInputOutput inputOutput)
    {
        if (_isEvaluating || FinishResultTransition())
        {
            return;
        }

        _isEvaluating = true;
        await _outputUpdate;
        _isEvaluating = false;

        OutputViewModel.ConsumeResult(
            result => MoveResultToInput(result, inputOutput),
            error => _userMessageDisplayer.ShowMessage(error.GetMessage(), null));
    }

    private async void MoveResultToInput(Number result, IInputOutput inputOutput)
    {
        var resultToken = new NumberToken(
            FormatResult(result, useGrouping: false),
            FormattingSettings.DecimalSeparator);

        if (HistorySettings.HistoryEnabled)
        {
            HistoryViewModel.InsertCommand.Execute(
                new HistoryItem(_tokens.ToTokenText(), resultToken.Value, CurrentNumeralSystem));
        }

        _transition = (resultToken, inputOutput);
        await inputOutput.AnimateResultTransition(AnimationSettings);

        if (_transition?.Result == resultToken)
        {
            FinishResultTransition();
        }
    }

    /// <summary>
    /// Puts the result into the input at once if it is still being animated there.
    /// </summary>
    /// <returns>Whether a transition was running.</returns>
    protected bool FinishResultTransition()
    {
        if (_transition is not { } transition)
        {
            return false;
        }

        _transition = null;
        InputViewModel.SetResult(transition.Result);
        transition.Display.FinishResultTransition(AnimationSettings);
        return true;
    }

    private bool TryStartEdit()
    {
        if (_isEvaluating)
        {
            return false;
        }

        FinishResultTransition();
        return true;
    }

    private void AppendTokenToInput(IToken token)
    {
        if (!TryStartEdit())
        {
            return;
        }

        InputViewModel.AddTokenAtCursor(token);
        UpdateOutput();
    }

    private void AppendExpression(HistoryItem item)
    {
        if (!TryStartEdit())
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
        if (!TryStartEdit())
        {
            return;
        }

        InputViewModel.RemoveTokenAtCursor();
        UpdateOutput();
    }
}
