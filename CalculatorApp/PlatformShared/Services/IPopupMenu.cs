namespace CalculatorApp.PlatformShared.Services;

public interface IPopupMenu
{
    bool TryShow(VisualElement anchor, IReadOnlyList<int> options, Action<int> onSelect);
}
