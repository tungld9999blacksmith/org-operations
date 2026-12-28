namespace HRM.Offboarding.Features.RecordAssetReturn;

internal sealed class RecordAssetReturnEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/offboarding/returns/{returnItemId:long}",
                async (long returnItemId, ReturnRecordBody body, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new RecordAssetReturnCommand(returnItemId, body), cancellationToken)).ToHttpResult())
            .WithName("recordAssetReturn")
            .WithTags("Recovery")
            .Produces<ReturnItemResponse>()
            .RequireAuthorization();
}
