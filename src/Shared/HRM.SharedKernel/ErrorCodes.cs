namespace HRM.SharedKernel;

/// <summary>API error codes. Source: hrm/onboarding/docs/api/README.md. Do not add codes outside the agreed list.</summary>
public static class ErrorCodes
{
    // Common
    public const string ValidationFailed = "VALIDATION_FAILED";
    public const string AuthInvalidCredentials = "AUTH_INVALID_CREDENTIALS";
    public const string AccessDenied = "ACCESS_DENIED";
    public const string ResourceNotFound = "RESOURCE_NOT_FOUND";
    public const string BusinessConflict = "BUSINESS_CONFLICT";
    public const string InternalServerError = "INTERNAL_SERVER_ERROR";

    // Onboarding, ticket
    public const string PublishValidationFailed = "PUBLISH_VALIDATION_FAILED";
    public const string CaseAlreadyOpen = "CASE_ALREADY_OPEN";
    public const string AssigneeBusy = "ASSIGNEE_BUSY";
    public const string TicketAlreadyClosed = "TICKET_ALREADY_CLOSED";
    public const string AssetCodeRequired = "ASSET_CODE_REQUIRED";
    public const string OutcomesOpen = "OUTCOMES_OPEN";
    public const string ConsentRequired = "CONSENT_REQUIRED";
    public const string UnresolvedFlags = "UNRESOLVED_FLAGS";
    public const string MissingFirstDayInfo = "MISSING_FIRST_DAY_INFO";
    public const string CloseConditionsNotMet = "CLOSE_CONDITIONS_NOT_MET";

    // Offboarding
    public const string NoticePeriodNotMet = "NOTICE_PERIOD_NOT_MET";
    public const string HandoverItemsOpen = "HANDOVER_ITEMS_OPEN";
    public const string ClearanceIncomplete = "CLEARANCE_INCOMPLETE";
}
