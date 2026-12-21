using BeautySalonBooking.Contracts.Appointment.Enums;
using BeautySalonBooking.Maui.Features.Panels.Workspace.Models.Beautician;
using BeautySalonBooking.Maui.Features.Panels.Workspace.Models.Common;
using BeautySalonBooking.Maui.Features.Panels.Workspace.Models.Manager;

namespace BeautySalonBooking.Maui.Features.Panels.Workspace.Services;

public sealed class DashboardDemoService : IDashboardService
{
    public Task<ManagerDashboardModel> GetManagerDashboardAsync(
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var today = DateOnly.FromDateTime(DateTime.Today);

        var model = new ManagerDashboardModel
        {
            Metrics =
            [
                new()
                {
                    Title = "نوبت‌های امروز",
                    Value = "۲۴",
                    Detail = "در تمام شعب",
                    Glyph = "event"
                },
                new()
                {
                    Title = "متخصصان فعال",
                    Value = "۱۸",
                    Detail = "در حال همکاری",
                    Glyph = "people"
                },
                new()
                {
                    Title = "شعب فعال",
                    Value = "۳",
                    Detail = "مجموع شعب مجموعه",
                    Glyph = "store"
                },
                new()
                {
                    Title = "درخواست‌های جدید",
                    Value = "۵",
                    Detail = "در انتظار بررسی",
                    Glyph = "person_add"
                }
            ],

            Branches =
            [
                new()
                {
                    BranchId = 1,
                    Title = "شعبه ونک",
                    Description = "شعبه مرکزی",
                    Glyph = "store",
                    StaffCount = 8,
                    TodayAppointmentCount = 12
                },
                new()
                {
                    BranchId = 2,
                    Title = "شعبه سعادت‌آباد",
                    Description = "شعبه غرب",
                    Glyph = "store",
                    StaffCount = 6,
                    TodayAppointmentCount = 8
                },
                new()
                {
                    BranchId = 3,
                    Title = "شعبه پاسداران",
                    Description = "شعبه شمال",
                    Glyph = "store",
                    StaffCount = 4,
                    TodayAppointmentCount = 4
                }
            ],

            PendingJoinRequests =
            [
                new()
                {
                    RequestId = 101,
                    TrackingCode = "REQ-1405-001",
                    PersonFullName = "مریم احمدی",
                    DisplayName = "مریم",
                    Status = "Pending",
                    SubmittedAt = DateTime.Now.AddHours(-2),
                    SelectedServiceTitles =
                    [
                        "رنگ و مش",
                        "کراتین مو"
                    ]
                },
                new()
                {
                    RequestId = 102,
                    TrackingCode = "REQ-1405-002",
                    PersonFullName = "سارا رضایی",
                    DisplayName = "سارا",
                    Status = "Pending",
                    SubmittedAt = DateTime.Now.AddHours(-5),
                    SelectedServiceTitles =
                    [
                        "کوتاهی مو",
                        "براشینگ"
                    ]
                }
            ],

            TodayAppointments =
            [
                new()
                {
                    AppointmentId = 1001,
                    CustomerName = "الهام محمدی",
                    ServiceTitle = "رنگ و مش",
                    OrganizationTitle = "سالن زیبایی رز",
                    BranchTitle = "شعبه ونک",
                    StylistName = "مریم احمدی",
                    Date = today,
                    StartTime = new TimeOnly(9, 0),
                    EndTime = new TimeOnly(11, 0),
                    TotalPrice = 2500000,
                    Status = AppointmentStatus.Confirmed,
                    PaymentStatus = PaymentStatus.Paid
                },
                new()
                {
                    AppointmentId = 1002,
                    CustomerName = "نگار کریمی",
                    ServiceTitle = "کوتاهی مو",
                    OrganizationTitle = "سالن زیبایی رز",
                    BranchTitle = "شعبه سعادت‌آباد",
                    StylistName = "سارا رضایی",
                    Date = today,
                    StartTime = new TimeOnly(11, 30),
                    EndTime = new TimeOnly(12, 15),
                    TotalPrice = 450000,
                    Status = AppointmentStatus.Pending,
                    PaymentStatus = PaymentStatus.Unpaid
                },
                new()
                {
                    AppointmentId = 1003,
                    CustomerName = "آزاده حسینی",
                    ServiceTitle = "کراتین مو",
                    OrganizationTitle = "سالن زیبایی رز",
                    BranchTitle = "شعبه ونک",
                    StylistName = "مریم احمدی",
                    Date = today,
                    StartTime = new TimeOnly(14, 0),
                    EndTime = new TimeOnly(16, 0),
                    TotalPrice = 3200000,
                    Status = AppointmentStatus.Confirmed,
                    PaymentStatus = PaymentStatus.PartiallyPaid
                }
            ]
        };

        return Task.FromResult(model);
    }

