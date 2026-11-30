using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;

namespace BeautySalonBooking.Maui.Common.Models;

public partial class CategoryItemModel : ObservableObject
{
    #region Properties
    public int Id { get; set; }
    public int? ParentId { get; set; }
    public string Title { get; set; } = string.Empty;
    public int Level { get; set; }
    public ObservableCollection<CategoryItemModel> Children { get; set; } = new();
    public bool HasChildren => Children.Count > 0;
    #endregion

    #region UI State
    [ObservableProperty] private bool isExpanded;
    #endregion
}