namespace HRM.Offboarding.Domain.Records;

internal enum OffboardingDocType
{
    TerminationDecision,
    HandoverMinutes,
    EmploymentConfirmation,
}

internal enum OffboardingDocStatus
{
    Draft,
    Issued,
    Signed,
    ReturnedOriginal,
}

/// <summary>Termination document of one leaver (<c>ofb_document</c>, BR-OFB-11).</summary>
internal sealed class OffboardingDocument : LeaverRecord
{
    public const int MaxBodyLength = 20_000;

    /// <summary>Documents every leaver gets before the case can close. The employment confirmation is on request.</summary>
    public static readonly OffboardingDocType[] Mandatory = [OffboardingDocType.TerminationDecision, OffboardingDocType.HandoverMinutes];

    private OffboardingDocument() { }

    internal OffboardingDocument(Leaver leaver, OffboardingDocType docType, string body, bool aiGenerated, long actorId, DateTimeOffset now)
        : base(leaver)
    {
        DocType = docType;
        SetDraft(body, aiGenerated, actorId, now);
    }

    public OffboardingDocType DocType { get; private set; }
    public OffboardingDocStatus Status { get; private set; }

    /// <summary>The text started as an AI draft. The label stays after HR edits it.</summary>
    public bool AiGenerated { get; private set; }
    public string Body { get; private set; } = string.Empty;
    public long CreatedBy { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? IssuedAt { get; private set; }
    public long? IssuedBy { get; private set; }
    public DateTimeOffset? OriginalsReturnedAt { get; private set; }
    public DateOnly? SignedAt { get; private set; }
    public DateTimeOffset? SignatureRecordedAt { get; private set; }
    public long? SignedFileId { get; private set; }

    /// <summary>A new draft replaces the old draft of the same type.</summary>
    public void Redraft(string body, bool aiGenerated, long actorId, DateTimeOffset now)
    {
        SetDraft(body, aiGenerated, actorId, now);
        Version++;
    }

    /// <summary>
    /// Issues a draft, or records that the originals were returned for a document that is already issued.
    /// AI text needs the text HR reviewed (AC-UC-OFB-07).
    /// </summary>
    public Result Issue(string? body, bool originalsReturned, long actorId, DateTimeOffset now)
    {
        if (Status != OffboardingDocStatus.Draft)
        {
            if (!originalsReturned || body is not null || OriginalsReturnedAt is not null)
            {
                return Conflict("This document is already issued.");
            }
        }
        else
        {
            if (AiGenerated && string.IsNullOrWhiteSpace(body))
            {
                return Conflict("This is an AI draft. Review the text and send it with the request.", "body");
            }

            Body = Trim(body) ?? Body;
            Status = OffboardingDocStatus.Issued;
            IssuedAt = now;
            IssuedBy = actorId;
        }

        if (originalsReturned)
        {
            OriginalsReturnedAt = now;
            Status = OffboardingDocStatus.ReturnedOriginal;
        }

        return Changed();
    }

    public Result RecordSignature(DateOnly signedAt, StoredFileRecord? file, DateTimeOffset now)
    {
        if (Status == OffboardingDocStatus.Draft)
        {
            return Conflict("Issue the document before you record the signature.");
        }

        if (SignatureRecordedAt is not null)
        {
            return Conflict("The signature is already recorded.");
        }

        SignedAt = signedAt;
        SignatureRecordedAt = now;
        SignedFile = file;
        Status = Status == OffboardingDocStatus.Issued ? OffboardingDocStatus.Signed : Status;
        return Changed();
    }

    /// <summary>Only set in the request that uploads the file, so both rows are saved together.</summary>
    public StoredFileRecord? SignedFile { get; private set; }

    private void SetDraft(string body, bool aiGenerated, long actorId, DateTimeOffset now)
    {
        Body = body;
        AiGenerated = aiGenerated;
        CreatedBy = actorId;
        CreatedAt = now;
    }
}

/// <summary>An uploaded file (<c>ofb_file</c>). The content is in the file storage.</summary>
internal sealed class StoredFileRecord : Entity
{
    private StoredFileRecord() { }

    internal StoredFileRecord(string name, string contentType, string fileKey, long actorId, DateTimeOffset now)
    {
        Name = name;
        ContentType = contentType;
        FileKey = fileKey;
        UploadedBy = actorId;
        UploadedAt = now;
    }

    public string Name { get; private set; } = string.Empty;
    public string ContentType { get; private set; } = string.Empty;
    public string FileKey { get; private set; } = string.Empty;
    public long UploadedBy { get; private set; }
    public DateTimeOffset UploadedAt { get; private set; }
}
