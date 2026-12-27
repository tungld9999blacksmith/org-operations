namespace HRM.Onboarding.Features.ListSessions;

internal sealed class ListSessionsHandler(SessionAccess access, ICaseRecordRepository records)
    : IRequestHandler<ListSessionsQuery, Result<SessionListResponse>>
{
    public async Task<Result<SessionListResponse>> Handle(ListSessionsQuery request, CancellationToken cancellationToken)
    {
        if (!await access.CanRunAsync(cancellationToken))
        {
            return Fail.Denied<SessionListResponse>("Only HR Onboarding and Learning and Development can view sessions.");
        }

        var sessions = await records.ListSessionsBetweenAsync(request.From.ToUniversalTime(), request.To.ToUniversalTime(), cancellationToken);
        return Result<SessionListResponse>.Success(new SessionListResponse(await access.ToResponsesAsync(sessions, cancellationToken)));
    }
}
