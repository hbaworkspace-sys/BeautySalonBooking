using BeautySalonBooking.Maui.Common.Interfaces;
using BeautySalonBooking.Maui.Features.Main.Models;
using BeautySalonBooking.Maui.Features.Panels.Models;
using BeautySalonBooking.Maui.Features.Panels.Workspace.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace BeautySalonBooking.Maui.Features.Panels.RoleSelection.ViewModels;

public partial class RoleSelectionViewModel : ObservableObject
{
    private readonly ActiveRoleService _activeRoleService;
    private readonly INavigationService _navigationService;
    private readonly IDialogService _dialogService;

    public ObservableCollection<PanelRole> Roles { get; } = [];

    [ObservableProperty]
    private bool isBusy;

    public RoleSelectionViewModel(
        ActiveRoleService activeRoleService,
        INavigationService navigationService,
        IDialogService dialogService)
    {
        _activeRoleService = activeRoleService;
        _navigationService = navigationService;
        _dialogService = dialogService;

        foreach (var role in _activeRoleService.AvailableRoles)
            Roles.Add(role);
    }

    [RelayCommand]
    private async Task SelectRoleAsync(PanelRole? role)
    {
        if (role is null || IsBusy)
            return;

        // جلوگیری از ورود نقش‌هایی که Workspace ندارند
        if (!role.IsCustomer && !role.IsWorkspaceSupported)
        {
            await _dialogService.ShowInfoAsync(
                "پنل در دست توسعه",
                $"پنل اختصاصی نقش «{role.Title}» هنوز در دسترس نیست.");

            return;
        }

        try
        {
            IsBusy = true;

            await _activeRoleService.ActivateRoleAsync(role);

            if (role.IsCustomer)
            {
                await _navigationService.GoToMainAsync(
                    MainTab.Dashboard);

                return;
            }

            await _navigationService.GoToPanelWorkspaceAsync(role.Code);
        }
        catch (Exception ex)
        {
            await _dialogService.ShowErrorAsync(ex.Message);
        }
        finally
        {
            IsBusy = false;
        }
    }
}