using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRM.Onboarding.Infrastructure.Persistence;

internal static class SnakeCaseColumns
{
    /// <summary>Common setup of the record tables: identity key, no domain events, enums as text, snake_case column names.</summary>
    public static void MapRecord<T>(this EntityTypeBuilder<T> builder, string table) where T : Entity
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
                builder.Property(property.Name).HasConversion<string>().HasMaxLength(20);
            }
        }

        if (typeof(AggregateRoot).IsAssignableFrom(typeof(T)))
        {
            builder.Property(nameof(AggregateRoot.Version)).IsConcurrencyToken();
        }
    }

    /// <summary>A private collection field mapped to a child table with a shadow foreign key.</summary>
    public static void HasChildren<T, TChild>(this EntityTypeBuilder<T> builder, string field, string foreignKey)
        where T : Entity where TChild : Entity
    {
        builder.HasMany<TChild>(field).WithOne().HasForeignKey(foreignKey).OnDelete(DeleteBehavior.Cascade).IsRequired();
        builder.Navigation(field).UsePropertyAccessMode(PropertyAccessMode.Field);
    }

    public static string ToSnakeCase(string name) => System.Text.Json.JsonNamingPolicy.SnakeCaseLower.ConvertName(name);
}
