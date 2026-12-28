namespace HRM.Offboarding.Features.GetOffboardingTracker;

/// <summary>Phases and tasks of every party, filtered by role (AC-UC-OFB-13). Operation <c>getOffboardingTracker</c>.</summary>
internal sealed record GetOffboardingTrackerQuery(long CaseId) : IQuery<TrackerResponse>;
