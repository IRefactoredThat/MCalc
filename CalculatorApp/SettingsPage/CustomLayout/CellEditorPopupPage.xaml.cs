using AndroidX.RecyclerView.Widget;
using CalculatorApp.CalculatorPage.Buttons;
using CalculatorApp.CalculatorPage.MainGrid.Parts;
using CalculatorApp.SettingsPage.Layout;
using CalculatorApp.SettingsPage.Typography;
using CalculatorApp.SharedElements.ContentButton;
using CalculatorApp.Platforms.Android.Menus;
using CalculatorApp.Services;
using CalculatorApp.SettingsPage.Appearance;
using View = Android.Views.View;
using MauiStyle = Microsoft.Maui.Controls.Style;

namespace CalculatorApp.SettingsPage.CustomLayout;

public partial class CellEditorPopupPage
{
    private readonly CellEditorViewModel _cell;
    private bool _suppress;
    private bool _finalized;
    private readonly AppearanceSettings _appearanceSettings;
    private readonly TypographySettings _typographySettings;
    private readonly IFontManager _fontManager;
    private readonly ICustomLayoutDialog _customLayoutDialog;

    public CustomLayoutViewModel Owner { get; }

    public CellEditorPopupPage(CustomLayoutViewModel owner, CellEditorViewModel cell,
        AppearanceSettings appearanceSettings, TypographySettings typographySettings,
        IFontManager fontManager, ICustomLayoutDialog customLayoutDialog)
    {
        Owner = owner;
        _cell = cell;
        _appearanceSettings = appearanceSettings;
        _typographySettings = typographySettings;
        _fontManager = fontManager;
        _customLayoutDialog = customLayoutDialog;
        InitializeComponent();

        SelectedItemsView.HandlerChanged += (_, _) =>
        {
            if (SelectedItemsView.Handler?.PlatformView is RecyclerView recyclerView)
            {
                recyclerView.SetItemAnimator(null);
            }
        };

        BuildCategoryChips();
        FocusCategory(Owner.LayoutSettings.ActiveCategory);
        BuildModeOptions();
        BindCell();

        SelectedItemsView.ItemsSource = _cell.Items;
        AvailableItemsView.ItemsSource = Owner.LayoutItems;
        UpdateSelectedItemsLayout();
    }

    private void BuildCategoryChips()
    {
        foreach (var category in Enum.GetValues<LayoutItemCategory>())
        {
            var label = new Label
            {
                Text = category.ToString(),
                LineBreakMode = LineBreakMode.NoWrap,
                MaxLines = 1,
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center,
                Style = Application.Current?.Resources["OptionLabel"] as MauiStyle
            };
            var btn = new ContentButton
            {
                Content = label,
                BindingContext = category,
                HorizontalOptions = LayoutOptions.Start,
                VerticalOptions = LayoutOptions.Center,
                Style = Application.Current?.Resources["Option"] as MauiStyle
            };
            FlexLayout.SetShrink(btn, 0);
            FlexLayout.SetGrow(btn, 0);
            btn.Clicked += OnCategoryClicked;
            Categories.Children.Add(btn);
        }
    }

    private void BindCell()
    {
        _suppress = true;
        RefreshAllRangeControls();
        _suppress = false;

        _cell.PropertyChanged += (_, args) =>
        {
            if (args.PropertyName is nameof(CellEditorViewModel.Row) or nameof(CellEditorViewModel.Column)
                or nameof(CellEditorViewModel.RowSpan) or nameof(CellEditorViewModel.ColumnSpan)
                or nameof(CellEditorViewModel.RowSpanOptions) or nameof(CellEditorViewModel.ColumnSpanOptions))
            {
                RefreshAllRangeControls();
            }

            if (args.PropertyName == nameof(CellEditorViewModel.LayoutMode))
            {
                FocusMode(_cell.LayoutMode);
            }

            if (args.PropertyName is nameof(CellEditorViewModel.ColumnSpan))
            {
                UpdateSelectedItemsLayout();
            }
        };
    }

