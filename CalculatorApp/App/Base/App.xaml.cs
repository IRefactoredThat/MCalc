using CalculatorApp.Pages.Settings.App;
using CalculatorApp.Pages.Settings.Appearance;
using CalculatorApp.Pages.Settings.Backup;
using CalculatorApp.Pages.Settings.Typography;

namespace CalculatorApp.App.Base;

public partial class App
{
    private readonly AppShell _appShell;

    public App(AppSettings appSettings,
        AppearanceSettings appearanceSettings,
        TypographySettings typographySettings,
        IReadOnlyList<IReload> reloadableSettings,
        PageCache pageCache)
    {
        InitializeComponent();

        appSettings.Initialize();
        appearanceSettings.Initialize(Resources);
        typographySettings.Initialize(Resources);

        foreach (var reloadableSetting in reloadableSettings)
        {
            reloadableSetting.Reload();
        }

        _appShell = new AppShell(appearanceSettings, pageCache);
    }

    protected override Window CreateWindow(IActivationState?
        activationState) => new(_appShell);
}