    public Task<BeauticianDashboardModel> GetBeauticianDashboardAsync(
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var today = DateOnly.FromDateTime(DateTime.Today);
        var currentDay = today.DayOfWeek;

        var todaySchedule = new List<BeauticianScheduleModel>
        {
            new()
            {
                DayOfWeek = currentDay,
                BranchTitle = "شعبه ونک",
                StartTime = new TimeOnly(9, 0),
                EndTime = new TimeOnly(13, 0),
                IsToday = true
            },
            new()
            {
                DayOfWeek = currentDay,
                BranchTitle = "شعبه سعادت‌آباد",
                StartTime = new TimeOnly(15, 0),
                EndTime = new TimeOnly(19, 0),
                IsToday = true
            }
        };

        var weeklySchedule = new List<BeauticianScheduleModel>
        {
            new()
            {
                DayOfWeek = DayOfWeek.Saturday,
                BranchTitle = "شعبه ونک",
                StartTime = new TimeOnly(9, 0),
                EndTime = new TimeOnly(13, 0)
            },
            new()
            {
                DayOfWeek = DayOfWeek.Sunday,
                BranchTitle = "شعبه ونک",
                StartTime = new TimeOnly(9, 0),
                EndTime = new TimeOnly(17, 0)
            },
            new()
            {
                DayOfWeek = DayOfWeek.Monday,
                BranchTitle = "شعبه سعادت‌آباد",
                StartTime = new TimeOnly(15, 0),
                EndTime = new TimeOnly(19, 0)
            },
            new()
            {
                DayOfWeek = DayOfWeek.Tuesday,
                BranchTitle = "شعبه ونک",
                StartTime = new TimeOnly(9, 0),
                EndTime = new TimeOnly(17, 0)
            },
            new()
            {
                DayOfWeek = DayOfWeek.Wednesday,
                BranchTitle = "شعبه سعادت‌آباد",
                StartTime = new TimeOnly(15, 0),
                EndTime = new TimeOnly(19, 0)
            }
        };

        var model = new BeauticianDashboardModel
        {
            Metrics =
            [
                new()
                {
                    Title = "نوبت‌های امروز",
                    Value = "۵",
                    Detail = "برنامه امروز",
                    Glyph = "event"
                },
                new()
                {
                    Title = "درخواست‌های همکاری",
                    Value = "۲",
                    Detail = "در انتظار پاسخ",
                    Glyph = "person_add"
                },
                new()
                {
                    Title = "شعب محل فعالیت",
                    Value = "۲",
                    Detail = "همکاری فعال",
                    Glyph = "store"
                }
            ],

            TodayAppointments =
            [
                new()
                {
                    AppointmentId = 2001,
                    CustomerName = "الهام محمدی",
                    ServiceTitle = "رنگ و مش",
                    OrganizationTitle = "سالن زیبایی رز",
                    BranchTitle = "شعبه ونک",
                    StylistName = "مریم احمدی",
                    Date = today,
                    StartTime = new TimeOnly(9, 0),
                    EndTime = new TimeOnly(11, 0),
                    TotalPrice = 2500000,
                    Status = AppointmentStatus.Confirmed,
                    PaymentStatus = PaymentStatus.Paid
                },
                new()
                {
                    AppointmentId = 2002,
                    CustomerName = "نگار کریمی",
                    ServiceTitle = "براشینگ",
                    OrganizationTitle = "سالن زیبایی رز",
                    BranchTitle = "شعبه ونک",
                    StylistName = "مریم احمدی",
                    Date = today,
                    StartTime = new TimeOnly(11, 30),
                    EndTime = new TimeOnly(12, 15),
                    TotalPrice = 350000,
                    Status = AppointmentStatus.Confirmed,
                    PaymentStatus = PaymentStatus.Unpaid
                }
            ],

            TodaySchedule = todaySchedule,

            WeeklySchedule = weeklySchedule,

            Branches =
            [
                new()
                {
                    BranchId = 1,
                    BranchMemberId = 11,
                    BranchTitle = "شعبه ونک",
                    BranchRoleTitle = "متخصص رنگ و مو",
                    StartDate = new DateOnly(2025, 3, 1),
                    ServiceTitles =
                    [
                        "رنگ و مش",
                        "کراتین مو",
                        "براشینگ"
                    ]
                },
                new()
                {
                    BranchId = 2,
                    BranchMemberId = 12,
                    BranchTitle = "شعبه سعادت‌آباد",
                    BranchRoleTitle = "متخصص مو",
                    StartDate = new DateOnly(2025, 6, 15),
                    ServiceTitles =
                    [
                        "کوتاهی مو",
                        "براشینگ"
                    ]
                }
            ]
        };

        return Task.FromResult(model);
    }


