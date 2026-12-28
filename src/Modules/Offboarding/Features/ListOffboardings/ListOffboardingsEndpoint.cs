namespace HRM.Offboarding.Features.ListOffboardings;

internal sealed class ListOffboardingsEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapGet("/offboarding/cases",
                async (string? status, string? timeStatus, int? page, int? pageSize, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new ListOffboardingsQuery(status, timeStatus, page ?? 1, pageSize ?? 20), cancellationToken)).ToHttpResult())
            .WithName("listOffboardings")
            .WithTags("Cases")
            .Produces<CasePageResponse>()
            .RequireAuthorization();
}
