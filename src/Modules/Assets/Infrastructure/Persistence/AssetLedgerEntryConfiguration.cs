using HRM.Assets.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRM.Assets.Infrastructure.Persistence;

internal sealed class AssetLedgerEntryConfiguration : IEntityTypeConfiguration<AssetLedgerEntry>
{
    public void Configure(EntityTypeBuilder<AssetLedgerEntry> builder)
    {
        builder.ToTable("shared_asset_ledger");
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id).HasColumnName("id").UseIdentityByDefaultColumn();
        builder.Property(a => a.HolderRef).HasColumnName("employee_ref").HasMaxLength(50).IsRequired();
        builder.Property(a => a.AssetKind).HasColumnName("asset_kind").HasMaxLength(30).IsRequired();
        builder.Property(a => a.AssetCode).HasColumnName("asset_code").HasMaxLength(50).IsRequired();
        builder.Property(a => a.SourceTicketId).HasColumnName("source_ticket_id").IsRequired();
        builder.Property(a => a.IssuedAt).HasColumnName("issued_at").IsRequired();
        builder.Property(a => a.IssuedBy).HasColumnName("issued_by").IsRequired();
        builder.Property(a => a.ReturnedAt).HasColumnName("returned_at");
        builder.Property(a => a.ReturnedBy).HasColumnName("returned_by");
        builder.Property(a => a.ReturnCondition).HasColumnName("return_condition").HasMaxLength(20);

        // One holder per asset at a time (us-002.api section 6.4).
        builder.HasIndex(a => a.AssetCode).IsUnique().HasFilter("returned_at IS NULL").HasDatabaseName("ux_shared_asset_ledger_code_open");
        builder.HasIndex(a => a.HolderRef).HasDatabaseName("ix_shared_asset_ledger_holder");
        builder.Ignore(a => a.DomainEvents);
    }
}
