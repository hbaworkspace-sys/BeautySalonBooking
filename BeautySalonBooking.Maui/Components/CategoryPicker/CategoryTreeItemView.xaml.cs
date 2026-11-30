using BeautySalonBooking.Maui.Common.Models;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Windows.Input;

namespace BeautySalonBooking.Maui.Components.CategoryPicker;

public partial class CategoryTreeItemView : ContentView
{
    public CategoryTreeItemView()
    {
        InitializeComponent();
        UpdateCategory();
    }

    #region Category

    public CategoryItemModel? Category
    {
        get => (CategoryItemModel?)GetValue(CategoryProperty);
        set => SetValue(CategoryProperty, value);
    }

    public static readonly BindableProperty CategoryProperty =
        BindableProperty.Create(
            nameof(Category),
            typeof(CategoryItemModel),
            typeof(CategoryTreeItemView),
            default(CategoryItemModel),
            propertyChanged: OnCategoryChanged);

    private static void OnCategoryChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        if (bindable is not CategoryTreeItemView control)
            return;

        control.UpdateCategory();
    }

    private void UpdateCategory()
    {
        if (Category is null)
        {
            UpdateTitle();
            UpdateChildren();
            UpdateExpansion();
            return;
        }

        Category.PropertyChanged -= OnCategoryPropertyChanged;
        Category.Children.CollectionChanged -= OnChildrenCollectionChanged;

        Category.PropertyChanged += OnCategoryPropertyChanged;
        Category.Children.CollectionChanged += OnChildrenCollectionChanged;

        UpdateTitle();
        UpdateChildren();
        UpdateExpansion();
    }

    #endregion

    #region Title

    private void UpdateTitle()
    {
        TitleLabel.Text = Category?.Title ?? string.Empty;
    }

    #endregion

    #region Children

    private void UpdateChildren()
    {
        BindableLayout.SetItemsSource(
            ChildrenLayout,
            Category?.Children);
    }

    private void OnChildrenCollectionChanged(
        object? sender,
        NotifyCollectionChangedEventArgs e)
    {
        UpdateExpansion();
    }

    #endregion

    #region Expansion

    private void UpdateExpansion()
    {
        bool hasChildren =
            Category is not null &&
            Category.Children.Count > 0;

        ChevronLabel.IsVisible = hasChildren;

        ChevronLabel.Rotation =
            Category?.IsExpanded == true ? 180 : 0;

        ChildrenLayout.IsVisible =
            hasChildren &&
            Category?.IsExpanded == true;
    }

    private void OnHeaderTapped(object? sender, TappedEventArgs e)
    {
        if (Category is null)
            return;

        if (Category.HasChildren)
        {
            Category.IsExpanded = !Category.IsExpanded;
            return;
        }

        if (_selectionCommand?.CanExecute(
                _selectionCommandParameter ?? Category) == true)
        {
            _selectionCommand.Execute(
                _selectionCommandParameter ?? Category);
        }
    }

    #endregion

    #region Property Changed

    private void OnCategoryPropertyChanged(
        object? sender,
        PropertyChangedEventArgs e)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            switch (e.PropertyName)
            {
                case nameof(CategoryItemModel.Title):
                    UpdateTitle();
                    break;

                case nameof(CategoryItemModel.IsExpanded):
                    UpdateExpansion();
                    break;
            }
        });
    }

    #endregion
    #region Selection Command

    private ICommand? _selectionCommand;

    public ICommand? SelectionCommand
    {
        get => (ICommand?)GetValue(SelectionCommandProperty);
        set => SetValue(SelectionCommandProperty, value);
    }

    public static readonly BindableProperty SelectionCommandProperty =
        BindableProperty.Create(
            nameof(SelectionCommand),
            typeof(ICommand),
            typeof(CategoryTreeItemView),
            default(ICommand),
            propertyChanged: OnSelectionCommandChanged);

    private static void OnSelectionCommandChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        if (bindable is CategoryTreeItemView control)
            control._selectionCommand = newValue as ICommand;
    }


    private object? _selectionCommandParameter;

    public object? SelectionCommandParameter
    {
        get => GetValue(SelectionCommandParameterProperty);
        set => SetValue(SelectionCommandParameterProperty, value);
    }

    public static readonly BindableProperty SelectionCommandParameterProperty =
        BindableProperty.Create(
            nameof(SelectionCommandParameter),
            typeof(object),
            typeof(CategoryTreeItemView),
            default(object),
            propertyChanged: OnSelectionCommandParameterChanged);

    private static void OnSelectionCommandParameterChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        if (bindable is CategoryTreeItemView control)
            control._selectionCommandParameter = newValue;
    }

    #endregion
}