    public Task<IReadOnlyList<BeauticianJoinRequestModel>>
        GetBeauticianRequestsAsync(
            CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        IReadOnlyList<BeauticianJoinRequestModel> requests =
        [
            new()
        {
            RequestId = 101,
            TrackingCode = "BSB-1405-001",
            Status = "Pending",
            SubmittedAt = DateTime.Today.AddDays(-1),
            SelectedServiceTitles =
            [
                "کوتاهی مو",
                "براشینگ",
                "رنگ مو"
            ]
        },
        new()
        {
            RequestId = 102,
            TrackingCode = "BSB-1405-002",
            Status = "Approved",
            SubmittedAt = DateTime.Today.AddDays(-5),
            SelectedServiceTitles =
            [
                "میکاپ",
                "شینیون"
            ]
        },
        new()
        {
            RequestId = 103,
            TrackingCode = "BSB-1405-003",
            Status = "Rejected",
            SubmittedAt = DateTime.Today.AddDays(-8),
            SelectedServiceTitles =
            [
                "ناخن",
                "پدیکور"
            ]
        }
        ];

        return Task.FromResult(requests);
    }


    public async Task<IReadOnlyList<DashboardAppointmentModel>>
        GetBeauticianAppointmentsAsync(
            CancellationToken cancellationToken = default)
    {
        var dashboard = await GetBeauticianDashboardAsync(cancellationToken);

        return dashboard.TodayAppointments;
    }

    public Task<IReadOnlyList<BeauticianSkillModel>>
        GetBeauticianSkillsAsync(
            CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        IReadOnlyList<BeauticianSkillModel> skills =
        [
            new()
        {
            Id = 1,
            Title = "کوتاهی مو",
            CategoryTitle = "مو",
            Description = "انواع کوتاهی و فرم‌دهی مو",
            IsActive = true
        },
        new()
        {
            Id = 2,
            Title = "رنگ و مش",
            CategoryTitle = "مو",
            Description = "رنگ، مش و تکنیک‌های ترکیبی",
            IsActive = true
        },
        new()
        {
            Id = 3,
            Title = "براشینگ",
            CategoryTitle = "مو",
            Description = "حالت‌دهی و براشینگ مو",
            IsActive = true
        },
        new()
        {
            Id = 4,
            Title = "شینیون",
            CategoryTitle = "مو",
            Description = "مدل‌های مختلف شینیون",
            IsActive = false
        }
        ];

        return Task.FromResult(skills);
    }

    public Task<BeauticianProfileModel>
        GetBeauticianProfileAsync(
            CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var profile = new BeauticianProfileModel
        {
            FullName = "مریم احمدی",
            DisplayName = "مریم",
            ProfessionalTitle = "متخصص زیبایی و مراقبت مو",
            Biography = "ارائه خدمات تخصصی زیبایی و مراقبت مو با تمرکز بر کیفیت و رضایت مشتری.",
            PhoneNumber = "09120000000",
            Email = "maryam@example.com",
            ExperienceYears = 5,
            ActiveBranchCount = 2,
            SkillCount = 4
        };

        return Task.FromResult(profile);
    }

