using HRM.SharedKernel;

namespace HRM.Onboarding.Domain;

/// <summary>New hire in a process (<c>onb_process_person</c>). Removed with <see cref="Remove"/>, not hard-deleted.</summary>
internal sealed class ProcessPerson : Entity
{
    private ProcessPerson() { }

    internal ProcessPerson(long processId, PersonDraft draft)
    {
        ProcessId = processId;
        FullName = draft.FullName.Trim();
        Email = NormalizeEmail(draft.Email);
        JobTitle = Trim(draft.JobTitle);
        DepartmentId = draft.DepartmentId;
        ManagerId = draft.ManagerId;
        Source = draft.Source;
        Status = PersonStatus.Active;
    }

    public long ProcessId { get; private set; }
    public string FullName { get; private set; } = string.Empty;
    public string? Email { get; private set; }
    public string? Phone { get; private set; }
    public string? JobTitle { get; private set; }
    public long? DepartmentId { get; private set; }
    public long? ManagerId { get; private set; }
    public PersonSource Source { get; private set; }
    public PersonStatus Status { get; private set; }
    public string? RemovedReason { get; private set; }

    public bool IsActive => Status == PersonStatus.Active;

    /// <summary>Minimum information required to publish (BR-ONB-16): full name, job title, department.</summary>
    public bool IsComplete =>
        !string.IsNullOrWhiteSpace(FullName)
        && !string.IsNullOrWhiteSpace(JobTitle)
        && DepartmentId is not null;

    internal void Apply(PersonPatch patch)
    {
        if (patch.FullName is not null) FullName = patch.FullName.Trim();
        if (patch.Email is not null) Email = NormalizeEmail(patch.Email);
        if (patch.Phone is not null) Phone = Trim(patch.Phone);
        if (patch.JobTitle is not null) JobTitle = Trim(patch.JobTitle);
        if (patch.DepartmentId is not null) DepartmentId = patch.DepartmentId;
        if (patch.ManagerId is not null) ManagerId = patch.ManagerId;
    }

    internal void Remove(string reason)
    {
        Status = PersonStatus.Removed;
        RemovedReason = reason.Trim();
    }

    internal static string? NormalizeEmail(string? email) =>
        string.IsNullOrWhiteSpace(email) ? null : email.Trim().ToLowerInvariant();

    private static string? Trim(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}

/// <summary>Data for one new hire when added to a process (format already validated in the Features layer).</summary>
internal sealed record PersonDraft(
    string FullName,
    string? Email,
    string? JobTitle,
    long? DepartmentId,
    long? ManagerId,
    PersonSource Source);

/// <summary>Partially updates new hire information: a <c>null</c> value means keep the current value.</summary>
internal sealed record PersonPatch(
    string? FullName,
    string? Email,
    string? JobTitle,
    long? DepartmentId,
    long? ManagerId,
    string? Phone = null);
