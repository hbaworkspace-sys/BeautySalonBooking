using System.Collections.ObjectModel;
using BeautySalonBooking.Maui.Common.Models;

namespace BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.Models;

public class ServicesExpertiseModel
{
    // منبع اصلی اطلاعات انتخاب‌شده؛ فقط شناسه‌ها
    public ObservableCollection<int> SelectedExpertiseIds { get; } = [];

    // مدل‌های نمایشی موردنیاز کنترل انتخاب دسته‌بندی
    public ObservableCollection<CategoryItemModel> SelectedCategories { get; } = [];

    public void Add(CategoryItemModel category)
    {
        if (SelectedExpertiseIds.Contains(category.Id))
            return;

        SelectedExpertiseIds.Add(category.Id);
        SelectedCategories.Add(category);
    }

    public void Remove(CategoryItemModel category)
    {
        SelectedExpertiseIds.Remove(category.Id);
        SelectedCategories.Remove(category);
    }

    public void RemoveById(int categoryId)
    {
        SelectedExpertiseIds.Remove(categoryId);

        var category = SelectedCategories
            .FirstOrDefault(x => x.Id == categoryId);

        if (category is not null)
            SelectedCategories.Remove(category);
    }
}