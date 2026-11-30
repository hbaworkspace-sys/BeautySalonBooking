using BeautySalonBooking.Contracts.Common.Attributes;

namespace BeautySalonBooking.Contracts.Branch.BranchService.Enums;

public enum OrganizationType : byte
{
    [PersianTitle("سالن زیبایی")]
    BeautySalon = 1,

    [PersianTitle("فروشگاه لوازم آرایشی و بهداشتی")]
    CosmeticsStore = 2,

    [PersianTitle("آموزشگاه زیبایی")]
    BeautyAcademy = 3,

    [PersianTitle("مرکز ماساژ")]
    MassageCenter = 4,

    [PersianTitle("مرکز اسپا")]
    SpaCenter = 5
}