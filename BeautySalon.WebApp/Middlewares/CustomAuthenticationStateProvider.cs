using BeautySalonBooking.WebApp.Interfaces.Common;
using Microsoft.AspNetCore.Components.Authorization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text.Json;

namespace BeautySalonBooking.WebApp.Authentication
{
    public class CustomAuthenticationStateProvider : AuthenticationStateProvider
    {
        private readonly ITokenService _tokenService;
        private readonly ILogger<CustomAuthenticationStateProvider> _logger;

        private static readonly AuthenticationState AnonymousState =
            new(new ClaimsPrincipal(new ClaimsIdentity()));

        public CustomAuthenticationStateProvider(
            ITokenService tokenService,
            ILogger<CustomAuthenticationStateProvider> logger)
        {
            _tokenService = tokenService;
            _logger = logger;
        }

        public override async Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            try
            {
                var token = await _tokenService.GetAccessTokenAsync();
                if (string.IsNullOrWhiteSpace(token))
                    return AnonymousState;

                var handler = new JwtSecurityTokenHandler();
                if (!handler.CanReadToken(token))
                    return AnonymousState;

                var jwt = handler.ReadJwtToken(token);
                if (jwt.ValidTo <= DateTime.UtcNow)
                    return AnonymousState;

                return new AuthenticationState(CreateClaimsPrincipal(token));
            }
            catch (InvalidOperationException)
            {
                return AnonymousState;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading authentication state");
                return AnonymousState;
            }
        }

        private ClaimsPrincipal CreateClaimsPrincipal(string token)
        {
            var claims = GetClaimsFromToken(token);
            var identity = new ClaimsIdentity(claims, "jwt");
            return new ClaimsPrincipal(identity);
        }

        private List<Claim> GetClaimsFromToken(string token)
        {
            var claims = new List<Claim>();
            try
            {
                var handler = new JwtSecurityTokenHandler();
                var jwt = handler.ReadJwtToken(token);

                foreach (var claim in jwt.Claims)
                    claims.Add(claim);

                var roles = jwt.Claims
                    .Where(x =>
                        x.Type.Equals("role", StringComparison.OrdinalIgnoreCase) ||
                        x.Type.Equals("roles", StringComparison.OrdinalIgnoreCase) ||
                        x.Type == ClaimTypes.Role)
                    .Select(x => x.Value);

                foreach (var role in roles)
                {
                    if (!claims.Any(x => x.Type == ClaimTypes.Role && x.Value == role))
                        claims.Add(new Claim(ClaimTypes.Role, role));
                }

                var permissions = jwt.Claims
                    .Where(x =>
                        x.Type.Equals("permission", StringComparison.OrdinalIgnoreCase) ||
                        x.Type.Equals("permissions", StringComparison.OrdinalIgnoreCase))
                    .ToList();

                foreach (var permission in permissions)
                {
                    if (permission.Value.StartsWith("["))
                    {
                        try
                        {
                            var items = JsonSerializer.Deserialize<List<string>>(permission.Value);
                            if (items != null)
                                foreach (var item in items)
                                    claims.Add(new Claim("permission", item));
                        }
                        catch { }
                    }
                    else
                    {
                        if (!claims.Any(x => x.Type == "permission" && x.Value == permission.Value))
                            claims.Add(new Claim("permission", permission.Value));
                    }
                }

                return claims;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "JWT parsing error");
                return claims;
            }
        }

        public void NotifyUserAuthentication(string token)
        {
            var user = CreateClaimsPrincipal(token);
            NotifyAuthenticationStateChanged(
                Task.FromResult(new AuthenticationState(user)));
        }

        public void NotifyUserLogout()
        {
            NotifyAuthenticationStateChanged(Task.FromResult(AnonymousState));
        }

        public void NotifyUserChanged()
        {
            NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
        }
    }
}