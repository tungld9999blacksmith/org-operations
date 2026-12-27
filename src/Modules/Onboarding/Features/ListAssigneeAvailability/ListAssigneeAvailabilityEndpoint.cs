namespace HRM.Onboarding.Features.ListAssigneeAvailability;

internal sealed class ListAssigneeAvailabilityEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapGet("/onboarding/assignees/availability",
                async (DateTimeOffset from, DateTimeOffset to, long? departmentId, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new ListAssigneeAvailabilityQuery(from, to, departmentId), cancellationToken)).ToHttpResult())
            .WithName("listAssigneeAvailability")
            .WithTags("Assignments")
            .Produces<AvailabilityListResponse>()
            .RequireAuthorization();
}
