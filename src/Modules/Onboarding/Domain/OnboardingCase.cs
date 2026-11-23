using HRM.SharedKernel;

namespace HRM.Onboarding.Domain;

/// <summary>
/// Hồ sơ onboarding của một người mới (<c>onb_case</c>), mở khi process được phát hành (BR-ONB-01).
/// Chỉ tạo ở bản này; các bước sau (sẵn sàng, đóng hồ sơ) thuộc sprint sau.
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
