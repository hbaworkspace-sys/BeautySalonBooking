using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using BeautySalonBooking.Maui.Features.Panels.Workspace.Models.Manager;
using BeautySalonBooking.Maui.Features.Panels.Workspace.Services;

namespace BeautySalonBooking.Maui.Features.Panels.Workspace.ViewModels;

public partial class ManagerServicesViewModel : ObservableObject
{
    private readonly IDashboardService _service;

    public ObservableCollection<ManagerServiceModel> Services { get; } = [];

    [ObservableProperty] private bool isLoading;
    [ObservableProperty] private string? errorMessage;

    public ManagerServicesViewModel(IDashboardService service) => _service = service;

    public async Task LoadAsync(CancellationToken cancellationToken = default)
    {
        if (IsLoading) return;

        try
        {
            IsLoading = true;
            ErrorMessage = null;
            var result = await _service.GetManagerServicesAsync(cancellationToken);

            cancellationToken.ThrowIfCancellationRequested();

            Services.Clear();
            foreach (var item in result) Services.Add(item);
        }
        catch (OperationCanceledException) { throw; }
        catch (Exception)
        {
            ErrorMessage = "دریافت خدمات با خطا مواجه شد.";
        }
        finally { IsLoading = false; }
    }
}
