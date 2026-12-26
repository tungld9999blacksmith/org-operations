using HRM.Onboarding.Domain;
using HRM.Onboarding.Domain.Repositories;
using HRM.Platform.Persistence;
using HRM.Platform.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;

namespace HRM.Onboarding.Infrastructure.Persistence;

/// <summary>Implements <see cref="ITemplateRepository"/> on <see cref="SqlRepository{TEntity,TId}"/> (ADR-013).</summary>
internal sealed class TemplateRepository(HrmDbContext db) : SqlRepository<OnboardingTemplate, long>(db), ITemplateRepository
{
    /// <summary>Every aggregate read loads all versions with their steps and outcomes, in separate queries.</summary>
    protected override IQueryable<OnboardingTemplate> Query() =>
        Set
            .AsSplitQuery()
            .Include("_versions")
            .Include("_versions._steps")
            .Include("_versions._steps._outcomes");

    public Task<OnboardingTemplate?> FindAsync(long templateId, CancellationToken cancellationToken) =>
        GetByIdAsync(templateId, cancellationToken);

    Task ITemplateRepository.AddAsync(OnboardingTemplate template, CancellationToken cancellationToken) =>
        AddAsync(template, cancellationToken);

    public async Task<TemplateListPage> ListAsync(int page, int pageSize, CancellationToken cancellationToken)
    {
        // The list reads header columns and one count; it starts from Set, not Query(), so no aggregate is loaded.
        var templates = Set.AsNoTracking();
        var total = await templates.CountAsync(cancellationToken);

        var items = await templates
            .OrderBy(t => t.Name)
            .ThenBy(t => t.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(t => new TemplateListItem(
                t.Id,
                t.Name,
                t.PositionGroup,
                t.VersionNo,
                t.EffectiveFrom,
                (from v in Db.Set<TemplateVersion>()
                 join s in Db.Set<TemplateStep>() on v.Id equals s.TemplateVersionId
                 where v.TemplateId == t.Id && v.VersionNo == t.VersionNo
                 select s.Id).Count()))
            .ToListAsync(cancellationToken);

        return new TemplateListPage(items, total);
    }

    public Task<bool> DuplicateExistsAsync(
        string name, string? positionGroup, DateOnly effectiveFrom, long? excludeTemplateId, CancellationToken cancellationToken)
    {
        var normalizedName = name.Trim().ToLower();
        var normalizedGroup = string.IsNullOrWhiteSpace(positionGroup) ? null : positionGroup.Trim().ToLower();

        return Db.Set<TemplateVersion>()
            .AsNoTracking()
            .Where(v => excludeTemplateId == null || v.TemplateId != excludeTemplateId)
            .Where(v => v.EffectiveFrom == effectiveFrom && v.Name.ToLower() == normalizedName)
            .Where(v => normalizedGroup == null ? v.PositionGroup == null : v.PositionGroup!.ToLower() == normalizedGroup)
            .AnyAsync(cancellationToken);
    }
}
