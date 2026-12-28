using HRM.Notifications.Interfaces;

namespace HRM.Offboarding.Common;

internal static class ResignationNotices
{
    /// <summary>Tells whoever decides the current step.</summary>
    public static void NextStep(INotifier notifier, ResignationRequest request, string employeeName)
    {
        if (request.CurrentStep is not { } step)
        {
            return;
        }

        // The ID is not known before the first save, so a new request links to the list.
        var link = request.Id == 0 ? "/resignations" : Links.Resignation(request.Id);
        var title = $"Decide the resignation request of {employeeName}";
        if (step.ApproverId is { } approverId)
        {
            notifier.ToUser(approverId, "RESIGNATION_TO_DECIDE", title, link);
        }
        else
        {
            notifier.ToRole(OffboardingRoles.OfbHr, "RESIGNATION_TO_DECIDE", title, link);
        }
    }
}
