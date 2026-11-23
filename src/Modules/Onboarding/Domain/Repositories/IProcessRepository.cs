namespace HRM.Onboarding.Domain.Repositories;

/// <summary>
/// Cổng truy cập aggregate <see cref="OnboardingProcess"/> (ADR-023: interface nằm trong Domain, cài đặt ở Infrastructure).
/// Handler chỉ dùng cổng này, không dùng EF Core.
/// </summary>
internal interface IProcessRepository
{
    /// <summary>Tải aggregate đầy đủ (người, chặng, giá trị, việc chuẩn bị, hồ sơ) để sửa. <c>null</c> nếu không có.</summary>
    Task<OnboardingProcess?> FindAsync(long processId, CancellationToken cancellationToken);

    /// <summary>Tải process chứa một việc chuẩn bị, dùng cho <c>updatePrepTask</c> (chỉ có <c>prepTaskId</c>).</summary>
    Task<OnboardingProcess?> FindByPrepTaskAsync(long prepTaskId, CancellationToken cancellationToken);

    Task AddAsync(OnboardingProcess process, CancellationToken cancellationToken);

    /// <summary>Danh sách process kèm số đếm (không tải aggregate). Phân trang theo <see cref="ProcessListQuery"/>.</summary>
    Task<ProcessListPage> ListAsync(ProcessListQuery query, DateTimeOffset now, CancellationToken cancellationToken);

    /// <summary>Số process có mã bắt đầu bằng <paramref name="prefix"/>, để sinh mã <c>PRC-yymm-nnn</c>.</summary>
    Task<int> CountByCodePrefixAsync(string prefix, CancellationToken cancellationToken);

    /// <summary>Các email (không phân biệt hoa thường) đang có hồ sơ mở ở process khác (BR-ONB-01).</summary>
    Task<IReadOnlyList<OpenCaseConflict>> FindOpenCaseConflictsAsync(
        IReadOnlyCollection<string> emails, long excludeProcessId, CancellationToken cancellationToken);
}

internal sealed record ProcessListQuery(
    ProcessStatus? Status,
    bool OverdueOnly,
    int Page,
    int PageSize);

internal sealed record ProcessListItem(
    long Id,
    string Code,
    string Name,
    ProcessType Type,
    DateOnly StartDate,
    ProcessStatus Status,
    int PeopleCount,
    int StepCount,
    int OverdueSteps,
    DateTimeOffset UpdatedAt);

internal sealed record ProcessListPage(IReadOnlyList<ProcessListItem> Items, int TotalItems);

internal sealed record OpenCaseConflict(string Email, string ProcessCode);
