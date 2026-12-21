
using System.Collections.ObjectModel;

namespace BeautySalonBooking.Maui.Features.Panels.Workspace.ViewModels;

public sealed class DashboardViewModel
{
    public bool IsOwner { get; }
    public bool IsBeautician => !IsOwner;
    public string WelcomeTitle { get; private set; }
    public string WelcomeDescription { get; private set; }

    public string AttendanceTime { get; private set; }
    public string BranchWorkingHours { get; private set; }

    public ObservableCollection<DashboardMetric> Metrics { get; } = [];
    public ObservableCollection<DashboardBranch> Branches { get; } = [];
    public ObservableCollection<DashboardAppointment> Appointments { get; } = [];
    public ObservableCollection<DashboardRequest> Requests { get; } = [];

    public DashboardViewModel(bool isOwner)
    {
        IsOwner = isOwner;

        if (IsOwner)
            LoadOwnerDashboard();
        else
            LoadBeauticianDashboard();
    }

    private void LoadOwnerDashboard()
    {
        WelcomeTitle = "به پنل مدیریت مجموعه خوش آمدید";
        WelcomeDescription = "وضعیت امروز سازمان و عملکرد شعب را در یک نگاه دنبال کنید.";

        Metrics.Add(new("۳", "شعب فعال", "۱ شعبه جدید", "#704D40"));
        Metrics.Add(new("۲۵", "متخصص و پرسنل", "در تمام شعب", "#704F67"));
        Metrics.Add(new("۴۱", "نوبت امروز", "۳۱ نوبت تأیید شده", "#397353"));
        Metrics.Add(new("۷", "در انتظار تأیید", "نیازمند بررسی", "#A16D31"));

        Branches.Add(new("شعبه ونک", "تهران، میدان ونک، خیابان ملاصدرا", "۱۲", "۲۴", true));
        Branches.Add(new("شعبه سعادت‌آباد", "تهران، بلوار دریا", "۸", "۱۷", true));
        Branches.Add(new("شعبه پاسداران", "تهران، بوستان دوم", "۵", "۰", false));

        Appointments.Add(new("آوا رستگار", "نگار محمدی • بالیاژ مو", "شعبه ونک", "۱۰:۰۰", "۲,۸۵۰,۰۰۰ تومان", "تأیید شده"));
        Appointments.Add(new("مهسا نادری", "سارا کریمی • ترمیم ژلیش", "شعبه ونک", "۱۱:۳۰", "۶۵۰,۰۰۰ تومان", "در انتظار تأیید"));
        Appointments.Add(new("ترانه شریفی", "مریم احمدی • فیشیال تخصصی", "شعبه سعادت‌آباد", "۱۳:۰۰", "۱,۲۰۰,۰۰۰ تومان", "تأیید شده"));

        Requests.Add(new("پریسا قاسمی", "متخصص رنگ و مش", "۶ سال سابقه", "شعبه ونک"));
        Requests.Add(new("آتنا یوسفی", "متخصص ناخن", "۴ سال سابقه", "شعبه ونک"));
        Requests.Add(new("شیما نیک‌روش", "متخصص پوست", "۸ سال سابقه", "شعبه سعادت‌آباد"));
    }


    private void LoadBeauticianDashboard()
    {
        WelcomeTitle = "روز خوبی داشته باشید، هستی";
        WelcomeDescription = "برنامه کاری، نوبت‌ها و فعالیت حرفه‌ای خود را از این قسمت دنبال کنید.";

        AttendanceTime = "۰۹:۰۰ تا ۱۵:۰۰";
        BranchWorkingHours = "۰۹:۰۰ تا ۲۰:۰۰";

        Metrics.Add(new("۳", "نوبت امروز", "۲ نوبت تأیید شده", "#704D40"));
        Metrics.Add(new("۲", "در انتظار پاسخ", "نیازمند اقدام", "#A16D31"));
        Metrics.Add(new("۲", "شعب محل فعالیت", "ونک و سعادت‌آباد", "#704F67"));
        Metrics.Add(new("۲۴", "ساعت این هفته", "برنامه ثبت‌شده", "#397353"));

        Branches.Add(new("شعبه ونک", "تهران، میدان ونک", "۱۲", "۲۴", true));
        Branches.Add(new("شعبه سعادت‌آباد", "تهران، بلوار دریا", "۸", "۱۷", true));

        Appointments.Add(new("آوا رستگار", "بالیاژ مو", "شعبه ونک", "۱۰:۰۰", "۲,۸۵۰,۰۰۰ تومان", "تأیید شده"));
        Appointments.Add(new("مهسا نادری", "ترمیم ژلیش", "شعبه ونک", "۱۱:۳۰", "۶۵۰,۰۰۰ تومان", "در انتظار تأیید"));
        Appointments.Add(new("ترانه شریفی", "فیشیال تخصصی", "شعبه سعادت‌آباد", "۱۳:۰۰", "۱,۲۰۰,۰۰۰ تومان", "تأیید شده"));
    }
}

public sealed record DashboardMetric(
    string Value,
    string Title,
    string Description,
    string Accent);

public sealed record DashboardBranch(
    string Name,
    string Address,
    string StaffCount,
    string TodayAppointments,
    bool IsActive);

public sealed record DashboardAppointment(
    string Customer,
    string Detail,
    string Location,
    string Time,
    string Price,
    string Status);

public sealed record DashboardRequest(
    string Name,
    string Specialty,
    string Experience,
    string Branch);
