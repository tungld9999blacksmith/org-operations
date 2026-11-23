# Chạy hạ tầng local (PostgreSQL, Redis, RedisInsight, Qdrant)

Hướng dẫn dựng hạ tầng cho backend khi debug. Hạ tầng chạy bằng Docker từ file `hrm/src/docker-compose.infra.yml`; backend chạy riêng (xem [RUN_LOCAL_DEBUG_BACKEND_VS2026.md](RUN_LOCAL_DEBUG_BACKEND_VS2026.md)).

## 1. Thành phần

| Service | Image | Cổng trên máy | Dữ liệu |
|---|---|---|---|
| `postgres` | `postgres:18.7` | 127.0.0.1:5432 | volume `hrm_postgres-data` |
| `redis` | `redis:8.10.3` (AOF bật) | 127.0.0.1:6379 | volume `hrm_redis-data` |
| `redisinsight` | `redis/redisinsight:3.8.0` | 127.0.0.1:5540 | volume `hrm_redisinsight-data` |
| `qdrant` | `qdrant/qdrant:v1.19.0` | 127.0.0.1:6333, 6334 | volume `hrm_qdrant-data` |

File tạo network `hrm-net`. Các compose khác join vào network này để gọi service theo tên (`postgres`, `redis`, `qdrant`).

Volume có tên cố định (`name:`), nên dữ liệu cũ từ lúc chỉ có một project `hrm` vẫn còn.

## 2. Chuẩn bị

- Docker Desktop đang chạy: `docker info` không báo lỗi.
- Mọi lệnh chạy trong `hrm\src`.

```powershell
cd C:\Users\Administrator\Documents\projects\human-resource\hrm\src
```

## 3. Bật hạ tầng

```powershell
docker compose -f docker-compose.infra.yml up -d
```

Kiểm tra:

```powershell
docker compose -f docker-compose.infra.yml ps
docker exec hrm-infra-postgres-1 pg_isready -U hrm -d hrm
docker exec hrm-infra-redis-1 redis-cli ping
curl http://localhost:6333/readyz
```

Đúng khi: `postgres` và `redis` có trạng thái `healthy`, `pg_isready` báo `accepting connections`, `redis-cli` trả `PONG`, Qdrant trả `200`.

Tên container có dạng `hrm-infra-<service>-1`. Nếu máy đặt tên khác, chạy `docker compose -f docker-compose.infra.yml ps` để xem.

## 4. Kết nối từ máy

| Dùng cho | Chuỗi |
|---|---|
| Backend trong VS 2026 (`http-infra`) | `Host=localhost;Port=5432;Database=hrm;Username=hrm;Password=hrm_dev_password` |
| Công cụ SQL (DBeaver, pgAdmin, VS SQL) | Host `localhost`, port `5432`, database `hrm`, user `hrm`, mật khẩu `hrm_dev_password` |
| Redis | `localhost:6379` |
| RedisInsight | Mở http://localhost:5540, thêm connection host `redis`, port `6379` (tên service trong network của RedisInsight) |

Trong RedisInsight, dùng host `redis` vì RedisInsight chạy trong `hrm-net`. Nếu dùng RedisInsight cài trên Windows thì dùng `localhost`.

## 5. Đổi mật khẩu

Đặt biến trước khi chạy compose; compose đọc biến này khi tạo container:

```powershell
$env:POSTGRES_PASSWORD = "mat_khau_moi"
docker compose -f docker-compose.infra.yml up -d
```

Đổi mật khẩu PostgreSQL sau khi volume đã có dữ liệu không có tác dụng: PostgreSQL chỉ đặt mật khẩu khi khởi tạo cluster. Đổi trong database: `ALTER USER hrm PASSWORD '...';` rồi cập nhật chuỗi kết nối.

## 6. Dừng

```powershell
docker compose -f docker-compose.infra.yml stop      # giữ container và dữ liệu
docker compose -f docker-compose.infra.yml down      # xoá container, giữ volume
```

Xoá cả dữ liệu (mất toàn bộ database, Redis, Qdrant):

```powershell
docker compose -f docker-compose.infra.yml down -v
```

## 7. Sự cố

| Triệu chứng | Nguyên nhân | Cách xử lý |
|---|---|---|
| `port is already allocated` với 5432 | PostgreSQL cài trên Windows đang chạy | Dừng service `postgresql-x64-*` trong `services.msc`, hoặc đổi cổng publish |
| `pg_isready` báo `no response` ngay sau khi tạo | PostgreSQL còn khởi tạo | Chờ 10–20 giây, kiểm tra lại. Xem `docker logs hrm-infra-postgres-1` |
| Backend báo `password authentication failed` | Mật khẩu trong chuỗi kết nối khác `POSTGRES_PASSWORD` | Đồng bộ mật khẩu, xem mục 5 |
| Backend báo `network hrm-net not found` | Chưa chạy file này | Chạy mục 3 trước |
| `docker compose` báo `The "xyz" variable is not set` | Mật khẩu có ký tự `$` | Bọc giá trị trong nháy đơn khi đặt trong `.env` |
