using System.Collections.ObjectModel;
using System.Collections.Specialized;
using BeautySalonBooking.Maui.Common.Models;

namespace BeautySalonBooking.Maui.Components.CategoryPicker;

public partial class SelectedCategoryChips : ContentView
{
    public SelectedCategoryChips()
    {
        InitializeComponent();
        UpdateCategories();
    }

    #region Selected Categories

    public ObservableCollection<CategoryItemModel> SelectedCategories
    {
        get => (ObservableCollection<CategoryItemModel>)GetValue(SelectedCategoriesProperty);
        set => SetValue(SelectedCategoriesProperty, value);
    }

    public static readonly BindableProperty SelectedCategoriesProperty =
        BindableProperty.Create(
            nameof(SelectedCategories),
            typeof(ObservableCollection<CategoryItemModel>),
            typeof(SelectedCategoryChips),
            defaultValueCreator: _ => new ObservableCollection<CategoryItemModel>(),
            propertyChanged: OnSelectedCategoriesChanged);

    private static void OnSelectedCategoriesChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        if (bindable is not SelectedCategoryChips control)
            return;

        control.UpdateCategories(
            oldValue as ObservableCollection<CategoryItemModel>);
    }

    private void UpdateCategories(
        ObservableCollection<CategoryItemModel>? oldCategories = null)
    {
        if (oldCategories is not null)
            oldCategories.CollectionChanged -= OnCategoriesCollectionChanged;

        if (SelectedCategories is not null)
            SelectedCategories.CollectionChanged += OnCategoriesCollectionChanged;

        BindableLayout.SetItemsSource(
            ChipsLayout,
            SelectedCategories);

        UpdateEmptyState();
    }

    #endregion

    #region Collection Changed

    private void OnCategoriesCollectionChanged(
        object? sender,
        NotifyCollectionChangedEventArgs e)
    {
        UpdateEmptyState();
    }

    private void UpdateEmptyState()
    {
        EmptyStateLabel.IsVisible =
            SelectedCategories is null ||
            SelectedCategories.Count == 0;
    }

    #endregion

    #region Remove Category

    private void OnRemoveTapped(object? sender, TappedEventArgs e)
    {
        if (sender is not BindableObject bindable ||
            bindable.BindingContext is not CategoryItemModel category)
            return;

        SelectedCategories?.Remove(category);
    }

    #endregion
}
