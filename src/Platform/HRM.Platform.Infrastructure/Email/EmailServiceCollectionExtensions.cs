using HRM.Platform.Abstractions.Email;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace HRM.Platform.Infrastructure.Email;

public static class EmailServiceCollectionExtensions
{
    public static IServiceCollection AddHrmEmail(this IServiceCollection services, IConfiguration configuration, IHostEnvironment environment)
    {
        var section = configuration.GetSection(EmailOptions.SectionName);
        services.AddOptions<EmailOptions>().Bind(section);

        var provider = section.Get<EmailOptions>()?.Provider ?? EmailProvider.None;
        if (provider == EmailProvider.Log && !environment.IsDevelopment())
        {
            throw new InvalidOperationException("Email:Provider = Log is allowed in Development only.");
        }

        return provider switch
        {
            EmailProvider.Smtp => services.AddSingleton<IEmailSender, SmtpEmailSender>(),
            EmailProvider.Log => services.AddSingleton<IEmailSender, LogEmailSender>(),
            _ => services.AddSingleton<IEmailSender, UnconfiguredEmailSender>(),
        };
    }
}