    public Task<IReadOnlyList<BeauticianNotificationModel>>
        GetBeauticianNotificationsAsync(
            CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        IReadOnlyList<BeauticianNotificationModel> notifications =
        [
            new()
        {
            Id = 1,
            Title = "نوبت جدید",
            Message = "یک نوبت جدید برای شما ثبت شده است.",
            Type = "Appointment",
            CreatedAt = DateTime.Now.AddHours(-1),
            IsRead = false
        },
        new()
        {
            Id = 2,
            Title = "درخواست همکاری تأیید شد",
            Message = "درخواست همکاری شما توسط سالن تأیید شده است.",
            Type = "Collaboration",
            CreatedAt = DateTime.Now.AddDays(-1),
            IsRead = false
        },
        new()
        {
            Id = 3,
            Title = "به‌روزرسانی سامانه",
            Message = "نسخه جدیدی از امکانات سامانه در دسترس قرار گرفته است.",
            Type = "System",
            CreatedAt = DateTime.Now.AddDays(-3),
            IsRead = true
        }
        ];

        return Task.FromResult(notifications);
    }


    public async Task<IReadOnlyList<DashboardAppointmentModel>>
        GetManagerAppointmentsAsync(
            CancellationToken cancellationToken = default)
    {
        var dashboard = await GetManagerDashboardAsync(cancellationToken);
        return dashboard.TodayAppointments;
    }

    public Task<IReadOnlyList<ManagerStaffModel>>
        GetManagerStaffAsync(
            CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        IReadOnlyList<ManagerStaffModel> staff =
        [
            new()
        {
            BranchMemberId = 1,
            FullName = "سارا محمدی",
            PhoneNumber = "09120000001",
            BranchTitle = "شعبه مرکزی",
            RoleTitle = "متخصص مو",
            StartDate = DateOnly.FromDateTime(DateTime.Today.AddYears(-2)),
            IsActive = true,
            ServicesDisplay = "کوتاهی مو، رنگ مو، براشینگ"
        },
        new()
        {
            BranchMemberId = 2,
            FullName = "نگار رضایی",
            PhoneNumber = "09120000002",
            BranchTitle = "شعبه مرکزی",
            RoleTitle = "متخصص ناخن",
            StartDate = DateOnly.FromDateTime(DateTime.Today.AddMonths(-8)),
            IsActive = true,
            ServicesDisplay = "کاشت ناخن، ژلیش، ترمیم"
        },
        new()
        {
            BranchMemberId = 3,
            FullName = "الهام کریمی",
            PhoneNumber = "09120000003",
            BranchTitle = "شعبه دوم",
            RoleTitle = "متخصص میکاپ",
            StartDate = DateOnly.FromDateTime(DateTime.Today.AddMonths(-5)),
            IsActive = false,
            ServicesDisplay = "میکاپ، گریم"
        }
        ];

        return Task.FromResult(staff);
    }

    public Task<IReadOnlyList<ManagerServiceModel>>
        GetManagerServicesAsync(
            CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        IReadOnlyList<ManagerServiceModel> services =
        [
            new()
        {
            BranchServiceId = 1,
            Title = "کوتاهی مو",
            CategoryTitle = "مو",
            BranchTitle = "شعبه مرکزی",
            Price = 350000,
            DurationMinutes = 45,
            IsActive = true
        },
        new()
        {
            BranchServiceId = 2,
            Title = "رنگ مو",
            CategoryTitle = "مو",
            BranchTitle = "شعبه مرکزی",
            Price = 1200000,
            DurationMinutes = 120,
            IsActive = true
        },
        new()
        {
            BranchServiceId = 3,
            Title = "ژلیش ناخن",
            CategoryTitle = "ناخن",
            BranchTitle = "شعبه مرکزی",
            Price = 450000,
            DurationMinutes = 60,
            IsActive = true
        },
        new()
        {
            BranchServiceId = 4,
            Title = "میکاپ",
            CategoryTitle = "آرایش",
            BranchTitle = "شعبه دوم",
            Price = 1800000,
            DurationMinutes = 90,
            IsActive = false
        }
        ];

        return Task.FromResult(services);
    }

