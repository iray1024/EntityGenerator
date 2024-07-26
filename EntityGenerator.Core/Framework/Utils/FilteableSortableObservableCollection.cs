namespace EntityGenerator.Core.Framework.Utils;

public sealed class FilteableSortableObservableCollection<T>(
    IEnumerable<T> collection,
    IComparer<T> comparer) : SortableObservableCollection<T>(collection, comparer)
    where T : class
{
    private readonly List<T> _itemsSource = collection.ToList();

    private int _isFiltering = 0;
    private bool IsFiltering
    {
        get => _isFiltering != 0;
        set => _ = Interlocked.Exchange(ref _isFiltering, value ? 1 : 0);
    }

    private Func<T, bool>? _lastFilter;

    public override void AddRange(IEnumerable<T> source)
    {
        if (!IsFiltering)
        {
            _itemsSource.AddRange(source);
        }
        else
        {
            IsFiltering = false;
        }

        base.AddRange(source);
    }

    public void UseFilter(Func<T, bool> predicate)
    {
        if (_lastFilter?.Equals(predicate) == true)
        {
            return;
        }

        _lastFilter = predicate;
        IsFiltering = true;

        Items.Clear();

        AddRange(_itemsSource.Where(predicate));

        OnCollectionChanged(new System.Collections.Specialized.NotifyCollectionChangedEventArgs(System.Collections.Specialized.NotifyCollectionChangedAction.Reset));
    }

    public new void Clear()
    {
        _itemsSource.Clear();
        base.Clear();
    }
}