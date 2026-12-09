namespace CalculatorApp.PlatformShared.Services;

public interface IClearHistoryDialog
{
    void ShowClearHistoryConfirmation(Action onConfirm);
}
