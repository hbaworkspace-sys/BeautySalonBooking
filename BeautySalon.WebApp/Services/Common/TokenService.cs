// TokenService.cs — نسخه نهایی
using BeautySalonBooking.Contracts.Authentication.Dtos;
using BeautySalonBooking.Contracts.Authentication.Responses;
using BeautySalonBooking.WebApp.Interfaces.Common;
using BeautySalonBooking.WebApp.Models;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using System.Text.Json;

namespace BeautySalonBooking.WebApp.Services.Common
{
    public class TokenService : ITokenService
    {
        private readonly ProtectedLocalStorage _storage;
        private readonly ILogger<TokenService> _logger;

        public TokenService(
            ProtectedLocalStorage storage,
            ILogger<TokenService> logger)
        {
            _storage = storage;
            _logger = logger;
        }

        private async Task<string?> GetItemAsync(string key)
        {
            try
            {
                var result = await _storage.GetAsync<string>(key);
                return result.Success ? result.Value : null;
            }
            catch (InvalidOperationException)
            {
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error reading {Key}", key);
                return null;
            }
        }

        private async Task SetItemAsync(string key, string value)
        {
            try
            {
                await _storage.SetAsync(key, value);
            }
            catch (InvalidOperationException)
            {
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error writing {Key}", key);
            }
        }

        private async Task RemoveItemAsync(string key)
        {
            try
            {
                await _storage.DeleteAsync(key);
            }
            catch (InvalidOperationException)
            {
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting {Key}", key);
            }
        }

        public Task<string?> GetAccessTokenAsync() => GetItemAsync("accessToken");
        public Task<string?> GetRefreshTokenAsync() => GetItemAsync("refreshToken");

        public async Task SetTokensAsync(TokenResponse token, UserDto? user)
        {
            await SetItemAsync("accessToken", token.AccessToken);
            await SetItemAsync("refreshToken", token.RefreshToken);
            await SetItemAsync("tokenExpiry", token.ExpiresAt.ToString("O"));
            if (user != null)
                await SetItemAsync("user", JsonSerializer.Serialize(user));

            _logger.LogInformation("Tokens saved successfully");
        }

        public async Task<bool> UpdateTokensAsync(TokenResponse newTokens)
        {
            var user = await GetCurrentUserAsync();
            await SetTokensAsync(newTokens, user);
            return true;
        }

        public async Task ClearTokensAsync()
        {
            await RemoveItemAsync("accessToken");
            await RemoveItemAsync("refreshToken");
            await RemoveItemAsync("tokenExpiry");
            await RemoveItemAsync("user");
            await RemoveItemAsync("user_sessions");
            await RemoveItemAsync("all_users");
        }

        public async Task<bool> IsTokenValidAsync()
        {
            var expiryStr = await GetItemAsync("tokenExpiry");
            if (string.IsNullOrEmpty(expiryStr)) return false;
            if (!DateTime.TryParse(expiryStr, out var expiry)) return false;
            return expiry > DateTime.UtcNow.AddMinutes(5);
        }

        public async Task<bool> IsSessionValidAsync()
        {
            var token = await GetAccessTokenAsync();
            if (string.IsNullOrEmpty(token)) return false;
            if (!await IsTokenValidAsync()) return false;
            return await GetCurrentUserAsync() != null;
        }

        public async Task<UserDto?> GetCurrentUserAsync()
        {
            var json = await GetItemAsync("user");
            if (string.IsNullOrEmpty(json)) return null;
            try { return JsonSerializer.Deserialize<UserDto>(json); }
            catch { return null; }
        }

        public async Task<List<UserDto>> GetAllUsersAsync()
        {
            var json = await GetItemAsync("all_users");
            if (string.IsNullOrEmpty(json)) return new();
            try { return JsonSerializer.Deserialize<List<UserDto>>(json) ?? new(); }
            catch { return new(); }
        }

        public async Task SetAllUsersAsync(List<UserDto> users)
            => await SetItemAsync("all_users", JsonSerializer.Serialize(users));

        public async Task SetMultipleTokensAsync(List<AuthResult> authResults)
        {
            var sessions = authResults
                .Where(x => x.User != null && x.Tokens != null)
                .Select(x => new UserSessionToken
                {
                    UserId = x.User!.Id,
                    User = x.User,
                    Tokens = x.Tokens
                })
                .ToList();

            await SetItemAsync("user_sessions", JsonSerializer.Serialize(sessions));
        }

        public async Task<UserSessionToken?> GetUserSessionAsync(long userId)
        {
            var json = await GetItemAsync("user_sessions");
            if (string.IsNullOrEmpty(json)) return null;
            try
            {
                return JsonSerializer.Deserialize<List<UserSessionToken>>(json)?
                    .FirstOrDefault(x => x.UserId == userId);
            }
            catch { return null; }
        }

        public async Task<bool> SwitchUserAsync(long userId)
        {
            var session = await GetUserSessionAsync(userId);
            if (session == null) return false;
            await SetTokensAsync(session.Tokens, session.User);
            return true;
        }
    }
}