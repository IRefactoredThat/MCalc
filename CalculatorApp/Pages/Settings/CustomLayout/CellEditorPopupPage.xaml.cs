using AndroidX.RecyclerView.Widget;
using CalculatorApp.Pages.Shared.Buttons;
using CalculatorApp.Pages.Shared.Keypad.Parts;
using CalculatorApp.Pages.Settings.Layout;
using CalculatorApp.PlatformShared.Services;
using CalculatorApp.PlatformShared.Visuals.ContentButton;
using CalculatorApp.PlatformShared.Visuals.TextButton;
using MauiStyle = Microsoft.Maui.Controls.Style;

namespace CalculatorApp.Pages.Settings.CustomLayout;

public partial class CellEditorPopupPage
{
    private readonly CellEditorViewModel _cell;
    private bool _suppress;
    private bool _finalized;
    private LayoutItemCategory _activeCategory;
    private bool _isAutoScrolling;
    private int _autoScrollVersion;
    private readonly ICustomLayoutDialog _customLayoutDialog;
    private readonly IPopupMenu _popupMenu;

    public CustomLayoutViewModel Owner { get; }

    public CellEditorPopupPage(CustomLayoutViewModel owner, CellEditorViewModel cell,
        ICustomLayoutDialog customLayoutDialog, IPopupMenu popupMenu)
    {
        Owner = owner;
        _cell = cell;
        _customLayoutDialog = customLayoutDialog;
        _popupMenu = popupMenu;
        InitializeComponent();

        SelectedItemsView.HandlerChanged += (_, _) =>
        {
            if (SelectedItemsView.Handler?.PlatformView is RecyclerView recyclerView)
            {
                recyclerView.SetItemAnimator(null);
            }
        };

        BuildCategoryChips();
        SyncAvailableItems();
        FocusCategory(GetButtonAt(0) is { BindingContext: IBaseButtonViewModel firstItem }
            ? firstItem.Category
            : default);
        BuildModeOptions();
        BindCell();

        SelectedItemsView.ItemsSource = _cell.Items;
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
                Style = Resources["CustomLayoutFallbackOptionLabel"] as MauiStyle
            };
            var btn = new ContentButton
            {
                Content = label,
                Padding = new Thickness(4, 0),
                IsChecked = option == selected,
                Style = Application.Current?.Resources["Option"] as MauiStyle
            };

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
        if (_popupMenu.TryShow(anchor, options, onSelect))
        {
            return;
        }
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
        if (sender is not TextButton { BindingContext: IBaseButtonViewModel item } ||
            !_cell.Items.Remove(item))
        {
            return;
        }
        Owner.ReturnItem(item);
        if (GetItemButton(item) is { } itemButton)
        {
            itemButton.IsVisible = true;
        }
    }

    private void OnAvailableItemClicked(object? sender, EventArgs e)
    {
        if (sender is not TextButton { BindingContext: IBaseButtonViewModel item } itemButton ||
            !Owner.TakeItem(item))
        {
            return;
        }

        itemButton.IsVisible = false;
        _cell.Items.Add(item);
    }

    private async void OnCategoryClicked(object? sender, EventArgs e)
    {
        if (sender is not ContentButton { BindingContext: LayoutItemCategory category } ||
            GetFirstButton(category) is not { } firstButton)
        {
            return;
        }

        FocusCategory(category);

        // The task completes when the scroll animation ends. A newer scroll abandons it (it never
        // completes), so only the latest scroll clears the flag.
        var scrollVersion = ++_autoScrollVersion;
        _isAutoScrolling = true;
        await AvailableItemsScroll.ScrollToAsync(firstButton, ScrollToPosition.Start, animated: true);
        if (scrollVersion == _autoScrollVersion)
        {
            _isAutoScrolling = false;
        }
    }

    // Runs on every scroll frame: index loops only, no enumerators or LINQ.
    private void OnAvailableScrolled(object? sender, ScrolledEventArgs e)
    {
        if (_isAutoScrolling ||
            GetButtonAt(e.ScrollX) is not { BindingContext: IBaseButtonViewModel item } ||
            item.Category == _activeCategory)
        {
            return;
        }

        FocusCategory(item.Category);
    }

    private void SyncAvailableItems()
    {
        var children = AvailableItems.Children;
        for (var i = 0; i < children.Count; i++)
        {
            if (children[i] is TextButton { BindingContext: IBaseButtonViewModel item } itemButton)
            {
                itemButton.IsVisible = Owner.IsAvailable(item);
            }
        }
    }

    private TextButton? GetItemButton(IBaseButtonViewModel item)
    {
        var children = AvailableItems.Children;
        for (var i = 0; i < children.Count; i++)
        {
            if (children[i] is TextButton itemButton && itemButton.BindingContext == item)
            {
                return itemButton;
            }
        }

        return null;
    }

    private TextButton? GetFirstButton(LayoutItemCategory category)
    {
        var children = AvailableItems.Children;
        for (var i = 0; i < children.Count; i++)
        {
            if (children[i] is TextButton { IsVisible: true, BindingContext: IBaseButtonViewModel item } itemButton &&
                item.Category == category)
            {
                return itemButton;
            }
        }

        return null;
    }

    private TextButton? GetButtonAt(double offset)
    {
        var children = AvailableItems.Children;
        for (var i = 0; i < children.Count; i++)
        {
            if (children[i] is TextButton { IsVisible: true } itemButton && itemButton.Frame.Right > offset)
            {
                return itemButton;
            }
        }

        return null;
    }

    private void FocusCategory(LayoutItemCategory category)
    {
        _activeCategory = category;
        var children = Categories.Children;
        for (var i = 0; i < children.Count; i++)
        {
            if (children[i] is ContentButton { BindingContext: LayoutItemCategory buttonCategory } categoryButton)
            {
                categoryButton.IsChecked = buttonCategory == category;
            }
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

            button.IsChecked = buttonMode == mode;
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
