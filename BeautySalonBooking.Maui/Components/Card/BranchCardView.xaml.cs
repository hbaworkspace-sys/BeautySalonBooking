
using System.Collections.Specialized;
using System.ComponentModel;
using BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.Models;

namespace BeautySalonBooking.Maui.Components.Card;

public partial class BranchCardView : ContentView
{
    private BranchItemModel? _observedBranch;
    private bool _isUpdating;

    public BranchCardView()
    {
        InitializeComponent();
    }

    #region Bindable Properties

    public BranchItemModel? Branch
    {
        get => (BranchItemModel?)GetValue(BranchProperty);
        set => SetValue(BranchProperty, value);
    }

    public static readonly BindableProperty BranchProperty =
        BindableProperty.Create(
            nameof(Branch),
            typeof(BranchItemModel),
            typeof(BranchCardView),
            default(BranchItemModel),
            propertyChanged: OnBranchChanged);

    private static void OnBranchChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        if (bindable is BranchCardView control)
        {
            control.UpdateBranch(
                oldValue as BranchItemModel);
        }
    }

    public bool SelectionOnly
    {
        get => (bool)GetValue(SelectionOnlyProperty);
        set => SetValue(SelectionOnlyProperty, value);
    }

    public static readonly BindableProperty SelectionOnlyProperty =
        BindableProperty.Create(
            nameof(SelectionOnly),
            typeof(bool),
            typeof(BranchCardView),
            true,
            propertyChanged: OnSelectionOnlyChanged);

    private static void OnSelectionOnlyChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        if (bindable is BranchCardView control)
            control.UpdateBranchVisuals();
    }

    #endregion

    #region Branch

    private void UpdateBranch(BranchItemModel? oldBranch = null)
    {
        if (oldBranch is not null)
        {
            oldBranch.PropertyChanged -= OnBranchPropertyChanged;
            oldBranch.AvailableServices.CollectionChanged -=
                OnAvailableServicesChanged;
        }

        _observedBranch = Branch;

        if (_observedBranch is not null)
        {
            _observedBranch.PropertyChanged += OnBranchPropertyChanged;

            _observedBranch.AvailableServices.CollectionChanged +=
                OnAvailableServicesChanged;
        }

        UpdateBranchVisuals();
    }

    private void OnBranchPropertyChanged(
        object? sender,
        PropertyChangedEventArgs e)
    {
        MainThread.BeginInvokeOnMainThread(UpdateBranchVisuals);
    }

    private void OnAvailableServicesChanged(
        object? sender,
        NotifyCollectionChangedEventArgs e)
    {
        MainThread.BeginInvokeOnMainThread(UpdateBranchVisuals);
    }

    private void UpdateBranchVisuals()
    {
        var branch = Branch;

        if (branch is null)
            return;

        BranchTitleLabel.Text = branch.Title;

        BranchAddressLabel.Text =
            string.IsNullOrWhiteSpace(branch.Address)
                ? "آدرس ثبت نشده است."
                : branch.Address;

        _isUpdating = true;

        BranchCheckBox.IsVisible = SelectionOnly;
        BranchCheckBox.IsChecked = branch.IsSelected;

        _isUpdating = false;

        bool showServices =
            !SelectionOnly &&
            branch.IsSelected &&
            branch.IsExpanded;

        ServicesSection.IsVisible = showServices;

        SelectedInfoLabel.IsVisible =
            !SelectionOnly &&
            branch.IsSelected &&
            !branch.IsExpanded;

        SelectedInfoLabel.Text =
            $"تعداد خدمات انتخاب‌شده: {branch.ServiceSelection.SelectedBranchServiceIds.Count}";

        EditServicesButton.Text =
            branch.IsExpanded ? "بستن" : "ویرایش خدمات";

        ServicesLoadingIndicator.IsVisible =
            showServices && branch.IsLoadingServices;

        ServicesLoadingIndicator.IsRunning =
            showServices && branch.IsLoadingServices;

        ServicesListLayout.IsVisible =
            showServices &&
            !branch.IsLoadingServices &&
            branch.AvailableServices.Count > 0;

        EmptyServicesLabel.IsVisible =
            showServices &&
            !branch.IsLoadingServices &&
            branch.AreServicesLoaded &&
            branch.AvailableServices.Count == 0;
    }

    #endregion

    #region Branch Selection

    private void OnBranchSelectionChanged(
        object? sender,
        CheckedChangedEventArgs e)
    {
        if (_isUpdating || Branch is null)
            return;

        Branch.IsSelected = e.Value;

        if (!e.Value)
            Branch.IsExpanded = false;

        UpdateBranchVisuals();
    }

    private void OnBranchHeaderTapped(
        object? sender,
        TappedEventArgs e)
    {
        if (Branch is null || SelectionOnly)
            return;

        if (!Branch.IsSelected)
            return;

        Branch.IsExpanded = !Branch.IsExpanded;

        UpdateBranchVisuals();
    }

    private void OnToggleServicesClicked(
        object? sender,
        EventArgs e)
    {
        if (Branch is null ||
            SelectionOnly ||
            !Branch.IsSelected)
            return;

        Branch.IsExpanded = !Branch.IsExpanded;

        UpdateBranchVisuals();
    }

    #endregion

    #region Service Selection

    private void OnServiceCheckedChanged(
        object? sender,
        CheckedChangedEventArgs e)
    {
        if (sender is not CheckBox checkBox ||
            checkBox.BindingContext is not BranchServiceItemModel service ||
            Branch is null)
            return;

        var selectedIds =
            Branch.ServiceSelection.SelectedBranchServiceIds;

        if (e.Value)
        {
            if (!selectedIds.Contains(service.Id))
                selectedIds.Add(service.Id);
        }
        else
        {
            selectedIds.Remove(service.Id);
        }

        UpdateBranchVisuals();
    }

    #endregion
}



