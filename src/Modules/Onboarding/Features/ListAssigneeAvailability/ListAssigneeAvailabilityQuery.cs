namespace HRM.Onboarding.Features.ListAssigneeAvailability;

/// <summary>Who is free in a time slot. Operation <c>listAssigneeAvailability</c>.</summary>
internal sealed record ListAssigneeAvailabilityQuery(DateTimeOffset From, DateTimeOffset To, long? DepartmentId) : IQuery<AvailabilityListResponse>;

internal sealed record AvailabilityListResponse(IReadOnlyList<AvailabilityResponse> Items);

internal sealed record AvailabilityResponse(long UserId, string Name, string? Department, bool Busy, IReadOnlyList<BusySlotResponse> BusySlots);

internal sealed record BusySlotResponse(DateTimeOffset From, DateTimeOffset To);
