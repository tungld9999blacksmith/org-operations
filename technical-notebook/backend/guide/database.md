# Database: PostgreSQL, EF Core, and migrations

This document replaces three EV Care documents about Supabase, Alembic, and the SQLModel repository. HRM uses **PostgreSQL 18.7** (ADR-004) with **EF Core 10 + Npgsql** and a single `HrmDbContext` (ADR-013). There is no Supabase.

## Overview

| Component | Value |
|---|---|
| Database | PostgreSQL 18.7, database `hrm`, schema `hrm` |
| ORM | EF Core 10.0.x, `Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.3 |
| DbContext | `HrmDbContext` (`Platform/HRM.Platform.Persistence/HrmDbContext.cs`) |
| Entity configuration | `IEntityTypeConfiguration<T>` located in `Modules/<M>/Infrastructure/Persistence` |
| Migration | `Platform/HRM.Platform.Persistence/Migrations/` |
| Migration history table | `hrm.__ef_migrations_history` |
| Connection string | key `hrm` (`ConnectionStrings:hrm`), registered with `AddNpgsqlDataSource("hrm")` |

Every table uses a `bigint` identity as its key (`Entity.Id`), points in time use `timestamptz` in UTC, and table names have a module prefix: `onb_`, `ofb_`, `tkt_`, `shared_` (rule in [src/README.md](../../../src/README.md)).

## One DbContext, many modules

`HrmDbContext` does not declare any `DbSet`. When the model is built, it scans the assemblies registered with `AddModelAssembly` and applies every `IEntityTypeConfiguration`:

```csharp
// OnboardingModule.cs
services.AddModelAssembly(assembly);     // ModelAssemblyRegistry keeps the assembly list

// HrmDbContext.cs
modelBuilder.HasDefaultSchema("hrm");
foreach (var assembly in registry.Assemblies)
    modelBuilder.ApplyConfigurationsFromAssembly(assembly);
```

Because one context is shared, one handler can write several aggregates in the same transaction (ADR-029). In return, a module must not access another module’s tables directly: go through `Interfaces` (ADR-025).

Each module has its own configuration. For example `Modules/Onboarding/Infrastructure/Persistence/OnboardingProcessConfiguration.cs`:

```csharp
builder.ToTable("onb_process", t =>
    t.HasCheckConstraint("ck_onb_process_status", "status IN ('Draft','Running','Done')"));

builder.Property(p => p.Version).HasColumnName("version").IsConcurrencyToken().IsRequired();
builder.HasMany<ProcessStep>("_steps").WithOne().HasForeignKey(s => s.ProcessId).OnDelete(DeleteBehavior.Restrict);
builder.Navigation("_steps").UsePropertyAccessMode(PropertyAccessMode.Field);
builder.Ignore(p => p.ActiveSteps);   // computed property, not mapped
```

## Mapping conventions

| Convention | How | Reason |
|---|---|---|
| Table name | `onb_process`, `onb_process_person`, `onb_step`, `onb_step_variant`, `onb_prep_task`, `onb_case` | Matches [05-data-model.md](../../../onboarding/docs/05-data-model.md) |
| Column name | snake_case, declared explicitly with `HasColumnName` | EF Core uses PascalCase by default |
| Enum | `HasConversion<string>()`, stored as the C# name (`Draft`, `Running`) | Readable directly in SQL; check constraints use the same names |
| Key | `UseIdentityByDefaultColumn()` | Matches `bigint identity` |
| Point in time | `DateTimeOffset` → `timestamptz`, stored in UTC | ADR-006 |
| Date | `DateOnly` → `date` | D0 has no time |
| Time | `TimeOnly` → `time` | Start and end time |
| Optimistic lock | column `version`, `IsConcurrencyToken()` | ADR-013 |
| Navigation | private field `_steps`, EF reads through the field | The aggregate encapsulates its collections |
| Computed property | `builder.Ignore(...)` | EF must not map it |

Note when you read data in SQL:

```sql
SELECT code, status FROM hrm.onb_process WHERE status = 'Running';   -- not 'RUNNING'
```

API names (`RUNNING`) appear only in JSON, through the converter in the HTTP layer. The DB always has the C# name.

## Load and write rules

- **Load an aggregate to edit it**: `LoadAggregate()` uses `AsSplitQuery()` and `Include("_steps._variants")`. Split queries avoid a Cartesian explosion when there are several collections.
- **Read a list**: use a projection (`Select(...)`) with `AsNoTracking()` and count with subqueries. Do not load aggregates to show a list.
- **Handlers do not commit directly** outside `IUnitOfWork.SaveChangesAsync`. One use case = one save.
- **A repository is a port in the Domain** (ADR-023): `IProcessRepository` is in `Domain/Repositories`, the implementation `ProcessRepository` in `Infrastructure`. The handler only sees the interface.

## Integrity constraints

Constraints live in the database, not only in code:

| Type | Example |
|---|---|
| Check constraint | `ck_onb_process_status`, `ck_onb_process_published` (`status = 'Draft' OR published_at IS NOT NULL`) |
| Unique | `ux_onb_process_code` on `code`, `ux_onb_step_variant_person_kind` |
| Conditional unique (partial) | `ux_onb_process_person_email` on `(process_id, email)` **only when** `status = 'Active'` |
| Partial index | `ix_onb_prep_task_due_open` on `due_at` **khi** `done_at IS NULL` |
| Foreign key | `ON DELETE RESTRICT` for every parent–child relationship in Onboarding |

Deletion: the aggregate uses soft delete (`deleted_at`) for steps while the process is in Draft. Processes, cases, and tickets are never hard deleted (ENT-ONB-001 section 16).

## Migration

Creating, checking, and applying migrations is described in a separate document: [migrations.md](migrations.md). Summary:

- Tool: `dotnet-ef` 10.0.15, run from `hrm/src` with `--startup-project Host/HRM.Api`.
- Create a migration: `dotnet ef migrations add <Name>`. Apply: `dotnet ef database update`.
- The API in Development and Staging applies migrations at startup (`Database:MigrateOnStartup`). Production sets `false`.

## Local data path

- Volume `hrm_postgres-data` keeps the database between runs of `down`/`up`. Delete it with `down -v`.
- Connect with a SQL tool: host `localhost`, port `5432`, database `hrm`, user `hrm`. Default password `hrm_dev_password` (xem [../RUN_LOCAL_DEBUG_INFRA.md](../../RUN_LOCAL_DEBUG_INFRA.md)).

## References

- [Onboarding data model](../../../onboarding/docs/05-data-model.md) and [ENT-ONB-001](../../../onboarding/docs/specs/process-setup-and-publish/us-001.entity.md).
- [Redis](redis.md) for temporary data; PostgreSQL is the source of truth, and Redis never holds the only copy of data (ADR-030).
