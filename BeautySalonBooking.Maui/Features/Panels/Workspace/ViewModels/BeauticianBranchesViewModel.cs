using System.Collections.ObjectModel;
using BeautySalonBooking.Maui.Features.Panels.Workspace.Models.Beautician;
using BeautySalonBooking.Maui.Features.Panels.Workspace.Services;
using CommunityToolkit.Mvvm.ComponentModel;

namespace BeautySalonBooking.Maui.Features.Panels.Workspace.ViewModels;

public partial class BeauticianBranchesViewModel : ObservableObject
{
    private readonly IDashboardService _dashboardService;

    public ObservableCollection<BeauticianBranchModel> Branches { get; } = [];

    [ObservableProperty]
    private bool isLoading;

    [ObservableProperty]
    private string? errorMessage;

    public BeauticianBranchesViewModel(IDashboardService dashboardService)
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

            Branches.Clear();

            foreach (var branch in result.Branches)
                Branches.Add(branch);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch
        {
            ErrorMessage = "دریافت اطلاعات شعب محل فعالیت با خطا مواجه شد.";
        }
        finally
        {
            IsLoading = false;
        }
    }
}
