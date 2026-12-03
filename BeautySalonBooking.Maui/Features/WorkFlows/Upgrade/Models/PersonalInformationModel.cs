using BeautySalonBooking.Contracts.Authentication.Enums;
using CommunityToolkit.Mvvm.ComponentModel;

namespace BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.ViewModels;

public partial class PersonalInformationModel : ObservableObject
{
    [ObservableProperty]
    private string? firstName;

    [ObservableProperty]
    private string? lastName;

    [ObservableProperty]
    private string? fatherName;

    [ObservableProperty]
    private string? birthDate;

    [ObservableProperty]
    private string? nationalCode;

    [ObservableProperty]
    private string? birthCertificateSerial;

    [ObservableProperty]
    private string? birthCertificateNumber;

    [ObservableProperty]
    private string? email;

    [ObservableProperty]
    private string? mobileNumber;

    [ObservableProperty]
    private Gender gender = Gender.Female;

    [ObservableProperty]
    private int? birthRegionId;
}
