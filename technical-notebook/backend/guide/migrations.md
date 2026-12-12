# Quản lý migration CSDL với EF Core tools

Tài liệu này là bản tương ứng của `alembic.md` trong EV Care, dành cho HRM dùng EF Core 10. Mọi lệnh chạy từ thư mục `hrm\src` bằng `dotnet ef`. Nền tảng (database, DbContext, quy ước ánh xạ) xem [database.md](database.md).

## 1. Cấu trúc

| Path | Role |
|---|---|
| `Platform/HRM.Platform.Persistence/HrmDbContext.cs` | The only DbContext. Applies the configuration of every module (`ModelAssemblyRegistry`) |
| `Platform/HRM.Platform.Persistence/Migrations/` | File migration và `HrmDbContextModelSnapshot.cs` |
| `Modules/<M>/Infrastructure/Persistence/*Configuration.cs` | EF configuration of each module, scanned when the model is built |
| `Host/HRM.Api/Program.cs` | Startup project: registers modules and connection strings. `dotnet ef` commands run through it |
| `Platform/HRM.Platform.Persistence/DatabaseMigrationExtensions.cs` | `ApplyHrmMigrationsAsync()`: applies migrations when the API starts |

Hai project khác nhau có vai trò khác nhau:

- **`--project` (nơi đặt migration)**: `HRM.Platform.Persistence`. File migration được sinh ở đây.
- **`--startup-project` (nơi dựng host)**: `HRM.Api`. Bắt buộc phải có. Nếu bỏ tham số này, `dotnet ef` không đăng ký module nào và migration sinh ra sẽ thiếu bảng của module.

## 2. Công cụ và phiên bản

| Component | Version | Notes |
|---|---|---|
| `dotnet-ef` (global tool) | 10.0.15 | Matches the EF Core runtime in `Microsoft.EntityFrameworkCore.Design` of `HRM.Api` |
| `Microsoft.EntityFrameworkCore.Design` | 10.0.15 | `PrivateAssets="all"`, design tools only |
| `Npgsql.EntityFrameworkCore.PostgreSQL` | 10.0.3 | Provider |

Cài công cụ (một lần cho máy):

```powershell
dotnet tool install --global dotnet-ef --version 10.0.15
dotnet ef --version     # 10.0.15
```

Nếu đã cài bản khác: `dotnet tool update --global dotnet-ef --version 10.0.15`. Lệch phiên bản gây cảnh báo, và một số lệnh có thể sinh file khác.

## 3. Cấu hình kết nối

`dotnet ef` khởi động `HRM.Api` ở chế độ thiết kế, nên đọc chuỗi kết nối từ cấu hình. Đặt trong môi trường của terminal:

```powershell
$env:ConnectionStrings__hrm = "Host=localhost;Port=5432;Database=hrm;Username=hrm;Password=hrm_dev_password"
$env:ConnectionStrings__redis = "localhost:6379"
```

Hai lưu ý:

- **`migrations add` không cần database đang chạy.** Chỉ cần chuỗi kết nối có định dạng đúng. Đã kiểm: tạo file thành công khi PostgreSQL tắt.
- **`database update`, `migrations remove`, `migrations list` cần PostgreSQL đang chạy.** Khi tắt, lệnh in cảnh báo `Failed to connect` và (với `remove`) vẫn xoá file. Chạy hạ tầng trước: [../../RUN_LOCAL_DEBUG_INFRA.md](../../RUN_LOCAL_DEBUG_INFRA.md).

Không đặt `Database:MigrateOnStartup` khi làm việc với `dotnet ef` trực tiếp; biến đó chỉ ảnh hưởng tới API lúc chạy.

Không đặt chuỗi kết nối thật (production) trong terminal hay trong file. Xem [security-pii.md](security-pii.md) mục 6.

## 4. Quy trình tạo migration

