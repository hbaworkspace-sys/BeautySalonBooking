using BeautySalonBooking.Contracts.Authentication.Dtos;
using BeautySalonBooking.Contracts.Authentication.Responses;

namespace BeautySalonBooking.Maui.Features.Panels.Models;

public sealed class PanelRole
{
    public int RoleId { get; }

    public string Code { get; }

    public string Title { get; }

    public string? Description { get; }

    // اطلاعات احراز هویت مخصوص همین نقش
    internal UserDto User { get; }

    internal TokenResponse Tokens { get; }

    public bool IsCustomer =>
        PanelRoleCodes.IsCustomer(Code);

    // نقش‌هایی که از نظر دامنه، نقش پنلی محسوب می‌شوند.
    // ممکن است هنوز Workspace اختصاصی نداشته باشند.
    public bool IsPanelRole =>
        Code is PanelRoleCodes.OrganizationManager
            or PanelRoleCodes.ServiceProvider
            or PanelRoleCodes.Receptionist;

    // فقط نقش‌هایی که در حال حاضر Workspace اختصاصی دارند.
    public bool IsWorkspaceSupported =>
        PanelRoleCodes.IsWorkspaceSupported(Code);

    public bool IsOrganizationManager =>
        PanelRoleCodes.IsOrganizationManager(Code);

    public bool IsServiceProvider =>
        PanelRoleCodes.IsServiceProvider(Code);

    public PanelRole(
        RoleDto role,
        UserDto user,
        TokenResponse tokens)
    {
        RoleId = role.Id;

        Code = role.Code;

        Description = role.Description;

        Title = role.Code switch
        {
            PanelRoleCodes.Customer => "مشتری",

            PanelRoleCodes.OrganizationManager => "مدیر سالن",

            PanelRoleCodes.ServiceProvider => "آرایشگر",

            PanelRoleCodes.Receptionist => "پذیرش",

            _ => role.Title
        };

        User = user;

        Tokens = tokens;
    }
}