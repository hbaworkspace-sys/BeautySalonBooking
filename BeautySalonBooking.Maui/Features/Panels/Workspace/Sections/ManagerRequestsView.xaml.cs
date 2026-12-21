using BeautySalonBooking.Maui.Features.Panels.Workspace.Services;
using BeautySalonBooking.Maui.Features.Panels.Workspace.ViewModels;

namespace BeautySalonBooking.Maui.Features.Panels.Workspace.Sections;

public partial class ManagerRequestsView : ContentView
{
    private readonly ManagerRequestsViewModel _viewModel;

    public ManagerRequestsView(ManagerRequestsViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;
        BindingContext = _viewModel;

        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
    }

    private async void OnLoaded(object? sender, EventArgs e)
    {
        await WorkspaceSectionLoadCoordinator.LoadOnceAsync(
            this,
            _viewModel.LoadAsync,
            () => _viewModel.ErrorMessage is null);
    }

    private void OnUnloaded(object? sender, EventArgs e)
    {
        WorkspaceSectionLoadCoordinator.Cancel(this);
    }

}
