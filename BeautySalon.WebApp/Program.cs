using BeautySalonBooking.WebApp.Authentication;
using BeautySalonBooking.WebApp.Components;
using BeautySalonBooking.WebApp.Interfaces.Categories;
using BeautySalonBooking.WebApp.Interfaces.Common;
using BeautySalonBooking.WebApp.Interfaces.Login;
using BeautySalonBooking.WebApp.Interfaces.Roles;
using BeautySalonBooking.WebApp.Interfaces.Service;
using BeautySalonBooking.WebApp.Middlewares;
using BeautySalonBooking.WebApp.Services;
using BeautySalonBooking.WebApp.Services.Categories;
using BeautySalonBooking.WebApp.Services.Common;
using BeautySalonBooking.WebApp.Services.Login;
using BeautySalonBooking.WebApp.Services.Roles;
using BeautySalonBooking.WebApp.Services.Services;
using BeautySalonBooking.WebApp.Settings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using MudBlazor.Services;

namespace BeautySalonBooking.WebApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // ==========================
            // Blazor
            // ==========================
            builder.Services
                .AddRazorComponents()
                .AddInteractiveServerComponents();

            // ==========================
            // Infrastructure
            // ==========================
            builder.Services.AddMemoryCache();

            builder.Services.Configure<ApiSettings>(
                builder.Configuration.GetSection("ApiSettings"));

            builder.Services.AddHttpClient<IApiClient, ApiClient>(client =>
            {
                client.Timeout = TimeSpan.FromSeconds(30);
                client.DefaultRequestHeaders.Accept.Add(
                    new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
            });

            builder.Services.AddMudServices();

            // ==========================
            // Storage
            // ==========================
            builder.Services.AddScoped<ProtectedLocalStorage>();

            // ==========================
            // Application Services
            // ==========================
            builder.Services.AddScoped<ITokenService, TokenService>();
            builder.Services.AddScoped<ISessionManager, SessionManager>();
            builder.Services.AddScoped<ILoginService, LoginService>();
            builder.Services.AddScoped<IRoleService, RoleService>();
            builder.Services.AddScoped<ICategoryService, CategoryService>();
            builder.Services.AddScoped<IServiceAppService, ServiceAppService>();

            // ==========================
            // Blazor Authentication
            // ==========================
            // ما فقط به AuthorizationCore برای Blazor نیاز داریم.
            // چون API جداست و توکن رو سمت کلاینت مدیریت می‌کنیم،
            // نیازی به AddAuthentication (Cookie یا Fake) نداریم.
            builder.Services.AddAuthorizationCore();
            builder.Services.AddCascadingAuthenticationState();

            builder.Services.AddScoped<CustomAuthenticationStateProvider>();
            builder.Services.AddScoped<AuthenticationStateProvider>(
                sp => sp.GetRequiredService<CustomAuthenticationStateProvider>());
            builder.Services.AddSingleton<IAuthorizationMiddlewareResultHandler, BlazorAuthorizationMiddlewareResultHandler>();

            // ==========================
            // Build
            // ==========================
            var app = builder.Build();

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            // ⚠️ نکته کلیدی: 
            // ما هیچ UseAuthentication یا UseAuthorization اینجا نداریم.
            // این یعنی Kestrel هیچ‌وقت به خاطر [Authorize] خطای 401 نمیده.
            // کنترل کامل دست AuthorizeRouteView در Blazor است.

            app.UseAntiforgery();

            app.MapRazorComponents<App>()
      .AddInteractiveServerRenderMode()
      .AllowAnonymous(); // ✅ این خط را اضافه کنید

            app.Run();
        }
    }
}