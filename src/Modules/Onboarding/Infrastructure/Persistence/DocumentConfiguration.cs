using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRM.Onboarding.Infrastructure.Persistence;

internal sealed class OnboardingDocumentConfiguration : IEntityTypeConfiguration<OnboardingDocument>
{
    public void Configure(EntityTypeBuilder<OnboardingDocument> builder)
    {
        builder.Ignore(d => d.Fields);
        builder.Ignore(d => d.Flags);
        builder.Ignore(d => d.IsAccepted);
        builder.MapRecord("onb_document");
        builder.ToTable(t =>
        {
            t.HasCheckConstraint("ck_onb_document_status",
                "status IN ('NotSubmitted','Submitted','NeedsSupplement','Accepted','OriginalVerified','Deferred')");
            t.HasCheckConstraint("ck_onb_document_verified", "status <> 'OriginalVerified' OR (accepted_at IS NOT NULL AND original_returned)");
            t.HasCheckConstraint("ck_onb_document_file", "status = 'Deferred' OR file_key IS NOT NULL");
        });
        builder.Property(d => d.DocType).HasMaxLength(30).IsRequired();
        builder.Property(d => d.FileKey).HasMaxLength(300);
        builder.Property(d => d.FileName).HasMaxLength(255);
        builder.Property(d => d.ContentType).HasMaxLength(100);
        builder.Property(d => d.SupplementReason).HasMaxLength(1000);
        builder.Property(d => d.OriginalDifferences).HasMaxLength(1000);
        builder.HasChildren<OnboardingDocument, DocumentField>("_fields", "DocumentId");
        builder.HasChildren<OnboardingDocument, DocumentFlag>("_flags", "DocumentId");
        builder.HasOne<OnboardingCase>().WithMany().HasForeignKey(d => d.CaseId).OnDelete(DeleteBehavior.Restrict);
        // One current document of each type; older uploads are kept with superseded_at.
        builder.HasIndex(d => new { d.CaseId, d.DocType }).IsUnique().HasFilter("superseded_at IS NULL")
            .HasDatabaseName("ux_onb_document_case_type_current");
        builder.HasIndex(d => new { d.Status, d.CaseId }).HasDatabaseName("ix_onb_document_status");
    }
}

internal sealed class DocumentFieldConfiguration : IEntityTypeConfiguration<DocumentField>
{
    public void Configure(EntityTypeBuilder<DocumentField> builder)
    {
        builder.Property<long>("DocumentId");
        builder.MapRecord("onb_document_field");
        builder.ToTable(t => t.HasCheckConstraint("ck_onb_document_field_confidence", "ocr_confidence BETWEEN 0 AND 1"));
        builder.Property(f => f.Key).HasColumnName("field_key").HasMaxLength(50).IsRequired();
        builder.Property(f => f.Confidence).HasColumnName("ocr_confidence").HasPrecision(4, 3);
        // Q-14 (open): how id_number is encrypted is still to be decided by Information Security. Stored as text for now.
        builder.Property(f => f.OcrValue).HasMaxLength(OnboardingDocument.MaxValueLength);
        builder.Property(f => f.FinalValue).HasMaxLength(OnboardingDocument.MaxValueLength);
        builder.HasIndex("DocumentId", nameof(DocumentField.Key)).IsUnique().HasDatabaseName("ux_onb_document_field_key");
    }
}

internal sealed class DocumentFlagConfiguration : IEntityTypeConfiguration<DocumentFlag>
{
    public void Configure(EntityTypeBuilder<DocumentFlag> builder)
    {
        builder.Property<long>("DocumentId");
        builder.Ignore(f => f.IsResolved);
        builder.MapRecord("onb_document_flag");
        builder.ToTable(t =>
        {
            t.HasCheckConstraint("ck_onb_document_flag_kind", "kind IN ('Inconsistent','Missing','Expired','CheckOriginal')");
            t.HasCheckConstraint("ck_onb_document_flag_resolved", "resolved_at IS NULL OR resolution_note IS NOT NULL");
        });
        builder.Property(f => f.FieldKey).HasMaxLength(50).IsRequired();
        builder.Property(f => f.Message).HasMaxLength(300).IsRequired();
        builder.Property(f => f.ResolutionNote).HasMaxLength(1000);
        builder.HasIndex("DocumentId").HasFilter("resolved_at IS NULL").HasDatabaseName("ix_onb_document_flag_open");
    }
}

internal sealed class DataConsentConfiguration : IEntityTypeConfiguration<DataConsent>
{
    public void Configure(EntityTypeBuilder<DataConsent> builder)
    {
        builder.MapRecord("onb_consent");
        builder.Property(c => c.PolicyVersion).HasMaxLength(50).IsRequired();
        builder.HasOne<OnboardingCase>().WithMany().HasForeignKey(c => c.CaseId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(c => new { c.CaseId, c.PolicyVersion }).IsUnique().HasDatabaseName("ux_onb_consent_case_version");
    }
}

internal sealed class PolicyAcknowledgementConfiguration : IEntityTypeConfiguration<PolicyAcknowledgement>
{
    public void Configure(EntityTypeBuilder<PolicyAcknowledgement> builder)
    {
        builder.MapRecord("onb_policy_ack");
        builder.HasOne<OnboardingCase>().WithMany().HasForeignKey(a => a.CaseId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(a => new { a.CaseId, a.PolicyId }).IsUnique().HasDatabaseName("ux_onb_policy_ack_case_policy");
    }
}
