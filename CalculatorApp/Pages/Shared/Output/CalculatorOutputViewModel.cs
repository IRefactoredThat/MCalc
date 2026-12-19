using System.ComponentModel;
using Essentials.ErrorType;
using Essentials.Numerics;
using Essentials.ResultType;

namespace CalculatorApp.Pages.Shared.Output;

public class CalculatorOutputViewModel(Calculation calculation) : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    public string Output
    {
        get;
        set
        {
            field = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Output)));
        }
    } = string.Empty;

    public void Update(Result<Number> newResult, Func<Number, string> format)
    {
        calculation.Result = newResult;
        Output = newResult.ValueOrDefault(format, string.Empty);
    }

    public void ConsumeResult(Action<Number> setResult, Action<Error> onError)
    {
        if (calculation.Result is null)
        {
            onError(new EmptyExpression());
            return;
        }
        calculation.Result?.Switch(result =>
        {
            setResult(result);
            calculation.Result = null;
        }, onError);
    }
}
