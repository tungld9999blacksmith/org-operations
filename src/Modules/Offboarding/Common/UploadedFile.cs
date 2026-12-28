namespace HRM.Offboarding.Common;

/// <summary>A signed copy from a multipart request, read into memory. A file over the limit is not read.</summary>
internal sealed record UploadedFile(string Name, long Length, byte[] Content)
{
    public const long MaxBytes = 10 * 1024 * 1024;

    /// <summary>Type found from the content. The name and the type sent by the browser are not trusted.</summary>
    public string? ContentType { get; } =
        Content.AsSpan().StartsWith("%PDF-"u8) ? "application/pdf"
        : Content.AsSpan().StartsWith((ReadOnlySpan<byte>)[0xFF, 0xD8, 0xFF]) ? "image/jpeg"
        : Content.AsSpan().StartsWith((ReadOnlySpan<byte>)[0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]) ? "image/png"
        : null;

    public string? Problem =>
        Length > MaxBytes ? "Select a file of at most 10 MB."
        : Length == 0 ? "The file is empty."
        : ContentType is null ? "Select a PDF, JPEG or PNG file."
        : null;

    public static async Task<UploadedFile> FromAsync(IFormFile file, CancellationToken cancellationToken)
    {
        // Browsers may send a path; keep only the last part.
        var name = Path.GetFileName(file.FileName.Replace('\\', '/'));
        name = string.IsNullOrWhiteSpace(name) ? "file" : name.Length > 200 ? name[^200..] : name;
        if (file.Length > MaxBytes)
        {
            return new UploadedFile(name, file.Length, []);
        }

        using var buffer = new MemoryStream((int)file.Length);
        await file.CopyToAsync(buffer, cancellationToken);
        return new UploadedFile(name, file.Length, buffer.ToArray());
    }
}
