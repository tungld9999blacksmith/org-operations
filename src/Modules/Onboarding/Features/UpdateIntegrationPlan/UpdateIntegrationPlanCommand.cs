namespace HRM.Onboarding.Features.UpdateIntegrationPlan;

/// <summary>The line manager of the new hire writes the plan and chooses the buddy (QL-01, QL-03). Operation <c>updateIntegrationPlan</c>.</summary>
internal sealed record UpdateIntegrationPlanCommand(long CaseId, IntegrationPlanBody Plan) : ICommand<IntegrationPlanBody>;
