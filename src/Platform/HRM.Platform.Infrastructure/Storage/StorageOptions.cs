namespace HRM.Platform.Infrastructure.Storage;

/// <summary>The "Storage" section of the configuration (ADR-008). S3 access keys go in the secret store, never committed.</summary>
public sealed class StorageOptions
{
    public const string SectionName = "Storage";

    public StorageProvider Provider { get; init; } = StorageProvider.Local;

    public LocalStorageOptions Local { get; init; } = new();

    public S3StorageOptions S3 { get; init; } = new();
}

public enum StorageProvider
{
    /// <summary>Local disk, used in development when MinIO is not running.</summary>
    Local,

    /// <summary>S3 API: MinIO (dev, via AppHost/docker) or AWS S3 (production).</summary>
    S3,
}

public sealed class LocalStorageOptions
{
    public string RootPath { get; init; } = "data/files";
}

public sealed class S3StorageOptions
{
    /// <summary>S3 endpoint. Local MinIO: http://localhost:9000. AWS S3: must not be left empty; set the regional endpoint.</summary>
    public string ServiceUrl { get; init; } = "http://localhost:9000";

    /// <summary>The bucket must exist before running (create it with the infrastructure script).</summary>
    public string Bucket { get; init; } = "hrm-files";

    public string AccessKey { get; init; } = "";

    public string SecretKey { get; init; } = "";

    public string Region { get; init; } = "us-east-1";

    /// <summary>MinIO needs path-style addressing (http://host/bucket/key).</summary>
    public bool ForcePathStyle { get; init; } = true;
}
