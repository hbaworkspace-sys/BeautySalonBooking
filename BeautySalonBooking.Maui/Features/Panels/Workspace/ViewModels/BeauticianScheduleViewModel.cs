using System.Collections.ObjectModel;
using BeautySalonBooking.Maui.Features.Panels.Workspace.Models.Beautician;
using BeautySalonBooking.Maui.Features.Panels.Workspace.Services;
using CommunityToolkit.Mvvm.ComponentModel;

namespace BeautySalonBooking.Maui.Features.Panels.Workspace.ViewModels;

public partial class BeauticianScheduleViewModel : ObservableObject
{
    private readonly IDashboardService _dashboardService;

    public ObservableCollection<BeauticianScheduleModel> TodaySchedule { get; } = [];
    public ObservableCollection<BeauticianScheduleModel> WeeklySchedule { get; } = [];

    [ObservableProperty]
    private bool isLoading;

    [ObservableProperty]
    private string? errorMessage;

    public BeauticianScheduleViewModel(IDashboardService dashboardService)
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

            var result = await _dashboardService.GetBeauticianDashboardAsync(
                cancellationToken);

            cancellationToken.ThrowIfCancellationRequested();

            TodaySchedule.Clear();
            WeeklySchedule.Clear();

            foreach (var item in result.TodaySchedule)
                TodaySchedule.Add(item);

            foreach (var item in result.WeeklySchedule)
                WeeklySchedule.Add(item);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch
        {
            ErrorMessage = "دریافت برنامه کاری با خطا مواجه شد.";
        }
        finally
        {
            IsLoading = false;
        }
    }
}
