using CalculatorApp.SettingsPage.Animations;
using CalculatorApp.SettingsPage.App;
using CalculatorApp.SettingsPage.Appearance;
using CalculatorApp.SettingsPage.Backup;
using CalculatorApp.SettingsPage.Colors;
using CalculatorApp.SettingsPage.Converter;
using CalculatorApp.SettingsPage.CustomLayout;
using CalculatorApp.SettingsPage.FontSize;
using CalculatorApp.SettingsPage.Formatting;
using CalculatorApp.SettingsPage.History;
using CalculatorApp.SettingsPage.Layout;
using CalculatorApp.SettingsPage.Typography;

namespace CalculatorApp.App.Base;

public partial class AppShell
{
    public AppShell(AppearanceSettings appearanceSettings)
    {
        InitializeComponent();
        BindingContext = appearanceSettings;

        Routing.RegisterRoute(nameof(AppearanceSettingsPage), typeof(AppearanceSettingsPage));
        Routing.RegisterRoute(nameof(ColorSettingsPage), typeof(ColorSettingsPage));
        Routing.RegisterRoute(nameof(ColorRoleSettingsPage), typeof(ColorRoleSettingsPage));
        Routing.RegisterRoute(nameof(LightColorRoleSettingsPage), typeof(LightColorRoleSettingsPage));
        Routing.RegisterRoute(nameof(FormattingSettingsPage), typeof(FormattingSettingsPage));
        Routing.RegisterRoute(nameof(FontSizeSettingsPage), typeof(FontSizeSettingsPage));
        Routing.RegisterRoute(nameof(NavigationFontSizeSettingsPage), typeof(NavigationFontSizeSettingsPage));
        Routing.RegisterRoute(nameof(CalculatorFontSizeSettingsPage), typeof(CalculatorFontSizeSettingsPage));
        Routing.RegisterRoute(nameof(HistoryFontSizeSettingsPage), typeof(HistoryFontSizeSettingsPage));
        Routing.RegisterRoute(nameof(SettingsFontSizeSettingsPage), typeof(SettingsFontSizeSettingsPage));
        Routing.RegisterRoute(nameof(DialogAndCellEditorFontSizeSettingsPage),
            typeof(DialogAndCellEditorFontSizeSettingsPage));
        Routing.RegisterRoute(nameof(TypographySettingsPage), typeof(TypographySettingsPage));
        Routing.RegisterRoute(nameof(HistorySettingsPage), typeof(HistorySettingsPage));
        Routing.RegisterRoute(nameof(AnimationSettingsPage), typeof(AnimationSettingsPage));
        Routing.RegisterRoute(nameof(BackupSettingsPage), typeof(BackupSettingsPage));
        Routing.RegisterRoute(nameof(LayoutSettingsPage), typeof(LayoutSettingsPage));
        Routing.RegisterRoute(nameof(ConverterSettingsPage), typeof(ConverterSettingsPage));
        Routing.RegisterRoute(nameof(CustomLayoutSettingsPage), typeof(CustomLayoutSettingsPage));
        Routing.RegisterRoute(nameof(AppSettingsPage), typeof(AppSettingsPage));

        Navigated += appearanceSettings.OnNavigated;
    }
}
