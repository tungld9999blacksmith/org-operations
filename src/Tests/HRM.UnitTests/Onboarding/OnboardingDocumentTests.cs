using HRM.Onboarding.Domain.Documents;
using HRM.SharedKernel;
using HRM.UnitTests.Common;

namespace HRM.UnitTests.Onboarding;

public class OnboardingDocumentTests
{
    private const decimal Threshold = 0.85m;
    private const string Name = "Nguyễn Hoàng Nam";
    private static readonly DateOnly Start = new(2026, 12, 1);
    private static readonly DateTimeOffset Now = new(2026, 11, 23, 2, 0, 0, TimeSpan.Zero);

    private static OnboardingDocument Upload(string code, long id = 1)
    {
        var document = OnboardingDocument.Upload(5, DocumentCatalog.Find(code)!, "key", "scan.pdf", "application/pdf", true, false, 9, Now).WithId(id);
        foreach (var (field, index) in document.Fields.Select((f, i) => (f, i)))
        {
            field.WithId(id * 100 + index);
        }

        return document;
    }

    /// <summary>A complete identity card read by OCR and submitted.</summary>
    private static OnboardingDocument IdentityCard(decimal nameConfidence = 0.95m, string dateOfBirth = "14/02/1998")
    {
        var document = Upload("CCCD");
        document.ApplyOcr(
            [("full_name", "NGUYEN HOANG NAM", nameConfidence), ("id_number", "001098000001", 0.95m), ("date_of_birth", dateOfBirth, 0.95m),
             ("address", "Hà Nội", 0.95m), ("expiry_date", "14/02/2038", 0.95m)], Threshold);
        return document;
    }

    private static void Check(OnboardingDocument document, params OnboardingDocument[] others) =>
        document.SetFlags(DocumentChecker.Check(document, others, Name, Start, Threshold));

    [Fact]
    public void A_value_below_the_threshold_is_kept_as_ocr_value_but_not_filled_in()
    {
        var document = Upload("CCCD");

        document.ApplyOcr([("full_name", "NGUYEN HOANG NAM", 0.84m), ("id_number", "001098000001", 0.85m), ("unknown", "x", 1m)], Threshold);

        var name = document.Fields.Single(f => f.Key == "full_name");
        Assert.Equal("NGUYEN HOANG NAM", name.OcrValue);
        Assert.Null(name.FinalValue);
        Assert.Equal("001098000001", document.ValueOf("id_number"));
        Assert.False(document.OcrPending);
    }

    [Fact]
    public void A_value_typed_while_ocr_was_running_is_not_overwritten()
    {
        var document = Upload("CCCD");
        Assert.True(document.UpdateFields([("full_name", Name)]).IsSuccess);

        document.ApplyOcr([("full_name", "NGUYEN HOANG MAN", 0.99m)], Threshold);

        Assert.Equal(Name, document.ValueOf("full_name"));
    }

    [Theory]
    [InlineData("id_number", "12345", false)]
    [InlineData("id_number", "001098000001", true)]
    [InlineData("date_of_birth", "1998-02-14", false)]
    [InlineData("date_of_birth", "31/02/1998", false)]
    [InlineData("date_of_birth", "14/02/1998", true)]
    [InlineData("health_conclusion", "Asthma", false)]
    [InlineData("health_conclusion", "FIT", true)]
    [InlineData("date_of_birth", " ", true)]
    public void Field_format_is_checked(string key, string value, bool valid) =>
        Assert.Equal(valid, DocumentChecker.FormatError(key, value) is null);

    [Fact]
    public void The_name_matches_without_diacritics_and_case()
    {
        Assert.True(DocumentChecker.SameName("NGUYEN  HOANG NAM", Name));
        Assert.True(DocumentChecker.SameName("Đỗ Đức", "DO DUC"));
        Assert.False(DocumentChecker.SameName("Trần Thu Hà", Name));
    }

    [Fact]
    public void A_clean_document_has_no_flag()
    {
        var document = IdentityCard();
        Check(document);
        Assert.Empty(document.Flags);
    }

