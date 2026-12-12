# Runbook: sao lưu, khôi phục và rollback

Tài liệu này thay thế runbook "load, SLO, rollback, backup" của EV Care. Phần tải và SLO được giữ lại dưới dạng mục tiêu; số liệu đo chưa có.

> Phạm vi: một tiến trình API, một PostgreSQL, một Redis, một Qdrant. Các lệnh dưới đây chạy trên máy có Docker (local hoặc máy chủ đơn lẻ). Môi trường đám mây thì thay bằng dịch vụ tương ứng.

## 1. Mục tiêu dịch vụ (SLO)

Mục tiêu lấy từ đặc tả, chưa đo được trong môi trường thật:

| Chỉ tiêu | Mục tiêu | Nguồn |
|---|---|---|
| Phát hành process (10 người, 12 chặng) | tối đa 5 giây; mục tiêu thực tế dưới 1 giây | NFR-PERF-03, [us-001.api.md](../../onboarding/docs/specs/process-setup-and-publish/us-001.api.md) mục 17 |
| Timeout request | 30 giây (Kestrel); command database 15 giây | us-001.api.md mục 18 |
| 5xx error rate | not yet settled | — |
| Availability | not settled | — |

Cách đo: trace trong Tempo (`duration`), metric `http_server_request_duration_seconds` trong Prometheus ([observability](../observability/observability-usage.md)).

## 2. Sao lưu PostgreSQL

Dữ liệu quan trọng nhất là PostgreSQL. Sao lưu hằng ngày ở mức tối thiểu; trước mỗi migration có thay đổi dữ liệu thì sao lưu thủ công.

### 2.1 Sao lưu logic

```powershell
$stamp = Get-Date -Format "yyyyMMdd-HHmm"
docker exec hrm-infra-postgres-1 pg_dump -U hrm -d hrm -Fc -f /tmp/hrm.dump
docker cp hrm-infra-postgres-1:/tmp/hrm.dump ".\backup-hrm-$stamp.dump"
```

- `-Fc`: định dạng nén của `pg_dump`, khôi phục được bằng `pg_restore`.
- File sao lưu chứa dữ liệu cá nhân. Lưu ở nơi có quyền truy cập hạn chế, mã hoá khi lưu trữ, không đưa lên thư mục đồng bộ chung.

### 2.2 Kiểm tra bản sao lưu

Sao lưu chưa được kiểm tra thì chưa đáng tin. Định kỳ khôi phục vào một database tạm:

```powershell
docker exec hrm-infra-postgres-1 psql -U hrm -d postgres -c "CREATE DATABASE hrm_restore_test;"
docker cp ".\backup-hrm-<stamp>.dump" hrm-infra-postgres-1:/tmp/restore.dump
docker exec hrm-infra-postgres-1 pg_restore -U hrm -d hrm_restore_test /tmp/restore.dump
docker exec hrm-infra-postgres-1 psql -U hrm -d hrm_restore_test -c "select count(*) from hrm.onb_process;"
docker exec hrm-infra-postgres-1 psql -U hrm -d postgres -c "DROP DATABASE hrm_restore_test;"
```

Số lượng dòng phải khớp với database gốc tại thời điểm sao lưu.

## 3. Khôi phục PostgreSQL

Chỉ khôi phục khi đã xác định nguyên nhân và đã sao lưu trạng thái hiện tại (kể cả trạng thái lỗi).

```powershell
# 1. dừng API để không ghi thêm
docker compose -f docker-compose.yml stop hrm.api    # từ hrm/src

# 2. khôi phục vào database đích (ghi đè)
docker cp ".\backup-hrm-<stamp>.dump" hrm-infra-postgres-1:/tmp/restore.dump
docker exec hrm-infra-postgres-1 pg_restore -U hrm -d hrm --clean --if-exists /tmp/restore.dump

# 3. bật lại API
docker compose -f docker-compose.yml start hrm.api
```

