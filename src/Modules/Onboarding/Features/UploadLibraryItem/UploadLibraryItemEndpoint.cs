using HRM.Onboarding.Common.Files;
using Microsoft.AspNetCore.Mvc;

namespace HRM.Onboarding.Features.UploadLibraryItem;

internal sealed class UploadLibraryItemEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/onboarding/processes/{processId:long}/library",
                async (long processId, IFormFile file, [FromForm] string? note, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new UploadLibraryItemCommand(processId, await UploadedFile.FromAsync(file, cancellationToken), note), cancellationToken))
                        .ToHttpResult(item => Results.Created((string?)null, item)))
            .WithName("uploadLibraryItem")
            .WithTags("Library")
            .Produces<LibraryItemResponse>(StatusCodes.Status201Created)
            .DisableAntiforgery()
            .RequireAuthorization();
}
