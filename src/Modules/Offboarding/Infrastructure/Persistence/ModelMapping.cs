using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRM.Offboarding.Infrastructure.Persistence;

internal static class ModelMapping
{
    /// <summary>Common setup: identity key, no domain events, enums as text, snake_case column names, optimistic lock on aggregates.</summary>
    public static void MapTable<T>(this EntityTypeBuilder<T> builder, string table) where T : Entity
    {
        builder.ToTable(table);
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).UseIdentityByDefaultColumn();
        builder.Ignore(e => e.DomainEvents);
        foreach (var property in builder.Metadata.GetProperties().ToList())
        {
            property.SetColumnName(ToSnakeCase(property.Name));
            if ((Nullable.GetUnderlyingType(property.ClrType) ?? property.ClrType).IsEnum)
            {
                builder.Property(property.Name).HasConversion<string>().HasMaxLength(30);
            }
        }

        if (typeof(AggregateRoot).IsAssignableFrom(typeof(T)))
        {
            builder.Property(nameof(AggregateRoot.Version)).IsConcurrencyToken();
        }
    }

    /// <summary>A record of one leaver: foreign key to the leaver and an index on it.</summary>
    public static void MapLeaverRecord<T>(this EntityTypeBuilder<T> builder, string table) where T : LeaverRecord
    {
        builder.MapTable(table);
        builder.HasOne(r => r.Leaver).WithMany().HasForeignKey(r => r.LeaverId).OnDelete(DeleteBehavior.Restrict).IsRequired();
        builder.Property(r => r.LeaverId).HasColumnName("leaver_id");
        builder.HasIndex(r => r.LeaverId).HasDatabaseName($"ix_{table}_leaver");
    }

    /// <summary>A private collection field mapped to a child table.</summary>
    public static void HasChildren<T, TChild>(this EntityTypeBuilder<T> builder, string field, string foreignKey)
        where T : Entity where TChild : Entity
    {
        builder.HasMany<TChild>(field).WithOne().HasForeignKey(foreignKey).OnDelete(DeleteBehavior.Cascade).IsRequired();
        builder.Navigation(field).UsePropertyAccessMode(PropertyAccessMode.Field);
    }

    public static string ToSnakeCase(string name) => System.Text.Json.JsonNamingPolicy.SnakeCaseLower.ConvertName(name);
}
