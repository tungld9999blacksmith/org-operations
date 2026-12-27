namespace HRM.Onboarding.Domain.Documents;

internal enum DocumentStatus
{
    NotSubmitted,
    Submitted,
    NeedsSupplement,
    Accepted,
    OriginalVerified,
    Deferred,
}

internal enum DocumentFlagKind
{
    Inconsistent,
    Missing,
    Expired,
    CheckOriginal,
}

/// <summary>
/// One document of a case (ENT-ONB-004). A new upload of the same type supersedes the old one, which is kept for traceability.
/// The OCR value is only a suggestion: identity fields count after HR Admin confirms them (BR-DOC-03).
/// </summary>
internal sealed class OnboardingDocument : AggregateRoot
{
    public const int MaxValueLength = 500;

    private readonly List<DocumentField> _fields = [];
    private readonly List<DocumentFlag> _flags = [];

    private OnboardingDocument() { }

    private OnboardingDocument(long caseId, DocumentType type, DocumentStatus status, long actorId, DateTimeOffset now)
    {
        CaseId = caseId;
        DocType = type.Code;
        Status = status;
        CreatedAt = now;
        CreatedBy = actorId;
        _fields.AddRange(type.Fields.Select(f => new DocumentField(f)));
    }

    public long CaseId { get; private set; }
    public string DocType { get; private set; } = string.Empty;
    public DocumentStatus Status { get; private set; }
    public string? FileKey { get; private set; }
    public string? FileName { get; private set; }
    public string? ContentType { get; private set; }
    public bool OcrPending { get; private set; }
    public DateOnly? SupplementDue { get; private set; }
    public string? SupplementReason { get; private set; }

