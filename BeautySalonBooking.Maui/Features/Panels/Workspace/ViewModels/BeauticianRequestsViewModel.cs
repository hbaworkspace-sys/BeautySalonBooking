
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using BeautySalonBooking.Maui.Features.Panels.Workspace.Models.Beautician;
using BeautySalonBooking.Maui.Features.Panels.Workspace.Services;

namespace BeautySalonBooking.Maui.Features.Panels.Workspace.ViewModels;

public partial class BeauticianRequestsViewModel : ObservableObject
{
    private readonly IDashboardService _dashboardService;

    public ObservableCollection<BeauticianJoinRequestModel> Requests { get; }
        = [];

    [ObservableProperty]
    private bool isLoading;

    [ObservableProperty]
    private string? errorMessage;

    public BeauticianRequestsViewModel(
        IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    public async Task LoadAsync(
        CancellationToken cancellationToken = default)
    {
        if (IsLoading)
            return;

        try
        {
            IsLoading = true;
            ErrorMessage = null;

            var requests =
                await _dashboardService.GetBeauticianRequestsAsync(
                    cancellationToken);

            cancellationToken.ThrowIfCancellationRequested();

            Requests.Clear();

            foreach (var request in requests)
                Requests.Add(request);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            ErrorMessage = "دریافت درخواست‌های همکاری با خطا مواجه شد.";
        }
        finally
        {
            IsLoading = false;
        }
    }
}
