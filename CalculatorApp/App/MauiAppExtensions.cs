using CalculatorApp.Platforms.Android.Handlers;

namespace CalculatorApp.App;

public static class MauiAppExtensions
{
    public static MauiApp RegisterMappers(this MauiApp app)
    {
        FontReapplyMapping.Register(app.Services.GetRequiredService<IFontManager>());
        return app;
    }
}