//using System.Collections.ObjectModel;
//using System.Collections.Specialized;
//using System.ComponentModel;
//using BeautySalonBooking.Maui.Common.Models;
//using BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.Models;

//namespace BeautySalonBooking.Maui.Components.Card;

//public partial class BranchCardView : ContentView
//{
//    private readonly ObservableCollection<CategoryItemModel> _selectedCategoryModels = new();

//    private readonly HashSet<CategoryItemModel> _observedCategories = [];

//    private BranchExpertiseSelectionModel? _observedExpertiseSelection;

//    private ObservableCollection<CategoryItemModel>? _observedAvailableCategories;

//    private bool _isSynchronizing;

//    public BranchCardView()
//    {
//        InitializeComponent();

//        _selectedCategoryModels.CollectionChanged +=
//            OnSelectedCategoryModelsChanged;

//        SelectedCategoriesView.SelectedCategories =
//            _selectedCategoryModels;

//        ExpertisePicker.SelectedCategories =
//            _selectedCategoryModels;

//        UpdateBranch();
//        UpdateAvailableCategories();
//    }

//    #region Bindable Properties

//    public BranchItemModel? Branch
//    {
//        get => (BranchItemModel?)GetValue(BranchProperty);
//        set => SetValue(BranchProperty, value);
//    }

//    public static readonly BindableProperty BranchProperty =
//        BindableProperty.Create(
//            nameof(Branch),
//            typeof(BranchItemModel),
//            typeof(BranchCardView),
//            default(BranchItemModel),
//            propertyChanged: OnBranchChanged);

//    private static void OnBranchChanged(
//        BindableObject bindable,
//        object oldValue,
//        object newValue)
//    {
//        if (bindable is BranchCardView control)
//        {
//            control.UpdateBranch(
//                oldValue as BranchItemModel);
//        }
//    }


//    public ObservableCollection<CategoryItemModel> AvailableCategories
//    {
//        get => (ObservableCollection<CategoryItemModel>)GetValue(AvailableCategoriesProperty);
//        set => SetValue(AvailableCategoriesProperty, value);
//    }

