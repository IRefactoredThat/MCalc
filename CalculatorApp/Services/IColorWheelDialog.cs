using Microsoft.Maui.Graphics;

namespace CalculatorApp.Services;

public interface IColorWheelDialog
{
    void ShowColorPicker(Color initialColor, Action<Color> onColorSelected);
}
