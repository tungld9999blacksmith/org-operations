namespace HRM.Onboarding.Features.SendMail;

internal sealed class SendMailEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/onboarding/cases/{caseId:long}/mail",
                async (long caseId, MailSendBody body, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new SendMailCommand(
                        caseId, body.TemplateId, body.To, body.Subject, body.Body, body.AiGenerated == true), cancellationToken))
                        .ToHttpResult(_ => Results.Accepted()))
            .WithName("sendMail")
            .WithTags("Mail")
            .Produces(StatusCodes.Status202Accepted)
            .RequireAuthorization();
}
