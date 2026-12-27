# Manage database migrations with EF Core tools

This document is the counterpart of `alembic.md` in EV Care, for HRM with EF Core 10. Every command runs from the folder `hrm\src` with `dotnet ef`. For the basics (database, DbContext, mapping conventions) see [database.md](database.md).

## 1. Structure

| Path | Role |
|---|---|
| `Platform/HRM.Platform.Persistence/HrmDbContext.cs` | The only DbContext. Applies the configuration of every module (`ModelAssemblyRegistry`) |
| `Platform/HRM.Platform.Persistence/Migrations/` | Migration files and `HrmDbContextModelSnapshot.cs` |
| `Modules/<M>/Infrastructure/Persistence/*Configuration.cs` | EF configuration of each module, scanned when the model is built |
| `Host/HRM.Api/Program.cs` | Startup project: registers modules and connection strings. `dotnet ef` commands run through it |
| `Platform/HRM.Platform.Persistence/DatabaseMigrationExtensions.cs` | `ApplyHrmMigrationsAsync()`: applies migrations when the API starts |

Two different projects have different roles:

- **`--project` (where migrations are stored)**: `HRM.Platform.Persistence`. Migration files are generated here.
- **`--startup-project` (where the host is built)**: `HRM.Api`. Required. Without this parameter, `dotnet ef` registers no modules and the generated migration misses the module tables.

## 2. Tool and version

| Component | Version | Notes |
|---|---|---|
| `dotnet-ef` (global tool) | 10.0.15 | Matches the EF Core runtime in `Microsoft.EntityFrameworkCore.Design` of `HRM.Api` |
| `Microsoft.EntityFrameworkCore.Design` | 10.0.15 | `PrivateAssets="all"`, design tools only |
| `Npgsql.EntityFrameworkCore.PostgreSQL` | 10.0.3 | Provider |

Install the tool (once per machine):

```powershell
dotnet tool install --global dotnet-ef --version 10.0.15
dotnet ef --version     # 10.0.15
```

If another version is installed: `dotnet tool update --global dotnet-ef --version 10.0.15`. A version mismatch causes warnings, and some commands may generate different files.

## 3. Connection configuration

`dotnet ef` starts `HRM.Api` in design mode, so it reads the connection string from configuration. Set it in the terminal environment:

```powershell
$env:ConnectionStrings__hrm = "Host=localhost;Port=5432;Database=hrm;Username=hrm;Password=hrm_dev_password"
$env:ConnectionStrings__redis = "localhost:6379"
```

Two notes:

- **`migrations add` does not need a running database.** It only needs a connection string in the right format. Verified: the file is created when PostgreSQL is off.
- **`database update`, `migrations remove`, `migrations list` needs a running PostgreSQL.** When it is off, the command prints the warning `Failed to connect` and (with `remove`) still deletes the file. Start the infrastructure first: [../../RUN_LOCAL_DEBUG_INFRA.md](../../RUN_LOCAL_DEBUG_INFRA.md).

Do not set `Database:MigrateOnStartup` when working with `dotnet ef` directly; that variable only affects the API at run time.

Do not put a real (production) connection string in the terminal or in a file. See [security-pii.md](security-pii.md) section 6.

## 4. Create a migration

1. Change the entity or EF configuration in the module (`Infrastructure/Persistence`).
2. Build to make sure there are no compile errors:

   ```powershell
   dotnet build Host\HRM.Api
   ```

3. Create the migration with a name that describes the change:

   ```powershell
   dotnet ef migrations add AddProcessNotes `
     --project Platform\HRM.Platform.Persistence `
     --startup-project Host\HRM.Api `
     --output-dir Migrations `
     --context HrmDbContext
   ```

4. **Review the generated file** in `Platform/HRM.Platform.Persistence/Migrations/`. Check that:
   - table and column names match [05-data-model.md](../../../onboarding/docs/05-data-model.md);
   - check constraints, indexes, and foreign keys are all created;
   - `Down()` correctly reverses `Up()`.
   EF cannot detect: column renames (generates drop and add, losing data), data changes, and changes to string enums. Edit these by hand.
5. Apply to the local database:

   ```powershell
   dotnet ef database update --project Platform\HRM.Platform.Persistence --startup-project Host\HRM.Api --context HrmDbContext
   ```

6. Confirm that the model has no pending changes:

   ```powershell
   dotnet ef migrations has-pending-model-changes --project Platform\HRM.Platform.Persistence --startup-project Host\HRM.Api --context HrmDbContext
   # "No changes have been made to the model since the last migration." is correct
   ```

7. Commit both the migration file and `HrmDbContextModelSnapshot.cs`. These two files always go together.

When the API runs in Development or Staging with `Database:MigrateOnStartup=true`, step 5 happens when the API starts. Still run step 5 by hand so that errors are clear.

## 5. Conventions

