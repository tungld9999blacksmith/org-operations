namespace HRM.Platform.Infrastructure.Storage;

/// <summary>Mục "Storage" trong cấu hình (ADR-008). Khoá truy cập S3 đặt ở secret store, không commit.</summary>
public sealed class StorageOptions
{
    public const string SectionName = "Storage";

    public StorageProvider Provider { get; init; } = StorageProvider.Local;

    public LocalStorageOptions Local { get; init; } = new();

    public S3StorageOptions S3 { get; init; } = new();
}

public enum StorageProvider
{
    /// <summary>Đĩa cục bộ, dùng khi dev chạy không có MinIO.</summary>
    Local,

    /// <summary>S3 API: MinIO (dev, qua AppHost/docker) hoặc AWS S3 (production).</summary>
    S3,
}

public sealed class LocalStorageOptions
{
    public string RootPath { get; init; } = "data/files";
}

public sealed class S3StorageOptions
{
    /// <summary>Endpoint S3. MinIO local: http://localhost:9000. AWS S3: để trống không được, đặt endpoint vùng.</summary>
    public string ServiceUrl { get; init; } = "http://localhost:9000";

    /// <summary>Bucket phải tồn tại trước khi chạy (tạo bằng script hạ tầng).</summary>
    public string Bucket { get; init; } = "hrm-files";

    public string AccessKey { get; init; } = "";

    public string SecretKey { get; init; } = "";

    public string Region { get; init; } = "us-east-1";

    /// <summary>MinIO cần path-style (http://host/bucket/key).</summary>
    public bool ForcePathStyle { get; init; } = true;
}
