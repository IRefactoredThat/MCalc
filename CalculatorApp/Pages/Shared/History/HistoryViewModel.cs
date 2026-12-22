using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Windows.Input;
using CalculatorApp.Pages.Shared.History.Storage;
using CalculatorApp.Pages.Settings.History;

namespace CalculatorApp.Pages.Shared.History;

public class HistoryViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;
    public ICommand InsertCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand DeleteAllCommand { get; }
    public ObservableCollection<HistoryItem> Items => field ??= LoadItems();

    private readonly HistoryStorage _storage;
    private readonly HistorySettings _historySettings;

    public ItemsUpdatingScrollMode ScrollMode
    {
        get;
        private set
        {
            field = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ScrollMode)));
        }
    } = ItemsUpdatingScrollMode.KeepLastItemInView;

    public HistoryViewModel(HistoryStorage storage, HistorySettings historySettings)
    {
        _storage = storage;
        _historySettings = historySettings;

        DeleteCommand = new Command<HistoryItem>(DeleteItem);
        DeleteAllCommand = new Command(DeleteAllItems);
        InsertCommand = new Command<HistoryItem>(AddItem);
    }

    private ObservableCollection<HistoryItem> LoadItems()
    {
        var items = _storage.Get();
        items.CollectionChanged += OnItemsCollectionChanged;
        return items;
    }

    private readonly SemaphoreSlim _saveGate = new(1, 1);

    private async void OnItemsCollectionChanged(object? sender,
        NotifyCollectionChangedEventArgs e)
    {
        await _saveGate.WaitAsync();
        try
        {
            await _storage.SaveAsync(Items);
        }
        finally
        {
            _saveGate.Release();
        }
    }

    private void AddItem(HistoryItem item)
    {
        switch (_historySettings.DuplicationBehavior)
        {
            case EntryDuplicationBehavior.SkipNew:
                if (Items.Contains(item))
                    return;
                break;

            case EntryDuplicationBehavior.MoveToEnd:
                Items.Remove(item);
                break;

            case EntryDuplicationBehavior.KeepBoth:
                break;
        }

        if (Items.Count >= _historySettings.MaxEntryCount)
        {
            switch (_historySettings.OverflowBehavior)
            {
                case EntryOverflowBehavior.SkipNew:
                    return;

                case EntryOverflowBehavior.ReplaceOldest:
                    RemoveOldestItems();
                    break;
            }
        }

        Items.Add(item);
    }

    private void RemoveOldestItems()
    {
        while (Items.Count >= _historySettings.MaxEntryCount)
        {
            Items.RemoveAt(0);
        }
    }

    private void DeleteItem(HistoryItem item)
    {
        ScrollMode = ItemsUpdatingScrollMode.KeepItemsInView;
        Items.Remove(item);
        ScrollMode = ItemsUpdatingScrollMode.KeepLastItemInView;
    }

    private void DeleteAllItems()
    {
        Items.Clear();
    }
}
