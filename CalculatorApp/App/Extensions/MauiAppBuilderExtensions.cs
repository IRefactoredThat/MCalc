using CalculatorApp.App.Base;
using CalculatorApp.Pages.Shared.Input;
using CalculatorApp.Pages.Settings.Typography;
using CalculatorApp.Platforms.Android.Handlers;
using CalculatorApp.Platforms.Android.Shell;
using CalculatorApp.PlatformShared.Visuals.BottomSheet;
using CalculatorApp.PlatformShared.Visuals.ContentButton;
using CalculatorApp.PlatformShared.Visuals.OutlinedSwitch;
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
                    .AddHandler<OutlinedSwitch, OutlinedSwitchHandler>()
                    .AddHandler<ScrollView, SmoothScrollViewHandler>()
                    .AddHandler<AppShell, AppShellHandler>()
                    .AddHandler<ShellSection, AppShellSectionHandler>();
                LayoutOpacityMapping.Append();
            });

        public MauiAppBuilder RegisterFonts() =>
            builder.ConfigureFonts(fontCollection =>
            {
                fontCollection.AddFont($"{TypographySettings.DefaultFont}.ttf",
                    TypographySettings.DefaultFont);
                fontCollection.AddFont($"{TypographySettings.Icons}.ttf",
                    TypographySettings.Icons);
                fontCollection.AddFont($"{TypographySettings.IconsFilled}.ttf",
                    TypographySettings.IconsFilled);
            });
    }
}
