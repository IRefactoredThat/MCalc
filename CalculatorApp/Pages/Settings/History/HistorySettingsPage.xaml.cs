using CalculatorApp.Pages.Settings.Animations;

namespace CalculatorApp.Pages.Settings.History;

public partial class HistorySettingsPage
{
    public HistorySettingsPage(HistorySettings historySettings,
        AnimationSettings animationSettings) : base(animationSettings)
    {
        InitializeComponent();
        BindingContext = historySettings;
    }
}
