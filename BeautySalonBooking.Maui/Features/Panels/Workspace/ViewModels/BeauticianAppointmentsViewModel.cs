using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using BeautySalonBooking.Maui.Features.Panels.Workspace.Models.Common;
using BeautySalonBooking.Maui.Features.Panels.Workspace.Services;

namespace BeautySalonBooking.Maui.Features.Panels.Workspace.ViewModels;

public partial class BeauticianAppointmentsViewModel : ObservableObject
{
    private readonly IDashboardService _dashboardService;

    public ObservableCollection<DashboardAppointmentModel> Appointments { get; } = [];

    [ObservableProperty]
    private bool isLoading;

    [ObservableProperty]
    private string? errorMessage;

    public BeauticianAppointmentsViewModel(IDashboardService dashboardService)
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
                .GetBeauticianAppointmentsAsync(cancellationToken);

            cancellationToken.ThrowIfCancellationRequested();

            Appointments.Clear();

            foreach (var item in result)
                Appointments.Add(item);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception)
        {
            ErrorMessage = "دریافت نوبت‌ها با خطا مواجه شد.";
        }
        finally
        {
            IsLoading = false;
        }
    }
}
