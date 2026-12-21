
using BeautySalonBooking.Maui.Features.Panels.Workspace.Models.Manager;
using BeautySalonBooking.Maui.Features.Panels.Workspace.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.ObjectModel;
using System.Threading;
using System.Threading.Tasks;

namespace BeautySalonBooking.Maui.Features.Panels.Workspace.ViewModels;

public partial class ManagerCustomersViewModel : ObservableObject
{
    private readonly IDashboardService _service;

    public ObservableCollection<ManagerCustomerModel> Customers { get; } = [];

    [ObservableProperty] private bool isLoading;
    [ObservableProperty] private string? errorMessage;

    public ManagerCustomersViewModel(IDashboardService service) => _service = service;

    public async Task LoadAsync(CancellationToken cancellationToken = default)
    {
        if (IsLoading) return;

        try
        {
            IsLoading = true;
            ErrorMessage = null;

            var result = await _service.GetManagerCustomersAsync(cancellationToken);

            cancellationToken.ThrowIfCancellationRequested();

            Customers.Clear();

            foreach (var item in result)
                Customers.Add(item);
        }
        catch (OperationCanceledException) { throw; }
        catch (Exception)
        {
            ErrorMessage = "دریافت مشتریان با خطا مواجه شد.";
        }
        finally { IsLoading = false; }
    }
}
