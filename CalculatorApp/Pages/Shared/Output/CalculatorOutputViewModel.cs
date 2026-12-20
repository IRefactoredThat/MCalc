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
        Output = newResult is Number value ? format(value) : string.Empty;
    }

    public void ConsumeResult(Action<Number> setResult, Action<Error> onError)
    {
        switch (calculation.Result)
        {
            case Number result:
                setResult(result);
                calculation.Result = null;
                break;
            case Error error:
                onError(error);
                break;
            case null:
                onError(new EmptyExpression());
                break;
        }
    }
}
