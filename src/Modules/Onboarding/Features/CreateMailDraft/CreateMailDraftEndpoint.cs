namespace HRM.Onboarding.Features.CreateMailDraft;

internal sealed class CreateMailDraftEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/onboarding/cases/{caseId:long}/mail/drafts",
                async (long caseId, MailDraftBody body, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new CreateMailDraftCommand(caseId, body.TemplateId, body.AiTone == true), cancellationToken))
                        .ToHttpResult(draft => Results.Created((string?)null, draft)))
            .WithName("createMailDraft")
            .WithTags("Mail")
            .Produces<MailDraftResponse>(StatusCodes.Status201Created)
            .RequireAuthorization();
}
