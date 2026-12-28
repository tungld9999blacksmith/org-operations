using System.Text.Json.Serialization;

namespace HRM.Offboarding.Common.Bodies;

// HTTP request bodies, matching the schemas in offboarding/docs/api/openapi.yaml. A missing [JsonRequired] field answers 400.

internal sealed record ResignationCreateBody(
    long? EmployeeId, [property: JsonRequired] ResignationReason ReasonCode, [property: JsonRequired] DateOnly DesiredLwd, string? Note,
    bool? AgreedEarlier, long? AgreementFileId);

internal enum ApprovalDecision
{
    Approve,
    Reject,
}

internal sealed record ResignationDecisionBody([property: JsonRequired] ApprovalDecision Decision, DateOnly? ApprovedLwd, string? Note);

internal sealed record WithdrawBody([property: JsonRequired] string Reason, bool? CompanyAgreed);

internal sealed record CaseCreateBody(
    [property: JsonRequired] OffboardingType Type, string? Name, [property: JsonRequired] ResignationReason ReasonCode,
    [property: JsonRequired] DateOnly LastWorkingDay, long? TemplateId, IReadOnlyList<long>? ResignationIds, IReadOnlyList<LeaverWriteBody>? Leavers);

internal sealed record CaseUpdateBody(string? Name, string? Notes, int? Version);

internal sealed record LwdChangeBody([property: JsonRequired] DateOnly LastWorkingDay, bool? AgreedEarlier, int? Version);

internal sealed record CaseCloseBody(bool? WithOutstanding, long? OutstandingOwnerId, string? Note);

internal sealed record LeaverWriteBody(
    [property: JsonRequired] long EmployeeId, [property: JsonRequired] ContractType ContractType, long? ManagerId, DateOnly? SubmittedAt,
    LeaverSource? Source);

internal sealed record LeaversAddBody([property: JsonRequired] IReadOnlyList<LeaverWriteBody> Leavers);

internal sealed record LeaverUpdateBody(ContractType? ContractType, long? ManagerId, bool? AgreedEarlier, long? AgreementFileId);

internal sealed record StepWriteBody(
    [property: JsonRequired] string Title, [property: JsonRequired] OffboardingPhase Phase, [property: JsonRequired] int LwdOffset,
    string? StartTime, string? EndTime, bool? DeadlineOnly, string? Location, string? LeaverAction, int? Version)
{
    public StepDraft ToDraft() => new(
        Title, Phase, LwdOffset, TimeParser.Parse(StartTime, "startTime"), TimeParser.Parse(EndTime, "endTime"), DeadlineOnly ?? false, Location,
        LeaverAction);
}

internal enum OwnerMode
{
    Dept,
    Person,
}

internal sealed record StepOwnerBody([property: JsonRequired] OwnerMode Mode, long? DepartmentId, long? UserId, bool? ConfirmBusy);

internal sealed record StepTicketBody(
    [property: JsonRequired] StepOwnerBody Recipient, StepPurpose? Template, [property: JsonRequired] string Title,
    [property: JsonRequired] string Description, DescriptionSource? DescriptionSource, long? AiSuggestionId, DateTimeOffset? AcceptDueAt,
    bool? SendEmail, TicketEmailBody? Email);

internal sealed record TicketEmailBody(IReadOnlyList<string>? To, string? Subject, string? Body);

internal sealed record OutcomeWriteBody(
    [property: JsonRequired] string Text, [property: JsonRequired] OutcomeAssigneeType AssigneeType, string? AssigneeRef);

internal sealed record OutcomeCompleteBody(string? Result, bool? OnBehalf);

internal sealed record ReasonBody([property: JsonRequired] string Reason);

internal sealed record NoteBody(string? Note);

internal sealed record PrepTaskWriteBody(
    [property: JsonRequired] string Text, PrepAssigneeType? AssigneeType, string? AssigneeRef, int? LwdOffset, long? StepId);

internal sealed record PrepTaskUpdateBody(bool? Done, string? AssigneeRef, string? NotApplicableReason, string? Note);

internal sealed record HandoverItemBody(
    [property: JsonRequired] HandoverKind Kind, [property: JsonRequired] string Title, [property: JsonRequired] long ReceiverId, string? Details,
    string? Link, DateOnly? DueDate);

internal sealed record HandoverSendBody(IReadOnlyList<long>? ItemIds);

internal sealed record HandoverResponseBody([property: JsonRequired] HandoverAction Action, string? Text);

internal sealed record SessionWriteBody(
    [property: JsonRequired] long ReceiverId, [property: JsonRequired] DateTimeOffset StartAt, [property: JsonRequired] DateTimeOffset EndAt,
    string? Place, string? Topic, bool? ConfirmBusy);

internal sealed record ReturnRecordBody([property: JsonRequired] ReturnCondition Condition, string? Note, IReadOnlyList<long>? EvidenceFileIds);

internal sealed record ForwardingBody([property: JsonRequired] DateOnly Until, string? ForwardTo);

internal sealed record ClearanceSubmitBody(
    [property: JsonRequired] ClearanceStatus Result, long? Amount, string? Basis, long? EvidenceFileId, bool? Disputed);

internal sealed record DocumentDraftBody([property: JsonRequired] OffboardingDocType DocType, bool? AiDraft);

internal sealed record DocumentIssueBody(string? Body, bool? OriginalsReturned);

internal sealed record ExitAnswerBody(string? QuestionId, string? Answer);

internal sealed record ExitInterviewBody(
    [property: JsonRequired] ExitInterviewResult Status, IReadOnlyList<ExitAnswerBody>? Answers, IReadOnlyList<string>? ReasonCodes);

internal sealed record TaskProgressBody([property: JsonRequired] string TaskCode, int? Percent, bool? Complete, string? Result, string? Note);

internal sealed record MessageWriteBody([property: JsonRequired] MessageChannel Channel, [property: JsonRequired] string Text, string? TaskCode);
