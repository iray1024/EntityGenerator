using EntityGenerator.Core.Models;
using System.Collections.ObjectModel;

namespace EntityGenerator.Core.Framework.Utils;

public class SortableObservableCollection<T> : ObservableCollection<T>
{
    private readonly Func<T, T, bool>? _predicate;
    private readonly IComparer<T>? _comparer;

    public SortableObservableCollection(IEnumerable<T> collection, Func<T, T, bool> predicate)
        : base(collection)
    {
        _predicate = predicate;
    }

    public SortableObservableCollection(IEnumerable<T> collection, IComparer<T> comparer)
        : base(collection)
    {
        _comparer = comparer;
    }

    protected override void InsertItem(int index, T item)
    {
        if (index <= Count)
        {
            for (var i = 0; i < Count; i++)
            {
                if (_predicate?.Invoke(item, this[i]) == true ||
                    ((_comparer?.Compare(item, this[i])) is int val && val > 0))
                {
                    index = i;

                    break;
                }
            }
        }

        base.InsertItem(index, item);
    }

    public virtual void AddRange(IEnumerable<T> source)
    {
        foreach (var item in source)
        {
            Add(item);
        }
    }
}

public class SchemaSortComparer : IComparer<SchemaModel>
{
    private readonly bool _ascending;

    public static SchemaSortComparer Ascending { get; } = new SchemaSortComparer();

    public static SchemaSortComparer Descending { get; } = new SchemaSortComparer(false);

    private SchemaSortComparer(bool ascending = true)
    {
        _ascending = ascending;
    }

    public int Compare(SchemaModel? x, SchemaModel? y)
    {
        return x is null || y is null
            ? 0
            : _ascending
                ? string.Compare(y.Name, x.Name)
                : string.Compare(x.Name, y.Name);
    }
}

public class TableSortComparer : IComparer<TableModel>
{
    private readonly bool _ascending;

    public static TableSortComparer Ascending { get; } = new TableSortComparer();

    public static TableSortComparer Descending { get; } = new TableSortComparer(false);

    private TableSortComparer(bool ascending = true)
    {
        _ascending = ascending;
    }

    public int Compare(TableModel? x, TableModel? y)
    {
        return x is null || y is null
            ? 0
            : _ascending
                ? string.Compare(y.Metadata.TableName, x.Metadata.TableName)
                : string.Compare(x.Metadata.TableName, y.Metadata.TableName);
    }
}

public class ColumnSortComparer : IComparer<ColumnModel>
{
    private readonly bool _ascending;

    public static ColumnSortComparer Ascending { get; } = new ColumnSortComparer();

    public static ColumnSortComparer Descending { get; } = new ColumnSortComparer(false);

    private ColumnSortComparer(bool ascending = true)
    {
        _ascending = ascending;
    }

    public int Compare(ColumnModel? x, ColumnModel? y)
    {
        return x is null || y is null
            ? 0
            : _ascending
                ? string.Compare(y.Metadata.ColumnName, x.Metadata.ColumnName)
                : string.Compare(x.Metadata.ColumnName, y.Metadata.ColumnName);
    }
}