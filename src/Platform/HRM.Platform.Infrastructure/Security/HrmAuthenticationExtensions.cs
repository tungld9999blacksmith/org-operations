using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace HRM.Platform.Infrastructure.Security;

/// <summary>
/// JWT authentication (OIDC, ADR-016). Endpoints declare <c>RequireAuthorization()</c>; roles are checked in the handler.
/// Do not set a fallback policy: the SPA and /health must not require sign-in.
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
                $"{DevHeaderEnabledKey} can only be enabled in the Development environment. Current environment: {environment.EnvironmentName}.");
        }

        var builder = services.AddAuthentication(devHeader
                ? DevHeaderAuthenticationHandler.SchemeName
                : JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                // Without Authority every token is rejected (401); there is no bypass.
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
