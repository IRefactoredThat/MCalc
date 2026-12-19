using CalculatorApp.PlatformShared.Visuals.ContentButton;

namespace CalculatorApp.Pages.Shared.Display;

/// <summary>
/// A page with a display and a keypad: one above the other in portrait, side by side in
/// landscape.
/// </summary>
public abstract class DisplayKeypadPage : ContentPage
{
    private Grid _root = null!;
    private ContentButton _display = null!;
    private View _keypad = null!;
    private double _portraitDisplayHeight;

    public View DisplayView => _display;

    protected bool IsLandscape { get; private set; }

    /// <summary>
    /// A view that covers the keypad, once there is one.
    /// </summary>
    protected virtual View? Overlay => null;

    // Pages call this at the end of their constructor, so a page created in landscape is
    // arranged before its first layout pass instead of during it.
    protected void InitializeLayout(
        Grid root,
        ContentButton display,
        View keypad,
        double portraitDisplayHeight = DisplayKeypadLayout.DefaultPortraitDisplayHeight)
    {
        _root = root;
        _display = display;
        _keypad = keypad;
        _portraitDisplayHeight = portraitDisplayHeight;
        ApplyOrientation();
    }

    protected override void OnSizeAllocated(double width, double height)
    {
        base.OnSizeAllocated(width, height);
        ApplyOrientation();
    }

    private void ApplyOrientation() =>
        IsLandscape = DisplayKeypadLayout.TryApply(
            _root, _display, _keypad, Overlay, IsLandscape, _portraitDisplayHeight);
}
