using System.Text.Json.Serialization;

namespace HRM.Onboarding.Common.Bodies;

/// <summary><c>IntegrationPlan</c> in openapi.yaml, used for the request and the response.</summary>
internal sealed record IntegrationPlanBody(long? BuddyUserId, IReadOnlyList<PlanGoalBody>? Goals, IReadOnlyList<PlanCheckinBody>? Checkins)
{
    public static IntegrationPlanBody From(IntegrationPlan? plan) => new(
        plan?.BuddyUserId,
        plan?.Goals.Select(g => new PlanGoalBody(g.Milestone, g.Text)).ToList() ?? [],
        plan?.Checkins.Select(c => new PlanCheckinBody(c.At, c.Note)).ToList() ?? []);
}

internal sealed record PlanGoalBody([property: JsonRequired] PlanMilestone Milestone, [property: JsonRequired] string Text);

internal sealed record PlanCheckinBody([property: JsonRequired] DateOnly At, string? Note);