//    public static readonly BindableProperty AvailableCategoriesProperty =
//        BindableProperty.Create(
//            nameof(AvailableCategories),
//            typeof(ObservableCollection<CategoryItemModel>),
//            typeof(BranchCardView),
//            defaultValueCreator: _ => new ObservableCollection<CategoryItemModel>(),
//            propertyChanged: OnAvailableCategoriesChanged);

//    private static void OnAvailableCategoriesChanged(
//        BindableObject bindable,
//        object oldValue,
//        object newValue)
//    {
//        if (bindable is BranchCardView control)
//        {
//            control.UpdateAvailableCategories(
//                oldValue as ObservableCollection<CategoryItemModel>);
//        }
//    }

//    #endregion

//    #region Branch

//    private void UpdateBranch(
//        BranchItemModel? oldBranch = null)
//    {
//        if (oldBranch is not null)
//            oldBranch.PropertyChanged -= OnBranchPropertyChanged;

//        UnsubscribeFromExpertiseSelection();

//        if (Branch is not null)
//        {
//            Branch.PropertyChanged += OnBranchPropertyChanged;

//            SubscribeToExpertiseSelection(
//                Branch.ExpertiseSelection);
//        }

//        UpdateBranchInformation();
//        UpdateBranchSelection();
//        RebuildSelectedCategoryModels();
//    }

//    private void OnBranchPropertyChanged(
//        object? sender,
//        PropertyChangedEventArgs e)
//    {
//        if (e.PropertyName == nameof(BranchItemModel.Title) ||
//            e.PropertyName == nameof(BranchItemModel.Address))
//        {
//            MainThread.BeginInvokeOnMainThread(
//                UpdateBranchInformation);
//        }

//        if (e.PropertyName == nameof(BranchItemModel.IsSelected) ||
//            e.PropertyName == nameof(BranchItemModel.IsExpanded))
//        {
//            MainThread.BeginInvokeOnMainThread(
//                UpdateBranchSelection);
//        }

//        if (e.PropertyName == nameof(BranchItemModel.ExpertiseSelection))
//        {
//            MainThread.BeginInvokeOnMainThread(() =>
//            {
//                UnsubscribeFromExpertiseSelection();

//                if (Branch is not null)
//                {
//                    SubscribeToExpertiseSelection(
//                        Branch.ExpertiseSelection);
//                }

//                RebuildSelectedCategoryModels();
//            });
//        }
//    }

//    private void UpdateBranchInformation()
//    {
//        BranchTitleLabel.Text =
//            Branch?.Title ?? string.Empty;

//        BranchAddressLabel.Text =
//            string.IsNullOrWhiteSpace(Branch?.Address)
//                ? "آدرس ثبت نشده است."
//                : Branch.Address;
//    }

//    #endregion

//    #region Branch Selection

//    private void OnBranchSelectionChanged(
//        object? sender,
//        CheckedChangedEventArgs e)
//    {
//        if (Branch is null)
//            return;

//        Branch.IsSelected = e.Value;

//        // در حالت انتخاب شعبه، ویرایش تخصص باز نمی‌شود.
//        Branch.IsExpanded = false;

//        UpdateBranchSelection();
//    }
//    private void OnToggleExpertiseClicked(
//        object? sender,
//        EventArgs e)
//    {
//        if (Branch is null || !Branch.IsSelected)
//            return;

//        Branch.IsExpanded = !Branch.IsExpanded;

//        UpdateBranchSelection();
//    }
//    private void OnBranchHeaderTapped(
//    object? sender,
//    TappedEventArgs e)
//    {
//        if (Branch is null)
//            return;

//        // در کارت داخل سازمان فقط انتخاب انجام می‌شود.
//        if (SelectionOnly)
//            return;

//        // شعبه باید قبلاً انتخاب شده باشد.
//        if (!Branch.IsSelected)
//            return;

//        Branch.IsExpanded = !Branch.IsExpanded;

