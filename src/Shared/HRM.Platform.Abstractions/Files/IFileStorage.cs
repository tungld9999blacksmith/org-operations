namespace HRM.Platform.Abstractions.Files;

/// <summary>
/// File storage (ADR-008, ADR-024). One API for local disk (dev) and S3/MinIO (staging, production);
/// changing provider only changes the <c>Storage:Provider</c> configuration. The database stores only the <c>fileKey</c>.
/// </summary>
public interface IFileStorage
{
    /// <summary>Stores a file and returns a stable file key (<c>fileKey</c>) that does not contain the user-supplied original name.</summary>
    Task<string> SaveAsync(Stream content, string fileName, string contentType, CancellationToken cancellationToken = default);

    Task<Stream> OpenReadAsync(string fileKey, CancellationToken cancellationToken = default);

    Task<bool> ExistsAsync(string fileKey, CancellationToken cancellationToken = default);

    Task DeleteAsync(string fileKey, CancellationToken cancellationToken = default);

    /// <summary>
    /// Signed download URL with expiry (ADR-008). Returns null when the provider has no signed URLs (local disk):
    /// in that case the API must serve the file through <see cref="OpenReadAsync"/>.
    /// </summary>
    Task<Uri?> CreateDownloadUrlAsync(string fileKey, TimeSpan validFor, CancellationToken cancellationToken = default);
}
