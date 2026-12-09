using CalculatorApp.Pages.Settings.Animations;
using CalculatorApp.PlatformShared.Services;

namespace CalculatorApp.Pages.Settings.CustomLayout;

public partial class CustomLayoutSettingsPage
{
    private readonly CustomLayoutViewModel _vm;
    private readonly ICustomLayoutDialog _customLayoutDialog;
    private readonly IPopupMenu _popupMenu;

    public CustomLayoutSettingsPage(CustomLayoutViewModel customLayoutViewModel,
        AnimationSettings animationSettings, ICustomLayoutDialog customLayoutDialog,
        IPopupMenu popupMenu) : base(animationSettings)
    {
        _customLayoutDialog = customLayoutDialog;
        _popupMenu = popupMenu;
        InitializeComponent();
        BindingContext = customLayoutViewModel;
        _vm = customLayoutViewModel;
    }

    private void OnPreviewClicked(object? sender, EventArgs e)
    {
        _customLayoutDialog.ShowPreview(_vm);
    }

    private async void ShowEditor(CellEditorViewModel cell)
    {
        var page = new CellEditorPopupPage(_vm, cell,
            _customLayoutDialog, _popupMenu);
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
        _popupMenu.TryShow(anchor, options, onSelect);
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
