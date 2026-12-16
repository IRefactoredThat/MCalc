namespace CalculatorApp.PlatformShared.Services;

public interface IFontFileLoader
{
    bool IsFont(string path);
    string LoadFontFamily(string path);
}
