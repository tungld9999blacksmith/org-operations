using System.Globalization;
using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace HRM.Platform.Infrastructure.Security;

/// <summary>
/// Xác thực giả lập cho phát triển cục bộ, KHÔNG có chữ ký. Chỉ đăng ký khi
/// <c>Authentication:DevHeader:Enabled = true</c> và môi trường là Development (xem <see cref="HrmAuthenticationExtensions"/>).
/// Gửi <c>X-Dev-User-Id: 1</c> và <c>X-Dev-Roles: ONB_HR</c> để đóng vai người dùng.
/// </summary>
internal sealed class DevHeaderAuthenticationHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory loggerFactory,
    UrlEncoder encoder)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, loggerFactory, encoder)
{
    public const string SchemeName = "DevHeader";
    public const string UserIdHeader = "X-Dev-User-Id";
    public const string RolesHeader = "X-Dev-Roles";

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.TryGetValue(UserIdHeader, out var userIdValues)
            || !long.TryParse(userIdValues.ToString(), NumberStyles.None, CultureInfo.InvariantCulture, out var userId)
            || userId <= 0)
        {
            return Task.FromResult(AuthenticateResult.NoResult());
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, userId.ToString(CultureInfo.InvariantCulture)),
        };

        if (Request.Headers.TryGetValue(RolesHeader, out var roleValues))
        {
            claims.AddRange(roleValues.ToString()
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(role => new Claim(ClaimTypes.Role, role)));
        }

        var ticket = new AuthenticationTicket(
            new ClaimsPrincipal(new ClaimsIdentity(claims, SchemeName)), SchemeName);
        return Task.FromResult(AuthenticateResult.Success(ticket));
    }
}
