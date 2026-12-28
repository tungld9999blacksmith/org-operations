namespace HRM.Offboarding.Features.AddLeavers;

internal sealed class AddLeaversEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/offboarding/cases/{caseId:long}/leavers",
                async (long caseId, LeaversAddBody body, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new AddLeaversCommand(caseId, body), cancellationToken)).ToHttpResult())
            .WithName("addLeavers")
            .WithTags("Cases")
            .Produces<CaseDetailResponse>()
            .RequireAuthorization();
}
