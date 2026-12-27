using System.Text;
using HRM.Onboarding.Common.Files;

namespace HRM.Onboarding.Features.GetLibraryFile;

internal sealed class GetLibraryFileHandler(IProcessRecordRepository records, IFileStorage files, ICurrentUser user)
    : IRequestHandler<GetLibraryFileQuery, Result<StoredFile>>
{
    public async Task<Result<StoredFile>> Handle(GetLibraryFileQuery request, CancellationToken cancellationToken)
    {
        if (!OnboardingAccess.CanView(user))
        {
            return Fail.Denied<StoredFile>("Only HR can open the documents of a process.");
        }

        if (await records.FindLibraryItemAsync(request.ProcessId, request.ItemId, cancellationToken) is not { } item)
        {
            return Fail.NotFound<StoredFile>("Document", request.ItemId);
        }

        return Result<StoredFile>.Success(item.FileKey is { } fileKey
            ? new StoredFile(await files.OpenReadAsync(fileKey, cancellationToken), item.ContentType, item.Name)
            : new StoredFile(new MemoryStream(Encoding.UTF8.GetBytes(item.Content!)), item.ContentType, $"{item.Name}.txt"));
    }
}