    public Task<IReadOnlyList<ManagerScheduleModel>>
        GetManagerScheduleAsync(
            CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        IReadOnlyList<ManagerScheduleModel> schedule =
        [
            new() { BranchTitle = "شعبه مرکزی", DayTitle = "شنبه", StartTime = "09:00", EndTime = "21:00", IsWorkingDay = true },
        new() { BranchTitle = "شعبه مرکزی", DayTitle = "یکشنبه", StartTime = "09:00", EndTime = "21:00", IsWorkingDay = true },
        new() { BranchTitle = "شعبه مرکزی", DayTitle = "دوشنبه", StartTime = "09:00", EndTime = "21:00", IsWorkingDay = true },
        new() { BranchTitle = "شعبه مرکزی", DayTitle = "سه‌شنبه", StartTime = "09:00", EndTime = "21:00", IsWorkingDay = true },
        new() { BranchTitle = "شعبه مرکزی", DayTitle = "چهارشنبه", StartTime = "09:00", EndTime = "21:00", IsWorkingDay = true },
        new() { BranchTitle = "شعبه مرکزی", DayTitle = "پنجشنبه", StartTime = "10:00", EndTime = "18:00", IsWorkingDay = true },
        new() { BranchTitle = "شعبه مرکزی", DayTitle = "جمعه", IsWorkingDay = false },

        new() { BranchTitle = "شعبه دوم", DayTitle = "شنبه", StartTime = "10:00", EndTime = "20:00", IsWorkingDay = true },
        new() { BranchTitle = "شعبه دوم", DayTitle = "یکشنبه", StartTime = "10:00", EndTime = "20:00", IsWorkingDay = true },
        new() { BranchTitle = "شعبه دوم", DayTitle = "دوشنبه", StartTime = "10:00", EndTime = "20:00", IsWorkingDay = true },
        new() { BranchTitle = "شعبه دوم", DayTitle = "سه‌شنبه", StartTime = "10:00", EndTime = "20:00", IsWorkingDay = true },
        new() { BranchTitle = "شعبه دوم", DayTitle = "چهارشنبه", StartTime = "10:00", EndTime = "20:00", IsWorkingDay = true },
        new() { BranchTitle = "شعبه دوم", DayTitle = "پنجشنبه", StartTime = "10:00", EndTime = "17:00", IsWorkingDay = true },
        new() { BranchTitle = "شعبه دوم", DayTitle = "جمعه", IsWorkingDay = false }
        ];

        return Task.FromResult(schedule);
    }


    public Task<ManagerOrganizationModel> GetManagerOrganizationAsync(
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        return Task.FromResult(new ManagerOrganizationModel
        {
            OrganizationId = 1,
            Title = "مجموعه زیبایی آرا",
            LicenseNumber = "LIC-1405-001",
            Signature = "Beauty Ara",
            Slogan = "زیبایی، هنر و اعتماد",
            Glyph = "✦"
        });
    }

    public Task<IReadOnlyList<ManagerContentModel>> GetManagerContentAsync(
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        IReadOnlyList<ManagerContentModel> items =
        [
            new()
        {
            Id = 1,
            Title = "معرفی خدمات رنگ مو",
            Type = "Post",
            Status = "Published",
            Caption = "معرفی خدمات تخصصی رنگ و مش",
            CreatedAt = DateTime.Today.AddDays(-1),
            ViewCount = 245
        },
        new()
        {
            Id = 2,
            Title = "تخفیف ویژه خدمات ناخن",
            Type = "Promotion",
            Status = "Published",
            Caption = "تخفیف ویژه برای رزرو خدمات ناخن",
            CreatedAt = DateTime.Today.AddDays(-3),
            ViewCount = 510
        },
        new()
        {
            Id = 3,
            Title = "معرفی شعبه دوم",
            Type = "Post",
            Status = "Draft",
            Caption = "معرفی امکانات و خدمات شعبه دوم",
            CreatedAt = DateTime.Today,
            ViewCount = 0
        },
        new()
        {
            Id = 4,
            Title = "پیشنهاد ویژه آخر هفته",
            Type = "Promotion",
            Status = "Scheduled",
            Caption = "پیشنهاد ویژه خدمات زیبایی",
            CreatedAt = DateTime.Today.AddDays(1),
            ViewCount = 0
        }
        ];

        return Task.FromResult(items);
    }

