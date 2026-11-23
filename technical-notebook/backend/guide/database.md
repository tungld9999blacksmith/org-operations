# Cơ sở dữ liệu: PostgreSQL, EF Core và migration

Tài liệu này thay thế ba tài liệu của EV Care về Supabase, Alembic và repository SQLModel. HRM dùng **PostgreSQL 18.7** (ADR-004) với **EF Core 10 + Npgsql** và một `HrmDbContext` duy nhất (ADR-013). Không có Supabase.

## Tổng quan

| Thành phần | Giá trị |
|---|---|
| Database | PostgreSQL 18.7, database `hrm`, schema `hrm` |
| ORM | EF Core 10.0.x, `Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.3 |
| DbContext | `HrmDbContext` (`Platform/HRM.Platform.Persistence/HrmDbContext.cs`) |
| Cấu hình entity | `IEntityTypeConfiguration<T>` đặt trong `Modules/<M>/Infrastructure/Persistence` |
| Migration | `Platform/HRM.Platform.Persistence/Migrations/` |
| Bảng lịch sử migration | `hrm.__ef_migrations_history` |
| Chuỗi kết nối | key `hrm` (`ConnectionStrings:hrm`), đăng ký bằng `AddNpgsqlDataSource("hrm")` |

Mọi bảng dùng `bigint` identity làm khoá (`Entity.Id`), thời điểm dùng `timestamptz` theo UTC, và tên bảng có tiền tố module: `onb_`, `ofb_`, `tkt_`, `shared_` (quy tắc trong [src/README.md](../../../src/README.md)).

## Một DbContext, nhiều module

`HrmDbContext` không khai báo `DbSet`. Khi model được tạo, nó quét các assembly đã đăng ký bằng `AddModelAssembly` và áp mọi `IEntityTypeConfiguration`:

```csharp
// OnboardingModule.cs
services.AddModelAssembly(assembly);     // ModelAssemblyRegistry giữ danh sách assembly

// HrmDbContext.cs
modelBuilder.HasDefaultSchema("hrm");
foreach (var assembly in registry.Assemblies)
    modelBuilder.ApplyConfigurationsFromAssembly(assembly);
```

Vì một context dùng chung, một handler có thể ghi nhiều aggregate trong cùng một transaction (ADR-029). Đổi lại, module không được truy cập bảng của module khác trực tiếp: đi qua `Interfaces` (ADR-025).

Mỗi module có cấu hình riêng. Ví dụ `Modules/Onboarding/Infrastructure/Persistence/OnboardingProcessConfiguration.cs`:

```csharp
builder.ToTable("onb_process", t =>
    t.HasCheckConstraint("ck_onb_process_status", "status IN ('Draft','Running','Done')"));

builder.Property(p => p.Version).HasColumnName("version").IsConcurrencyToken().IsRequired();
builder.HasMany<ProcessStep>("_steps").WithOne().HasForeignKey(s => s.ProcessId).OnDelete(DeleteBehavior.Restrict);
builder.Navigation("_steps").UsePropertyAccessMode(PropertyAccessMode.Field);
builder.Ignore(p => p.ActiveSteps);   // thuộc tính tính toán, không ánh xạ
```

## Quy ước ánh xạ

| Quy ước | Cách làm | Lý do |
|---|---|---|
| Tên bảng | `onb_process`, `onb_process_person`, `onb_step`, `onb_step_variant`, `onb_prep_task`, `onb_case` | Khớp [05-data-model.md](../../../onboarding/docs/05-data-model.md) |
| Tên cột | snake_case, khai báo rõ bằng `HasColumnName` | EF Core mặc định dùng PascalCase |
| Enum | `HasConversion<string>()`, lưu theo tên C# (`Draft`, `Running`) | Đọc được trực tiếp trong SQL; check constraint viết cùng tên |
| Khoá | `UseIdentityByDefaultColumn()` | Khớp `bigint identity` |
| Thời điểm | `DateTimeOffset` → `timestamptz`, lưu UTC | ADR-006 |
| Ngày | `DateOnly` → `date` | D0 không có giờ |
| Giờ | `TimeOnly` → `time` | Giờ bắt đầu, kết thúc |
| Khoá lạc quan | cột `version`, `IsConcurrencyToken()` | ADR-013 |
| Navigation | field riêng `_steps`, EF đọc qua field | Aggregate đóng gói tập con |
| Thuộc tính tính toán | `builder.Ignore(...)` | EF không được ánh xạ |

Lưu ý khi đọc dữ liệu trong SQL:

```sql
SELECT code, status FROM hrm.onb_process WHERE status = 'Running';   -- không phải 'RUNNING'
```

Tên API (`RUNNING`) chỉ xuất hiện trong JSON, do converter ở tầng HTTP. Trong DB luôn là tên C#.

## Quy tắc tải và ghi

- **Đọc aggregate để sửa**: `LoadAggregate()` dùng `AsSplitQuery()` và `Include("_steps._variants")`. Tách truy vấn tránh bùng nổ tích Đề các khi có nhiều tập con.
- **Đọc danh sách**: dùng projection (`Select(...)`) với `AsNoTracking()` và đếm bằng subquery. Không tải aggregate để hiển thị danh sách.
- **Handler không commit trực tiếp** ngoài `IUnitOfWork.SaveChangesAsync`. Một use case = một lần lưu.
- **Repository là port trong Domain** (ADR-023): `IProcessRepository` nằm ở `Domain/Repositories`, cài đặt `ProcessRepository` ở `Infrastructure`. Handler chỉ nhìn thấy interface.

## Ràng buộc toàn vẹn

Ràng buộc nằm ở CSDL, không chỉ ở code:

| Loại | Ví dụ |
|---|---|
| Check constraint | `ck_onb_process_status`, `ck_onb_process_published` (`status = 'Draft' OR published_at IS NOT NULL`) |
| Unique | `ux_onb_process_code` trên `code`, `ux_onb_step_variant_person_kind` |
| Unique có điều kiện (partial) | `ux_onb_process_person_email` trên `(process_id, email)` **chỉ khi** `status = 'Active'` |
| Partial index | `ix_onb_prep_task_due_open` trên `due_at` **khi** `done_at IS NULL` |
| Foreign key | `ON DELETE RESTRICT` cho mọi quan hệ cha–con của Onboarding |

Xoá: aggregate dùng xoá mềm (`deleted_at`) cho chặng khi process còn Nháp. Không xoá cứng process, hồ sơ hay ticket (ENT-ONB-001 mục 16).

## Migration

### Tạo và áp dụng

Chạy từ `hrm/src`. Cần `dotnet-ef` 10.0.15 (`dotnet tool install --global dotnet-ef --version 10.0.15`).

```powershell
cd C:\Users\Administrator\Documents\projects\human-resource\hrm\src

