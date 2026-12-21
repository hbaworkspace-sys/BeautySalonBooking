using BeautySalonBooking.Contracts.Authentication.Services;
using BeautySalonBooking.Maui.Features.Auth.Models;
using BeautySalonBooking.Maui.Features.Auth.Services;
using BeautySalonBooking.Maui.Features.Panels.Models;

namespace BeautySalonBooking.Maui.Features.Panels.Workspace.Services;

public sealed class ActiveRoleService
{
    private const string LastRoleKey = "panels.active-role";

    private readonly IAuthSessionService _authSessionService;
    private readonly IUserContext _userContext;

    private IReadOnlyList<PanelRole> _availableRoles = [];

    public IReadOnlyList<PanelRole> AvailableRoles =>
        _availableRoles;

    public ActiveRoleService(
        IAuthSessionService authSessionService,
        IUserContext userContext)
    {
        _authSessionService = authSessionService;
        _userContext = userContext;
    }

    public void SetAvailableRoles(IEnumerable<PanelRole> roles)
    {
        _availableRoles = roles
            .GroupBy(x => x.Code, StringComparer.OrdinalIgnoreCase)
            .Select(x => x.First())
            .ToList();
    }

    public PanelRole? FindRole(string? code)
    {
        if (string.IsNullOrWhiteSpace(code))
            return null;

        return _availableRoles.FirstOrDefault(
            x => string.Equals(
                x.Code,
                code,
                StringComparison.OrdinalIgnoreCase));
    }

    public string? GetLastRoleCode()
    {
        var code = Preferences.Default.Get(
            LastRoleKey,
            string.Empty);

        return string.IsNullOrWhiteSpace(code)
            ? null
            : code;
    }

    public async Task ActivateRoleAsync(PanelRole role)
    {
        ArgumentNullException.ThrowIfNull(role);

        if (string.IsNullOrWhiteSpace(role.Tokens.AccessToken) ||
            string.IsNullOrWhiteSpace(role.Tokens.RefreshToken))
        {
            throw new InvalidOperationException(
                "اطلاعات احراز هویت نقش کامل نیست.");
        }

        await _authSessionService.SaveAsync(
            new AuthSession
            {
                AccessToken = role.Tokens.AccessToken,
                RefreshToken = role.Tokens.RefreshToken,
                ExpiresAt = role.Tokens.ExpiresAt
            });

        _userContext.SetUser(role.User);

        Preferences.Default.Set(
            LastRoleKey,
            role.Code);
    }

    public void ClearLastRole()
    {
        Preferences.Default.Remove(LastRoleKey);
        _availableRoles = [];
    }
}