namespace HRM.Onboarding.Common.Documents;

/// <summary>OCR did not finish during the upload; it continues after the commit.</summary>
internal sealed record DocumentOcrRequested(string FileKey, DateTimeOffset OccurredAt) : IIntegrationEvent
{
    public Guid Id { get; init; } = Guid.NewGuid();
}

internal sealed class DocumentOcrRequestedHandler(
    ICaseRecordRepository records, IProcessRepository processes, IFileStorage files, DocumentReader reader, IUnitOfWork unitOfWork, IClock clock)
    : IIntegrationEventHandler<DocumentOcrRequested>
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(30);

    /// <summary>After this time the new hire types the values, so an engine that is down never blocks the submission.</summary>
    private static readonly TimeSpan GiveUpAfter = TimeSpan.FromMinutes(10);

    public async Task HandleAsync(DocumentOcrRequested integrationEvent, CancellationToken cancellationToken)
    {
        // Already read, or replaced by a newer upload.
        if (await records.FindDocumentByFileAsync(integrationEvent.FileKey, cancellationToken) is not { OcrPending: true } document
            || await processes.FindByCaseAsync(document.CaseId, cancellationToken) is not { } process)
        {
            return;
        }

        var person = process.PersonOf(process.FindCase(document.CaseId)!);
        await using var content = await files.OpenReadAsync(integrationEvent.FileKey, cancellationToken);
        if (await reader.ReadAsync(document, content, person.FullName, Timeout, cancellationToken) == OcrOutcome.Later)
        {
            if (clock.UtcNow - integrationEvent.OccurredAt < GiveUpAfter)
            {
                throw new TimeoutException("OCR has not finished; the outbox tries again.");
            }

            document.SkipOcr();
        }

        var all = await records.ListDocumentsAsync([document.CaseId], cancellationToken);
        reader.Check(document, all, person.FullName, process.StartDate);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