# Lệnh thiết kế chỉ cần chuỗi kết nối có định dạng đúng; không cần DB đang chạy để tạo file migration
$env:ConnectionStrings__hrm = "Host=localhost;Port=5432;Database=hrm;Username=hrm;Password=hrm_dev_password"
$env:ConnectionStrings__redis = "localhost:6379"

dotnet ef migrations add <TenMigration> `
  --project Platform\HRM.Platform.Persistence `
  --startup-project Host\HRM.Api `
  --output-dir Migrations `
  --context HrmDbContext
```

Áp dụng:

- **Khi chạy API**: `Database:MigrateOnStartup = true` (mặc định ở Development và Staging) gọi `Database.MigrateAsync()` trước khi nhận request. Xem `Platform/HRM.Platform.Persistence/DatabaseMigrationExtensions.cs`.
- **Thủ công**: `dotnet ef database update --project Platform\HRM.Platform.Persistence --startup-project Host\HRM.Api`.
- **Production**: đặt `MigrateOnStartup = false` và chạy migration bằng quy trình riêng (xem [../operations/deployment.md](../../operations/deployment.md)).

### Quy tắc

- Mỗi migration một thay đổi logic. Đặt tên theo mục đích: `InitialOnboarding`, `AddProcessNotes`.
- **Không sửa migration đã áp dụng** ở môi trường dùng chung. Tạo migration mới để sửa.
- Sau khi đổi cấu hình hoặc entity, luôn tạo migration và đọc lại file sinh ra. Kiểm tra: tên bảng, check constraint, index, `Down()`.
- Khi đổi entity nhưng chưa tạo migration, `MigrateAsync` không báo lỗi; schema thiếu cột và API lỗi khi chạy. Kiểm tra bằng `dotnet ef migrations list` sau mỗi thay đổi.
- Migration sinh ra có thể chứa `CREATE SCHEMA hrm`. Đây là đúng.

### Xử lý sự cố

| Triệu chứng | Nguyên nhân | Cách xử lý |
|---|---|---|
| `ef migrations remove` hoặc `database update` báo `Failed to connect` | Hai lệnh này cần kết nối DB thật | Chạy infra trước. `migrations add` không cần DB (đã kiểm: tạo file thành công khi DB tắt) |
| `Npgsql: password authentication failed` khi API khởi động | Mật khẩu trong chuỗi kết nối khác container | Đồng bộ với `POSTGRES_PASSWORD` |
| `permission denied for schema hrm` | User không có quyền | Dùng user `hrm` của compose infra |
| Log lặp `No instantiatable types implementing IEntityTypeConfiguration` | Module chưa có cấu hình EF | Bình thường với module khung (Offboarding, Assets…); không ảnh hưởng |
| Muốn làm lại từ đầu (chỉ local) | Schema cũ không khớp | `docker compose -f docker-compose.infra.yml down -v`, rồi chạy lại infra và API. Không làm trên môi trường dùng chung |

## Đường dẫn dữ liệu cục bộ

- Volume `hrm_postgres-data` giữ database giữa các lần `down`/`up`. Xoá bằng `down -v`.
- Kết nối bằng công cụ SQL: host `localhost`, port `5432`, database `hrm`, user `hrm`. Mật khẩu mặc định `hrm_dev_password` (xem [../RUN_LOCAL_DEBUG_INFRA.md](../../RUN_LOCAL_DEBUG_INFRA.md)).

## Tham khảo

- [Data model Onboarding](../../../onboarding/docs/05-data-model.md) và [ENT-ONB-001](../../../onboarding/docs/specs/process-setup-and-publish/us-001.entity.md).
- [Redis](redis.md) cho dữ liệu tạm; PostgreSQL là nguồn sự thật, Redis không giữ dữ liệu duy nhất (ADR-030).
