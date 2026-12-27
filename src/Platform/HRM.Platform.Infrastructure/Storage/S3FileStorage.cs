using System.Net;
using Amazon.S3;
using Amazon.S3.Model;
using HRM.Platform.Abstractions.Files;
using Microsoft.Extensions.Options;

namespace HRM.Platform.Infrastructure.Storage;

/// <summary>
/// File storage over the S3 API (ADR-008): MinIO in development, AWS S3 in production. Same code, only the endpoint and keys differ.
/// Upload needs a stream with a known length (seekable), so the SDK can set Content-Length.
/// </summary>
internal sealed class S3FileStorage(IAmazonS3 s3, IOptions<StorageOptions> options) : IFileStorage
{
    private const int MaxPresignDays = 7;

    private readonly string _bucket = options.Value.S3.Bucket;

    public async Task<string> SaveAsync(Stream content, string fileName, string contentType, CancellationToken cancellationToken = default)
    {
        if (!content.CanSeek)
        {
            throw new ArgumentException("The upload stream must be seekable so its length is known.", nameof(content));
        }

        var key = StorageKey.Create(fileName, DateTimeOffset.UtcNow);
        await s3.PutObjectAsync(new PutObjectRequest
        {
            BucketName = _bucket,
            Key = key,
            InputStream = content,
            ContentType = contentType,
            AutoCloseStream = false,
        }, cancellationToken);

        return key;
    }

    public async Task<Stream> OpenReadAsync(string fileKey, CancellationToken cancellationToken = default)
    {
        StorageKey.Validate(fileKey);
        var response = await s3.GetObjectAsync(_bucket, fileKey, cancellationToken);
        return response.ResponseStream;
    }

    public async Task<bool> ExistsAsync(string fileKey, CancellationToken cancellationToken = default)
    {
        StorageKey.Validate(fileKey);
        try
        {
            await s3.GetObjectMetadataAsync(_bucket, fileKey, cancellationToken);
            return true;
        }
        catch (AmazonS3Exception ex) when (ex.StatusCode == HttpStatusCode.NotFound)
        {
            return false;
        }
    }

    public async Task DeleteAsync(string fileKey, CancellationToken cancellationToken = default)
    {
        StorageKey.Validate(fileKey);
        await s3.DeleteObjectAsync(_bucket, fileKey, cancellationToken);
    }

    public Task<Uri?> CreateDownloadUrlAsync(string fileKey, TimeSpan validFor, CancellationToken cancellationToken = default)
    {
        StorageKey.Validate(fileKey);
        if (validFor <= TimeSpan.Zero || validFor > TimeSpan.FromDays(MaxPresignDays))
        {
            throw new ArgumentOutOfRangeException(nameof(validFor), $"The signed URL lifetime must be within (0, {MaxPresignDays} days].");
        }

        var url = s3.GetPreSignedURL(new GetPreSignedUrlRequest
        {
            BucketName = _bucket,
            Key = fileKey,
            Verb = HttpVerb.GET,
            Expires = DateTime.UtcNow.Add(validFor),
        });

        return Task.FromResult<Uri?>(new Uri(url));
    }
}
