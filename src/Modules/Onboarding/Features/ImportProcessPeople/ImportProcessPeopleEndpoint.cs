using HRM.Onboarding.Common.Files;

namespace HRM.Onboarding.Features.ImportProcessPeople;

internal sealed class ImportProcessPeopleEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/onboarding/processes/{processId:long}/people/import",
                async (long processId, IFormFile file, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new ImportProcessPeopleCommand(processId, await UploadedFile.FromAsync(file, cancellationToken)), cancellationToken))
                        .ToHttpResult())
            .WithName("importProcessPeople")
            .WithTags("Processes")
            .Produces<PeopleImportResponse>()
            .DisableAntiforgery()
            .RequireAuthorization();
}
