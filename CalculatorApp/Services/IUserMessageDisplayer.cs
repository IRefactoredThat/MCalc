namespace CalculatorApp.Services;

public interface IUserMessageDisplayer
{
    void ShowMessage(string message, Action? onConfirmed);
}
