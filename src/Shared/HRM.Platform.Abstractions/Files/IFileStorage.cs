namespace HRM.Platform.Abstractions.Files;

/// <summary>Kho tệp (ADR-008): đĩa cục bộ khi dev, S3/MinIO khi chạy thật.</summary>
public interface IFileStorage
{
    Task<string> SaveAsync(Stream content, string fileName, string contentType, CancellationToken cancellationToken = default);
    Task<Stream> OpenReadAsync(string fileKey, CancellationToken cancellationToken = default);
}
