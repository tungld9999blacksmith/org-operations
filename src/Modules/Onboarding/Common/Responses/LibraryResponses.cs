using HRM.TicketManagement.Interfaces;

namespace HRM.Onboarding.Common.Responses;

internal sealed record LibraryListResponse(IReadOnlyList<LibraryItemResponse> Items);

internal sealed record LibraryItemResponse(
    long Id, LibraryKind Kind, string DocType, string Name, string? Source, IReadOnlyList<long> UsedInSteps, ActorResponse CreatedBy,
    bool AiGenerated, DateTimeOffset CreatedAt)
{
    public static LibraryItemResponse From(LibraryItem item, OnboardingProcess process, NameBook names) => new(
        item.Id, item.Kind, item.DocType, item.Name, item.Source,
        process.ActiveSteps.Where(s => s.DocumentIds.Contains(item.Id)).Select(s => s.Id).ToList(),
        names.Actor(item.CreatedBy)!, item.AiGenerated, item.CreatedAt);
}
