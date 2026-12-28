namespace HRM.Offboarding.Common;

/// <summary>The document library of a case. HR only (FEAT-OFB-001).</summary>
internal sealed class LibraryViews(CaseScope scope, IRecordRepository records, ResponseBuilder responses)
{
    public async Task<Result<OffboardingLibraryResponse>> ListAsync(long processId, LibraryKind kind, CancellationToken cancellationToken)
    {
        var loaded = await scope.LoadForHrAsync(processId, "view the document library", cancellationToken);
        if (loaded.IsFailure)
        {
            return Fail.Forward<OffboardingLibraryResponse>(loaded);
        }

        var items = await records.ListLibraryAsync(processId, kind, cancellationToken);
        var mapper = await responses.RecordsAsync(items.Select(i => (long?)i.CreatedBy), cancellationToken);
        return Result.Success(new OffboardingLibraryResponse(items.Select(mapper.ToResponse).ToList()));
    }
}
