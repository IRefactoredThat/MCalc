namespace CalculatorApp.Services;

public interface IClearHistoryDialog
{
    void ShowClearHistoryConfirmation(Action onConfirm);
}
