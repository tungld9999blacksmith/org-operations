using HRM.Onboarding.Common.Responses;
using HRM.Onboarding.Domain;
using HRM.Platform.Abstractions.Messaging;

namespace HRM.Onboarding.Features.CreateTemplate;

/// <summary>Creates a template with its first version. Operation <c>createTemplate</c>.</summary>
internal sealed record CreateTemplateCommand(TemplateDraft Draft) : ICommand<TemplateResponse>;
