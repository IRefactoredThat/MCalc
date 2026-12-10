using System.ComponentModel;
using System.Runtime.CompilerServices;
using CalculatorApp.Pages.Calculator.MainGrid.Models;
using CalculatorApp.Pages.Settings.Backup;

namespace CalculatorApp.Pages.Settings.Layout;

public enum GridLayout
{
    Simple,
    Mixed,
    Custom,
}

public enum LayoutItemCategory
{
    Numbers,
    Primary,
    Secondary,
    Trigonometric,
    Hyperbolic,
    Special,
}

public class LayoutSettings(
    IPreferences preferences,
    CustomModelStorage customModelStorage,
    SimpleGridViewModel simpleGridViewModel,
    MixedGridViewModel mixedGridViewModel)
    : INotifyPropertyChanged, IReload
{
    private Lazy<CustomGridViewModel> _customGridViewModel = new(customModelStorage.Get);

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    public GridLayout GridLayout
    {
        get;
        set
        {
            field = value;
            preferences.Set(nameof(GridLayout), (int)value);
            OnPropertyChanged();
            OnPropertyChanged(nameof(GridViewModel));
            GridViewModel.Update(IncludeACButton);
        }
    }

    public CustomGridViewModel CustomGridViewModel => _customGridViewModel.Value;

    public IGridViewModel GridViewModel => GridLayout switch
    {
        GridLayout.Simple => simpleGridViewModel,
        GridLayout.Mixed => mixedGridViewModel,
        _ => CustomGridViewModel
    };

    public static readonly Enum[] RequiredLayoutForCustomModel =
    [
        GridLayout.Custom,
    ];

    public const int MaxUnitWidth = 5;
    public const int MaxUnitHeight = 10;
    public const int DefaultUnitWidth = 4;
    public const int DefaultUnitHeight = 5;

    public const double MinButtonSpacing = 5;
    public const double MaxButtonSpacing = 15;
    public const double DefaultButtonSpacing = 10;
    public const double ButtonSpacingStep = 0.5;

    public const double MinRoundness = 0;
    public const double MaxRoundness = 1;
    public const double DefaultRoundness = 1;
    public const double RoundnessStep = 0.05;

    public double ButtonSpacing
    {
        get;
        set
        {
            field = value;
            preferences.Set(nameof(ButtonSpacing), value);
            OnPropertyChanged();
        }
    }

    public bool IncludeACButton
    {
        get;
        set
        {
            field = value;
            preferences.Set(nameof(IncludeACButton), value);
            GridViewModel.Update(value);
            OnPropertyChanged();
        }
    }

    public LayoutItemCategory ActiveCategory
    {
        get;
        set
        {
            field = value;
            preferences.Set(nameof(ActiveCategory), (int)ActiveCategory);
            OnPropertyChanged();
        }
    }

    public double Roundness
    {
        get;
        set
        {
            field = Math.Clamp(value, MinRoundness, MaxRoundness);
            preferences.Set(nameof(Roundness), field);
            OnPropertyChanged();
        }
    }

    public void Reload()
    {
        _customGridViewModel = new Lazy<CustomGridViewModel>(customModelStorage.Get);
        GridLayout = (GridLayout)preferences.Get(nameof(GridLayout), 0);
        ActiveCategory = (LayoutItemCategory)preferences.Get(nameof(ActiveCategory), 0);
        ButtonSpacing = preferences.Get(nameof(ButtonSpacing), DefaultButtonSpacing);
        Roundness = preferences.Get(nameof(Roundness), DefaultRoundness);
        IncludeACButton = preferences.Get(nameof(IncludeACButton), false);
        OnPropertyChanged(nameof(GridViewModel));
    }
}
