namespace HRM.Onboarding.Common.Files;

/// <summary>A file from a multipart request, read into memory. A file over the limit is not read.</summary>
internal sealed record UploadedFile(string Name, long Length, byte[] Content)
{
    public const long MaxBytes = 10 * 1024 * 1024;
    public const string Pdf = "application/pdf";
    public const string Jpeg = "image/jpeg";
    public const string Png = "image/png";
    public const string Csv = "text/csv";
    public const string Xlsx = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
    private const string Docx = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
    private const string Pptx = "application/vnd.openxmlformats-officedocument.presentationml.presentation";

    public static readonly string[] Scans = [Pdf, Jpeg, Png];
    public static readonly string[] PeopleLists = [Csv, Xlsx, .. Scans];
    public static readonly string[] LibraryFiles = [Xlsx, Docx, Pptx, .. Scans];

    /// <summary>Type found from the content. The name and the type sent by the browser are not trusted.</summary>
    public string? ContentType { get; } = Detect(Name, Content);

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

    /// <returns>What to fix, or null when the file can be used.</returns>
    public string? Problem(string[] allowed, string allowedText) =>
        Length > MaxBytes ? "Select a file of at most 10 MB."
        : Length == 0 ? "The file is empty."
        : ContentType is null || !allowed.Contains(ContentType) ? $"Select a {allowedText} file."
        : null;

    private static string? Detect(string name, byte[] content)
    {
        ReadOnlySpan<byte> bytes = content;
        if (bytes.StartsWith("%PDF-"u8))
        {
            return Pdf;
        }

        if (bytes.StartsWith((ReadOnlySpan<byte>)[0xFF, 0xD8, 0xFF]))
        {
            return Jpeg;
        }

        if (bytes.StartsWith((ReadOnlySpan<byte>)[0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]))
        {
            return Png;
        }

        var extension = Path.GetExtension(name).ToLowerInvariant();
        if (bytes.StartsWith((ReadOnlySpan<byte>)[0x50, 0x4B, 0x03, 0x04]))
        {
            return extension switch { ".xlsx" => Xlsx, ".docx" => Docx, ".pptx" => Pptx, _ => null };
        }

        return extension == ".csv" && !content.Contains((byte)0) ? Csv : null;
    }
}