1. Đổi entity hoặc cấu hình EF trong module (`Infrastructure/Persistence`).
2. Build để chắc chắn không lỗi biên dịch:

   ```powershell
   dotnet build Host\HRM.Api
   ```

3. Tạo migration với tên mô tả thay đổi:

   ```powershell
   dotnet ef migrations add AddProcessNotes `
     --project Platform\HRM.Platform.Persistence `
     --startup-project Host\HRM.Api `
     --output-dir Migrations `
     --context HrmDbContext
   ```

4. **Đọc lại file sinh ra** trong `Platform/HRM.Platform.Persistence/Migrations/`. Kiểm tra:
   - tên bảng và cột đúng với [05-data-model.md](../../../onboarding/docs/05-data-model.md);
   - check constraint, index và khoá ngoại được tạo đầy đủ;
   - `Down()` đảo đúng `Up()`.
   EF không phát hiện được: đổi tên cột (sinh ra drop và add, mất dữ liệu), thay đổi dữ liệu, thay đổi kiểu enum dạng chuỗi. Các trường hợp này cần sửa tay.
5. Áp dụng vào database local:

   ```powershell
   dotnet ef database update --project Platform\HRM.Platform.Persistence --startup-project Host\HRM.Api --context HrmDbContext
   ```

6. Xác nhận model không còn lệch:

   ```powershell
   dotnet ef migrations has-pending-model-changes --project Platform\HRM.Platform.Persistence --startup-project Host\HRM.Api --context HrmDbContext
   # "No changes have been made to the model since the last migration." là đúng
   ```

7. Commit cả file migration và `HrmDbContextModelSnapshot.cs`. Hai file này luôn đi cùng nhau.

Khi API chạy ở Development hoặc Staging với `Database:MigrateOnStartup=true`, bước 5 xảy ra khi khởi động API. Vẫn nên chạy bước 5 bằng tay để thấy lỗi rõ ràng.

## 5. Quy ước

- **Tên migration**: mô tả thay đổi, PascalCase tiếng Anh. Ví dụ: `InitialOnboarding`, `AddPrepTaskStepForeignKey`. Không dùng `Migration1`.
- **Mỗi migration một thay đổi logic.** Gộp nhiều thay đổi không liên quan làm khó rollback.
- **Không sửa migration đã áp dụng** trên môi trường dùng chung hoặc đã push. Tạo migration mới để sửa. Riêng trên máy local, có thể xoá và tạo lại migration chưa push bằng `migrations remove` rồi `migrations add`.
- **Tên bảng và tên constraint** giữ tiền tố module (`onb_`, `ofb_`, `tkt_`) và kiểu tên đã dùng: `ck_`, `ux_`, `ix_`, `fk_` (EF tự đặt tên FK theo quy ước `FK_<bảng>_<bảng cha>_<cột>`).
- **Enum trong DB** lưu theo tên C# (`Draft`, `Running`). Check constraint phải viết đúng tên này. Xem [database.md](database.md) mục "Quy ước ánh xạ".

## 6. Lệnh thường dùng

| Lệnh | Mục đích | Cần DB |
|---|---|---|
| `dotnet ef migrations list` | Lists migrations and whether they are applied | Yes |
| `dotnet ef migrations add <Name>` | Creates a migration from model changes | No |
| `dotnet ef migrations remove` | Removes the last unapplied migration (and the snapshot file) | Recommended; when the warning is off, the command still deletes the file |
| `dotnet ef database update` | Applies all remaining migrations | Yes |
| `dotnet ef database update <Name>` | Applies up to migration `<Name>` | Yes |
| `dotnet ef database update 0` | Reverts all migrations (drops the tables). Use only on a local machine | Yes |
| `dotnet ef migrations script --idempotent -o migrate.sql` | Generates SQL that checks what has been applied, so a DBA can review it first | No |
| `dotnet ef migrations has-pending-model-changes` | Checks whether the model differs from the migrations | No |

Ví dụ sinh SQL cho production:

