using HRM.Organization.Interfaces;

namespace HRM.Onboarding.Features.ListAssigneeAvailability;

internal sealed class ListAssigneeAvailabilityHandler(IOrganizationDirectory directory, ICurrentUser user)
    : IRequestHandler<ListAssigneeAvailabilityQuery, Result<AvailabilityListResponse>>
{
    public async Task<Result<AvailabilityListResponse>> Handle(ListAssigneeAvailabilityQuery request, CancellationToken cancellationToken)
    {
        if (!OnboardingAccess.CanManage(user))
        {
            return Fail.Denied<AvailabilityListResponse>("Only HR Onboarding can view availability.");
        }

        var people = await directory.GetAvailabilityAsync(request.From, request.To, request.DepartmentId, cancellationToken);
        return Result<AvailabilityListResponse>.Success(new AvailabilityListResponse(people.Select(p => new AvailabilityResponse(
            p.Employee.UserId, p.Employee.FullName, p.Employee.DepartmentName, p.IsBusy,
            p.BusySlots.Select(b => new BusySlotResponse(b.From, b.To)).ToList())).ToList()));
    }
}
