
using BeautySalonBooking.Maui.Features.Panels.Workspace.Services;
using BeautySalonBooking.Maui.Features.Panels.Workspace.ViewModels;

namespace BeautySalonBooking.Maui.Features.Panels.Workspace.Sections;

public partial class NotificationsView : ContentView
{
    private readonly ManagerNotificationsViewModel _viewModel;

    public NotificationsView(ManagerNotificationsViewModel viewModel)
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
