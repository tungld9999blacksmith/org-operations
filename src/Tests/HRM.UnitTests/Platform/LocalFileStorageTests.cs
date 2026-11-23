using System.Text;
using HRM.Platform.Infrastructure.Storage;
using Microsoft.Extensions.Options;

namespace HRM.UnitTests.Platform;

public sealed class LocalFileStorageTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "hrm-storage-tests", Guid.NewGuid().ToString("N"));
    private readonly LocalFileStorage _storage;

    public LocalFileStorageTests()
    {
        _storage = new LocalFileStorage(Options.Create(new StorageOptions
        {
            Provider = StorageProvider.Local,
            Local = new LocalStorageOptions { RootPath = _root },
        }));
    }

    [Fact]
    public async Task Save_then_read_then_delete_round_trip()
    {
        var bytes = Encoding.UTF8.GetBytes("hồ sơ nhân sự");
        using var content = new MemoryStream(bytes);

        var key = await _storage.SaveAsync(content, "Hợp đồng.PDF", "application/pdf");

        Assert.Matches(@"^\d{4}/\d{2}/[0-9a-f]{32}\.pdf$", key);
        Assert.True(await _storage.ExistsAsync(key));

        await using (var read = await _storage.OpenReadAsync(key))
        using (var buffer = new MemoryStream())
        {
            await read.CopyToAsync(buffer);
            Assert.Equal(bytes, buffer.ToArray());
        }

        await _storage.DeleteAsync(key);
        Assert.False(await _storage.ExistsAsync(key));
    }

    [Fact]
    public async Task Download_url_is_not_available_on_local_disk()
    {
        using var content = new MemoryStream([1, 2, 3]);
        var key = await _storage.SaveAsync(content, "a.bin", "application/octet-stream");

        Assert.Null(await _storage.CreateDownloadUrlAsync(key, TimeSpan.FromMinutes(5)));
    }

    [Theory]
    [InlineData("../secret.txt")]
    [InlineData("2026/11/../../../etc/passwd")]
    [InlineData("2026/11/not-a-guid.txt")]
    public async Task Rejects_keys_outside_the_storage_format(string key)
    {
        await Assert.ThrowsAsync<ArgumentException>(() => _storage.ExistsAsync(key));
    }

    public void Dispose()
    {
        if (Directory.Exists(_root))
        {
            Directory.Delete(_root, recursive: true);
        }
    }
}
