using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRM.Onboarding.Infrastructure.Persistence;

internal sealed class TrackMessageConfiguration : IEntityTypeConfiguration<TrackMessage>
{
    public void Configure(EntityTypeBuilder<TrackMessage> builder)
    {
        builder.MapRecord("onb_track_message");
        builder.ToTable(t => t.HasCheckConstraint("ck_onb_track_message_channel", "channel IN ('Common','Internal')"));
        builder.Property(m => m.Text).HasMaxLength(TrackMessage.MaxLength).IsRequired();
        builder.Property(m => m.ItemCode).HasMaxLength(40);
        builder.Property(m => m.AuthorName).HasMaxLength(150).IsRequired();
        builder.Property(m => m.AuthorRole).HasMaxLength(30);
        builder.HasOne<OnboardingCase>().WithMany().HasForeignKey(m => m.CaseId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(m => new { m.CaseId, m.Id }).HasDatabaseName("ix_onb_track_message_case");
    }
}

internal sealed class IntegrationPlanConfiguration : IEntityTypeConfiguration<IntegrationPlan>
{
    public void Configure(EntityTypeBuilder<IntegrationPlan> builder)
    {
        builder.OwnsMany(p => p.Goals, g =>
        {
            g.ToJson("goals");
            g.Property(x => x.Milestone).HasConversion<string>();
        });
        builder.OwnsMany(p => p.Checkins, c => c.ToJson("checkins"));
        builder.MapRecord("onb_integration_plan");
        builder.HasOne<OnboardingCase>().WithMany().HasForeignKey(p => p.CaseId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(p => p.CaseId).IsUnique().HasDatabaseName("ux_onb_integration_plan_case");
    }
}

internal sealed class OnboardingMailConfiguration : IEntityTypeConfiguration<OnboardingMail>
{
    public void Configure(EntityTypeBuilder<OnboardingMail> builder)
    {
        builder.MapRecord("onb_mail");
        builder.ToTable(t => t.HasCheckConstraint("ck_onb_mail_status", "status IN ('Queued','Sent','Failed')"));
        builder.Property(m => m.Key).HasColumnName("mail_key");
        builder.HasIndex(m => m.Key).IsUnique().HasDatabaseName("ux_onb_mail_key");
        builder.Property(m => m.Subject).HasMaxLength(OnboardingMail.MaxSubjectLength).IsRequired();
        builder.Property(m => m.Body).HasMaxLength(OnboardingMail.MaxBodyLength).IsRequired();
        builder.HasOne<OnboardingCase>().WithMany().HasForeignKey(m => m.CaseId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(m => new { m.CaseId, m.Status }).HasDatabaseName("ix_onb_mail_case_status");
    }
}

internal sealed class OnboardingSessionConfiguration : IEntityTypeConfiguration<OnboardingSession>
{
    public void Configure(EntityTypeBuilder<OnboardingSession> builder)
    {
        builder.Ignore(s => s.Attendees);
        builder.MapRecord("onb_session");
        builder.ToTable(t => t.HasCheckConstraint("ck_onb_session_time", "end_at > start_at"));
        builder.Property(s => s.Title).HasMaxLength(OnboardingSession.MaxTitleLength).IsRequired();
        builder.Property(s => s.Room).HasMaxLength(100);
        builder.HasChildren<OnboardingSession, SessionAttendee>("_attendees", "SessionId");
        builder.HasIndex(s => new { s.Room, s.StartAt }).HasDatabaseName("ix_onb_session_room");
    }
}

internal sealed class SessionAttendeeConfiguration : IEntityTypeConfiguration<SessionAttendee>
{
    public void Configure(EntityTypeBuilder<SessionAttendee> builder)
    {
        builder.Property<long>("SessionId");
        builder.MapRecord("onb_session_attendee");
        builder.Property(a => a.Score).HasPrecision(5, 2);
        builder.HasOne<OnboardingCase>().WithMany().HasForeignKey(a => a.CaseId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex("SessionId", nameof(SessionAttendee.CaseId)).IsUnique().HasDatabaseName("ux_onb_session_attendee_case");
    }
}
