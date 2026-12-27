using HRM.Onboarding.Common.Files;
using HRM.Onboarding.Common.Validation;
using HRM.Onboarding.Interfaces;
using HRM.Organization.Interfaces;
using HRM.Platform.Abstractions.Ocr;
using Microsoft.Extensions.Options;

namespace HRM.Onboarding.Features.ImportProcessPeople;

internal sealed class ImportProcessPeopleHandler(
    IProcessRepository processes, IOrganizationDirectory directory, IDocumentOcr ocr, IOptions<OnboardingOptions> options,
    ResponseBuilder responses, IAuditLog audit, IUnitOfWork unitOfWork, ICurrentUser user, IClock clock)
    : IRequestHandler<ImportProcessPeopleCommand, Result<PeopleImportResponse>>
{
    private static readonly PersonDraftValidator Validator = new();

    public async Task<Result<PeopleImportResponse>> Handle(ImportProcessPeopleCommand request, CancellationToken cancellationToken)
    {
        if (!OnboardingAccess.CanManage(user))
        {
            return Fail.Denied<PeopleImportResponse>("Only HR Onboarding can import new hires.");
        }

        if (await processes.FindAsync(request.ProcessId, cancellationToken) is not { } process)
        {
            return Fail.NotFound<PeopleImportResponse>("Process", request.ProcessId);
        }

        var file = request.File;
        if (file.Problem(UploadedFile.PeopleLists, "Excel (.xlsx), CSV, PDF, JPG or PNG") is { } problem)
        {
            return Fail.Invalid<PeopleImportResponse>(problem, "file");
        }

        var lowConfidence = new List<string>();
        var isScan = UploadedFile.Scans.Contains(file.ContentType);
        IReadOnlyList<PeopleRow> rows;
        try
        {
            rows = isScan ? await ReadScanAsync(file, lowConfidence, cancellationToken) : PeopleSheet.Read(file);
        }
        catch (FormatException ex)
        {
            return Fail.Invalid<PeopleImportResponse>(ex.Message, "file");
        }
        catch (OcrUnavailableException)
        {
            return Fail.Invalid<PeopleImportResponse>("Scanned lists cannot be read now. Import an Excel or CSV file.", "file");
        }

        var skipped = new List<SkippedRowResponse>();
        var drafts = await SelectAsync(process, rows, isScan ? PersonSource.Ocr : PersonSource.Excel, skipped, cancellationToken);
        var added = process.AddPeople(drafts, user.UserId, clock.UtcNow);
        if (added.IsFailure)
        {
            return OnboardingErrors.Forward<PeopleImportResponse>(added);
        }

        if (drafts.Count > 0)
        {
            audit.Add("PEOPLE_IMPORTED", "process", process.Id, $"{drafts.Count} added, {skipped.Count} skipped");
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return Result<PeopleImportResponse>.Success(new PeopleImportResponse(
            await responses.PeopleAsync(process, added.Value, cancellationToken), skipped, lowConfidence));
    }

    private async Task<IReadOnlyList<PeopleRow>> ReadScanAsync(UploadedFile file, List<string> lowConfidence, CancellationToken cancellationToken)
    {
        var people = await ocr.ExtractPeopleAsync(new MemoryStream(file.Content), file.ContentType!, cancellationToken);
        return people.Select((p, i) => new PeopleRow(i + 1, Read(i, "fullName", p.FullName), Read(i, "email", p.Email),
            Read(i, "jobTitle", p.JobTitle), null, null)).ToList();

        string? Read(int index, string name, OcrField field)
        {
            if (string.IsNullOrWhiteSpace(field.Value) || field.Confidence >= options.Value.OcrThreshold)
            {
                return field.Value;
            }

            // BR-DOC-02: left blank for HR to type.
            lowConfidence.Add($"rows[{index + 1}].{name}");
            return null;
        }
    }

    private async Task<List<PersonDraft>> SelectAsync(
        OnboardingProcess process, IReadOnlyList<PeopleRow> rows, PersonSource source, List<SkippedRowResponse> skipped,
        CancellationToken cancellationToken)
    {
        var departments = await directory.ListDepartmentsAsync(cancellationToken);
        var emails = process.ActiveEmails().ToHashSet(StringComparer.OrdinalIgnoreCase);
        var idNumbers = new HashSet<string>();
        var drafts = new List<PersonDraft>();
        foreach (var row in rows)
        {
            var department = row.Department is null ? null : departments.FirstOrDefault(d =>
                string.Equals(d.Code, row.Department, StringComparison.OrdinalIgnoreCase)
                || DocumentChecker.Fold(d.Name) == DocumentChecker.Fold(row.Department));
            var draft = new PersonDraft(row.FullName ?? string.Empty, row.Email, row.JobTitle, department?.Id, null, source);
            var reason =
                row.FullName is null ? "The name is missing or could not be read. Add this person by hand."
                : row.Department is not null && department is null ? $"Department \"{row.Department}\" does not exist."
                : Validator.Validate(draft) is { IsValid: false } result ? result.Errors[0].ErrorMessage
                : row.Email is not null && !emails.Add(row.Email.Trim()) ? "The email is already in the process or in the file."
                : row.IdNumber is not null && !idNumbers.Add(row.IdNumber) ? "The identity number appears twice in the file."
                : null;
            if (reason is null)
            {
                drafts.Add(draft);
            }
            else
            {
                skipped.Add(new SkippedRowResponse(row.Number, reason));
            }
        }

        return drafts;
    }
}
