namespace HRM.Onboarding.Domain.Library;

internal enum LibraryKind
{
    Import,
    Export,
}

/// <summary>
/// A document of the process: imported by HR, or exported when HR sent it or applied it (BR-ONB-19).
/// Exports store text; imports store a file.
/// </summary>
internal sealed class LibraryItem : Entity
{
    public const int MaxNameLength = 255;

    private LibraryItem() { }

    public static LibraryItem Import(long processId, string name, string contentType, string fileKey, string? note, long actorId, DateTimeOffset now) =>
        new()
        {
            ProcessId = processId,
            Kind = LibraryKind.Import,
            DocType = "FILE",
            Name = Limit(name),
            Source = string.IsNullOrWhiteSpace(note) ? null : note.Trim(),
            ContentType = contentType,
            FileKey = fileKey,
            CreatedBy = actorId,
            CreatedAt = now,
        };

    public static LibraryItem Export(
        long processId, string docType, string name, string source, string content, bool aiGenerated, long actorId, DateTimeOffset now) =>
        new()
        {
            ProcessId = processId,
            Kind = LibraryKind.Export,
            DocType = docType,
            Name = Limit(name),
            Source = source,
            ContentType = "text/plain; charset=utf-8",
            Content = content,
            AiGenerated = aiGenerated,
            CreatedBy = actorId,
            CreatedAt = now,
        };

    public long ProcessId { get; private set; }
    public LibraryKind Kind { get; private set; }
    public string DocType { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string? Source { get; private set; }
    public string ContentType { get; private set; } = string.Empty;
    public string? FileKey { get; private set; }
    public string? Content { get; private set; }
    public bool AiGenerated { get; private set; }
    public long CreatedBy { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    private static string Limit(string name) => name.Trim() is var text && text.Length > MaxNameLength ? text[..MaxNameLength] : name.Trim();
}
