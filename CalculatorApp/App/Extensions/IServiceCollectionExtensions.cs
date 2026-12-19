using Calculator.ExpressionComposition;
using Calculator.ExpressionParsing;
using CalculatorApp.Pages.Calculator;
using CalculatorApp.Pages.Shared.Buttons;
using CalculatorApp.Pages.Shared.History;
using CalculatorApp.Pages.Shared.History.Storage;
using CalculatorApp.Pages.Shared.Input;
using CalculatorApp.Pages.Shared.Keypad.Models;
using CalculatorApp.Pages.Shared.Output;
using CalculatorApp.Pages.Shared.Display;
using CalculatorApp.Pages.Converter;
using CalculatorApp.Pages.Date;
using CalculatorApp.Pages.Programmer;
using CalculatorApp.Pages.Settings.Animations;
using CalculatorApp.Pages.Settings.App;
using CalculatorApp.Pages.Settings.Appearance;
using CalculatorApp.Pages.Settings.Backup;
using CalculatorApp.Pages.Settings.Base;
using CalculatorApp.Pages.Settings.Colors;
using CalculatorApp.Pages.Settings.Converter;
using CalculatorApp.Pages.Settings.CustomLayout;
using CalculatorApp.Pages.Settings.Date;
using CalculatorApp.Pages.Settings.FontSize;
using CalculatorApp.Pages.Settings.Formatting;
using CalculatorApp.Pages.Settings.History;
using CalculatorApp.Pages.Settings.Layout;
using CalculatorApp.Pages.Settings.Typography;
using CalculatorApp.Platforms.Android.Appearance;
using CalculatorApp.Platforms.Android.ColorWheel;
using CalculatorApp.Platforms.Android.Common;
using CalculatorApp.Platforms.Android.Extensions;
using CalculatorApp.Platforms.Android.Menus;
using CalculatorApp.Platforms.Android.Popups.ChangeLog;
using CalculatorApp.Platforms.Android.Popups.CustomLayout;
using CalculatorApp.Platforms.Android.Popups.Date;
using CalculatorApp.Platforms.Android.Popups.ExceptionLog;
using CalculatorApp.Platforms.Android.Popups.History;
using CalculatorApp.Platforms.Android.Popups.Messages;
using CalculatorApp.Platforms.Android.Typography;
using CalculatorApp.PlatformShared.Services;

namespace CalculatorApp.App.Extensions;

public static class ServiceCollectionExtensions
{
    // The calculator and programmer pages each get their own tokens, engine, result,
    // history file and input/output/history view models, resolved by these keys.
    private const string CalculatorKey = nameof(CalculatorPageViewModel);
    private const string ProgrammerKey = nameof(ProgrammerPageViewModel);

    private static CalculatorInputViewModel CreateInputViewModel(
        IServiceProvider services, object? key) =>
        new(services.GetRequiredKeyedService<Tokens>(key),
            services.GetRequiredService<FormattingSettings>());

    private static CalculatorOutputViewModel CreateOutputViewModel(
        IServiceProvider services, object? key) =>
        new(services.GetRequiredService<FormattingSettings>(),
            services.GetRequiredKeyedService<Calculation>(key));

    private static HistoryViewModel CreateHistoryViewModel(
        IServiceProvider services, object? key) =>
        new(services.GetRequiredKeyedService<HistoryStorage>(key),
            services.GetRequiredService<HistorySettings>());

    extension(IServiceCollection services)
    {
        public IServiceCollection AddAndroidServices()
        {
            return services.AddSingleton<ISystemScheme, SystemScheme>()
                .AddSingleton<IFontFileLoader, FontFileLoader>()
                .AddSingleton<ITextExtensions, TextExtensions>()
                .AddTransient<IUserMessageDisplayer, AndroidUserMessageDisplayer>()
                .AddTransient<IChangeLogDialog, ChangeLogDialog>()
                .AddTransient<IClearHistoryDialog, ClearHistoryDialog>()
                .AddTransient<IColorWheelDialog, ColorWheelDialog>()
                .AddTransient<IDatePickerDialog, DatePickerDialog>()
                .AddTransient<ITimePickerDialog, TimePickerDialog>()
                .AddTransient<ICalendarEventCreator, CalendarEventCreator>()
                .AddTransient<IExceptionLogDialog, ExceptionLogDialog>()
                .AddTransient<ICustomLayoutDialog, CustomLayoutDialogs>()
                .AddTransient<IPopupMenu, PopupMenu>();
        }

        public IServiceCollection AddPersistence() =>
            services.AddKeyedSingleton<Tokens>(CalculatorKey)
                .AddKeyedSingleton<Tokens>(ProgrammerKey)
                .AddKeyedSingleton(CalculatorKey,
                    (_, _) => new HistoryStorage(HistoryStorage.CalculatorFileName))
                .AddKeyedSingleton(ProgrammerKey,
                    (_, _) => new HistoryStorage(HistoryStorage.ProgrammerFileName))
                .AddKeyedSingleton<ExpressionEngine>(CalculatorKey)
                .AddKeyedSingleton<ExpressionEngine>(ProgrammerKey)
                .AddKeyedSingleton<Calculation>(CalculatorKey)
                .AddKeyedSingleton<Calculation>(ProgrammerKey)
                .AddSingleton<CustomModelStorage>()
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
                .AddSingleton<DateSettings>()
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
                    sp.GetRequiredService<DateSettings>(),
                    sp.GetRequiredService<DatePageViewModel>(),
                    sp.GetRequiredService<BackupSettings>()
                ]);

        public IServiceCollection AddViewModels() =>
            services.AddKeyedTransient(CalculatorKey, CreateInputViewModel)
                .AddKeyedTransient(ProgrammerKey, CreateInputViewModel)
                .AddKeyedTransient(CalculatorKey, CreateOutputViewModel)
                .AddKeyedTransient(ProgrammerKey, CreateOutputViewModel)
                .AddKeyedTransient(CalculatorKey, CreateHistoryViewModel)
                .AddKeyedTransient(ProgrammerKey, CreateHistoryViewModel)
                .AddTransient<CalculatorPageViewModel>()
                .AddSingleton<ConverterPageViewModel>()
                .AddSingleton<DatePageViewModel>()
                .AddTransient<ProgrammerPageViewModel>()
                .AddTransient<MixedGridViewModel>()
                .AddTransient<SimpleGridViewModel>()
                .AddTransient<CustomLayoutViewModel>()
                .AddTransient<ProgrammerGridViewModel>()
                .AddTransient<BackupViewModel>()
                .AddTransient<TypographyViewModel>();

        public IServiceCollection AddPages() =>
            services.AddTransient<CalculatorGridPage>()
                .AddTransient<ConverterPage>()
                .AddTransient<ProgrammerPage>()
                .AddTransient<DatePage>()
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
                .AddTransient<DateSettingsPage>()
                .AddTransient<CustomLayoutSettingsPage>()
                .AddTransient<AppSettingsPage>()
                .AddTransient<BackupSettingsPage>();
    }
}
