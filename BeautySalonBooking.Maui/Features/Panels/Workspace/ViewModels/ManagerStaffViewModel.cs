
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using BeautySalonBooking.Maui.Features.Panels.Workspace.Models.Manager;
using BeautySalonBooking.Maui.Features.Panels.Workspace.Services;

namespace BeautySalonBooking.Maui.Features.Panels.Workspace.ViewModels;

public partial class ManagerStaffViewModel : ObservableObject
{
    private readonly IDashboardService _service;

    public ObservableCollection<ManagerStaffModel> Staff { get; } = [];

    [ObservableProperty] private bool isLoading;
    [ObservableProperty] private string? errorMessage;

    public ManagerStaffViewModel(IDashboardService service) => _service = service;

    public async Task LoadAsync(CancellationToken cancellationToken = default)
    {
        if (IsLoading) return;

        try
        {
            IsLoading = true;
            ErrorMessage = null;
            var result = await _service.GetManagerStaffAsync(cancellationToken);

            cancellationToken.ThrowIfCancellationRequested();

            Staff.Clear();
            foreach (var item in result) Staff.Add(item);
        }
        catch (OperationCanceledException) { throw; }
        catch (Exception)
        {
            ErrorMessage = "دریافت فهرست پرسنل با خطا مواجه شد.";
        }
        finally { IsLoading = false; }
    }
}
