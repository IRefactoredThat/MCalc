using System.ComponentModel;
using CalculatorApp.Pages.Settings.Formatting;
using Essentials.ErrorType;
using Essentials.Numerics;
using Essentials.ResultType;

namespace CalculatorApp.Pages.Calculator.Output;

public class CalculatorOutputViewModel : INotifyPropertyChanged
{
    private readonly FormattingSettings _formattingSettings;
    private readonly Calculation _calculation;

    public CalculatorOutputViewModel(FormattingSettings formattingSettings,
        Calculation calculation)
    {
        _formattingSettings = formattingSettings;
        _calculation = calculation;

        Output = calculation.Result?
            .ValueOrDefault(_formattingSettings.Format, string.Empty) ?? string.Empty;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public string Output
    {
        get;
        set
        {
            field = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Output)));
        }
    }

    public void Update(Result<Number> newResult)
    {
        _calculation.Result = newResult;
        Output = newResult.ValueOrDefault(_formattingSettings.Format, string.Empty);
    }

    public void ConsumeResult(Action<Number> setResult, Action<Error> onError)
    {
        if (_calculation.Result is null)
        {
            onError(new EmptyExpression());
            return;
        }
        _calculation.Result?.Switch(result =>
        {
            setResult(result);
            _calculation.Result = null;
        }, onError);
    }
}
