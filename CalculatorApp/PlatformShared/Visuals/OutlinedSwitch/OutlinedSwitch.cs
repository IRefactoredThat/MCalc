namespace CalculatorApp.PlatformShared.Visuals.OutlinedSwitch;

public class OutlinedSwitch : Switch
{
    public static readonly BindableProperty TrackOutlineColorProperty =
        BindableProperty.Create(
            nameof(TrackOutlineColor),
            typeof(Color),
            typeof(OutlinedSwitch),
            defaultValue: Colors.Transparent);

    public Color TrackOutlineColor
    {
        get => (Color)GetValue(TrackOutlineColorProperty);
        set => SetValue(TrackOutlineColorProperty, value);
    }
}
