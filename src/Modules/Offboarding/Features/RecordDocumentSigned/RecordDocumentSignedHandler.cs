namespace HRM.Offboarding.Features.RecordDocumentSigned;

internal sealed class RecordDocumentSignedHandler(
    CaseScope scope, IRecordRepository records, IFileStorage files, IAuditLog audit, IUnitOfWork unitOfWork, ICurrentUser user, IClock clock,
    OffboardingSchedule schedule)
    : IRequestHandler<RecordDocumentSignedCommand, Result<OffboardingDocumentResponse>>
{
    private static readonly string[] Roles = [OffboardingRoles.OfbHr];

    public async Task<Result<OffboardingDocumentResponse>> Handle(RecordDocumentSignedCommand request, CancellationToken cancellationToken)
    {
        if (!scope.IsHr)
        {
            return Fail.Denied<OffboardingDocumentResponse>("Only HR can record a signature.");
        }

        var document = await records.FindAsync<OffboardingDocument>(request.DocumentId, cancellationToken);
        var loaded = document is null ? null : await scope.LoadLeaverAsync(document.LeaverId, Roles, (v, _) => v.IsHr, cancellationToken);
        if (document is null || loaded!.IsFailure)
        {
            return Fail.NotFound<OffboardingDocumentResponse>("Document", request.DocumentId);
        }

        var now = clock.UtcNow;
        var today = schedule.LocalDate(now);
        var signedAt = request.SignedAt ?? today;
        if (signedAt > today)
        {
            return Fail.Invalid<OffboardingDocumentResponse>("Select today or an earlier date.", "signedAt");
        }

        if (request.File?.Problem is { } problem)
        {
            return Fail.Invalid<OffboardingDocumentResponse>(problem, "file");
        }

        if (request.File is not { } file)
        {
            return await SaveAsync(document, loaded.Value.Process, null, null, signedAt, now, cancellationToken);
        }

        // The state is checked first, so that a refused request does not store a file.
        if (document.Status == OffboardingDocStatus.Draft || document.SignatureRecordedAt is not null)
        {
            return Fail.Forward<OffboardingDocumentResponse>(document.RecordSignature(signedAt, null, now));
        }

        var fileKey = await files.SaveAsync(new MemoryStream(file.Content), file.Name, file.ContentType!, cancellationToken);
        try
        {
            return await SaveAsync(document, loaded.Value.Process, file, fileKey, signedAt, now, cancellationToken);
        }
        catch
        {
            await files.DeleteAsync(fileKey, CancellationToken.None);
            throw;
        }
    }

    private async Task<Result<OffboardingDocumentResponse>> SaveAsync(
        OffboardingDocument document, OffboardingProcess process, UploadedFile? file, string? fileKey, DateOnly signedAt, DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        var stored = file is null ? null : new StoredFileRecord(file.Name, file.ContentType!, fileKey!, user.UserId, now);
        var recorded = document.RecordSignature(signedAt, stored, now);
        if (recorded.IsFailure)
        {
            return Fail.Forward<OffboardingDocumentResponse>(recorded);
        }

        if (file is not null)
        {
            records.Add(LibraryItem.Import(process.Id, ApiNames.Of(document.DocType), file.Name, fileKey!, user.UserId, now));
        }

        audit.Add("DOCUMENT_SIGNED", "offboarding_document", document.Id);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(RecordMapper.ToResponse(document));
    }
}
