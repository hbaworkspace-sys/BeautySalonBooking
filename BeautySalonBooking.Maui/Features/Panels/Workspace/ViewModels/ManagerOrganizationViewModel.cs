using CommunityToolkit.Mvvm.ComponentModel;
using BeautySalonBooking.Maui.Features.Panels.Workspace.Models.Manager;
using BeautySalonBooking.Maui.Features.Panels.Workspace.Services;

namespace BeautySalonBooking.Maui.Features.Panels.Workspace.ViewModels;

public partial class ManagerOrganizationViewModel : ObservableObject
{
    private readonly IDashboardService _service;

    [ObservableProperty]
    private ManagerOrganizationModel? organization;

    [ObservableProperty]
    private bool isLoading;

    [ObservableProperty]
    private string? errorMessage;

    public ManagerOrganizationViewModel(IDashboardService service)
        => _service = service;

    public async Task LoadAsync(CancellationToken cancellationToken = default)
    {
        if (IsLoading) return;

        try
        {
            IsLoading = true;
            ErrorMessage = null;

            var organization = await _service
                .GetManagerOrganizationAsync(cancellationToken);

            cancellationToken.ThrowIfCancellationRequested();

            Organization = organization;
        }
        catch (OperationCanceledException) { throw; }
        catch (Exception)
        {
            ErrorMessage = "دریافت اطلاعات سازمان با خطا مواجه شد.";
        }
        finally { IsLoading = false; }
    }
}
