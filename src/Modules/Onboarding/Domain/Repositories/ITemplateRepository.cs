namespace HRM.Onboarding.Domain.Repositories;

/// <summary>Access port for the <see cref="OnboardingTemplate"/> aggregate (ADR-023).</summary>
internal interface ITemplateRepository
{
    /// <summary>Loads the template with every version, step and outcome. <c>null</c> if not found.</summary>
    Task<OnboardingTemplate?> FindAsync(long templateId, CancellationToken cancellationToken);

    Task AddAsync(OnboardingTemplate template, CancellationToken cancellationToken);

    /// <summary>Templates ordered by name, with the step count of the latest version.</summary>
    Task<TemplateListPage> ListAsync(int page, int pageSize, CancellationToken cancellationToken);

    /// <summary>
    /// True when a version of another template has the same name (case-insensitive), position group and effective date
    /// (AC-UC-ONB-01, 409). Versions of <paramref name="excludeTemplateId"/> are checked by the aggregate itself.
    /// </summary>
    Task<bool> DuplicateExistsAsync(
        string name, string? positionGroup, DateOnly effectiveFrom, long? excludeTemplateId, CancellationToken cancellationToken);
}

internal sealed record TemplateListItem(
    long Id,
    string Name,
    string? PositionGroup,
    int VersionNo,
    DateOnly EffectiveFrom,
    int StepCount);

internal sealed record TemplateListPage(IReadOnlyList<TemplateListItem> Items, int TotalItems);
