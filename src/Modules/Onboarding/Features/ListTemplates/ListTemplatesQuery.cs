using HRM.Onboarding.Common.Responses;
using HRM.Platform.Abstractions.Messaging;

namespace HRM.Onboarding.Features.ListTemplates;

/// <summary>Paged list of templates with their latest version. Operation <c>listTemplates</c>.</summary>
internal sealed record ListTemplatesQuery(int Page, int PageSize) : IQuery<TemplatePageResponse>;
