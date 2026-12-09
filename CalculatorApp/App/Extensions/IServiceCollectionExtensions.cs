using Calculator.ExpressionComposition;
using Calculator.ExpressionParsing;
using CalculatorApp.CalculatorPage.History;
using CalculatorApp.CalculatorPage.History.Converters;
using CalculatorApp.CalculatorPage.History.Storage;
using CalculatorApp.CalculatorPage.Input;
using CalculatorApp.CalculatorPage.MainGrid.Models;
using CalculatorApp.CalculatorPage.Output;
using CalculatorApp.CalculatorPage.Page;
using CalculatorApp.ConverterPage;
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
using CalculatorApp.SettingsPage.Animations;
using CalculatorApp.SettingsPage.App;
using CalculatorApp.SettingsPage.Appearance;
using CalculatorApp.SettingsPage.Backup;
using CalculatorApp.SettingsPage.Base;
using CalculatorApp.SettingsPage.Colors;
using CalculatorApp.SettingsPage.Converter;
using CalculatorApp.SettingsPage.CustomLayout;
using CalculatorApp.SettingsPage.FontSize;
using CalculatorApp.SettingsPage.Formatting;
using CalculatorApp.SettingsPage.History;
using CalculatorApp.SettingsPage.Layout;
using CalculatorApp.SettingsPage.Typography;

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
                .AddSingleton<MixedGridViewModel>()
                .AddSingleton<SimpleGridViewModel>()
                .AddTransient<CustomLayoutViewModel>()
                .AddTransient<BackupViewModel>();

        public IServiceCollection AddPages() =>
            services.AddTransient<CalculatorGridPage>()
                .AddTransient<ConverterPage.ConverterPage>()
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
