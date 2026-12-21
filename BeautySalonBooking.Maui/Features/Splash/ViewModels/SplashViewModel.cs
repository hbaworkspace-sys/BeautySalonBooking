using BeautySalonBooking.Contracts.Authentication.Requests;
using BeautySalonBooking.Contracts.Authentication.Responses;
using BeautySalonBooking.Contracts.Authentication.Services;
using BeautySalonBooking.Maui.Common.Interfaces;
using BeautySalonBooking.Maui.Features.Auth.Models;
using BeautySalonBooking.Maui.Features.Auth.Services;
using BeautySalonBooking.Maui.Features.Main.Models;
using BeautySalonBooking.Maui.Features.Panels.Models;
using BeautySalonBooking.Maui.Features.Panels.Workspace.Services;
using CommunityToolkit.Mvvm.ComponentModel;

namespace BeautySalonBooking.Maui.Features.Splash.ViewModels;

public partial class SplashViewModel : ObservableObject
{
    private readonly INavigationService _navigationService;
    private readonly IAuthSessionService _authSessionService;
    private readonly IAuthApiService _authApiService;
    private readonly IUserContext _userContext;
    private readonly ActiveRoleService _activeRoleService;

    public SplashViewModel(
        INavigationService navigationService,
        IAuthSessionService authSessionService,
        IAuthApiService authApiService,
        IUserContext userContext,
        ActiveRoleService activeRoleService)
    {
        _navigationService = navigationService;
        _authSessionService = authSessionService;
        _authApiService = authApiService;
        _userContext = userContext;
        _activeRoleService = activeRoleService;
    }

    public async Task InitializeAsync(Task animationTask)
    {
        await _authSessionService.ClearAllAsync();
        Preferences.Default.Remove("panels.active-role");
        _userContext.Clear();


        var loginCheckTask = CheckLoginStatusAsync();

        await Task.WhenAll(animationTask, loginCheckTask);

        var isLoggedIn = await loginCheckTask;

        if (!isLoggedIn)
        {
            await _navigationService.GoToOnboardingAsync();
            return;
        }

        await NavigateToLastRoleAsync();
    }

    private async Task NavigateToLastRoleAsync()
    {
        var lastRoleCode = _activeRoleService.GetLastRoleCode();

        var lastRole = _activeRoleService.FindRole(lastRoleCode);

        // اگر آخرین نقش هنوز معتبر و دارای مقصد مشخص باشد
        if (lastRole is not null &&
            (lastRole.IsCustomer || lastRole.IsWorkspaceSupported))
        {
            await _activeRoleService.ActivateRoleAsync(lastRole);

            if (lastRole.IsCustomer)
            {
                await _navigationService.GoToMainAsync(
                    MainTab.Dashboard);
            }
            else
            {
                await _navigationService.GoToPanelWorkspaceAsync(
                    lastRole.Code);
            }

            return;
        }

        // اگر فقط یک نقش وجود دارد
        if (_activeRoleService.AvailableRoles.Count == 1)
        {
            var role = _activeRoleService.AvailableRoles[0];

            if (role.IsCustomer || role.IsWorkspaceSupported)
            {
                await _activeRoleService.ActivateRoleAsync(role);

                if (role.IsCustomer)
                {
                    await _navigationService.GoToMainAsync(
                        MainTab.Dashboard);
                }
                else
                {
                    await _navigationService.GoToPanelWorkspaceAsync(
                        role.Code);
                }

                return;
            }

            // نقش موجود است ولی Workspace اختصاصی ندارد
            await _navigationService.GoToRoleSelectionAsync();

            return;
        }

        // اگر چند نقش وجود دارد ولی آخرین نقش قابل استفاده نیست
        if (_activeRoleService.AvailableRoles.Count > 1)
        {
            await _navigationService.GoToRoleSelectionAsync();

            return;
        }

        // هیچ نقش معتبری در دسترس نیست
        await _authSessionService.ClearAsync();

        _activeRoleService.ClearLastRole();

        _userContext.Clear();

        await _navigationService.GoToOnboardingAsync();
    }
    public async Task<bool> CheckLoginStatusAsync()
    {
        var session = await _authSessionService.GetAsync();

        if (session is null)
            return false;

        // Access Token منقضی شده → Refresh
        if (session.ExpiresAt <= DateTime.UtcNow)
        {
            var refreshRequest = new RefreshTokenRequest
            {
                AccessToken = session.AccessToken,
                RefreshToken = session.RefreshToken
            };

            var response = await _authApiService.RefreshTokenAsync(
                refreshRequest,
                session.AccessToken);

            var tokens = response.Payload?.Tokens;

            if (tokens is null ||
                string.IsNullOrWhiteSpace(tokens.AccessToken) ||
                string.IsNullOrWhiteSpace(tokens.RefreshToken))
            {
                await _authSessionService.ClearAsync();
                _activeRoleService.ClearLastRole();
                _userContext.Clear();

                return false;
            }

            session = new AuthSession
            {
                AccessToken = tokens.AccessToken,
                RefreshToken = tokens.RefreshToken,
                ExpiresAt = tokens.ExpiresAt
            };

            await _authSessionService.SaveAsync(session);
        }

        // دریافت اطلاعات فعلی کاربر از سرور
        var userResponse =
            await _authApiService.GetCurrentUserAsync();

        if (!userResponse.IsSuccess ||
            userResponse.Payload is null)
        {
            await _authSessionService.ClearAsync();
            _activeRoleService.ClearLastRole();
            _userContext.Clear();

            return false;
        }

        var user = userResponse.Payload;

        _userContext.SetUser(user);

        // بازسازی نقش‌ها بعد از اجرای مجدد برنامه
        var tokensForRoles = new TokenResponse
        {
            AccessToken = session.AccessToken,
            RefreshToken = session.RefreshToken,
            ExpiresAt = session.ExpiresAt
        };

        var availableRoles = user.ListRoles
            .Select(role => new PanelRole(
                role,
                user,
                tokensForRoles))
            .ToList();

        _activeRoleService.SetAvailableRoles(availableRoles);

        return true;
    }
}