```powershell
dotnet ef migrations script --idempotent `
  --project Platform\HRM.Platform.Persistence `
  --startup-project Host\HRM.Api `
  --context HrmDbContext `
  -o migrate-to-latest.sql
```

File `migrate-to-latest.sql` được kiểm tra bởi người có quyền trước khi chạy trên production.

Các lệnh tiện ích khi cần: `dotnet ef dbcontext list` (danh sách DbContext) và `dotnet ef dbcontext info` (thông tin provider). Kết quả có thể chứa cấu hình kết nối; không dán vào tài liệu hay issue.

## 7. Chuỗi migration hiện tại

| # | Migration | Nội dung |
|---|---|---|
| 1 | `20261123034945_InitialOnboarding` | Schema `hrm`, sáu bảng `onb_process`, `onb_process_person`, `onb_step`, `onb_step_variant`, `onb_prep_task`, `onb_case`, cùng check constraint, index và khoá ngoại |

Danh sách này là ảnh chụp tại thời điểm viết. Nguồn sự thật: `dotnet ef migrations list` và bảng `hrm.__ef_migrations_history` trong database.

Kiểm tra bằng SQL:

```powershell
docker exec hrm-infra-postgres-1 psql -U hrm -d hrm -c 'select "MigrationId", "ProductVersion" from hrm.__ef_migrations_history order by 1;'
```

## 8. Xử lý sự cố

| Symptom | Cause | How to handle |
|---|---|---|
| Migration sinh ra thiếu bảng của module | Thiếu `--startup-project Host\HRM.Api`, hoặc module không được đăng ký | Thêm `--startup-project`; kiểm `Program.cs` có `AddOnboardingModule(...)` (bên trong gọi `AddModelAssembly`) |
| Lệnh `dotnet ef` lỗi biên dịch | Code chưa build được | Chạy `dotnet build Host\HRM.Api` xem lỗi cụ thể |
| `No changes have been made` but the table is missing | Migration was created but not applied | Run `dotnet ef database update` |
| `has-pending-model-changes` reports changes | Model was edited after the migration | Create a new migration |
| `Failed to connect to 127.0.0.1:5432` | PostgreSQL is not running | `docker compose -f docker-compose.infra.yml up -d` |
| `password authentication failed for user "hrm"` | The password in the environment variable differs from the container's | Sync `Password` with `POSTGRES_PASSWORD` |
| `relation "hrm.onb_process" already exists` | Table was created by hand or the migration ran twice | Check `__ef_migrations_history`; if the local database is dirty, rebuild it (section 9) |
| `The migration '...' has already been applied to the database` on `remove` | The migration is already applied to the DB | Revert with `database update <previous migration>`, then `remove` |
| Cảnh báo `No instantiatable types implementing IEntityTypeConfiguration` | Module chưa có cấu hình EF (Offboarding, Assets…) | Bình thường; không ảnh hưởng |

## 9. Dựng lại database local

Chỉ làm trên máy phát triển. Không làm trên database dùng chung.

```powershell
cd C:\Users\Administrator\Documents\projects\human-resource\hrm\src
docker compose -f docker-compose.infra.yml down -v     # xoá cả volume: mất dữ liệu local
docker compose -f docker-compose.infra.yml up -d
dotnet ef database update --project Platform\HRM.Platform.Persistence --startup-project Host\HRM.Api --context HrmDbContext
```

Sau đó dữ liệu mẫu (nếu có) cần nạp lại qua API hoặc script riêng. Hiện chưa có seed.

## 10. Liên quan

- [database.md](database.md): nền tảng database, quy ước ánh xạ, ràng buộc.
- [../../RUN_LOCAL_DEBUG_INFRA.md](../../RUN_LOCAL_DEBUG_INFRA.md): dựng hạ tầng.
- [../../operations/runbook-backup-rollback.md](../../operations/runbook-backup-rollback.md): rollback migration trên môi trường thật.