    /// <summary>HR uploaded it for the new hire.</summary>
    public bool OnBehalf { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public long CreatedBy { get; private set; }
    public DateTimeOffset? SubmittedAt { get; private set; }
    public DateTimeOffset? AcceptedAt { get; private set; }
    public long? AcceptedBy { get; private set; }
    public DateTimeOffset? OriginalVerifiedAt { get; private set; }
    public long? OriginalVerifiedBy { get; private set; }
    public bool OriginalReturned { get; private set; }
    public string? OriginalDifferences { get; private set; }
    public DateTimeOffset? SupersededAt { get; private set; }

    public IReadOnlyCollection<DocumentField> Fields => _fields.AsReadOnly();
    public IReadOnlyCollection<DocumentFlag> Flags => _flags.AsReadOnly();
    public bool IsAccepted => Status is DocumentStatus.Accepted or DocumentStatus.OriginalVerified;

    public static OnboardingDocument Upload(
        long caseId, DocumentType type, string fileKey, string fileName, string contentType, bool ocrPending, bool onBehalf, long actorId,
        DateTimeOffset now) =>
        new(caseId, type, DocumentStatus.NotSubmitted, actorId, now)
        {
            FileKey = fileKey,
            FileName = fileName,
            ContentType = contentType,
            OcrPending = ocrPending,
            OnBehalf = onBehalf,
        };

    /// <summary>The new hire promises the document later (BR-DOC-07). No file yet.</summary>
    public static OnboardingDocument Defer(long caseId, DocumentType type, DateOnly due, long actorId, DateTimeOffset now) =>
        new(caseId, type, DocumentStatus.Deferred, actorId, now) { SupplementDue = due };

    public string? ValueOf(string fieldKey) => _fields.FirstOrDefault(f => f.Key == fieldKey)?.FinalValue;

    public void Supersede(DateTimeOffset now)
    {
        SupersededAt = now;
        Version++;
    }

    /// <summary>Stores what OCR read. A value below the threshold is kept as the OCR value but not filled in (BR-DOC-02, 11).</summary>
    public void ApplyOcr(IEnumerable<(string Key, string? Value, decimal Confidence)> values, decimal threshold)
    {
        foreach (var (key, value, confidence) in values)
        {
            _fields.FirstOrDefault(f => f.Key == key)?.SetOcr(Limit(value), Math.Clamp(confidence, 0m, 1m), threshold);
        }

        OcrPending = false;
        Version++;
    }

    /// <summary>OCR is unavailable: the fields stay empty and are typed by hand (NFR-AI-05).</summary>
    public void SkipOcr()
    {
        OcrPending = false;
        Version++;
    }

    public Result UpdateFields(IReadOnlyList<(string Key, string Value)> values)
    {
        if (Status is not (DocumentStatus.NotSubmitted or DocumentStatus.NeedsSupplement))
        {
            return Conflict("The document has been submitted. Ask HR to request a supplement before changing it.");
        }

        var errors = new List<Error>();
        foreach (var (key, value) in values)
        {
            if (_fields.FirstOrDefault(f => f.Key == key) is not { } field)
            {
                errors.Add(new Error(ErrorCodes.ValidationFailed, "This document has no such field.", key));
            }
            else if (DocumentChecker.FormatError(key, value) is { } message)
            {
                errors.Add(new Error(ErrorCodes.ValidationFailed, message, key));
            }
            else
            {
                field.SetFinal(Limit(value));
            }
        }

        if (errors.Count > 0)
        {
            return Result.Failure(ErrorCodes.ValidationFailed, errors.ToArray());
        }

        // A corrected document can be submitted again.
        Status = DocumentStatus.NotSubmitted;
        Version++;
        return Result.Success();
    }

    public void Submit(DateTimeOffset now)
    {
        if (Status == DocumentStatus.NotSubmitted)
        {
            Status = DocumentStatus.Submitted;
            SubmittedAt = now;
            Version++;
        }
    }

    /// <summary>Replaces the open flags with the result of a new check. Flags a person already resolved stay as they are.</summary>
    public void SetFlags(IEnumerable<FlagDraft> drafts)
    {
        _flags.RemoveAll(f => !f.IsResolved);
        foreach (var draft in drafts.Where(d => !_flags.Any(f => f.Kind == d.Kind && f.FieldKey == d.FieldKey && f.Message == d.Message)))
        {
            _flags.Add(new DocumentFlag(draft));
        }

        Version++;
    }

    /// <summary>HR Admin sets the value of record and closes the flags of the field (BR-DOC-03, 04).</summary>
    public Result<DocumentField> ConfirmField(long fieldId, string finalValue, string? resolution, long actorId, DateTimeOffset now)
    {
        if (_fields.FirstOrDefault(f => f.Id == fieldId) is not { } field)
        {
            return Result<DocumentField>.Failure(ErrorCodes.ResourceNotFound,
                new Error(ErrorCodes.ResourceNotFound, $"Field not found: {fieldId} in the document."));
        }

        if (Status != DocumentStatus.Submitted)
        {
            return Result<DocumentField>.Failure(ErrorCodes.BusinessConflict,
                new Error(ErrorCodes.BusinessConflict, "Only fields of a submitted document can be confirmed.", "status"));
        }

        if (DocumentChecker.FormatError(field.Key, finalValue) is { } message)
        {
            return Result<DocumentField>.Failure(ErrorCodes.ValidationFailed, new Error(ErrorCodes.ValidationFailed, message, "finalValue"));
        }

        var open = _flags.Where(f => !f.IsResolved && f.FieldKey == field.Key && f.Kind != DocumentFlagKind.CheckOriginal).ToList();
        if (open.Any(f => f.Kind != DocumentFlagKind.Missing) && string.IsNullOrWhiteSpace(resolution))
        {
            return Result<DocumentField>.Failure(ErrorCodes.ValidationFailed,
                new Error(ErrorCodes.ValidationFailed, "Write how the flag on this field was resolved.", "resolution"));
        }

        foreach (var flag in open)
        {
            flag.Resolve(string.IsNullOrWhiteSpace(resolution) ? "Value confirmed" : resolution.Trim(), actorId, now);
        }

        field.Confirm(Limit(finalValue), actorId, now);
        Version++;
        return Result<DocumentField>.Success(field);
    }

    /// <summary>BR-DOC-04. "Check the original" does not block: it is closed when the original is verified.</summary>
    public Result Accept(long actorId, DateTimeOffset now)
    {
        if (Status != DocumentStatus.Submitted)
        {
            return Conflict("Only a submitted document can be accepted.");
        }

        var violations = _flags
            .Where(f => !f.IsResolved && f.Kind != DocumentFlagKind.CheckOriginal)
            .Select(f => new Error("BR-DOC-04", f.Message, $"field:{f.FieldKey}"))
            .Concat(_fields
                .Where(f => f is { IsIdentity: true, FinalValue: not null, ConfirmedBy: null })
                .Select(f => new Error("BR-DOC-03", $"Confirm \"{DocumentCatalog.Label(DocType, f.Key)}\" first.", $"field:{f.Key}")))
            .ToArray();
        if (violations.Length > 0)
        {
            return Result.Failure(ErrorCodes.UnresolvedFlags, violations);
        }

        Status = DocumentStatus.Accepted;
        AcceptedAt = now;
        AcceptedBy = actorId;
        Version++;
        return Result.Success();
    }

    public Result RequestSupplement(string reason)
    {
        if (Status is not (DocumentStatus.Submitted or DocumentStatus.Accepted))
        {
            return Conflict("A supplement can be requested only for a submitted or accepted document.");
        }

        Status = DocumentStatus.NeedsSupplement;
        SupplementReason = reason.Trim();
        AcceptedAt = null;
        AcceptedBy = null;
        Version++;
        return Result.Success();
    }

    /// <summary>The hard copy was compared and handed back (BR-DOC-05, 06). Differences send the document back for a supplement.</summary>
    public Result VerifyOriginal(bool returned, string? differences, long actorId, DateTimeOffset now)
    {
        if (Status != DocumentStatus.Accepted)
        {
            return Conflict("Accept the document before verifying the original.");
        }

        if (!returned)
        {
            return Result.Failure(ErrorCodes.ValidationFailed,
                new Error(ErrorCodes.ValidationFailed, "Return the original to the new hire, then confirm it (BR-DOC-06).", "originalReturned"));
        }

        OriginalReturned = true;
        if (!string.IsNullOrWhiteSpace(differences))
        {
            OriginalDifferences = differences.Trim();
            return RequestSupplement(OriginalDifferences);
        }

        foreach (var flag in _flags.Where(f => !f.IsResolved))
        {
            flag.Resolve("Original verified", actorId, now);
        }

        Status = DocumentStatus.OriginalVerified;
        OriginalVerifiedAt = now;
        OriginalVerifiedBy = actorId;
        Version++;
        return Result.Success();
    }

    private static string? Limit(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim() is var text && text.Length > MaxValueLength ? text[..MaxValueLength] : value.Trim();

    private static Result Conflict(string message) =>
        Result.Failure(ErrorCodes.BusinessConflict, new Error(ErrorCodes.BusinessConflict, message, "status"));
}

internal sealed class DocumentField : Entity
{
    private DocumentField() { }

    internal DocumentField(DocumentFieldType type)
    {
        Key = type.Key;
        IsIdentity = type.IsIdentity;
    }

    public string Key { get; private set; } = string.Empty;
    public string? OcrValue { get; private set; }
    public decimal? Confidence { get; private set; }
    public string? FinalValue { get; private set; }
    public bool IsIdentity { get; private set; }
    public long? ConfirmedBy { get; private set; }
    public DateTimeOffset? ConfirmedAt { get; private set; }

    internal void SetOcr(string? value, decimal confidence, decimal threshold)
    {
        OcrValue = value;
        Confidence = value is null ? null : confidence;
        // A value the new hire typed while OCR was running wins.
        if (value is not null && confidence >= threshold)
        {
            FinalValue ??= value;
        }
    }

    internal void SetFinal(string? value)
    {
        FinalValue = value;
        ConfirmedBy = null;
        ConfirmedAt = null;
    }

    internal void Confirm(string? value, long actorId, DateTimeOffset now)
    {
        FinalValue = value;
        ConfirmedBy = actorId;
        ConfirmedAt = now;
    }
}

internal sealed class DocumentFlag : Entity
{
    private DocumentFlag() { }

    internal DocumentFlag(FlagDraft draft)
    {
        Kind = draft.Kind;
        FieldKey = draft.FieldKey;
        Message = draft.Message;
        RelatedDocumentId = draft.RelatedDocumentId;
    }

    public DocumentFlagKind Kind { get; private set; }
    public string FieldKey { get; private set; } = string.Empty;
    public string Message { get; private set; } = string.Empty;
    public long? RelatedDocumentId { get; private set; }
    public long? ResolvedBy { get; private set; }
    public DateTimeOffset? ResolvedAt { get; private set; }
    public string? ResolutionNote { get; private set; }
    public bool IsResolved => ResolvedAt is not null;

    internal void Resolve(string note, long actorId, DateTimeOffset now)
    {
        ResolutionNote = note;
        ResolvedBy = actorId;
        ResolvedAt = now;
    }
}

internal sealed record FlagDraft(DocumentFlagKind Kind, string FieldKey, string Message, long? RelatedDocumentId = null);
