using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Windows.Input;
using BeautySalonBooking.Maui.Common.Models;

namespace BeautySalonBooking.Maui.Components.CategoryPicker;

public partial class HierarchicalCategoryPicker : ContentView
{
    private readonly HashSet<CategoryItemModel> _observedCategories = [];

    public HierarchicalCategoryPicker()
    {
        InitializeComponent();

        SelectCategoryCommand = new Command<CategoryItemModel>(
            SelectCategory);

        UpdateCategories();
        UpdateSelectedCategories();
    }

    #region Bindable Properties

    public ObservableCollection<CategoryItemModel> Categories
    {
        get => (ObservableCollection<CategoryItemModel>)GetValue(CategoriesProperty);
        set => SetValue(CategoriesProperty, value);
    }

    public static readonly BindableProperty CategoriesProperty =
        BindableProperty.Create(
            nameof(Categories),
            typeof(ObservableCollection<CategoryItemModel>),
            typeof(HierarchicalCategoryPicker),
            defaultValueCreator: _ => new ObservableCollection<CategoryItemModel>(),
            propertyChanged: OnCategoriesChanged);


    public ObservableCollection<CategoryItemModel> SelectedCategories
    {
        get => (ObservableCollection<CategoryItemModel>)GetValue(SelectedCategoriesProperty);
        set => SetValue(SelectedCategoriesProperty, value);
    }

    public static readonly BindableProperty SelectedCategoriesProperty =
        BindableProperty.Create(
            nameof(SelectedCategories),
            typeof(ObservableCollection<CategoryItemModel>),
            typeof(HierarchicalCategoryPicker),
            defaultValueCreator: _ => new ObservableCollection<CategoryItemModel>(),
            propertyChanged: OnSelectedCategoriesChanged);

    private static void OnCategoriesChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        if (bindable is HierarchicalCategoryPicker control)
            control.UpdateCategories(
                oldValue as ObservableCollection<CategoryItemModel>);
    }

    private static void OnSelectedCategoriesChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        if (bindable is HierarchicalCategoryPicker control)
            control.UpdateSelectedCategories(
                oldValue as ObservableCollection<CategoryItemModel>);
    }

    #endregion

    #region Commands

    public ICommand SelectCategoryCommand { get; }

    #endregion

    #region Search Results

    public ObservableCollection<CategoryItemModel> SearchResults { get; } = new();

    private void OnSearchTextChanged(object? sender, TextChangedEventArgs e)
    {
        UpdateSearchResults();
    }

    private void UpdateSearchResults()
    {
        SearchResults.Clear();

        string searchText = SearchEntry.Text?.Trim() ?? string.Empty;

        bool isSearching = !string.IsNullOrWhiteSpace(searchText);

        CategoryTreeLayout.IsVisible = !isSearching;
        SearchResultsLayout.IsVisible = isSearching;

        if (isSearching)
        {
            FindMatchingCategories(Categories, searchText);
        }

        SearchEmptyLabel.IsVisible =
            isSearching && SearchResults.Count == 0;
    }

    private void FindMatchingCategories(
        IEnumerable<CategoryItemModel> categories,
        string searchText)
    {
        foreach (var category in categories)
        {
            if (!category.HasChildren &&
                category.Title.Contains(
                    searchText,
                    StringComparison.CurrentCultureIgnoreCase))
            {
                SearchResults.Add(category);
            }

            if (category.HasChildren)
            {
                FindMatchingCategories(
                    category.Children,
                    searchText);
            }
        }
    }

    #endregion

    #region Category Selection

    private void SelectCategory(CategoryItemModel? category)
    {
        if (category is null || category.HasChildren)
            return;

        bool alreadySelected = SelectedCategories.Any(
            x => x.Id == category.Id);

        if (alreadySelected)
            return;

        SelectedCategories.Add(category);

        SearchEntry.Text = string.Empty;

        UpdateSelectedCount();
    }

    #endregion

    #region Categories


    private void UpdateCategories(
        ObservableCollection<CategoryItemModel>? oldCategories = null)
    {
        if (oldCategories is not null)
            oldCategories.CollectionChanged -= OnCategoryCollectionChanged;

        foreach (var category in _observedCategories)
        {
            category.PropertyChanged -= OnCategoryPropertyChanged;
            category.Children.CollectionChanged -= OnCategoryCollectionChanged;
        }

        _observedCategories.Clear();

        if (Categories is not null)
        {
            Categories.CollectionChanged -= OnCategoryCollectionChanged;
            Categories.CollectionChanged += OnCategoryCollectionChanged;

            SubscribeToCategories(Categories);
        }

        UpdateSearchResults();
    }


    private void SubscribeToCategories(
        IEnumerable<CategoryItemModel> categories)
    {
        foreach (var category in categories)
        {
            if (!_observedCategories.Add(category))
                continue;

            category.PropertyChanged += OnCategoryPropertyChanged;
            category.Children.CollectionChanged += OnCategoryCollectionChanged;

            SubscribeToCategories(category.Children);
        }
    }

    private void UnsubscribeFromCategories()
    {
        foreach (var category in _observedCategories)
        {
            category.PropertyChanged -= OnCategoryPropertyChanged;
            category.Children.CollectionChanged -= OnCategoryCollectionChanged;
        }

        _observedCategories.Clear();

        if (Categories is not null)
            Categories.CollectionChanged -= OnCategoryCollectionChanged;
    }

    private void OnCategoryCollectionChanged(
        object? sender,
        NotifyCollectionChangedEventArgs e)
    {
        UnsubscribeFromCategories();

        if (Categories is not null)
        {
            Categories.CollectionChanged += OnCategoryCollectionChanged;
            SubscribeToCategories(Categories);
        }

        UpdateSearchResults();
    }

    private void OnCategoryPropertyChanged(
        object? sender,
        PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(CategoryItemModel.Title))
        {
            MainThread.BeginInvokeOnMainThread(UpdateSearchResults);
        }
    }

    #endregion

    #region Selected Categories

    private void UpdateSelectedCategories(
        ObservableCollection<CategoryItemModel>? oldCategories = null)
    {
        if (oldCategories is not null)
            oldCategories.CollectionChanged -= OnSelectedCollectionChanged;

        if (SelectedCategories is not null)
            SelectedCategories.CollectionChanged += OnSelectedCollectionChanged;

        UpdateSelectedCount();
    }

    private void OnSelectedCollectionChanged(
        object? sender,
        NotifyCollectionChangedEventArgs e)
    {
        UpdateSelectedCount();
    }

    private void UpdateSelectedCount()
    {
        int count = SelectedCategories?.Count ?? 0;

        SelectedCountLabel.Text = $"{count} تخصص";
    }

    #endregion
}