//        UpdateBranchSelection();
//    }
//    private void UpdateBranchSelection()
//    {
//        bool isSelected = Branch?.IsSelected == true;
//        bool isExpanded = Branch?.IsExpanded == true;

//        BranchCheckBox.IsVisible = SelectionOnly;
//        BranchCheckBox.IsChecked = isSelected;

//        SelectionDescriptionLabel.IsVisible = false;
//        // tugh

//        SelectedExpertiseLayout.IsVisible =
//            !SelectionOnly && isSelected && !isExpanded;

//        ExpertiseLayout.IsVisible =
//            !SelectionOnly && isSelected && isExpanded;

//        EditExpertiseButton.Text = isExpanded
//            ? "بستن ویرایش"
//            : "ویرایش تخصص‌ها";
//    }
//    #endregion

//    #region Available Categories

//    private void UpdateAvailableCategories(
//        ObservableCollection<CategoryItemModel>? oldCategories = null)
//    {
//        UnsubscribeFromCategories();

//        _observedAvailableCategories = AvailableCategories;

//        if (_observedAvailableCategories is not null)
//        {
//            _observedAvailableCategories.CollectionChanged +=
//                OnAvailableCategoriesCollectionChanged;

//            SubscribeToCategoryTree(
//                _observedAvailableCategories);
//        }

//        ExpertisePicker.Categories =
//            AvailableCategories;

//        RebuildSelectedCategoryModels();
//    }

//    private void SubscribeToCategoryTree(
//        IEnumerable<CategoryItemModel> categories)
//    {
//        foreach (var category in categories)
//        {
//            if (!_observedCategories.Add(category))
//                continue;

//            category.Children.CollectionChanged +=
//                OnNestedCategoriesCollectionChanged;

//            SubscribeToCategoryTree(category.Children);
//        }
//    }

//    private void UnsubscribeFromCategories()
//    {
//        if (_observedAvailableCategories is not null)
//        {
//            _observedAvailableCategories.CollectionChanged -=
//                OnAvailableCategoriesCollectionChanged;
//        }

//        foreach (var category in _observedCategories)
//        {
//            category.Children.CollectionChanged -=
//                OnNestedCategoriesCollectionChanged;
//        }

//        _observedCategories.Clear();
//        _observedAvailableCategories = null;
//    }

//    private void OnAvailableCategoriesCollectionChanged(
//        object? sender,
//        NotifyCollectionChangedEventArgs e)
//    {
//        RefreshAvailableCategories();
//    }

//    private void OnNestedCategoriesCollectionChanged(
//        object? sender,
//        NotifyCollectionChangedEventArgs e)
//    {
//        RefreshAvailableCategories();
//    }

//    private void RefreshAvailableCategories()
//    {
//        UnsubscribeFromCategories();

//        _observedAvailableCategories = AvailableCategories;

//        if (_observedAvailableCategories is not null)
//        {
//            _observedAvailableCategories.CollectionChanged +=
//                OnAvailableCategoriesCollectionChanged;

//            SubscribeToCategoryTree(
//                _observedAvailableCategories);
//        }

//        ExpertisePicker.Categories =
//            AvailableCategories;

//        RebuildSelectedCategoryModels();
//    }

//    #endregion

//    #region Expertise Selection Synchronization

//    private void SubscribeToExpertiseSelection(
//        BranchExpertiseSelectionModel? selection)
//    {
//        if (selection is null)
//            return;

//        _observedExpertiseSelection = selection;

//        _observedExpertiseSelection.ExpertiseIds.CollectionChanged +=
//            OnExpertiseIdsChanged;
//    }

//    private void UnsubscribeFromExpertiseSelection()
//    {
//        if (_observedExpertiseSelection is not null)
//        {
//            _observedExpertiseSelection.ExpertiseIds.CollectionChanged -=
//                OnExpertiseIdsChanged;
//        }

//        _observedExpertiseSelection = null;
//    }

