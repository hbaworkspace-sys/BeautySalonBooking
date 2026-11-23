using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using System.Text.Encodings.Web;

namespace BeautySalonBooking.WebApp.Middlewares
{

    public class FakeAuthHandler : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        public FakeAuthHandler(
            IOptionsMonitor<AuthenticationSchemeOptions> options,
            ILoggerFactory logger,
            UrlEncoder encoder)
            : base(options, logger, encoder) { }

        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            // هیچ‌وقت احراز هویت انجام نمی‌دهد، به لایه بالایی اجازه می‌دهد تصمیم بگیرد
            return Task.FromResult(AuthenticateResult.NoResult());
        }
    }
}
