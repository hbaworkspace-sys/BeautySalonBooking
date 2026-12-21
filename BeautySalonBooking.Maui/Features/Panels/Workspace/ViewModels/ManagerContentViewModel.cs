
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using BeautySalonBooking.Maui.Features.Panels.Workspace.Models.Manager;
using BeautySalonBooking.Maui.Features.Panels.Workspace.Services;

namespace BeautySalonBooking.Maui.Features.Panels.Workspace.ViewModels;

public partial class ManagerContentViewModel : ObservableObject
{
    private readonly IDashboardService _service;

    public ObservableCollection<ManagerContentModel> Contents { get; } = [];

    [ObservableProperty] private bool isLoading;
    [ObservableProperty] private string? errorMessage;

    public ManagerContentViewModel(IDashboardService service) => _service = service;

    public async Task LoadAsync(CancellationToken cancellationToken = default)
    {
        if (IsLoading) return;

        try
        {
            IsLoading = true;
            ErrorMessage = null;

            var result = await _service.GetManagerContentAsync(cancellationToken);

            cancellationToken.ThrowIfCancellationRequested();

            Contents.Clear();

            foreach (var item in result)
                Contents.Add(item);
        }
        catch (OperationCanceledException) { throw; }
        catch (Exception)
        {
            ErrorMessage = "دریافت محتوا با خطا مواجه شد.";
        }
        finally { IsLoading = false; }
    }
}
