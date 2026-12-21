using System.Collections.ObjectModel;
using BeautySalonBooking.Maui.Features.Panels.Workspace.Models.Common;
using BeautySalonBooking.Maui.Features.Panels.Workspace.Models.Manager;
using BeautySalonBooking.Maui.Features.Panels.Workspace.Services;
using CommunityToolkit.Mvvm.ComponentModel;

namespace BeautySalonBooking.Maui.Features.Panels.Workspace.ViewModels;

public partial class ManagerDashboardViewModel : ObservableObject
{
    private readonly IDashboardService _dashboardService;

    public ObservableCollection<DashboardMetricModel> Metrics { get; } = [];
    public ObservableCollection<ManagerBranchSummaryModel> Branches { get; } = [];
    public ObservableCollection<ManagerJoinRequestModel> PendingJoinRequests { get; } = [];
    public ObservableCollection<DashboardAppointmentModel> TodayAppointments { get; } = [];

    [ObservableProperty]
    private bool isLoading;

    [ObservableProperty]
    private string? errorMessage;

    public ManagerDashboardViewModel(IDashboardService dashboardService)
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

            var model = await _dashboardService.GetManagerDashboardAsync(
                cancellationToken);

            cancellationToken.ThrowIfCancellationRequested();

            ReplaceItems(Metrics, model.Metrics);
            ReplaceItems(Branches, model.Branches);
            ReplaceItems(PendingJoinRequests, model.PendingJoinRequests);
            ReplaceItems(TodayAppointments, model.TodayAppointments);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch
        {
            ErrorMessage = "دریافت اطلاعات داشبورد با خطا مواجه شد.";
        }
        finally
        {
            IsLoading = false;
        }
    }

    private static void ReplaceItems<T>(
        ObservableCollection<T> target,
        IEnumerable<T> source)
    {
        target.Clear();

        foreach (var item in source)
            target.Add(item);
    }
}
