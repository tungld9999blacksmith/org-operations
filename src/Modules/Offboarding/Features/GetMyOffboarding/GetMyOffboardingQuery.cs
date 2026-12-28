namespace HRM.Offboarding.Features.GetMyOffboarding;

/// <summary>Home page of the leaver. Operation <c>getMyOffboarding</c>.</summary>
internal sealed record GetMyOffboardingQuery() : IQuery<LeaverHomeResponse>;
