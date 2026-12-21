
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using BeautySalonBooking.Maui.Features.Panels.Workspace.Models.Manager;
using BeautySalonBooking.Maui.Features.Panels.Workspace.Services;

namespace BeautySalonBooking.Maui.Features.Panels.Workspace.ViewModels;

public partial class ManagerNotificationsViewModel : ObservableObject
{
    private readonly IDashboardService _service;

    public ObservableCollection<ManagerNotificationModel> Notifications { get; } = [];

    [ObservableProperty] private bool isLoading;
    [ObservableProperty] private string? errorMessage;

    public ManagerNotificationsViewModel(IDashboardService service) => _service = service;

    public async Task LoadAsync(CancellationToken cancellationToken = default)
    {
        if (IsLoading) return;

        try
        {
            IsLoading = true;
            ErrorMessage = null;

            var result = await _service.GetManagerNotificationsAsync(cancellationToken);

            cancellationToken.ThrowIfCancellationRequested();

            Notifications.Clear();

            foreach (var item in result)
                Notifications.Add(item);
        }
        catch (OperationCanceledException) { throw; }
        catch (Exception)
        {
            ErrorMessage = "دریافت اعلان‌ها با خطا مواجه شد.";
        }
        finally { IsLoading = false; }
    }
}
