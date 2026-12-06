using BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.Models;
using CommunityToolkit.Mvvm.Input;
using System.ComponentModel;

namespace BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.ViewModels;

public partial class RegistrationWizardViewModel
{
    private const int OrganizationPageSize = 20;

    private CancellationTokenSource? _organizationSearchCts;

    #region Search

    private void OnWorkLocationsPropertyChanged(
        object? sender,
        PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(WorkLocationsModel.SearchText))
            ScheduleOrganizationSearch();
    }

    private void ScheduleOrganizationSearch()
    {
        _organizationSearchCts?.Cancel();
        _organizationSearchCts?.Dispose();

        var cts = new CancellationTokenSource();
        WorkLocations.IsSearching = false;
        _organizationSearchCts = cts;

        string searchText = WorkLocations.SearchText?.Trim() ?? string.Empty;

        if (searchText.Length < 2)
        {
            ClearOrganizations();

            WorkLocations.HasSearched = false;
            WorkLocations.HasMoreOrganizations = false;
            WorkLocations.CurrentPage = 0;
            WorkLocations.IsSearching = false;

            return;
        }

        ClearOrganizations();

        WorkLocations.HasSearched = false;
        WorkLocations.HasMoreOrganizations = false;
        WorkLocations.CurrentPage = 0;

        _ = DebouncedSearchAsync(searchText, cts);
    }

    private async Task DebouncedSearchAsync(
        string searchText,
        CancellationTokenSource cts)
    {
        try
        {
            await Task.Delay(400, cts.Token);

            await SearchOrganizationsAsync(
                searchText,
                1,
                cts.Token);
        }
        catch (OperationCanceledException)
        {
            // جستجوی جدید جایگزین جستجوی قبلی شده است.
        }
    }

    private async Task SearchOrganizationsAsync(
        string searchText,
        int page,
        CancellationToken cancellationToken)
    {
        try
        {
            WorkLocations.IsSearching = true;

            var result = await _workLocationService.SearchOrganizationsAsync(
                searchText,
                page,
                OrganizationPageSize,
                cancellationToken);

            cancellationToken.ThrowIfCancellationRequested();

            if (page == 1)
                ClearOrganizations();

            foreach (var organization in result.Items)
            {
                // جلوگیری از اضافه‌شدن سازمان تکراری
                if (WorkLocations.Organizations.Any(
                    x => x.Id == organization.Id))
                    continue;

                organization.IsSelected =
                    WorkLocations.SelectedOrganizations.Any(
                        x => x.Id == organization.Id);

                SubscribeOrganization(organization);

                WorkLocations.Organizations.Add(organization);
            }

            WorkLocations.CurrentPage = result.Page;
            WorkLocations.HasMoreOrganizations = result.HasMore;
            WorkLocations.HasSearched = true;
        }
        catch (OperationCanceledException)
        {
            // نتیجه جستجوی لغوشده نباید اعمال شود.
        }
        catch (Exception)
        {
            ValidationMessage = "دریافت فهرست سازمان‌ها با خطا مواجه شد.";
        }
        finally
        {
            if (!cancellationToken.IsCancellationRequested)
                WorkLocations.IsSearching = false;
        }
    }

    [RelayCommand]
    private async Task LoadMoreOrganizationsAsync()
    {
        if (WorkLocations.IsSearching ||
            !WorkLocations.HasMoreOrganizations)
            return;

        string searchText = WorkLocations.SearchText?.Trim() ?? string.Empty;

        if (searchText.Length < 2)
            return;

        var cts = _organizationSearchCts;

        if (cts is null || cts.IsCancellationRequested)
            return;

        await SearchOrganizationsAsync(
            searchText,
            WorkLocations.CurrentPage + 1,
            cts.Token);
    }

    private void ClearOrganizations()
    {
        foreach (var organization in WorkLocations.Organizations)
        {
            bool isSelectedOrganization =
                WorkLocations.SelectedOrganizations.Any(
                    x => ReferenceEquals(x, organization));

            if (!isSelectedOrganization)
                UnsubscribeOrganization(organization);
        }

        WorkLocations.Organizations.Clear();
    }

    #endregion

    #region Organization Expansion

    private void SubscribeOrganization(OrganizationItemModel organization)
    {
        organization.PropertyChanged -= OnOrganizationPropertyChanged;
        organization.PropertyChanged += OnOrganizationPropertyChanged;
    }

    private void UnsubscribeOrganization(OrganizationItemModel organization)
    {
        organization.PropertyChanged -= OnOrganizationPropertyChanged;
    }

    private async void OnOrganizationPropertyChanged(
        object? sender,
        PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(OrganizationItemModel.IsExpanded))
            return;

        if (sender is not OrganizationItemModel organization)
            return;

        if (!organization.IsExpanded)
            return;

        // در هر لحظه فقط یک سازمان باز باشد.
        foreach (var item in WorkLocations.SelectedOrganizations)
        {
            if (item.Id != organization.Id)
                item.IsExpanded = false;
        }

        WorkLocations.ExpandedOrganization = organization;

        // اگر قبلاً شعب بارگذاری شده‌اند، از Cache استفاده کن.
        if (organization.AreBranchesLoaded ||
            organization.IsLoadingBranches)
            return;

        await LoadOrganizationBranchesAsync(organization);
    }

    private async Task LoadOrganizationBranchesAsync(
        OrganizationItemModel organization)
    {
        try
        {
            organization.IsLoadingBranches = true;

            var branches = await _workLocationService.GetBranchesAsync(
                organization.Id);

            organization.Branches.Clear();

            foreach (var branch in branches)
            {
                var existingBranch = WorkLocations.SelectedBranches
                    .FirstOrDefault(x =>
                        x.Id == branch.Id &&
                        x.OrganizationId == branch.OrganizationId);

                if (existingBranch is not null)
                {
                    organization.Branches.Add(existingBranch);
                    continue;
                }

                SubscribeBranch(branch);
                organization.Branches.Add(branch);
            }

            organization.AreBranchesLoaded = true;
        }
        catch (Exception)
        {
            organization.AreBranchesLoaded = false;
            ValidationMessage = "دریافت شعب این سازمان با خطا مواجه شد.";
        }
        finally
        {
            organization.IsLoadingBranches = false;
        }
    }
    #endregion

    #region Branch Selection

    private void SubscribeBranch(BranchItemModel branch)
    {
        branch.PropertyChanged -= OnBranchPropertyChanged;
        branch.PropertyChanged += OnBranchPropertyChanged;
    }

    private async void OnBranchPropertyChanged(
        object? sender,
        PropertyChangedEventArgs e)
    {
        if (sender is not BranchItemModel branch)
            return;

        if (e.PropertyName == nameof(BranchItemModel.IsSelected))
        {
            SyncSelectedBranch(branch);
            return;
        }

        if (e.PropertyName == nameof(BranchItemModel.IsExpanded))
        {
            if (branch.IsExpanded &&
                branch.IsSelected &&
                !branch.AreServicesLoaded &&
                !branch.IsLoadingServices)
            {
                await LoadBranchServicesAsync(branch);
            }
        }
    }
    private async Task LoadBranchServicesAsync(
    BranchItemModel branch)
    {
        try
        {
            branch.IsLoadingServices = true;

            var response =
                await _branchServiceApiService.GetServicesByBranchAsync(
                    branch.Id);

            if (!response.IsSuccess || response.Payload is null)
            {
                ValidationMessage =
                    response.Message ?? "دریافت خدمات شعبه با خطا مواجه شد.";

                return;
            }

            branch.AvailableServices.Clear();

            foreach (var item in response.Payload.Items)
            {
                var service = new BranchServiceItemModel
                {
                    Id = item.Id,
                    BranchId = item.BranchId,
                    ServiceTitle = item.ServiceTitle,
                    Price = item.Price,
                    Duration = item.Duration,
                    Description = item.Description,

                    IsSelected =
                        branch.ServiceSelection.SelectedBranchServiceIds
                            .Contains(item.Id)
                };

                branch.AvailableServices.Add(service);
            }

            branch.AreServicesLoaded = true;
        }
        catch (Exception ex)
        {
            ValidationMessage =
                $"خطا در دریافت خدمات شعبه: {ex.Message}";
        }
        finally
        {
            branch.IsLoadingServices = false;
        }
    }
    private void SyncSelectedBranch(BranchItemModel branch)
    {
        var selected = WorkLocations.SelectedBranches.FirstOrDefault(
            x => x.Id == branch.Id &&
                 x.OrganizationId == branch.OrganizationId);

        if (branch.IsSelected && selected is null)
        {
            WorkLocations.SelectedBranches.Add(branch);
        }
        else if (!branch.IsSelected && selected is not null)
        {
            WorkLocations.SelectedBranches.Remove(selected);
        }
    }

    private void UnsubscribeBranch(BranchItemModel branch)
    {
        branch.PropertyChanged -= OnBranchPropertyChanged;
    }
    [RelayCommand]
    private void AddOrganization(OrganizationItemModel organization)
    {
        if (WorkLocations.SelectedOrganizations.Any(x => x.Id == organization.Id))
            return;

        organization.IsSelected = true;
        organization.IsExpanded = false;

        SubscribeOrganization(organization);

        WorkLocations.SelectedOrganizations.Add(organization);
    }

    [RelayCommand]
    private void RemoveOrganization(OrganizationItemModel organization)
    {
        var selectedOrganization = WorkLocations.SelectedOrganizations
            .FirstOrDefault(x => x.Id == organization.Id);

        if (selectedOrganization is null)
            return;

        foreach (var branch in selectedOrganization.Branches.ToList())
        {
            branch.IsSelected = false;
            branch.IsExpanded = false;
            UnsubscribeBranch(branch);
        }

        selectedOrganization.IsSelected = false;
        selectedOrganization.IsExpanded = false;

        UnsubscribeOrganization(selectedOrganization);

        WorkLocations.SelectedOrganizations.Remove(selectedOrganization);
    }
    #endregion
}
