
using BeautySalonBooking.Maui.Common.Models;
using BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.Models;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Windows.Input;

namespace BeautySalonBooking.Maui.Components.Card;

public partial class OrganizationCardView_2 : ContentView
{
    public OrganizationCardView_2()
    {
        InitializeComponent();

        UpdateOrganization();
        UpdateAvailableCategories();
    }

    #region Bindable Properties

    public OrganizationItemModel? Organization
    {
        get => (OrganizationItemModel?)GetValue(OrganizationProperty);
        set => SetValue(OrganizationProperty, value);
    }

    public static readonly BindableProperty OrganizationProperty =
        BindableProperty.Create(
            nameof(Organization),
            typeof(OrganizationItemModel),
            typeof(OrganizationCardView_2),
            default(OrganizationItemModel),
            propertyChanged: OnOrganizationChanged);

    public ICommand? RemoveOrganizationCommand
    {
        get => (ICommand?)GetValue(RemoveOrganizationCommandProperty);
        set => SetValue(RemoveOrganizationCommandProperty, value);
    }

    public static readonly BindableProperty RemoveOrganizationCommandProperty =
        BindableProperty.Create(
            nameof(RemoveOrganizationCommand),
            typeof(ICommand),
            typeof(OrganizationCardView_2));
    private static void OnOrganizationChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        if (bindable is OrganizationCardView_2 control)
        {
            control.UpdateOrganization(
                oldValue as OrganizationItemModel);
        }
    }


    public ObservableCollection<CategoryItemModel> AvailableCategories
    {
        get => (ObservableCollection<CategoryItemModel>)GetValue(AvailableCategoriesProperty);
        set => SetValue(AvailableCategoriesProperty, value);
    }

    public static readonly BindableProperty AvailableCategoriesProperty =
        BindableProperty.Create(
            nameof(AvailableCategories),
            typeof(ObservableCollection<CategoryItemModel>),
            typeof(OrganizationCardView_2),
            defaultValueCreator: _ => new ObservableCollection<CategoryItemModel>(),
            propertyChanged: OnAvailableCategoriesChanged);

    private static void OnAvailableCategoriesChanged(
        BindableObject bindable,
        object oldValue,
        object newValue)
    {
        if (bindable is OrganizationCardView_2 control)
            control.UpdateAvailableCategories();
    }

    #endregion

    #region Organization

    private void UpdateOrganization(
        OrganizationItemModel? oldOrganization = null)
    {
        if (oldOrganization is not null)
        {
            oldOrganization.PropertyChanged -=
                OnOrganizationPropertyChanged;

            oldOrganization.Branches.CollectionChanged -=
                OnBranchesCollectionChanged;
        }

        if (Organization is not null)
        {
            Organization.PropertyChanged +=
                OnOrganizationPropertyChanged;

            Organization.Branches.CollectionChanged +=
                OnBranchesCollectionChanged;
        }

        UpdateOrganizationInformation();
        UpdateBranches();
        UpdateBranchesState();
    }


    private void OnOrganizationPropertyChanged(
        object? sender,
        PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(OrganizationItemModel.Title) ||
            e.PropertyName == nameof(OrganizationItemModel.Address) ||
            e.PropertyName == nameof(OrganizationItemModel.Description) ||
            e.PropertyName == nameof(OrganizationItemModel.Logo))
        {
            MainThread.BeginInvokeOnMainThread(
                UpdateOrganizationInformation);
        }

        if (e.PropertyName == nameof(OrganizationItemModel.IsExpanded) ||
            e.PropertyName == nameof(OrganizationItemModel.IsLoadingBranches) ||
            e.PropertyName == nameof(OrganizationItemModel.AreBranchesLoaded))
        {
            MainThread.BeginInvokeOnMainThread(
                UpdateBranchesState);
        }
    }

    private void OnOrganizationHeaderTapped(
        object? sender,
        TappedEventArgs e)
    {
        if (Organization is null)
            return;

        Organization.IsExpanded = !Organization.IsExpanded;
    }

    private void UpdateBranchesState()
    {
        if (Organization is null)
            return;

        bool isExpanded = Organization.IsExpanded;
        bool isLoading = Organization.IsLoadingBranches;
        bool areLoaded = Organization.AreBranchesLoaded;
        int branchCount = Organization.Branches.Count;

        BranchesSection.IsVisible = isExpanded;

        BranchesLoadingLayout.IsVisible =
            isExpanded && isLoading;

        BranchesLoadingIndicator.IsRunning =
            isExpanded && isLoading;

        BranchesLayout.IsVisible =
            isExpanded && areLoaded && !isLoading && branchCount > 0;

        EmptyBranchesLabel.IsVisible =
            isExpanded && areLoaded && !isLoading && branchCount == 0;

        ExpandIndicator.Text = isExpanded
            ? "بستن شعب  ⌃"
            : "مشاهده شعب  ⌄";

        BranchCountLabel.Text = $"{branchCount} شعبه";
    }

    private void UpdateOrganizationInformation()
    {
        OrganizationTitleLabel.Text =
            Organization?.Title ?? string.Empty;

        OrganizationAddressLabel.Text =
            string.IsNullOrWhiteSpace(Organization?.Address)
                ? "آدرس ثبت نشده است."
                : Organization.Address;

        OrganizationDescriptionLabel.Text =
            Organization?.Description ?? string.Empty;

        OrganizationDescriptionLabel.IsVisible =
            !string.IsNullOrWhiteSpace(Organization?.Description);

        UpdateOrganizationLogo();
        UpdateBranchCount();
    }

    private void UpdateOrganizationLogo()
    {
        string? logo = Organization?.Logo;

        if (string.IsNullOrWhiteSpace(logo))
        {
            OrganizationLogoImage.Source = null;
            OrganizationLogoImage.IsVisible = false;
            OrganizationLogoFallbackLabel.IsVisible = true;
            return;
        }

        if (Uri.TryCreate(
                logo,
                UriKind.Absolute,
                out Uri? uri) &&
            (uri.Scheme == Uri.UriSchemeHttp ||
             uri.Scheme == Uri.UriSchemeHttps))
        {
            OrganizationLogoImage.Source =
                ImageSource.FromUri(uri);
        }
        else
        {
            OrganizationLogoImage.Source =
                ImageSource.FromFile(logo);
        }

        OrganizationLogoImage.IsVisible = true;
        OrganizationLogoFallbackLabel.IsVisible = false;
    }

    #endregion

    #region Branches

    private void OnBranchesCollectionChanged(
        object? sender,
        NotifyCollectionChangedEventArgs e)
    {
        MainThread.BeginInvokeOnMainThread(
            UpdateBranches);
    }

    private void UpdateBranches()
    {
        BindableLayout.SetItemsSource(
                BranchesLayout,
                Organization?.Branches);

        UpdateBranchCount();
        UpdateBranchesState();
    }

    private void UpdateBranchCount()
    {
        int count = Organization?.Branches.Count ?? 0;

        BranchCountLabel.Text = $"{count} شعبه";
    }


    #endregion

    #region Available Categories

    private void UpdateAvailableCategories()
    {
        // Re-assigning the ItemsSource recreates the branch
        // item bindings with the latest AvailableCategories.
        BindableLayout.SetItemsSource(
            BranchesLayout,
            Organization?.Branches);
    }

    #endregion
}