    public Task<IReadOnlyList<ManagerCustomerModel>> GetManagerCustomersAsync(
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        IReadOnlyList<ManagerCustomerModel> customers =
        [
            new()
        {
            CustomerId = 1,
            FullName = "نگین احمدی",
            PhoneNumber = "09120000011",
            AppointmentCount = 12,
            LastAppointmentAt = DateTime.Today.AddDays(-2),
            TotalSpent = 8500000
        },
        new()
        {
            CustomerId = 2,
            FullName = "مریم رضایی",
            PhoneNumber = "09120000012",
            AppointmentCount = 7,
            LastAppointmentAt = DateTime.Today.AddDays(-5),
            TotalSpent = 4200000
        },
        new()
        {
            CustomerId = 3,
            FullName = "الهام کریمی",
            PhoneNumber = "09120000013",
            AppointmentCount = 3,
            LastAppointmentAt = DateTime.Today.AddDays(-12),
            TotalSpent = 2100000
        },
        new()
        {
            CustomerId = 4,
            FullName = "سارا محمدی",
            PhoneNumber = "09120000014",
            AppointmentCount = 1,
            LastAppointmentAt = DateTime.Today.AddDays(-20),
            TotalSpent = 650000
        }
        ];

        return Task.FromResult(customers);
    }

    public Task<IReadOnlyList<ManagerReportModel>> GetManagerReportsAsync(
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        IReadOnlyList<ManagerReportModel> reports =
        [
            new()
        {
            Title = "نوبت‌های امروز",
            Value = "۲۴",
            Description = "تعداد نوبت‌های ثبت‌شده امروز",
            Glyph = "◷"
        },
        new()
        {
            Title = "مجموع مشتریان",
            Value = "۱۸۶",
            Description = "مشتریان ثبت‌شده مجموعه",
            Glyph = "♙"
        },
        new()
        {
            Title = "خدمات فعال",
            Value = "۳۲",
            Description = "خدمات قابل رزرو در شعب",
            Glyph = "✦"
        },
        new()
        {
            Title = "شعب فعال",
            Value = "۲",
            Description = "تعداد شعب مجموعه",
            Glyph = "⌖"
        }
        ];

        return Task.FromResult(reports);
    }

    public Task<IReadOnlyList<ManagerNotificationModel>> GetManagerNotificationsAsync(
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        IReadOnlyList<ManagerNotificationModel> notifications =
        [
            new()
        {
            Id = 1,
            Title = "نوبت جدید ثبت شد",
            Message = "یک نوبت جدید در شعبه مرکزی ثبت شده است.",
            Type = "Appointment",
            CreatedAt = DateTime.Now.AddMinutes(-30),
            IsRead = false
        },
        new()
        {
            Id = 2,
            Title = "درخواست همکاری جدید",
            Message = "یک متخصص درخواست همکاری ارسال کرده است.",
            Type = "Staff",
            CreatedAt = DateTime.Now.AddHours(-2),
            IsRead = false
        },
        new()
        {
            Id = 3,
            Title = "محتوا منتشر شد",
            Message = "محتوای معرفی خدمات رنگ مو منتشر شده است.",
            Type = "Content",
            CreatedAt = DateTime.Now.AddDays(-1),
            IsRead = true
        },
        new()
        {
            Id = 4,
            Title = "به‌روزرسانی سامانه",
            Message = "امکانات جدیدی به سامانه اضافه شده است.",
            Type = "System",
            CreatedAt = DateTime.Now.AddDays(-3),
            IsRead = true
        }
        ];

        return Task.FromResult(notifications);
    }

}