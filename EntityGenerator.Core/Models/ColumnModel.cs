using CommunityToolkit.Mvvm.ComponentModel;
using EntityGenerator.Core.Generator.Metadata;

namespace EntityGenerator.Core.Models;

public partial class ColumnModel : ObservableObject
{
    [ObservableProperty]
    private bool _isSelected = true;

    public ColumnMetadata Metadata { get; set; } = null!;

    partial void OnIsSelectedChanged(bool oldValue, bool newValue)
    {
        
    }
}