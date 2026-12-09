namespace CalculatorApp.PlatformShared.Services;

public interface IChangeLogDialog
{
    void ShowChangeLogs();
    Task<bool> ShowReleaseForVersion(string version);
}
