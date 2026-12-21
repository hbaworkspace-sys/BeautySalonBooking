
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using BeautySalonBooking.Maui.Features.Panels.Workspace.Models.Beautician;
using BeautySalonBooking.Maui.Features.Panels.Workspace.Services;

namespace BeautySalonBooking.Maui.Features.Panels.Workspace.ViewModels;

public partial class BeauticianNotificationsViewModel : ObservableObject
{
    private readonly IDashboardService _dashboardService;

    public ObservableCollection<BeauticianNotificationModel> Notifications { get; } = [];

    [ObservableProperty]
    private bool isLoading;

    [ObservableProperty]
    private string? errorMessage;

    public BeauticianNotificationsViewModel(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    public async Task LoadAsync(CancellationToken cancellationToken = default)
    {
        if (IsLoading)
            return;

        try
        {
            IsLoading = true;
            ErrorMessage = null;

            var result = await _dashboardService
                .GetBeauticianNotificationsAsync(cancellationToken);

            cancellationToken.ThrowIfCancellationRequested();

            Notifications.Clear();

            foreach (var item in result)
                Notifications.Add(item);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception)
        {
            ErrorMessage = "دریافت اعلان‌ها با خطا مواجه شد.";
        }
        finally
        {
            IsLoading = false;
        }
    }
}