    private void RefreshAllRangeControls()
    {
        _suppress = true;
        RowValueLabel.Text = _cell.Row.ToString();
        ColumnValueLabel.Text = _cell.Column.ToString();
        RowSpanValueLabel.Text = _cell.RowSpan.ToString();
        ColumnSpanValueLabel.Text = _cell.ColumnSpan.ToString();

        BuildOptionList(RowOptionsList, _cell.RowOptions, _cell.Row, selectedRow =>
        {
            _cell.Row = selectedRow;
            CollapseAllOptionLists();
        });
        BuildOptionList(ColumnOptionsList, _cell.ColumnOptions, _cell.Column, selectedColumn =>
        {
            _cell.Column = selectedColumn;
            CollapseAllOptionLists();
        });
        BuildOptionList(RowSpanOptionsList, _cell.RowSpanOptions, _cell.RowSpan, selectedRowSpan =>
        {
            _cell.RowSpan = selectedRowSpan;
            CollapseAllOptionLists();
        });
        BuildOptionList(ColumnSpanOptionsList, _cell.ColumnSpanOptions, _cell.ColumnSpan, selectedColumnSpan =>
        {
            _cell.ColumnSpan = selectedColumnSpan;
            CollapseAllOptionLists();
        });
        FocusCategory(LayoutItemCategory.Numbers);
        _suppress = false;
    }

    private void BuildModeOptions()
    {
        ModeOptionsList.Children.Clear();
        foreach (var mode in Enum.GetValues<SubgridLayoutMode>())
        {
            var label = new Label
            {
                Text = mode.ToString(),
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center,
                Style = Application.Current?.Resources["OptionLabel"] as MauiStyle
            };
            var btn = new ContentButton
            {
                Content = label,
                BindingContext = mode,
                Padding = new Thickness(10, 6),
                Margin = new Thickness(2, 0),
                Style = Application.Current?.Resources["Option"] as MauiStyle
            };
            btn.Clicked += (_, _) =>
            {
                if (_suppress)
                {
                    return;
                }
                _cell.LayoutMode = mode;
            };
            ModeOptionsList.Children.Add(btn);
        }
        FocusMode(_cell.LayoutMode);
    }

    private void BuildOptionList(VerticalStackLayout container,
        IReadOnlyList<int> options, int selected, Action<int> onSelect)
    {
        container.Children.Clear();
        foreach (var option in options)
        {
            var label = new Label
            {
                Text = option.ToString(),
                Padding = new Thickness(8, 6),
                Style = Application.Current?.Resources["CustomLayoutFallbackOptionLabel"] as MauiStyle
            };
            var btn = new ContentButton
            {
                Content = label,
                Padding = new Thickness(4, 0),
                HorizontalOptions = LayoutOptions.Fill,
                Style = Application.Current?.Resources["Option"] as MauiStyle
            };
            if (option == selected)
            {
                VisualStateManager.GoToState(btn, "Checked");
            }

            var capturedOption = option;
            btn.Clicked += (_, _) =>
            {
                if (_suppress)
                {
                    return;
                }

                onSelect(capturedOption);
            };
            container.Children.Add(btn);
        }
    }

    private void CollapseAllOptionLists()
    {
        RowOptionsList.IsVisible = false;
        ColumnOptionsList.IsVisible = false;
        RowSpanOptionsList.IsVisible = false;
        ColumnSpanOptionsList.IsVisible = false;
    }

    private void ToggleOptions(VerticalStackLayout target)
    {
        var show = !target.IsVisible;
        CollapseAllOptionLists();
        target.IsVisible = show;
    }

    private void ShowRangeMenu(VisualElement anchor, IReadOnlyList<int> options,
        Action<int> onSelect, VerticalStackLayout fallbackList)
    {
#if ANDROID
        if (anchor.Handler?.PlatformView is View platformView &&
            Platform.CurrentActivity is { } activity)
        {
            PopupMenu.Show(activity, platformView,
                _appearanceSettings, _typographySettings, _fontManager, options, onSelect);
            return;
        }
#endif
        ToggleOptions(fallbackList);
    }

    private void OnRowHeaderClicked(object? sender, EventArgs e) =>
        ShowRangeMenu(RowField, _cell.RowOptions, selectedRow =>
            _cell.Row = selectedRow, RowOptionsList);
    private void OnColumnHeaderClicked(object? sender, EventArgs e) =>
        ShowRangeMenu(ColumnField, _cell.ColumnOptions, selectedColumn =>
            _cell.Column = selectedColumn, ColumnOptionsList);
    private void OnRowSpanHeaderClicked(object? sender, EventArgs e) =>
        ShowRangeMenu(RowSpanField, _cell.RowSpanOptions, selectedRowSpan =>
            _cell.RowSpan = selectedRowSpan, RowSpanOptionsList);
    private void OnColumnSpanHeaderClicked(object? sender, EventArgs e) =>
        ShowRangeMenu(ColumnSpanField, _cell.ColumnSpanOptions, selectedColumnSpan =>
            _cell.ColumnSpan = selectedColumnSpan, ColumnSpanOptionsList);

