using System.ComponentModel;
using System.Runtime.CompilerServices;
using CalculatorApp.Pages.Settings.Backup;
using CalculatorApp.PlatformShared.Services;

namespace CalculatorApp.Pages.Settings.Typography;

public enum FontSource { Default, System, Custom }

public class TypographySettings(IPreferences preferences, IFontFileLoader fontFileLoader) :
    INotifyPropertyChanged, IReload
{
    private ResourceDictionary _resources = null!;
    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    private const string SystemFont = "System";
    public const string DefaultFont = "Inconsolata";
    private static readonly string FontDirectory = Path.Combine(FileSystem.AppDataDirectory, "fonts");
    public const string Icons = "MaterialSymbols";
    public const string IconsFilled = "MaterialSymbolsFilled";

    public const double FlyoutHeaderSize = 30;
    public const double FlyoutItemSize = 20;
    public const double InputSize = 80;
    private const double InputMinSize = 50;
    private const double InputMaxSize = 90;
    public const double OutputSize = 50;
    public const double HistoryItemSize = 40;
    public const double HistoryHeaderSize = 30;
    public const double SettingGroupHeaderSize = 40;
    public const double SettingGroupSubheaderSize = 25;
    public const double SettingNameSize = 20;
    public const double SettingDescriptionSize = 14;
    public const double SettingOptionSize = 14;
    public const double HistoryClearQuestionSize = 30;
    public const double HistoryEmptySize = 30;
    public const double DefaultFontSize = 14;
    public const double ShellTitleSize = 25;
    public const double IconSize = 24;
    public const double LayoutOptionSize = 18;
    public const double NumberPreviewSize = 34;
    public const double SnackbarSize = 18;
    public const double ButtonMinFontSize = 10;
    public const double DialogTitleSize = 24;
    public const double DialogTextSize = 14;
    public const double CellEditorLabelSize = 12;
    public const double CellEditorIndicatorSize = 20;
    public const double CellEditorRemoveSize = 15;

    public const double MinScale = 0.8;
    public const double MaxScale = 1.2;
    public const double DefaultScale = 1;
    public const double ScaleStep = 0.02;
    public const double InputWidthFactor = 0.95;
    public const double InputRescaleFactor = 0.2;

    private static readonly (string Key, string FactorKey, double Default)[] FontSizes =
    [
        (nameof(FlyoutHeaderSize), nameof(FlyoutHeaderScale), FlyoutHeaderSize),
        (nameof(FlyoutItemSize), nameof(FlyoutItemScale), FlyoutItemSize),
        (nameof(InputSize), nameof(InputScale), InputSize),
        (nameof(OutputSize), nameof(OutputScale), OutputSize),
        (nameof(HistoryItemSize), nameof(HistoryItemScale), HistoryItemSize),
        (nameof(HistoryHeaderSize), nameof(HistoryHeaderScale), HistoryHeaderSize),
        (nameof(SettingGroupHeaderSize), nameof(SettingGroupHeaderScale), SettingGroupHeaderSize),
        (nameof(SettingGroupSubheaderSize), nameof(SettingGroupSubheaderScale), SettingGroupSubheaderSize),
        (nameof(SettingNameSize), nameof(SettingNameScale), SettingNameSize),
        (nameof(SettingDescriptionSize), nameof(SettingDescriptionScale), SettingDescriptionSize),
        (nameof(SettingOptionSize), nameof(SettingOptionScale), SettingOptionSize),
        (nameof(HistoryClearQuestionSize), nameof(HistoryClearQuestionScale), HistoryClearQuestionSize),
        (nameof(HistoryEmptySize), nameof(HistoryEmptyScale), HistoryEmptySize),
        (nameof(DefaultFontSize), nameof(DefaultFontScale), DefaultFontSize),
        (nameof(ShellTitleSize), nameof(ShellTitleScale), ShellTitleSize),
        (nameof(IconSize), nameof(IconScale), IconSize),
        (nameof(LayoutOptionSize), nameof(LayoutOptionScale), LayoutOptionSize),
        (nameof(NumberPreviewSize), nameof(NumberPreviewScale), NumberPreviewSize),
        (nameof(SnackbarSize), nameof(SnackbarScale), SnackbarSize),
        (nameof(DialogTitleSize), nameof(DialogTitleScale), DialogTitleSize),
        (nameof(DialogTextSize), nameof(DialogTextScale), DialogTextSize),
        (nameof(CellEditorLabelSize), nameof(CellEditorLabelScale), CellEditorLabelSize),
        (nameof(CellEditorIndicatorSize), nameof(CellEditorIndicatorScale), CellEditorIndicatorSize),
        (nameof(CellEditorRemoveSize), nameof(CellEditorRemoveScale), CellEditorRemoveSize),
        (nameof(ButtonMinFontSize), nameof(ButtonMinFontScale), ButtonMinFontSize),
    ];

    private readonly Dictionary<string, double> _factors = new();

    private string? _importedFontFamily;

    public static readonly Enum[] RequiredFontSourceForImport = [FontSource.Custom];

    // Custom falls back to the default font until a font is imported.
    public string AppFont => FontSource switch
    {
        FontSource.System => SystemFont,
        FontSource.Custom when _importedFontFamily is { } importedFontFamily => importedFontFamily,
        _ => DefaultFont,
    };

    public FontSource FontSource
    {
        get;
        set
        {
            if (field == value)
            {
                return;
            }

            field = value;
            preferences.Set(nameof(FontSource), value);
            ApplyAppFont();
            OnPropertyChanged();
        }
    }

    public string ImportedFont
    {
        get;
        set
        {
            field = value;
            _importedFontFamily = value.Length > 0 ? fontFileLoader.LoadFontFamily(GetFontPath(value)) : null;
            preferences.Set(nameof(ImportedFont), value);
            ApplyAppFont();
            OnPropertyChanged();
        }
    } = string.Empty;

    public static string GetFontPath(string font) => Path.Combine(FontDirectory, font);

    private void ApplyAppFont() => _resources[nameof(AppFont)] = AppFont;

    public bool DynamicTextScaling
    {
        get;
        set
        {
            field = value;
            preferences.Set(nameof(DynamicTextScaling), value);
            OnPropertyChanged();
        }
    }

    public bool GlobalScaling
    {
        get;
        set
        {
            if (field == value)
            {
                return;
            }

            field = value;
            preferences.Set(nameof(GlobalScaling), value);
            ApplyScale();
            OnPropertyChanged();
            NotifyAllSizeScales();
        }
    }

    public double GlobalScale
    {
        get;
        set
        {
            value = Snap(value);

            if (Math.Abs(field - value) < 0.0001)
            {
                return;
            }

            field = value;
            preferences.Set(nameof(GlobalScale), value);
            ApplyScale();
            OnPropertyChanged();

            if (GlobalScaling)
            {
                NotifyAllSizeScales();
            }
        }
    }

    public double FlyoutHeaderScale
    {
        get => GetSizeScale(nameof(FlyoutHeaderScale));
        set => SetSizeScale(nameof(FlyoutHeaderScale), value);
    }

    public double FlyoutItemScale
    {
        get => GetSizeScale(nameof(FlyoutItemScale));
        set => SetSizeScale(nameof(FlyoutItemScale), value);
    }

    public double InputScale
    {
        get => GetSizeScale(nameof(InputScale));
        set => SetSizeScale(nameof(InputScale), value);
    }

    public double OutputScale
    {
        get => GetSizeScale(nameof(OutputScale));
        set => SetSizeScale(nameof(OutputScale), value);
    }

    public double HistoryItemScale
    {
        get => GetSizeScale(nameof(HistoryItemScale));
        set => SetSizeScale(nameof(HistoryItemScale), value);
    }

    public double HistoryHeaderScale
    {
        get => GetSizeScale(nameof(HistoryHeaderScale));
        set => SetSizeScale(nameof(HistoryHeaderScale), value);
    }

    public double SettingGroupHeaderScale
    {
        get => GetSizeScale(nameof(SettingGroupHeaderScale));
        set => SetSizeScale(nameof(SettingGroupHeaderScale), value);
    }

    public double SettingGroupSubheaderScale
    {
        get => GetSizeScale(nameof(SettingGroupSubheaderScale));
        set => SetSizeScale(nameof(SettingGroupSubheaderScale), value);
    }

    public double SettingNameScale
    {
        get => GetSizeScale(nameof(SettingNameScale));
        set => SetSizeScale(nameof(SettingNameScale), value);
    }

    public double SettingDescriptionScale
    {
        get => GetSizeScale(nameof(SettingDescriptionScale));
        set => SetSizeScale(nameof(SettingDescriptionScale), value);
    }

    public double SettingOptionScale
    {
        get => GetSizeScale(nameof(SettingOptionScale));
        set => SetSizeScale(nameof(SettingOptionScale), value);
    }

    public double HistoryClearQuestionScale
    {
        get => GetSizeScale(nameof(HistoryClearQuestionScale));
        set => SetSizeScale(nameof(HistoryClearQuestionScale), value);
    }

    public double HistoryEmptyScale
    {
        get => GetSizeScale(nameof(HistoryEmptyScale));
        set => SetSizeScale(nameof(HistoryEmptyScale), value);
    }

    public double DefaultFontScale
    {
        get => GetSizeScale(nameof(DefaultFontScale));
        set => SetSizeScale(nameof(DefaultFontScale), value);
    }

    public double ShellTitleScale
    {
        get => GetSizeScale(nameof(ShellTitleScale));
        set => SetSizeScale(nameof(ShellTitleScale), value);
    }

    public double IconScale
    {
        get => GetSizeScale(nameof(IconScale));
        set => SetSizeScale(nameof(IconScale), value);
    }

    public double LayoutOptionScale
    {
        get => GetSizeScale(nameof(LayoutOptionScale));
        set => SetSizeScale(nameof(LayoutOptionScale), value);
    }

    public double NumberPreviewScale
    {
        get => GetSizeScale(nameof(NumberPreviewScale));
        set => SetSizeScale(nameof(NumberPreviewScale), value);
    }

    public double SnackbarScale
    {
        get => GetSizeScale(nameof(SnackbarScale));
        set => SetSizeScale(nameof(SnackbarScale), value);
    }

    public double DialogTitleScale
    {
        get => GetSizeScale(nameof(DialogTitleScale));
        set => SetSizeScale(nameof(DialogTitleScale), value);
    }

    public double DialogTextScale
    {
        get => GetSizeScale(nameof(DialogTextScale));
        set => SetSizeScale(nameof(DialogTextScale), value);
    }

    public double CellEditorLabelScale
    {
        get => GetSizeScale(nameof(CellEditorLabelScale));
        set => SetSizeScale(nameof(CellEditorLabelScale), value);
    }

    public double CellEditorIndicatorScale
    {
        get => GetSizeScale(nameof(CellEditorIndicatorScale));
        set => SetSizeScale(nameof(CellEditorIndicatorScale), value);
    }

    public double CellEditorRemoveScale
    {
        get => GetSizeScale(nameof(CellEditorRemoveScale));
        set => SetSizeScale(nameof(CellEditorRemoveScale), value);
    }

    public double ButtonMinFontScale
    {
        get => GetSizeScale(nameof(ButtonMinFontScale));
        set => SetSizeScale(nameof(ButtonMinFontScale), value);
    }

    public double ScaledInputMinSize => InputMinSize * GetSizeScale(nameof(InputScale));
    public double ScaledInputMaxSize => InputMaxSize * GetSizeScale(nameof(InputScale));

    public void Initialize(ResourceDictionary resources)
    {
        _resources = resources;
    }

    public void Reload()
    {
        foreach (var (_, factorKey, _) in FontSizes)
        {
            _factors[factorKey] = preferences.Get(factorKey, DefaultScale);
        }

        FontSource = preferences.Get(nameof(FontSource), FontSource.Default);
        var importedFont = preferences.Get(nameof(ImportedFont), string.Empty);
        ImportedFont = importedFont.Length > 0 && File.Exists(GetFontPath(importedFont)) ?
            importedFont :
            string.Empty;
        GlobalScale = preferences.Get(nameof(GlobalScale), DefaultScale);
        GlobalScaling = preferences.Get(nameof(GlobalScaling), true);
        DynamicTextScaling = preferences.Get(nameof(DynamicTextScaling), true);

        ApplyScale();
        NotifyAllSizeScales();
    }

    private double GetSizeScale(string factorKey) =>
        GlobalScaling ? GlobalScale : _factors[factorKey];

    private void SetSizeScale(string factorKey, double value)
    {
        value = Snap(value);

        if (GlobalScaling)
        {
            GlobalScale = value;
            return;
        }

        if (Math.Abs(_factors[factorKey] - value) < 0.0001)
        {
            return;
        }

        _factors[factorKey] = value;
        preferences.Set(factorKey, value);
        ApplyScale();
        OnPropertyChanged(factorKey);
    }

    private static double Snap(double value) =>
        Math.Clamp(Math.Round(value / ScaleStep, MidpointRounding.AwayFromZero) * ScaleStep,
            MinScale, MaxScale);

    private void NotifyAllSizeScales()
    {
        foreach (var (_, factorKey, _) in FontSizes)
        {
            OnPropertyChanged(factorKey);
        }
    }

    private void ApplyScale()
    {
        foreach (var (key, factorKey, defaultSize) in FontSizes)
        {
            _resources[key] = defaultSize *
                (GlobalScaling ? GlobalScale : _factors[factorKey]);
        }
    }

    public static double GetCurrentSize(string key, double defaultSize) =>
        Application.Current?.Resources.TryGetValue(key, out var value) == true
        && value is double size and > 0 ? size : defaultSize;
}
