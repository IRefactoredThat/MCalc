namespace CalculatorApp.PlatformShared.Services;

public interface IColorWheelDialog
{
    void ShowColorPicker(Color initialColor, Action<Color> onColorSelected);
}
