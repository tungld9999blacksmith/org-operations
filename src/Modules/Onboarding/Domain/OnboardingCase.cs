using HRM.SharedKernel;

namespace HRM.Onboarding.Domain;

/// <summary>
/// The onboarding case of one new hire (<c>onb_case</c>), opened when the process is published (BR-ONB-01).
/// Only created in this version; later steps (readiness, closing the case) belong to later sprints.
/// </summary>
internal sealed class OnboardingCase : Entity
{
    private OnboardingCase() { }

    internal OnboardingCase(long processId, long processPersonId, DateTimeOffset openedAt)
    {
        ProcessId = processId;
        ProcessPersonId = processPersonId;
        Status = CaseStatus.Preparing;
        OpenedAt = openedAt;
    }

    public long ProcessId { get; private set; }
    public long ProcessPersonId { get; private set; }
    public CaseStatus Status { get; private set; }
    public DateTimeOffset OpenedAt { get; private set; }
}
