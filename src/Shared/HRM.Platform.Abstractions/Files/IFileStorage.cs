namespace HRM.Platform.Abstractions.Files;

/// <summary>
/// Kho tệp (ADR-008, ADR-024). Một API duy nhất cho đĩa cục bộ (dev) và S3/MinIO (staging, production);
/// đổi nhà cung cấp chỉ đổi cấu hình <c>Storage:Provider</c>. Database chỉ lưu <c>fileKey</c>.
/// </summary>
public interface IFileStorage
{
    /// <summary>Lưu tệp và trả về khoá tệp (<c>fileKey</c>) ổn định, không chứa tên gốc do người dùng nhập.</summary>
    Task<string> SaveAsync(Stream content, string fileName, string contentType, CancellationToken cancellationToken = default);

    Task<Stream> OpenReadAsync(string fileKey, CancellationToken cancellationToken = default);

    Task<bool> ExistsAsync(string fileKey, CancellationToken cancellationToken = default);

    Task DeleteAsync(string fileKey, CancellationToken cancellationToken = default);

    /// <summary>
    /// URL tải ký có hạn (ADR-008). Trả null khi nhà cung cấp không có URL ký (đĩa cục bộ):
    /// khi đó API phải phục vụ tệp qua <see cref="OpenReadAsync"/>.
    /// </summary>
    Task<Uri?> CreateDownloadUrlAsync(string fileKey, TimeSpan validFor, CancellationToken cancellationToken = default);
}
