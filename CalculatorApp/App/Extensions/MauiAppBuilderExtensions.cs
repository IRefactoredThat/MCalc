using CalculatorApp.App.Base;
using CalculatorApp.Pages.Calculator.Input;
using CalculatorApp.Pages.Settings.Typography;
using CalculatorApp.Platforms.Android.Handlers;
using CalculatorApp.Platforms.Android.Shell;
using CalculatorApp.PlatformShared.Visuals.BottomSheet;
using CalculatorApp.PlatformShared.Visuals.ContentButton;
using CalculatorApp.PlatformShared.Visuals.StepSlider;
using CalculatorApp.PlatformShared.Visuals.TextButton;

namespace CalculatorApp.App.Extensions;

public static class MauiAppBuilderExtensions
{
    extension(MauiAppBuilder builder)
    {
        public MauiAppBuilder ConfigureHandlers() =>
            builder.ConfigureMauiHandlers(handlers =>
            {
                handlers.AddHandler<CalculatorInput, CalculatorInputHandler>()
                    .AddHandler<StepSlider, StepSliderHandler>()
                    .AddHandler<BottomSheet, BottomSheetHandler>()
                    .AddHandler<ContentButton, ContentButtonHandler>()
                    .AddHandler<TextButton, TextButtonHandler>()
                    .AddHandler<AppShell, AppShellHandler>()
                    .AddHandler<ShellSection, AppShellSectionHandler>();
            });

        public MauiAppBuilder RegisterFonts() =>
            builder.ConfigureFonts(fontCollection =>
            {
                foreach (var alias in Enum.GetNames<CustomFonts>())
                {
                    fontCollection.AddFont($"{alias}.ttf", alias);
                }

                fontCollection.AddFont($"{TypographySettings.Icons}.ttf",
                    TypographySettings.Icons);
                fontCollection.AddFont($"{TypographySettings.IconsFilled}.ttf",
                    TypographySettings.IconsFilled);
            });
    }
}
