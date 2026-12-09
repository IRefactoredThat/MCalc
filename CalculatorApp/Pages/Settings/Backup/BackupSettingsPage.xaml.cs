using CalculatorApp.Pages.Settings.Animations;

namespace CalculatorApp.Pages.Settings.Backup;

public partial class BackupSettingsPage
{
    public BackupSettingsPage(AnimationSettings animationSettings,
        BackupViewModel backupViewModel)
        : base(animationSettings)
    {
        InitializeComponent();
        BindingContext = backupViewModel;
    }
}

