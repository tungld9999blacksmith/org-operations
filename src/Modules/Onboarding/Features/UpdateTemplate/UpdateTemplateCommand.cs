using HRM.Onboarding.Common.Responses;
using HRM.Onboarding.Domain;
using HRM.Platform.Abstractions.Messaging;

namespace HRM.Onboarding.Features.UpdateTemplate;

/// <summary>
/// Saves a new version of a template; earlier versions stay as they are (BR-ONB-02). Operation <c>updateTemplate</c>.
/// </summary>
internal sealed record UpdateTemplateCommand(long TemplateId, TemplateDraft Draft) : ICommand<TemplateResponse>;
