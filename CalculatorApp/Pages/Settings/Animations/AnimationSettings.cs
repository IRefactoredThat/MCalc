using System.ComponentModel;
using System.Runtime.CompilerServices;
using CalculatorApp.Pages.Settings.Backup;

namespace CalculatorApp.Pages.Settings.Animations;

public enum OutputToInputAnimation { Morph, Push, None }
public enum ClickAnimation { Scale, Spring, None }
public enum TransitionAnimation { Fade, None }
public enum IconAnimation { Bouncy, Smooth, None }
public enum TitleAnimation { Morph, Fade, None }

public class AnimationSettings(IPreferences preferences) :
    INotifyPropertyChanged, IReload
{
    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    public ClickAnimation CalculatorClickAnimation
    {
        get;
        set
        {
            preferences.Set(nameof(CalculatorClickAnimation), value);
            field = value;
            OnPropertyChanged();
        }
    }

    public TransitionAnimation CalculatorTransitionAnimation
    {
        get;
        set
        {
            preferences.Set(nameof(CalculatorTransitionAnimation), value);
            field = value;
            OnPropertyChanged();
        }
    }

    public OutputToInputAnimation OutputToInputAnimation
    {
        get;
        set
        {
            preferences.Set(nameof(OutputToInputAnimation), value);
            field = value;
            OnPropertyChanged();
        }
    }

    public ClickAnimation SettingsClickAnimation
    {
        get;
        set
        {
            preferences.Set(nameof(SettingsClickAnimation), value);
            field = value;
            OnPropertyChanged();
        }
    }

    public TransitionAnimation SettingsTransitionAnimation
    {
        get;
        set
        {
            preferences.Set(nameof(SettingsTransitionAnimation), value);
            field = value;
            OnPropertyChanged();
        }
    }

    public IconAnimation ShellIconAnimation
    {
        get;
        set
        {
            preferences.Set(nameof(ShellIconAnimation), value);
            field = value;
            OnPropertyChanged();
        }
    }

    public TitleAnimation ShellTitleAnimation
    {
        get;
        set
        {
            preferences.Set(nameof(ShellTitleAnimation), value);
            field = value;
            OnPropertyChanged();
        }
    }

    public void Reload()
    {
        CalculatorClickAnimation =
            preferences.Get(nameof(CalculatorClickAnimation), ClickAnimation.Scale);
        CalculatorTransitionAnimation =
            preferences.Get(nameof(CalculatorTransitionAnimation), TransitionAnimation.Fade);
        OutputToInputAnimation =
            preferences.Get(nameof(OutputToInputAnimation), OutputToInputAnimation.Morph);
        SettingsClickAnimation =
            preferences.Get(nameof(SettingsClickAnimation), ClickAnimation.Scale);
        SettingsTransitionAnimation =
            preferences.Get(nameof(SettingsTransitionAnimation), TransitionAnimation.Fade);
        ShellIconAnimation =
            preferences.Get(nameof(ShellIconAnimation), IconAnimation.Bouncy);
        ShellTitleAnimation =
            preferences.Get(nameof(ShellTitleAnimation), TitleAnimation.Morph);
    }
}
