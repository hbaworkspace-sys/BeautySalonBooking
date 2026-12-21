
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using BeautySalonBooking.Maui.Features.Panels.Workspace.Models.Manager;
using BeautySalonBooking.Maui.Features.Panels.Workspace.Services;

namespace BeautySalonBooking.Maui.Features.Panels.Workspace.ViewModels;

public partial class ManagerScheduleViewModel : ObservableObject
{
    private readonly IDashboardService _service;

    public ObservableCollection<ManagerScheduleModel> Schedule { get; } = [];

    [ObservableProperty] private bool isLoading;
    [ObservableProperty] private string? errorMessage;

    public ManagerScheduleViewModel(IDashboardService service) => _service = service;

    public async Task LoadAsync(CancellationToken cancellationToken = default)
    {
        if (IsLoading) return;

        try
        {
            IsLoading = true;
            ErrorMessage = null;
            var result = await _service.GetManagerScheduleAsync(cancellationToken);

            cancellationToken.ThrowIfCancellationRequested();

            Schedule.Clear();
            foreach (var item in result) Schedule.Add(item);
        }
        catch (OperationCanceledException) { throw; }
        catch (Exception)
        {
            ErrorMessage = "دریافت برنامه کاری با خطا مواجه شد.";
        }
        finally { IsLoading = false; }
    }
}
