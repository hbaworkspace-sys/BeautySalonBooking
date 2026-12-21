using CommunityToolkit.Mvvm.ComponentModel;

namespace BeautySalonBooking.Maui.Features.Panels.Workspace.ViewModels;

public partial class SettingsViewModel : ObservableObject
{
    [ObservableProperty] private string roleTitle = "تنظیمات";
    [ObservableProperty] private string description = string.Empty;
    [ObservableProperty] private bool appointmentNotifications = true;
    [ObservableProperty] private bool collaborationNotifications = true;
    [ObservableProperty] private bool systemNotifications = true;
    [ObservableProperty] private bool reminderNotifications = true;

    public void Initialize(bool isOwner)
    {
        RoleTitle = isOwner ? "تنظیمات مدیریت مجموعه" : "تنظیمات متخصص";
        Description = isOwner
            ? "مدیریت اعلان‌ها و ترجیحات پنل مجموعه"
            : "مدیریت اعلان‌ها و ترجیحات پنل تخصصی";
    }
}
