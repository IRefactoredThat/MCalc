using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Calculator.ExpressionComposition;
using Calculator.ExpressionParsing;
using CalculatorApp.Pages.Calculator.Buttons;
using CalculatorApp.Pages.Calculator.History;
using CalculatorApp.Pages.Calculator.Input;
using CalculatorApp.Pages.Calculator.Output;
using CalculatorApp.Pages.Settings.Animations;
using CalculatorApp.Pages.Settings.Formatting;
using CalculatorApp.Pages.Settings.History;
using CalculatorApp.Pages.Settings.Layout;
using CalculatorApp.PlatformShared.Services;
using Essentials.Calculator;

namespace CalculatorApp.Pages.Calculator.Page;

public class CalculatorPageViewModel : INotifyPropertyChanged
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
    public ICommand ClearInputCommand { get; }
    public ICommand DeleteTokenCommand { get; }
    public ICommand EvaluateCommand { get; }
    public ICommand AppendTokenCommand { get; }
    public ICommand AppendTokensCommand { get; }
    public ICommand ToggleInverseModeCommand { get; }

    public CalculatorPageViewModel(CalculatorInputViewModel inputViewModel,
        CalculatorOutputViewModel outputViewModel, FormattingSettings formattingSettings,
        HistoryViewModel historyViewModel, HistorySettings historySettings,
        AnimationSettings animationSettings, LayoutSettings layoutSettings,
        IUserMessageDisplayer userMessageDisplayer, Tokens tokens, ExpressionEngine engine)
    {
        FormattingSettings = formattingSettings;
        AnimationSettings = animationSettings;
        InputViewModel = inputViewModel;
        OutputViewModel = outputViewModel;
        HistoryViewModel = historyViewModel;
        HistorySettings = historySettings;
        LayoutSettings = layoutSettings;

        _userMessageDisplayer = userMessageDisplayer;
        _tokens = tokens;
        _engine = engine;

        ToggleAngleModeCommand = new Command(ToggleAngleMode);
        ClearInputCommand = new Command(ClearInput);
        DeleteTokenCommand = new Command(DeleteToken);
        EvaluateCommand = new Command<IInputOutput>(Evaluate);
        AppendTokenCommand = new Command<IToken>(AppendTokenToInput);
        AppendTokensCommand = new Command<IReadOnlyList<IToken>>(AppendTokensToInput);
        ToggleInverseModeCommand = new Command(ToggleInverseMode);
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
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

    private void ClearInput()
    {
        if (_isAnimating) return;

        InputViewModel.Clear();
        _engine.Clear();
        UpdateOutput();
    }

    private async void UpdateOutput()
    {
        var numberFormat = FormattingSettings.NumberFormatInfo;
        var angleMode = AngleMode;
        var version = ++_outputVersion;

        var result = await Task.Run(() =>
            _engine.ParseAndEvaluate(_tokens, numberFormat, angleMode));

        if (version != _outputVersion)
        {
            return;
        }

        OutputViewModel.Update(result);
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
                FormattingSettings.Format(result, useGrouping: false),
                FormattingSettings.DecimalSeparator);
            if (HistorySettings.HistoryEnabled)
            {
                var item = new HistoryItem
                {
                    Expression = [.._tokens],
                    Result = resultToken
                };
                HistoryViewModel.InsertCommand.Execute(item);
            }
            await inputOutput.AnimateResultPreTransition(AnimationSettings);
            InputViewModel.SetResult(resultToken);
            await inputOutput.AnimateResultPostTransition(AnimationSettings);
            _isAnimating = false;
        }, error =>
        {
            _userMessageDisplayer.ShowMessage(error.Message, null);
        });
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

    private void AppendTokensToInput(IReadOnlyList<IToken> tokens)
    {
        if (_isAnimating)
        {
            return;
        }

        InputViewModel.AddTokensAtCursor(tokens);
        UpdateOutput();
    }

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
