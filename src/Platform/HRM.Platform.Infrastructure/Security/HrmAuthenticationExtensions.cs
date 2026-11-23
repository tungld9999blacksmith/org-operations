using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace HRM.Platform.Infrastructure.Security;

/// <summary>
/// Xác thực JWT (OIDC, ADR-016). Endpoint khai báo <c>RequireAuthorization()</c>; vai trò kiểm trong handler.
/// Không đặt fallback policy: SPA và /health không được yêu cầu đăng nhập.
/// </summary>
public static class HrmAuthenticationExtensions
{
    public const string AuthorityKey = "Authentication:Authority";
    public const string AudienceKey = "Authentication:Audience";
    public const string DevHeaderEnabledKey = "Authentication:DevHeader:Enabled";

    public static IServiceCollection AddHrmAuthentication(
        this IServiceCollection services, IConfiguration configuration, IHostEnvironment environment)
    {
        var devHeader = configuration.GetValue<bool>(DevHeaderEnabledKey);
        if (devHeader && !environment.IsDevelopment())
        {
            throw new InvalidOperationException(
                $"{DevHeaderEnabledKey} chỉ được bật ở môi trường Development. Môi trường hiện tại: {environment.EnvironmentName}.");
        }

        var builder = services.AddAuthentication(devHeader
                ? DevHeaderAuthenticationHandler.SchemeName
                : JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                // Thiếu Authority thì mọi token bị từ chối (401); không có đường vòng.
                options.Authority = configuration[AuthorityKey];
                options.Audience = configuration[AudienceKey];
                options.RequireHttpsMetadata = !environment.IsDevelopment();
            });

        if (devHeader)
        {
            builder.AddScheme<AuthenticationSchemeOptions, DevHeaderAuthenticationHandler>(
                DevHeaderAuthenticationHandler.SchemeName, _ => { });
        }

        services.AddAuthorization();
        return services;
    }
}
