using BeautySalonBooking.Contracts.Geography.Dtos;
using CommunityToolkit.Mvvm.ComponentModel;

namespace BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.Models;

public partial class OrganizationLocationModel : ObservableObject
{
    #region Geographic Location

    [ObservableProperty]
    private RegionDto? country;

    [ObservableProperty]
    private RegionDto? province;

    [ObservableProperty]
    private RegionDto? county;

    [ObservableProperty]
    private RegionDto? district;

    [ObservableProperty]
    private RegionDto? ruralDistrict;

    [ObservableProperty]
    private RegionDto? village;

    #endregion

    #region Address

    [ObservableProperty]
    private string? fullAddress;

    [ObservableProperty]
    private string? postalCode;

    [ObservableProperty]
    private string? searchAddress;

    #endregion

    #region Coordinates

    [ObservableProperty]
    private double? latitude;

    [ObservableProperty]
    private double? longitude;

    public string CoordinateText =>
        Latitude.HasValue && Longitude.HasValue
            ? $"عرض جغرافیایی: {Latitude.Value:F6} | طول جغرافیایی: {Longitude.Value:F6}"
            : "موقعیت جغرافیایی انتخاب نشده است";

    partial void OnLatitudeChanged(double? value)
    {
        OnPropertyChanged(nameof(CoordinateText));
    }

    partial void OnLongitudeChanged(double? value)
    {
        OnPropertyChanged(nameof(CoordinateText));
    }

    #endregion

    #region Region Ids

    public int? CountryId => Country?.Id;
    public int? ProvinceId => Province?.Id;

    public int? CountyId => County?.Id;

    public int? DistrictId => District?.Id;

    public int? RuralDistrictId => RuralDistrict?.Id;

    public int? VillageId => Village?.Id;

    #endregion

    partial void OnCountryChanged(RegionDto? value)
    {
        OnPropertyChanged(nameof(CountryId));
    }

    partial void OnProvinceChanged(RegionDto? value)
    {
        OnPropertyChanged(nameof(ProvinceId));
    }

    partial void OnCountyChanged(RegionDto? value)
    {
        OnPropertyChanged(nameof(CountyId));
    }

    partial void OnDistrictChanged(RegionDto? value)
    {
        OnPropertyChanged(nameof(DistrictId));
    }

    partial void OnRuralDistrictChanged(RegionDto? value)
    {
        OnPropertyChanged(nameof(RuralDistrictId));
    }

    partial void OnVillageChanged(RegionDto? value)
    {
        OnPropertyChanged(nameof(VillageId));
    }
}