    private void OnRemoveItemClicked(object? sender, EventArgs e)
    {
        if (sender is not Button { BindingContext: IBaseButtonViewModel item } ||
            !_cell.Items.Remove(item))
        {
            return;
        }
        Owner.ReturnItem(item);
    }

    private void OnAvailableItemsSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.Count == 0 || e.CurrentSelection[0] is not IBaseButtonViewModel item)
        {
            return;
        }

        if (Owner.LayoutItems.Remove(item))
        {
            _cell.Items.Add(item);
        }

        AvailableItemsView.SelectedItem = null;
    }

    private void OnCategoryClicked(object? sender, EventArgs e)
    {
        if (sender is not ContentButton { BindingContext: LayoutItemCategory category })
        {
            return;
        }

        FocusCategory(category);
        var firstItem = GetFirstItem(category);
        if (firstItem is null)
        {
            return;
        }

        _suppress = true;
        AvailableItemsView.ScrollTo(firstItem, position: ScrollToPosition.Start, animate: true);
    }

    private void OnAvailableScrolled(object? sender, ItemsViewScrolledEventArgs e)
    {
        if (_suppress)
        {
            if (e.HorizontalDelta < 0 ||
                (e.FirstVisibleItemIndex >= 0 &&
                 e.FirstVisibleItemIndex < Owner.LayoutItems.Count &&
                 Owner.LayoutItems[e.FirstVisibleItemIndex].Category == Owner.LayoutSettings.ActiveCategory))
            {
                _suppress = false;
            }

            return;
        }

        if (e.FirstVisibleItemIndex < 0 || e.FirstVisibleItemIndex >= Owner.LayoutItems.Count)
        {
            return;
        }

        var item = Owner.LayoutItems[e.FirstVisibleItemIndex];
        if (Owner.LayoutSettings.ActiveCategory != item.Category)
        {
            FocusCategory(item.Category);
        }
    }

    private void FocusCategory(LayoutItemCategory category)
    {
        Owner.LayoutSettings.ActiveCategory = category;
        foreach (var button in Categories.Children.OfType<ContentButton>())
        {
            if (button.BindingContext is not LayoutItemCategory buttonCategory)
            {
                continue;
            }

            var state = buttonCategory == category ? "Checked" : "Normal";
            VisualStateManager.GoToState(button, state);
            VisualStateManager.GoToState(button.Content, state);
        }
    }

    private void FocusMode(SubgridLayoutMode mode)
    {
        foreach (var child in ModeOptionsList.Children)
        {
            if (child is not ContentButton
                    { BindingContext: SubgridLayoutMode buttonMode } button)
            {
                continue;
            }

            var state = buttonMode == mode ? "Checked" : "Normal";
            VisualStateManager.GoToState(button, state);
            VisualStateManager.GoToState(button.Content, state);
        }
    }

    private void UpdateSelectedItemsLayout()
    {
        if (SelectedItemsView is null)
        {
            return;
        }

        var span = Math.Max(1, _cell.ColumnSpan);
        if (SelectedItemsView.ItemsLayout is GridItemsLayout existing && existing.Span == span)
        {
            return;
        }

        SelectedItemsView.ItemsLayout = new GridItemsLayout(ItemsLayoutOrientation.Vertical)
        {
            Span = span,
            HorizontalItemSpacing = 4,
            VerticalItemSpacing = 4
        };
    }

    private IBaseButtonViewModel? GetFirstItem(LayoutItemCategory category)
    {
        var items = Owner.LayoutItems;
        var low = 0;
        var high = items.Count - 1;
        var firstIndex = -1;
        while (low <= high)
        {
            var midIndex = low + (high - low) / 2;
            var midCategory = items[midIndex].Category;
            if (midCategory >= category)
            {
                if (midCategory == category)
                {
                    firstIndex = midIndex;
                }

                high = midIndex - 1;
            }
            else
            {
                low = midIndex + 1;
            }
        }

        return firstIndex >= 0 ? items[firstIndex] : null;
    }

    private void FinalizeCell()
    {
        if (_finalized)
        {
            return;
        }

        _finalized = true;
        Owner.FinalizeCell(_cell);
    }

    protected override void OnDisappearing()
    {
        FinalizeCell();
        base.OnDisappearing();
    }

    private async void OnDoneClicked(object? sender, EventArgs e)
    {
        FinalizeCell();
        await Navigation.PopModalAsync(true);
    }

    private void OnPreviewClicked(object? sender, EventArgs e)
    {
        Owner.SyncModel();
        _customLayoutDialog.ShowPreview(Owner);
    }
}
