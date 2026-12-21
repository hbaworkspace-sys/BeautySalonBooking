
using System.Collections.ObjectModel;
using BeautySalonBooking.Maui.Features.Panels.Workspace.Models.Beautician;
using BeautySalonBooking.Maui.Features.Panels.Workspace.Models.Common;
using BeautySalonBooking.Maui.Features.Panels.Workspace.Services;
using CommunityToolkit.Mvvm.ComponentModel;

namespace BeautySalonBooking.Maui.Features.Panels.Workspace.ViewModels;

public partial class BeauticianDashboardViewModel : ObservableObject
{
    private readonly IDashboardService _dashboardService;

    public ObservableCollection<DashboardMetricModel> Metrics { get; } = [];
    public ObservableCollection<DashboardAppointmentModel> TodayAppointments { get; } = [];
    public ObservableCollection<BeauticianScheduleModel> TodaySchedule { get; } = [];
    public ObservableCollection<BeauticianScheduleModel> WeeklySchedule { get; } = [];
    public ObservableCollection<BeauticianBranchModel> Branches { get; } = [];

    [ObservableProperty]
    private bool isLoading;

    [ObservableProperty]
    private string? errorMessage;

    public BeauticianDashboardViewModel(IDashboardService dashboardService)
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

            var model = await _dashboardService.GetBeauticianDashboardAsync(
                cancellationToken);

            ReplaceItems(Metrics, model.Metrics);
            ReplaceItems(TodayAppointments, model.TodayAppointments);
            ReplaceItems(TodaySchedule, model.TodaySchedule);
            ReplaceItems(WeeklySchedule, model.WeeklySchedule);
            ReplaceItems(Branches, model.Branches);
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
