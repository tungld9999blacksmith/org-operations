namespace HRM.Offboarding.Features.ListOffboardingLibrary;

internal sealed class ListOffboardingLibraryHandler(LibraryViews library)
    : IRequestHandler<ListOffboardingLibraryQuery, Result<OffboardingLibraryResponse>>
{
    public Task<Result<OffboardingLibraryResponse>> Handle(ListOffboardingLibraryQuery request, CancellationToken cancellationToken) =>
        library.ListAsync(request.CaseId, LibraryKind.Import, cancellationToken);
}
