using HRM.Notifications.Interfaces;
using HRM.Onboarding.Common.Documents;
using HRM.Onboarding.Interfaces;
using Microsoft.Extensions.Options;

namespace HRM.Onboarding.Features.SubmitDocuments;

internal sealed class SubmitDocumentsHandler(
    CaseAccess access, ICaseRecordRepository records, DocumentReader reader, PortalHome home, IOptions<OnboardingOptions> options,
    INotifier notifier, IAuditLog audit, IUnitOfWork unitOfWork, ICurrentUser user, IClock clock, WorkSchedule schedule)
    : IRequestHandler<SubmitDocumentsCommand, Result<PortalHomeResponse>>
{
    public async Task<Result<PortalHomeResponse>> Handle(SubmitDocumentsCommand request, CancellationToken cancellationToken)
    {
        var own = await access.LoadOwnAsync(cancellationToken);
        if (own.IsFailure)
        {
            return OnboardingErrors.Forward<PortalHomeResponse>(own);
        }

        var (process, onboardingCase, person, _) = own.Value;
        var documents = (await records.ListDocumentsAsync([onboardingCase.Id], cancellationToken)).ToDictionary(d => d.DocType);
        var now = clock.UtcNow;
        var errors = DeferralErrors(request.Deferred, documents, schedule.LocalDate(now));
        errors.AddRange(OpenDocumentErrors(request.Deferred, documents));
        if (errors.Count > 0)
        {
            return Result<PortalHomeResponse>.Failure(ErrorCodes.ValidationFailed, errors.ToArray());
        }

        foreach (var deferred in request.Deferred)
        {
            records.Add(OnboardingDocument.Defer(onboardingCase.Id, DocumentCatalog.Find(deferred.DocType)!, deferred.DueDate, user.UserId, now));
        }

        var submitted = documents.Values.Where(d => d.Status == DocumentStatus.NotSubmitted).ToList();
        submitted.ForEach(d => d.Submit(now));
        foreach (var document in documents.Values.Where(d => d.Status == DocumentStatus.Submitted))
        {
            // A new document can disagree with one that is already waiting for review.
            reader.Check(document, documents.Values, person.FullName, process.StartDate);
        }

        if (submitted.Count > 0)
        {
            notifier.ToRole(OnboardingRoles.OnbHrAdmin, "DOCUMENTS_SUBMITTED", $"{person.FullName} submitted {submitted.Count} document(s)",
                $"/onboarding/review/{onboardingCase.Id}");
            audit.Add("DOCUMENTS_SUBMITTED", "case", onboardingCase.Id, string.Join(",", submitted.Select(d => d.DocType)));
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<PortalHomeResponse>.Success(await home.BuildAsync(own.Value, cancellationToken));
    }

    private List<Error> DeferralErrors(
        IReadOnlyList<DeferredDocumentBody> deferred, Dictionary<string, OnboardingDocument> documents, DateOnly today)
    {
        var errors = new List<Error>();
        var latest = today.AddDays(options.Value.DeferMaxDays);
        var seen = new HashSet<string>();
        for (var i = 0; i < deferred.Count; i++)
        {
            var (docType, dueDate) = deferred[i];
            var type = DocumentCatalog.Find(docType);
            var typeError = type is null ? "Select a document type from the list."
                : !type.Deferrable ? $"{type.Name} cannot be supplied later."
                : documents.ContainsKey(docType) || !seen.Add(docType) ? $"{type.Name} is already uploaded or has a date."
                : null;
            if (typeError is not null)
            {
                errors.Add(new Error(ErrorCodes.ValidationFailed, typeError, $"deferred[{i}].docType"));
            }

            if (dueDate <= today || dueDate > latest)
            {
                errors.Add(new Error(ErrorCodes.ValidationFailed,
                    $"Select a date after today and at most {options.Value.DeferMaxDays} days ahead.", $"deferred[{i}].dueDate"));
            }
        }

        return errors;
    }

    private static IEnumerable<Error> OpenDocumentErrors(
        IReadOnlyList<DeferredDocumentBody> deferred, Dictionary<string, OnboardingDocument> documents)
    {
        foreach (var type in DocumentCatalog.Mandatory.Where(t => deferred.All(d => d.DocType != t.Code) && !documents.ContainsKey(t.Code)))
        {
            yield return new Error(ErrorCodes.ValidationFailed,
                type.Deferrable ? $"Upload {type.Name}, or select a date to supply it." : $"Upload {type.Name}.", type.Code);
        }

        foreach (var document in documents.Values)
        {
            if (document.Status == DocumentStatus.NeedsSupplement)
            {
                yield return new Error(ErrorCodes.ValidationFailed,
                    $"Correct or replace {DocumentCatalog.Name(document.DocType)} first.", document.DocType);
            }
            else if (document.OcrPending)
            {
                yield return new Error(ErrorCodes.ValidationFailed,
                    $"{DocumentCatalog.Name(document.DocType)} is still being read. Try again in a moment.", document.DocType);
            }
        }
    }
}
