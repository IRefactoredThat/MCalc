namespace CalculatorApp.PlatformShared.Services;

public interface ITextExtensions
{
    double BestFontSize(string? text, string fontFamily, double availableWidth);
}
