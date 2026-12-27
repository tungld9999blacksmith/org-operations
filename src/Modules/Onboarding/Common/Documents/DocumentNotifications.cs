using HRM.Notifications.Interfaces;

namespace HRM.Onboarding.Common.Documents;

internal static class DocumentNotifications
{
    public static void SupplementRequested(this INotifier notifier, ReviewContext context)
    {
        if (context.Case.Case.PortalUserId is { } portalUserId)
        {
            notifier.ToUser(portalUserId, "DOCUMENT_SUPPLEMENT",
                $"{DocumentCatalog.Name(context.Document.DocType)}: HR asks for a correction", "/portal/documents");
        }
    }
}
