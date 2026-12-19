namespace CalculatorApp.PlatformShared.Services;

public interface IPopupMenu
{
    bool TryShow<T>(VisualElement anchor, IReadOnlyList<T> options, Action<T> onSelect);
}