- **Migration name**: describes the change, PascalCase in English. Example: `InitialOnboarding`, `AddPrepTaskStepForeignKey`. Do not use `Migration1`.
- **One logical change per migration.** Combining unrelated changes makes rollback hard.
- **Do not edit an applied migration** on a shared environment or one that is pushed. Create a new migration to fix it. On a local machine only, you can delete and recreate a migration that is not pushed with `migrations remove` then `migrations add`.
- **Table and constraint names** keep the module prefix (`onb_`, `ofb_`, `tkt_`) and the existing naming style: `ck_`, `ux_`, `ix_`, `fk_` (EF names FKs by the convention `FK_<table>_<parent table>_<column>`).
- **Enums in the DB** are stored as C# names (`Draft`, `Running`). Check constraints must use exactly these names. See [database.md](database.md) section "Mapping conventions".

## 6. Common commands

| Command | Purpose | Needs DB |
|---|---|---|
| `dotnet ef migrations list` | Lists migrations and whether they are applied | Yes |
| `dotnet ef migrations add <Name>` | Creates a migration from model changes | No |
| `dotnet ef migrations remove` | Removes the last unapplied migration (and the snapshot file) | Recommended; when the warning is off, the command still deletes the file |
| `dotnet ef database update` | Applies all remaining migrations | Yes |
| `dotnet ef database update <Name>` | Applies up to migration `<Name>` | Yes |
| `dotnet ef database update 0` | Reverts all migrations (drops the tables). Use only on a local machine | Yes |
| `dotnet ef migrations script --idempotent -o migrate.sql` | Generates SQL that checks what has been applied, so a DBA can review it first | No |
| `dotnet ef migrations has-pending-model-changes` | Checks whether the model differs from the migrations | No |

Example of generating SQL for production:

```powershell
dotnet ef migrations script --idempotent `
  --project Platform\HRM.Platform.Persistence `
  --startup-project Host\HRM.Api `
  --context HrmDbContext `
  -o migrate-to-latest.sql
```

File `migrate-to-latest.sql` is reviewed by an authorized person before it runs in production.

Utility commands when needed: `dotnet ef dbcontext list` (DbContext list) and `dotnet ef dbcontext info` (provider information). The output can contain the connection configuration; do not paste it into documents or issues.

## 7. Current migration chain

| # | Migration | Content |
|---|---|---|
| 1 | `20261123034945_InitialOnboarding` | Schema `hrm`, six tables `onb_process`, `onb_process_person`, `onb_step`, `onb_step_variant`, `onb_prep_task`, `onb_case`, with check constraints, indexes, and foreign keys |

This list is a snapshot at the time of writing. Source of truth: `dotnet ef migrations list` and the table `hrm.__ef_migrations_history` in the database.

Check with SQL:

```powershell
docker exec hrm-infra-postgres-1 psql -U hrm -d hrm -c 'select "MigrationId", "ProductVersion" from hrm.__ef_migrations_history order by 1;'
```

## 8. Troubleshooting

| Symptom | Cause | How to handle |
|---|---|---|
| The generated migration misses module tables | Missing `--startup-project Host\HRM.Api`, or the module is not registered | Add `--startup-project`; check that `Program.cs` has `AddOnboardingModule(...)` (which calls `AddModelAssembly`) |
| The command `dotnet ef` fails with a compile error | The code does not build | Run `dotnet build Host\HRM.Api` to see the exact error |
| `No changes have been made` but the table is missing | Migration was created but not applied | Run `dotnet ef database update` |
| `has-pending-model-changes` reports changes | Model was edited after the migration | Create a new migration |
| `Failed to connect to 127.0.0.1:5432` | PostgreSQL is not running | `docker compose -f docker-compose.infra.yml up -d` |
| `password authentication failed for user "hrm"` | The password in the environment variable differs from the container's | Sync `Password` with `POSTGRES_PASSWORD` |
| `relation "hrm.onb_process" already exists` | Table was created by hand or the migration ran twice | Check `__ef_migrations_history`; if the local database is dirty, rebuild it (section 9) |
| `The migration '...' has already been applied to the database` on `remove` | The migration is already applied to the DB | Revert with `database update <previous migration>`, then `remove` |
| Warning `No instantiatable types implementing IEntityTypeConfiguration` | The module has no EF configuration yet (Offboarding, Assets…) | Normal; no effect |

## 9. Rebuild the local database

Only on a development machine. Never on a shared database.

```powershell
cd C:\Users\Administrator\Documents\projects\human-resource\hrm\src
docker compose -f docker-compose.infra.yml down -v     # deletes volumes too: local data is lost
docker compose -f docker-compose.infra.yml up -d
dotnet ef database update --project Platform\HRM.Platform.Persistence --startup-project Host\HRM.Api --context HrmDbContext
```

After that, sample data (if any) must be loaded again through the API or a separate script. There is no seed yet.

## 10. Related

- [database.md](database.md): database basics, mapping conventions, constraints.
- [../../RUN_LOCAL_DEBUG_INFRA.md](../../RUN_LOCAL_DEBUG_INFRA.md): set up the infrastructure.
- [../../operations/runbook-backup-rollback.md](../../operations/runbook-backup-rollback.md): migration rollback in a real environment.
