using System.Collections.ObjectModel;
using BeautySalonBooking.Maui.Common.Interfaces;
using BeautySalonBooking.Maui.Features.Panels.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BeautySalonBooking.Maui.Features.Panels.Workspace.ViewModels;

public partial class WorkspaceViewModel : ObservableObject
{
    private readonly INavigationService _navigationService;

    public ObservableCollection<PanelMenuItem> MenuItems { get; } = [];

    [ObservableProperty]
    private string roleCode = string.Empty;

    [ObservableProperty]
    private string roleTitle = string.Empty;

    [ObservableProperty]
    private string currentSectionKey = "overview";

    [ObservableProperty]
    private string pageTitle = "داشبورد";

    [ObservableProperty]
    private string pageSubtitle = string.Empty;

    [ObservableProperty]
    private bool isOwner;

    public WorkspaceViewModel(INavigationService navigationService)
    {
        _navigationService = navigationService;
    }

    public void Initialize(string selectedRoleCode)
    {
        if (!PanelRoleCodes.IsWorkspaceSupported(selectedRoleCode))
        {
            throw new NotSupportedException(
                $"برای نقش '{selectedRoleCode}' هنوز Workspace اختصاصی تعریف نشده است.");
        }

        RoleCode = selectedRoleCode;

        IsOwner = PanelRoleCodes.IsOrganizationManager(selectedRoleCode);

        RoleTitle = IsOwner
            ? "مدیریت مجموعه"
            : "پنل ارائه‌دهنده خدمت";

        BuildMenu();

        SelectSection(MenuItems.FirstOrDefault(x => x.Key == "overview"));
    }

    private void BuildMenu()
    {
        MenuItems.Clear();

        var items = IsOwner
            ? new Dictionary<string, string>
            {
                ["overview"] = "داشبورد",
                ["branches"] = "شعب",
                ["requests"] = "درخواست همکاری",
                ["services"] = "خدمات",
                ["staff"] = "پرسنل",
                ["schedule"] = "ساعات کاری",
                ["appointments"] = "نوبت‌ها",
                ["organization"] = "اطلاعات سازمان",
                ["content"] = "محتوا و پیشنهادها",
                ["customers"] = "مشتریان",
                ["reports"] = "گزارش‌ها",
                ["notifications"] = "اعلان‌ها",
                ["settings"] = "تنظیمات"
            }
            : new Dictionary<string, string>
            {
                ["overview"] = "داشبورد",
                ["mybranches"] = "شعب من",
                ["availability"] = "برنامه حضور",
                ["appointments"] = "نوبت‌ها",
                ["skills"] = "تخصص‌ها",
                ["profile"] = "پروفایل حرفه‌ای",
                ["collaboration"] = "درخواست همکاری",
                ["notifications"] = "اعلان‌ها",
                ["settings"] = "تنظیمات"
            };

        foreach (var item in items)
        {
            MenuItems.Add(new PanelMenuItem
            {
                Key = item.Key,
                Title = item.Value
            });
        }
    }

    [RelayCommand]
    private void SelectSection(PanelMenuItem? item)
    {
        if (item is null)
            return;

        foreach (var menuItem in MenuItems)
            menuItem.IsSelected = menuItem.Key == item.Key;

        CurrentSectionKey = item.Key;

        PageTitle = item.Title;

        PageSubtitle =
            "اطلاعات نمونه • عملیات این بخش در حال حاضر با داده‌های آزمایشی انجام می‌شود.";
    }

    [RelayCommand]
    private async Task BackToRoleSelectionAsync()
    {
        await _navigationService.GoToRoleSelectionAsync();
    }
}