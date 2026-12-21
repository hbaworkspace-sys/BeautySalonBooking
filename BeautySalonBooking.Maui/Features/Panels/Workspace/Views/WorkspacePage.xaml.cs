using BeautySalonBooking.Maui.Features.Panels.Workspace.Services;
using BeautySalonBooking.Maui.Features.Panels.Workspace.ViewModels;

namespace BeautySalonBooking.Maui.Features.Panels.Workspace.Views;

public partial class WorkspacePage : ContentPage, IQueryAttributable
{
    private readonly WorkspaceViewModel _viewModel;
    private readonly IWorkspaceSectionFactory _sectionFactory;

    private bool _isAppearing;
    private bool _isSubscribed;

    public WorkspacePage(
        WorkspaceViewModel viewModel,
        IWorkspaceSectionFactory sectionFactory)
    {
        InitializeComponent();

        _viewModel = viewModel;
        _sectionFactory = sectionFactory;

        BindingContext = _viewModel;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (!query.TryGetValue("RoleCode", out var value))
            return;

        _viewModel.Initialize(value?.ToString() ?? string.Empty);

        ShowSection(_viewModel.CurrentSectionKey);
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        _isAppearing = true;

        SubscribeToViewModel();

        // همگام‌سازی بخش فعلی هنگام بازگشت به Workspace
        ShowSection(_viewModel.CurrentSectionKey);
    }

    protected override void OnDisappearing()
    {
        _isAppearing = false;

        UnsubscribeFromViewModel();

        base.OnDisappearing();
    }

    private void SubscribeToViewModel()
    {
        if (_isSubscribed)
            return;

        _viewModel.PropertyChanged += ViewModel_PropertyChanged;

        _isSubscribed = true;
    }

    private void UnsubscribeFromViewModel()
    {
        if (!_isSubscribed)
            return;

        _viewModel.PropertyChanged -= ViewModel_PropertyChanged;

        _isSubscribed = false;
    }

    private void ViewModel_PropertyChanged(
        object? sender,
        System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(WorkspaceViewModel.CurrentSectionKey))
            return;

        MainThread.BeginInvokeOnMainThread(() =>
        {
            // جلوگیری از اجرای تغییرات معوق پس از خروج از صفحه
            if (!_isAppearing)
                return;

            ShowSection(_viewModel.CurrentSectionKey);
        });
    }

    private void ShowSection(string sectionKey)
    {
        if (string.IsNullOrWhiteSpace(sectionKey))
            return;

        var section = _sectionFactory.GetOrCreate(
            _viewModel.IsOwner,
            sectionKey);

        // جلوگیری از اتصال مجدد همان View به SectionHost
        if (ReferenceEquals(SectionHost.Content, section))
            return;

        SectionHost.Content = section;
    }
}
