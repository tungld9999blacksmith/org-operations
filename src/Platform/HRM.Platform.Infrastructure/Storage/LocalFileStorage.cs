using HRM.Platform.Abstractions.Files;
using Microsoft.Extensions.Options;

namespace HRM.Platform.Infrastructure.Storage;

/// <summary>
/// File storage on disk for development. Paths always stay inside the root directory (checked after combining).
/// <c>contentType</c> is not stored because the disk has no metadata; the API serving the file must set the header itself.
/// </summary>
internal sealed class LocalFileStorage : IFileStorage
{
    private const int BufferSize = 81920;

    private readonly string _root;

    public LocalFileStorage(IOptions<StorageOptions> options)
    {
        _root = Path.GetFullPath(options.Value.Local.RootPath);
    }

    public async Task<string> SaveAsync(Stream content, string fileName, string contentType, CancellationToken cancellationToken = default)
    {
        var key = StorageKey.Create(fileName, DateTimeOffset.UtcNow);
        var path = ResolvePath(key);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);

        await using var target = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None, BufferSize, useAsync: true);
        await content.CopyToAsync(target, cancellationToken);
        return key;
    }

    public Task<Stream> OpenReadAsync(string fileKey, CancellationToken cancellationToken = default)
    {
        var path = ResolvePath(fileKey);
        Stream stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, BufferSize, useAsync: true);
        return Task.FromResult(stream);
    }

    public Task<bool> ExistsAsync(string fileKey, CancellationToken cancellationToken = default) =>
        Task.FromResult(File.Exists(ResolvePath(fileKey)));

    public Task DeleteAsync(string fileKey, CancellationToken cancellationToken = default)
    {
        var path = ResolvePath(fileKey);
        if (File.Exists(path))
        {
            File.Delete(path);
        }

        return Task.CompletedTask;
    }

    /// <summary>The local disk has no signed URL; returns null per the IFileStorage contract.</summary>
    public Task<Uri?> CreateDownloadUrlAsync(string fileKey, TimeSpan validFor, CancellationToken cancellationToken = default)
    {
        ResolvePath(fileKey);
        return Task.FromResult<Uri?>(null);
    }

    private string ResolvePath(string fileKey)
    {
        StorageKey.Validate(fileKey);
        var full = Path.GetFullPath(Path.Combine(_root, fileKey));
        if (!full.StartsWith(_root + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("The file path is outside the storage folder.");
        }

        return full;
    }
}
