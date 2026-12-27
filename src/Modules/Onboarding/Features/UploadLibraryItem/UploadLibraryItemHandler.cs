using HRM.Onboarding.Common.Files;

namespace HRM.Onboarding.Features.UploadLibraryItem;

internal sealed class UploadLibraryItemHandler(
    IProcessRepository processes, IProcessRecordRepository records, IFileStorage files, NameBookFactory names, IAuditLog audit,
    IUnitOfWork unitOfWork, ICurrentUser user, IClock clock)
    : IRequestHandler<UploadLibraryItemCommand, Result<LibraryItemResponse>>
{
    public async Task<Result<LibraryItemResponse>> Handle(UploadLibraryItemCommand request, CancellationToken cancellationToken)
    {
        if (!OnboardingAccess.CanView(user))
        {
            return Fail.Denied<LibraryItemResponse>("Only HR can add documents to a process.");
        }

        if (await processes.FindAsync(request.ProcessId, cancellationToken) is not { } process)
        {
            return Fail.NotFound<LibraryItemResponse>("Process", request.ProcessId);
        }

        var file = request.File;
        if (file.Problem(UploadedFile.LibraryFiles, "PDF, Word, Excel, PowerPoint, JPG or PNG") is { } problem)
        {
            return Fail.Invalid<LibraryItemResponse>(problem, "file");
        }

        var fileKey = await files.SaveAsync(new MemoryStream(file.Content), file.Name, file.ContentType!, cancellationToken);
        var item = LibraryItem.Import(process.Id, file.Name, file.ContentType!, fileKey, request.Note, user.UserId, clock.UtcNow);
        records.Add(item);
        audit.Add("LIBRARY_ITEM_ADDED", "process", process.Id);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<LibraryItemResponse>.Success(
            LibraryItemResponse.From(item, process, await names.ForAsync([process], [user.UserId], cancellationToken)));
    }
}