//    private void OnExpertiseIdsChanged(
//        object? sender,
//        NotifyCollectionChangedEventArgs e)
//    {
//        MainThread.BeginInvokeOnMainThread(
//            RebuildSelectedCategoryModels);
//    }

//    private void OnSelectedCategoryModelsChanged(
//        object? sender,
//        NotifyCollectionChangedEventArgs e)
//    {
//        if (_isSynchronizing || Branch?.ExpertiseSelection is null)
//            return;

//        SyncExpertiseIds();
//    }

//    private void RebuildSelectedCategoryModels()
//    {
//        if (Branch?.ExpertiseSelection is null)
//        {
//            _isSynchronizing = true;

//            _selectedCategoryModels.Clear();

//            _isSynchronizing = false;
//            return;
//        }

//        var categoryLookup = new Dictionary<int, CategoryItemModel>();

//        AddCategoriesToLookup(
//            AvailableCategories,
//            categoryLookup);

//        var selectedIds =
//            Branch.ExpertiseSelection.ExpertiseIds.ToHashSet();

//        _isSynchronizing = true;

//        _selectedCategoryModels.Clear();

//        foreach (int id in selectedIds)
//        {
//            if (categoryLookup.TryGetValue(id, out var category))
//            {
//                _selectedCategoryModels.Add(category);
//            }
//        }

//        _isSynchronizing = false;
//    }

//    private void AddCategoriesToLookup(
//        IEnumerable<CategoryItemModel> categories,
//        IDictionary<int, CategoryItemModel> lookup)
//    {
//        foreach (var category in categories)
//        {
//            if (!lookup.ContainsKey(category.Id))
//                lookup.Add(category.Id, category);

//            if (category.Children.Count > 0)
//            {
//                AddCategoriesToLookup(
//                    category.Children,
//                    lookup);
//            }
//        }
//    }

//    private void SyncExpertiseIds()
//    {
//        if (Branch?.ExpertiseSelection is null)
//            return;

//        var allAvailableIds = new HashSet<int>();

//        CollectCategoryIds(
//            AvailableCategories,
//            allAvailableIds);

//        var expertiseIds =
//            Branch.ExpertiseSelection.ExpertiseIds;

//        // Preserve IDs that are not currently present
//        // in the available category tree.
//        var unknownIds = expertiseIds
//            .Where(id => !allAvailableIds.Contains(id))
//            .ToList();

//        var selectedIds = _selectedCategoryModels
//            .Select(category => category.Id)
//            .Distinct()
//            .ToList();

//        var finalIds = unknownIds
//            .Concat(selectedIds)
//            .Distinct()
//            .ToList();

//        if (expertiseIds.SequenceEqual(finalIds))
//            return;

//        expertiseIds.CollectionChanged -= OnExpertiseIdsChanged;

//        expertiseIds.Clear();

//        foreach (int id in finalIds)
//        {
//            expertiseIds.Add(id);
//        }

//        expertiseIds.CollectionChanged += OnExpertiseIdsChanged;
//    }
//    public bool SelectionOnly
//    {
//        get => (bool)GetValue(SelectionOnlyProperty);
//        set => SetValue(SelectionOnlyProperty, value);
//    }

//    public static readonly BindableProperty SelectionOnlyProperty =
//        BindableProperty.Create(
//            nameof(SelectionOnly),
//            typeof(bool),
//            typeof(BranchCardView),
//            true,
//            propertyChanged: OnSelectionOnlyChanged);

//    private static void OnSelectionOnlyChanged(
//        BindableObject bindable,
//        object oldValue,
//        object newValue)
//    {
//        if (bindable is BranchCardView control)
//            control.UpdateBranchSelection();
//    }
//    private void CollectCategoryIds(
//        IEnumerable<CategoryItemModel> categories,
//        ISet<int> ids)
//    {
//        foreach (var category in categories)
//        {
//            ids.Add(category.Id);

//            if (category.Children.Count > 0)
//            {
//                CollectCategoryIds(
//                    category.Children,
//                    ids);
//            }
//        }
//    }

//    #endregion
//}
