
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using BeautySalonBooking.Maui.Features.Panels.Workspace.Models.Manager;
using BeautySalonBooking.Maui.Features.Panels.Workspace.Services;

namespace BeautySalonBooking.Maui.Features.Panels.Workspace.ViewModels;

public partial class ManagerReportsViewModel : ObservableObject
{
    private readonly IDashboardService _service;

    public ObservableCollection<ManagerReportModel> Reports { get; } = [];

    [ObservableProperty] private bool isLoading;
    [ObservableProperty] private string? errorMessage;

    public ManagerReportsViewModel(IDashboardService service) => _service = service;

    public async Task LoadAsync(CancellationToken cancellationToken = default)
    {
        if (IsLoading) return;

        try
        {
            IsLoading = true;
            ErrorMessage = null;

            var result = await _service.GetManagerReportsAsync(cancellationToken);

            cancellationToken.ThrowIfCancellationRequested();

            Reports.Clear();

            foreach (var item in result)
                Reports.Add(item);
        }
        catch (OperationCanceledException) { throw; }
        catch (Exception)
        {
            ErrorMessage = "دریافت گزارش‌ها با خطا مواجه شد.";
        }
        finally { IsLoading = false; }
    }
}
