using CalculatorApp.Pages.Settings.Animations;
using CalculatorApp.Pages.Settings.Appearance;
using CalculatorApp.PlatformShared.Services;

namespace CalculatorApp.Pages.Settings.Colors;

public partial class ColorRoleSettingsPage
{
    public IColorWheelDialog ColorWheelDialog { get; }
    public IReadOnlyList<ColorRole> ColorRoles { get; }

    public static readonly BindableProperty PresetProperty =
        BindableProperty.Create(
            nameof(Preset),
            typeof(ColorPreset),
            typeof(ColorRoleSettingsPage),
            defaultValue: ColorPreset.Custom,
            defaultBindingMode: BindingMode.TwoWay);

    public ColorPreset Preset
    {
        get => (ColorPreset)GetValue(PresetProperty);
        set => SetValue(PresetProperty, value);
    }

    public ColorRoleSettingsPage(AppearanceSettings appearanceSettings,
        AnimationSettings animationSettings, IColorWheelDialog colorWheelDialog)
        : this(appearanceSettings, animationSettings, colorWheelDialog,
            appearanceSettings.DarkColorRoles, true) { }

    protected ColorRoleSettingsPage(AppearanceSettings appearanceSettings,
        AnimationSettings animationSettings, IColorWheelDialog colorWheelDialog,
        IReadOnlyList<ColorRole> colorRoles, bool isDarkPalette)
        : base(animationSettings)
    {
        ColorWheelDialog = colorWheelDialog;
        ColorRoles = colorRoles;
        Header = isDarkPalette ? "Dark theme colors" : "Light theme colors";
        InitializeComponent();
        BindingContext = appearanceSettings;
        this.SetBinding(PresetProperty, isDarkPalette
            ? Binding.Create(static (AppearanceSettings settings) => settings.DarkColorPreset)
            : Binding.Create(static (AppearanceSettings settings) => settings.LightColorPreset));
    }
}
