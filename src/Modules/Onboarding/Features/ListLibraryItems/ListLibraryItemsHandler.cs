namespace HRM.Onboarding.Features.ListLibraryItems;

internal sealed class ListLibraryItemsHandler(
    IProcessRepository processes, IProcessRecordRepository records, NameBookFactory names, ICurrentUser user)
    : IRequestHandler<ListLibraryItemsQuery, Result<LibraryListResponse>>
{
    public async Task<Result<LibraryListResponse>> Handle(ListLibraryItemsQuery request, CancellationToken cancellationToken)
    {
        if (!OnboardingAccess.CanView(user))
        {
            return Fail.Denied<LibraryListResponse>("Only HR can view the documents of a process.");
        }

        if (await processes.FindAsync(request.ProcessId, cancellationToken) is not { } process)
        {
            return Fail.NotFound<LibraryListResponse>("Process", request.ProcessId);
        }

        var items = await records.ListLibraryAsync(process.Id, request.ExportsOnly ? LibraryKind.Export : null, cancellationToken);
        var book = await names.ForAsync([process], items.Select(i => (long?)i.CreatedBy), cancellationToken);
        return Result<LibraryListResponse>.Success(
            new LibraryListResponse(items.Select(i => LibraryItemResponse.From(i, process, book)).ToList()));
    }
}
