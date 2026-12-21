using BeautySalonBooking.Maui.Features.Panels.Workspace.Models.Beautician;
using BeautySalonBooking.Maui.Features.Panels.Workspace.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.ObjectModel;
using System.Threading;
using System.Threading.Tasks;

namespace BeautySalonBooking.Maui.Features.Panels.Workspace.ViewModels;

public partial class BeauticianSkillsViewModel : ObservableObject
{
    private readonly IDashboardService _dashboardService;

    public ObservableCollection<BeauticianSkillModel> Skills { get; } = [];

    [ObservableProperty]
    private bool isLoading;

    [ObservableProperty]
    private string? errorMessage;

    public BeauticianSkillsViewModel(IDashboardService dashboardService)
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
                .GetBeauticianSkillsAsync(cancellationToken);

            cancellationToken.ThrowIfCancellationRequested();

            Skills.Clear();

            foreach (var item in result)
                Skills.Add(item);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception)
        {
            ErrorMessage = "دریافت مهارت‌ها با خطا مواجه شد.";
        }
        finally
        {
            IsLoading = false;
        }
    }
}
