namespace CalculatorApp.PlatformShared.Visuals.ContentButton;

public interface IPressableButton
{
    event EventHandler? Pressed;
    event EventHandler? Released;

    void SendPressed();
    void SendReleased();
    void SendClicked();
    bool SendLongClicked();
}
