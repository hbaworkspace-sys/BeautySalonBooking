
using System.Collections.ObjectModel;
using BeautySalonBooking.Maui.Features.Panels.Workspace.Models.Manager;
using BeautySalonBooking.Maui.Features.Panels.Workspace.Services;
using CommunityToolkit.Mvvm.ComponentModel;

namespace BeautySalonBooking.Maui.Features.Panels.Workspace.ViewModels;

public partial class ManagerRequestsViewModel : ObservableObject
{
    private readonly IDashboardService _dashboardService;

    public ObservableCollection<ManagerJoinRequestModel> Requests { get; } = [];

    [ObservableProperty]
    private bool isLoading;

    [ObservableProperty]
    private string? errorMessage;

    public ManagerRequestsViewModel(IDashboardService dashboardService)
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

            var result = await _dashboardService.GetManagerDashboardAsync(
                cancellationToken);

            cancellationToken.ThrowIfCancellationRequested();

            Requests.Clear();

            foreach (var request in result.PendingJoinRequests)
                Requests.Add(request);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch
        {
            ErrorMessage = "دریافت درخواست‌های همکاری با خطا مواجه شد.";
        }
        finally
        {
            IsLoading = false;
        }
    }
}
