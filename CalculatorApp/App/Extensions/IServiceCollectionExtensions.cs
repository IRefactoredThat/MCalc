using Calculator.ExpressionComposition;
using Calculator.ExpressionParsing;
using CalculatorApp.Pages.Calculator.Buttons;
using CalculatorApp.Pages.Calculator.History;
using CalculatorApp.Pages.Calculator.History.Converters;
using CalculatorApp.Pages.Calculator.History.Storage;
using CalculatorApp.Pages.Calculator.Input;
using CalculatorApp.Pages.Calculator.MainGrid.Models;
using CalculatorApp.Pages.Calculator.Output;
using CalculatorApp.Pages.Calculator.Page;
using CalculatorApp.Pages.Converter;
using CalculatorApp.Pages.Programmer;
using CalculatorApp.Pages.Settings.Animations;
using CalculatorApp.Pages.Settings.App;
using CalculatorApp.Pages.Settings.Appearance;
using CalculatorApp.Pages.Settings.Backup;
using CalculatorApp.Pages.Settings.Base;
using CalculatorApp.Pages.Settings.Colors;
using CalculatorApp.Pages.Settings.Converter;
using CalculatorApp.Pages.Settings.CustomLayout;
using CalculatorApp.Pages.Settings.FontSize;
using CalculatorApp.Pages.Settings.Formatting;
using CalculatorApp.Pages.Settings.History;
using CalculatorApp.Pages.Settings.Layout;
using CalculatorApp.Pages.Settings.Typography;
using CalculatorApp.Platforms.Android.Appearance;
using CalculatorApp.Platforms.Android.ColorWheel;
using CalculatorApp.Platforms.Android.Extensions;
using CalculatorApp.Platforms.Android.Menus;
using CalculatorApp.Platforms.Android.Popups.ChangeLog;
using CalculatorApp.Platforms.Android.Popups.CustomLayout;
using CalculatorApp.Platforms.Android.Popups.ExceptionLog;
using CalculatorApp.Platforms.Android.Popups.History;
using CalculatorApp.Platforms.Android.Popups.Messages;
using CalculatorApp.PlatformShared.Services;

namespace CalculatorApp.App.Extensions;

public static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddAndroidServices()
        {
            return services.AddSingleton<ISystemScheme, SystemScheme>()
                .AddSingleton<ITextExtensions, TextExtensions>()
                .AddTransient<IUserMessageDisplayer, AndroidUserMessageDisplayer>()
                .AddSingleton<IChangeLogDialog, ChangeLogDialog>()
                .AddSingleton<IClearHistoryDialog, ClearHistoryDialog>()
                .AddSingleton<IColorWheelDialog, ColorWheelDialog>()
                .AddSingleton<IExceptionLogDialog, ExceptionLogDialog>()
                .AddSingleton<ICustomLayoutDialog, CustomLayoutDialogs>()
                .AddSingleton<IPopupMenu, AndroidPopupMenu>();
        }

        public IServiceCollection AddPersistence() =>
            services.AddSingleton<Tokens>()
                .AddSingleton<ProgrammerTokens>()
                .AddSingleton<ExpressionEngine>()
                .AddSingleton<Calculation>()
                .AddSingleton<TokenConverter>()
                .AddSingleton<NumberTokenConverter>()
                .AddSingleton<HistoryStorage>()
                .AddSingleton<CustomModelStorage>()
                .AddSingleton<AppearanceSchemeStorage>()
                .AddSingleton<IPreferences>(sp =>
                    sp.GetRequiredService<SettingsPreferences>())
                .AddSingleton<SettingsPreferences>();

        public IServiceCollection AddSettings() =>
            services.AddSingleton<AppearanceSettings>()
                .AddSingleton<AppSettings>()
                .AddSingleton<TypographySettings>()
                .AddSingleton<FormattingSettings>()
                .AddTransient<DecimalSeparatorButtonViewModel>()
                .AddSingleton<HistorySettings>()
                .AddSingleton<AnimationSettings>()
                .AddSingleton<LayoutSettings>()
                .AddSingleton<ConverterSettings>()
                .AddSingleton<BackupSettings>()
                .AddSingleton<IReadOnlyList<IReload>>(sp =>
                [
                    sp.GetRequiredService<AppearanceSettings>(),
                    sp.GetRequiredService<TypographySettings>(),
                    sp.GetRequiredService<FormattingSettings>(),
                    sp.GetRequiredService<HistorySettings>(),
                    sp.GetRequiredService<AnimationSettings>(),
                    sp.GetRequiredService<LayoutSettings>(),
                    sp.GetRequiredService<ConverterSettings>(),
                    sp.GetRequiredService<BackupSettings>()
                ]);

        public IServiceCollection AddViewModels() =>
            services.AddTransient<CalculatorOutputViewModel>()
                .AddTransient<CalculatorInputViewModel>()
                .AddTransient<HistoryViewModel>()
                .AddTransient<CalculatorPageViewModel>()
                .AddSingleton<ConverterPageViewModel>()
                .AddTransient<ProgrammerPageViewModel>()
                .AddTransient<MixedGridViewModel>()
                .AddTransient<SimpleGridViewModel>()
                .AddTransient<CustomLayoutViewModel>()
                .AddTransient<ProgrammerGridViewModel>()
                .AddTransient<BackupViewModel>();

        public IServiceCollection AddPages() =>
            services.AddTransient<CalculatorGridPage>()
                .AddTransient<ConverterPage>()
                .AddTransient<ProgrammerPage>()
                .AddTransient<ColorSettingsPage>()
                .AddTransient<ColorRoleSettingsPage>()
                .AddTransient<LightColorRoleSettingsPage>()
                .AddTransient<AppearanceSettingsPage>()
                .AddTransient<FontSizeSettingsPage>()
                .AddTransient<NavigationFontSizeSettingsPage>()
                .AddTransient<CalculatorFontSizeSettingsPage>()
                .AddTransient<HistoryFontSizeSettingsPage>()
                .AddTransient<SettingsFontSizeSettingsPage>()
                .AddTransient<DialogAndCellEditorFontSizeSettingsPage>()
                .AddTransient<TypographySettingsPage>()
                .AddTransient<HistorySettingsPage>()
                .AddTransient<LayoutSettingsPage>()
                .AddTransient<ConverterSettingsPage>()
                .AddTransient<CustomLayoutSettingsPage>()
                .AddTransient<AppSettingsPage>()
                .AddTransient<BackupSettingsPage>();
    }
}
