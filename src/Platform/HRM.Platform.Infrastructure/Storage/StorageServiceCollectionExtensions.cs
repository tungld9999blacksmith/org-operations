using Amazon.Runtime;
using Amazon.S3;
using HRM.Platform.Abstractions.Files;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace HRM.Platform.Infrastructure.Storage;

public static class StorageServiceCollectionExtensions
{
    /// <summary>Selects IFileStorage by Storage:Provider. Modules inject only IFileStorage (ADR-024).</summary>
    public static IServiceCollection AddHrmStorage(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<StorageOptions>().Bind(configuration.GetSection(StorageOptions.SectionName));

        var provider = configuration.GetSection(StorageOptions.SectionName).Get<StorageOptions>()?.Provider ?? StorageProvider.Local;
        if (provider == StorageProvider.S3)
        {
            services.AddSingleton<IAmazonS3>(sp =>
            {
                var s3 = sp.GetRequiredService<IOptions<StorageOptions>>().Value.S3;
                var credentials = new BasicAWSCredentials(s3.AccessKey, s3.SecretKey);
                return new AmazonS3Client(credentials, new AmazonS3Config
                {
                    ServiceURL = s3.ServiceUrl,
                    ForcePathStyle = s3.ForcePathStyle,
                    AuthenticationRegion = s3.Region,
                });
            });
            services.AddSingleton<IFileStorage, S3FileStorage>();
        }
        else
        {
            services.AddSingleton<IFileStorage, LocalFileStorage>();
        }

        return services;
    }
}