Sau khôi phục, chạy `dotnet ef migrations list` (hoặc xem `__ef_migrations_history`) để đảm bảo phiên bản schema khớp với mã nguồn đang chạy.

Nếu bản sao lưu cũ hơn migration mới nhất, cần rollback mã nguồn về phiên bản tương ứng trước khi khởi động API.

## 4. Rollback migration

EF Core không có lệnh rollback tự động an toàn. Cách làm:

1. Xác định migration đích (migration ngay trước migration có lỗi):

   ```powershell
   dotnet ef migrations list --project Platform\HRM.Platform.Persistence --startup-project Host\HRM.Api
   ```

2. Viết `Down()` của migration có lỗi đã kiểm tra. Migration sinh tự động thường có `Down()` đúng, nhưng với thay đổi dữ liệu thì không.
3. Áp dụng xuống:

   ```powershell
   dotnet ef database update <TênMigrationĐích> --project Platform\HRM.Platform.Persistence --startup-project Host\HRM.Api
   ```

4. Rollback mã nguồn về commit tương ứng, rồi build và triển khai lại API.

Note:

- Không sửa migration đã áp dụng trên môi trường dùng chung (xem [database.md](../backend/guide/database.md)). Tạo migration sửa mới.
- Thao tác này xoá cột hoặc bảng nếu `Down()` làm vậy; kiểm tra dữ liệu trước.
- Trên production, ưu tiên "roll forward": sửa bằng migration mới thay vì quay lại.

## 5. Rollback image

Image được gắn tag phiên bản (xem [deployment.md](deployment.md) mục 3).

```powershell
# chạy lại image trước đó
docker tag hrm.api:<phiên-bản-trước> hrm.api:dev
docker compose -f docker-compose.yml up -d --no-build hrm.api
```

Trước khi rollback image, kiểm tra migration: nếu bản cũ không hiểu schema mới thì phải rollback migration trước (mục 4). Ngược lại, bản cũ có thể lỗi khi đọc cột mới.

## 6. Redis

Redis chỉ giữ dữ liệu tạm (ADR-030). Khi Redis mất dữ liệu:

- Khoá job còn hiệu lực sẽ hết hạn theo TTL; job chạy lại ở lượt tiếp theo.
- Cache đọc lại từ nguồn khi miss.

Không cần sao lưu Redis cho nghiệp vụ. Volume `hrm_redis-data` có AOF bật, chỉ để tiện debug.

## 7. Qdrant (khi bật AI)

Qdrant chỉ chứa chỉ mục từ tài liệu đã duyệt, có thể nạp lại từ nguồn. Sao lưu không bắt buộc. Nếu cần giữ collector nhanh: dùng cơ chế snapshot của Qdrant ([tài liệu Qdrant](https://qdrant.tech/documentation/concepts/snapshots/)).

Khi đổi model embedding, phải nạp lại toàn bộ collector (xem [vector-store.md](../backend/guide/vector-store.md)).

## 8. Sự cố thường gặp

| Triệu chứng | Nguyên nhân | Việc cần làm |
|---|---|---|
| API không lên sau migration | Migration lỗi giữa chừng | Đọc log; kiểm `__ef_migrations_history`; nếu bảng dở dang, khôi phục bản sao lưu (mục 3) |
| `password authentication failed` after changing the password | Old connection string | Update the secret and restart the API |
| Dữ liệu trùng sau khi retry | Command không idempotent | Ghi nhận; sửa command hoặc thêm khoá chống trùng |
| Outbox có bản ghi `DEAD` | Handler lỗi vĩnh viễn | Xử lý dữ liệu nguồn; chuyển lại `PENDING` sau khi kiểm tra |

## 9. Ghi nhận sau sự cố

Ghi lại: thời điểm, triệu chứng, nguyên nhân, việc đã làm, thời gian khôi phục, và việc cần sửa để không lặp lại. Lưu trong thư mục `technical-notebook/operations/` (một file cho mỗi sự cố, đặt tên theo ngày).
