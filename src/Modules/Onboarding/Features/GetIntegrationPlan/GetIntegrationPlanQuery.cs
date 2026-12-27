namespace HRM.Onboarding.Features.GetIntegrationPlan;

/// <summary>30-60-90 plan of a new hire; empty until the manager writes it. Operation <c>getIntegrationPlan</c>.</summary>
internal sealed record GetIntegrationPlanQuery(long CaseId) : IQuery<IntegrationPlanBody>;