    [Fact]
    public void Missing_conflicting_and_expired_values_are_flagged()
    {
        var resume = Upload("RESUME", 2);
        resume.ApplyOcr([("full_name", Name, 0.99m), ("date_of_birth", "15/02/1998", 0.99m)], Threshold);
        var card = Upload("CCCD");
        card.ApplyOcr([("full_name", "TRAN THU HA", 0.99m), ("date_of_birth", "14/02/1998", 0.99m), ("address", "Hà Nội", 0.99m),
            ("expiry_date", "15/01/2027", 0.99m)], Threshold);

        Check(card, resume);

        Assert.Contains(card.Flags, f => f is { Kind: DocumentFlagKind.Missing, FieldKey: "id_number" });
        Assert.Contains(card.Flags, f => f is { Kind: DocumentFlagKind.Inconsistent, FieldKey: "full_name" });
        Assert.Contains(card.Flags, f => f is { Kind: DocumentFlagKind.Inconsistent, FieldKey: "date_of_birth", RelatedDocumentId: 2 });
        Assert.Contains(card.Flags, f => f is { Kind: DocumentFlagKind.Expired, FieldKey: "expiry_date" });
    }

    [Fact]
    public void Accept_needs_every_identity_field_confirmed_and_every_flag_resolved()
    {
        var document = IdentityCard(dateOfBirth: "14/02/1998");
        Check(document, Upload("RESUME", 2) is var resume && resume.UpdateFields([("date_of_birth", "15/02/1998")]).IsSuccess ? resume : resume);
        document.Submit(Now);

        var refused = document.Accept(3, Now);
        Assert.Equal(ErrorCodes.UnresolvedFlags, refused.ErrorCode);
        Assert.Contains(refused.Errors, e => e.Code == "BR-DOC-04");
        Assert.Equal(3, refused.Errors.Count(e => e.Code == "BR-DOC-03"));

        var birth = document.Fields.Single(f => f.Key == "date_of_birth");
        Assert.Equal("resolution", document.ConfirmField(birth.Id, "14/02/1998", null, 3, Now).Errors.Single().Target);
        Assert.True(document.ConfirmField(birth.Id, "14/02/1998", "Checked with the new hire", 3, Now).IsSuccess);
        foreach (var field in document.Fields.Where(f => f.IsIdentity && f.ConfirmedBy is null).ToList())
        {
            Assert.True(document.ConfirmField(field.Id, field.FinalValue!, null, 3, Now).IsSuccess);
        }

        Assert.True(document.Accept(3, Now).IsSuccess);
        Assert.Equal(DocumentStatus.Accepted, document.Status);
    }

    [Fact]
    public void An_original_must_be_returned_and_differences_send_the_document_back()
    {
        var document = Upload("PREVIOUS_RESIGNATION");
        document.Submit(Now);
        Assert.Equal(ErrorCodes.BusinessConflict, document.VerifyOriginal(true, null, 3, Now).ErrorCode);
        Assert.True(document.Accept(3, Now).IsSuccess);

        Assert.Equal("originalReturned", document.VerifyOriginal(false, null, 3, Now).Errors.Single().Target);
        Assert.True(document.VerifyOriginal(true, "The date is different", 3, Now).IsSuccess);

        Assert.Equal(DocumentStatus.NeedsSupplement, document.Status);
        Assert.Equal("The date is different", document.SupplementReason);
        Assert.Null(document.AcceptedAt);
    }

    [Fact]
    public void A_submitted_document_cannot_be_edited_until_a_supplement_is_requested()
    {
        var document = IdentityCard();
        document.Submit(Now);
        Assert.Equal(ErrorCodes.BusinessConflict, document.UpdateFields([("address", "Đà Nẵng")]).ErrorCode);

        Assert.True(document.RequestSupplement("Page 2 is missing").IsSuccess);
        Assert.True(document.UpdateFields([("address", "Đà Nẵng")]).IsSuccess);
        document.Submit(Now);

        Assert.Equal(DocumentStatus.Submitted, document.Status);
    }

    [Fact]
    public void A_new_check_keeps_the_flags_a_person_resolved()
    {
        var document = IdentityCard();
        document.SetFlags([new FlagDraft(DocumentFlagKind.Inconsistent, "address", "Address differs.")]);
        document.Submit(Now);
        var address = document.Fields.Single(f => f.Key == "address");
        Assert.True(document.ConfirmField(address.Id, "Hà Nội", "Moved last month", 3, Now).IsSuccess);

        document.SetFlags([new FlagDraft(DocumentFlagKind.Inconsistent, "address", "Address differs.")]);

        Assert.True(Assert.Single(document.Flags).IsResolved);
    }
}
