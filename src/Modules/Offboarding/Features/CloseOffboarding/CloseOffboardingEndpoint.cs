namespace HRM.Offboarding.Features.CloseOffboarding;

internal sealed class CloseOffboardingEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/offboarding/cases/{caseId:long}/close",
                async (long caseId, CaseCloseBody? body, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new CloseOffboardingCommand(caseId, body ?? new CaseCloseBody(null, null, null)), cancellationToken)).ToHttpResult())
            .WithName("closeOffboarding")
            .WithTags("Cases")
            .Produces<CaseDetailResponse>()
            .RequireAuthorization();
}
