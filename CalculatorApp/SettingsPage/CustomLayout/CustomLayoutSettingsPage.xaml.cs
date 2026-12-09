using CalculatorApp.SettingsPage.Animations;
using CalculatorApp.Platforms.Android.Menus;
using CalculatorApp.Platforms.Android.Popups.CustomLayout;
using CalculatorApp.SettingsPage.Appearance;
using CalculatorApp.SettingsPage.Typography;
using View = Android.Views.View;

namespace CalculatorApp.SettingsPage.CustomLayout;

public partial class CustomLayoutSettingsPage
{
    private readonly CustomLayoutViewModel _vm;
    private readonly AppearanceSettings _appearanceSettings;
    private readonly TypographySettings _typographySettings;
    private readonly IFontManager _fontManager;

    public CustomLayoutSettingsPage(CustomLayoutViewModel customLayoutViewModel,
        AnimationSettings animationSettings, AppearanceSettings appearanceSettings,
        TypographySettings typographySettings, IFontManager fontManager) : base(animationSettings)
    {
        _appearanceSettings = appearanceSettings;
        _typographySettings = typographySettings;
        _fontManager = fontManager;
        InitializeComponent();
        BindingContext = customLayoutViewModel;
        _vm = customLayoutViewModel;
    }

    private void OnPreviewClicked(object? sender, EventArgs e)
    {
        CustomLayoutDialogs.ShowPreview(_vm, _appearanceSettings, _typographySettings, _fontManager);
    }

    private async void ShowEditor(CellEditorViewModel cell)
    {
        var page = new CellEditorPopupPage(_vm, cell,
            _appearanceSettings, _typographySettings, _fontManager);
        await Navigation.PushModalAsync(page, true);
    }

    private void OnAddCellClicked(object? sender, EventArgs e)
    {
        var cell = _vm.CreateCell();
        ShowEditor(cell);
    }

    private void OnEditCellClicked(object? sender, EventArgs e)
    {
        if (sender is BindableObject { BindingContext: CellEditorViewModel cell })
        {
            ShowEditor(cell);
        }
    }

    private void ShowNumberMenu(VisualElement anchor, IReadOnlyList<int> options, Action<int> onSelect)
    {
        if (anchor.Handler?.PlatformView is View platformView &&
            Platform.CurrentActivity is { } activity)
        {
            PopupMenu.Show(activity, platformView, _appearanceSettings,
                _typographySettings, _fontManager, options, onSelect);
        }
    }

    private void OnWidthClicked(object? sender, EventArgs e)
    {
        ShowNumberMenu(WidthField, CustomLayoutViewModel.WidthOptions, newWidth => _vm.UnitWidth = newWidth);
    }

    private void OnHeightClicked(object? sender, EventArgs e)
    {
        ShowNumberMenu(HeightField, CustomLayoutViewModel.HeightOptions, newHeight => _vm.UnitHeight = newHeight);
    }
}
