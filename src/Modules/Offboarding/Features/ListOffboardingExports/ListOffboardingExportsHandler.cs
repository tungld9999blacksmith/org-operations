namespace HRM.Offboarding.Features.ListOffboardingExports;

internal sealed class ListOffboardingExportsHandler(LibraryViews library)
    : IRequestHandler<ListOffboardingExportsQuery, Result<OffboardingLibraryResponse>>
{
    public Task<Result<OffboardingLibraryResponse>> Handle(ListOffboardingExportsQuery request, CancellationToken cancellationToken) =>
        library.ListAsync(request.CaseId, LibraryKind.Export, cancellationToken);
}
