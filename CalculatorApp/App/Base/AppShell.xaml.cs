using CalculatorApp.Pages.Settings.Animations;
using CalculatorApp.Pages.Settings.App;
using CalculatorApp.Pages.Settings.Appearance;
using CalculatorApp.Pages.Settings.Backup;
using CalculatorApp.Pages.Settings.Colors;
using CalculatorApp.Pages.Settings.Converter;
using CalculatorApp.Pages.Settings.CustomLayout;
using CalculatorApp.Pages.Settings.Date;
using CalculatorApp.Pages.Settings.FontSize;
using CalculatorApp.Pages.Settings.Formatting;
using CalculatorApp.Pages.Settings.History;
using CalculatorApp.Pages.Settings.Layout;
using CalculatorApp.Pages.Settings.Typography;

namespace CalculatorApp.App.Base;

public partial class AppShell
{
    public AppShell(AppearanceSettings appearanceSettings, PageCache pageCache)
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
        Routing.RegisterRoute(nameof(DateSettingsPage), typeof(DateSettingsPage));
        Routing.RegisterRoute(nameof(CustomLayoutSettingsPage), typeof(CustomLayoutSettingsPage));
        Routing.RegisterRoute(nameof(AppSettingsPage), typeof(AppSettingsPage));

        Navigated += appearanceSettings.OnNavigated;
        Navigated += pageCache.OnNavigated;
    }
}
