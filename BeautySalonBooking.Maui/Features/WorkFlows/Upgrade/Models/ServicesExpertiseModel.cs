using System.Collections.ObjectModel;
using System.Collections.Specialized;
using BeautySalonBooking.Maui.Common.Models;

namespace BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.Models;

public class ServicesExpertiseModel
{
    public ObservableCollection<int> SelectedExpertiseIds { get; } = [];

    public ObservableCollection<CategoryItemModel> SelectedCategories { get; } = [];

    public ServicesExpertiseModel()
    {
        SelectedCategories.CollectionChanged += OnSelectedCategoriesChanged;
    }

    private void OnSelectedCategoriesChanged(
        object? sender,
        NotifyCollectionChangedEventArgs e)
    {
        if (e.Action == NotifyCollectionChangedAction.Reset)
        {
            SelectedExpertiseIds.Clear();

            foreach (var category in SelectedCategories)
                SelectedExpertiseIds.Add(category.Id);

            return;
        }

        if (e.OldItems is not null)
        {
            foreach (CategoryItemModel category in e.OldItems)
                SelectedExpertiseIds.Remove(category.Id);
        }

        if (e.NewItems is not null)
        {
            foreach (CategoryItemModel category in e.NewItems)
            {
                if (!SelectedExpertiseIds.Contains(category.Id))
                    SelectedExpertiseIds.Add(category.Id);
            }
        }
    }

    public void Add(CategoryItemModel category)
    {
        if (!SelectedCategories.Any(x => x.Id == category.Id))
            SelectedCategories.Add(category);
    }

    public void Remove(CategoryItemModel category)
    {
        var selected = SelectedCategories.FirstOrDefault(
            x => x.Id == category.Id);

        if (selected is not null)
            SelectedCategories.Remove(selected);
    }

    public void RemoveById(int categoryId)
    {
        var selected = SelectedCategories.FirstOrDefault(
            x => x.Id == categoryId);

        if (selected is not null)
            SelectedCategories.Remove(selected);
    }
}