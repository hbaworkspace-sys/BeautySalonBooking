using BeautySalonBooking.Contracts.Branch.BranchService.Enums;
using BeautySalonBooking.Maui.Common.Models;
using CommunityToolkit.Mvvm.ComponentModel;

namespace BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.Models;

public partial class OrganizationInformationModel : ObservableObject
{
    [ObservableProperty]
    private string? title;

    [ObservableProperty]
    private EnumOption<OrganizationType>? selectedTypeOption;

    public OrganizationType? SelectedType =>
        SelectedTypeOption?.Value;

    partial void OnSelectedTypeOptionChanged(
        EnumOption<OrganizationType>? value)
    {
        OnPropertyChanged(nameof(SelectedType));
    }

    [ObservableProperty]
    private string? licenseNumber;

    [ObservableProperty]
    private string? description;

    [ObservableProperty]
    private string? phoneNumber;

    [ObservableProperty]
    private string? instagram;

    [ObservableProperty]
    private ImageSource? logoPreview;

    [ObservableProperty]
    private byte[]? logoContent;

    [ObservableProperty]
    private string? logoFileName;
}
