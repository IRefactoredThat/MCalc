using CalculatorApp.App.Extensions;
using CommunityToolkit.Maui;

namespace CalculatorApp.App;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp
            .CreateBuilder()
            .UseMauiCommunityToolkit()
            .RegisterFonts()
            .UseMauiApp<Base.App>()
            .ConfigureHandlers();

        builder.Services
            .AddPersistence()
            .AddSettings()
            .AddViewModels()
            .AddPages()
#if ANDROID
            .AddAndroidServices();
#endif

        return builder.Build();
    }
}
