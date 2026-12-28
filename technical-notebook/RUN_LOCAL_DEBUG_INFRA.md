# Run the local infrastructure (PostgreSQL, Redis, RedisInsight, Qdrant)

How to set up the infrastructure for the backend while debugging. The infrastructure runs in Docker from the file `hrm/src/docker-compose.infra.yml`; the backend runs separately (see [RUN_LOCAL_DEBUG_BACKEND_VS2026.md](RUN_LOCAL_DEBUG_BACKEND_VS2026.md)).

## 1. Components

| Service | Image | Port on the machine | Data |
|---|---|---|---|
| `postgres` | `postgres:18.7` | 127.0.0.1:5432 | volume `hrm_postgres-data` |
| `redis` | `redis:8.10.3` (AOF enabled) | 127.0.0.1:6379 | volume `hrm_redis-data` |
| `redisinsight` | `redis/redisinsight:3.8.0` | 127.0.0.1:5540 | volume `hrm_redisinsight-data` |
| `qdrant` | `qdrant/qdrant:v1.19.0` | 127.0.0.1:6333, 6334 | volume `hrm_qdrant-data` |

The file creates the network `hrm-net`. Other compose files join this network to call services by name (`postgres`, `redis`, `qdrant`).

Volumes have fixed names (`name:`), so old data from when there was only one project `hrm` is still there.

## 2. Preparation

- Docker Desktop is running: `docker info` reports no error.
- Every command runs in `hrm\src`.

```powershell
cd C:\Users\Administrator\Documents\projects\human-resource\hrm\src
```

## 3. Start the infrastructure

```powershell
docker compose -f docker-compose.infra.yml up -d
```

Check:

```powershell
docker compose -f docker-compose.infra.yml ps
docker exec hrm-infra-postgres-1 pg_isready -U hrm -d hrm
docker exec hrm-infra-redis-1 redis-cli ping
curl http://localhost:6333/readyz
```

Correct when: `postgres` and `redis` show `healthy`, `pg_isready` reports `accepting connections`, `redis-cli` returns `PONG`, Qdrant returns `200`.

Container names have the form `hrm-infra-<service>-1`. If your machine uses other names, run `docker compose -f docker-compose.infra.yml ps` to see them.

## 4. Connect from the machine

| Used for | String |
|---|---|
| Backend in VS 2026 (`http-infra`) | `Host=localhost;Port=5432;Database=hrm;Username=hrm;Password=hrm_dev_password` |
| SQL tools (DBeaver, pgAdmin, VS SQL) | Host `localhost`, port `5432`, database `hrm`, user `hrm`, password `hrm_dev_password` |
| Redis | `localhost:6379` |
| RedisInsight | Open http://localhost:5540, add a connection with host `redis`, port `6379` (the service name in the RedisInsight network) |

In RedisInsight, use host `redis` because RedisInsight runs in `hrm-net`. If you use RedisInsight installed on Windows, use `localhost`.

## 5. Change passwords

Set the variable before running compose; compose reads it when creating the containers:

```powershell
$env:POSTGRES_PASSWORD = "mat_khau_moi"
docker compose -f docker-compose.infra.yml up -d
```

Changing the PostgreSQL password after the volume has data has no effect: PostgreSQL sets the password only when the cluster is initialised. Change it in the database with `ALTER USER hrm PASSWORD '...';`, then update the connection string.

## 6. Stop

```powershell
docker compose -f docker-compose.infra.yml stop      # keep containers and data
docker compose -f docker-compose.infra.yml down      # remove containers, keep volumes
```

Delete the data too (loses the whole database, Redis, Qdrant):

```powershell
docker compose -f docker-compose.infra.yml down -v
```

## 7. Incidents

| Symptom | Cause | How to handle |
|---|---|---|
| `port is already allocated` on 5432 | PostgreSQL installed on Windows is running | Stop the `postgresql-x64-*` service in `services.msc`, or change the published port |
| `pg_isready` reports `no response` right after creation | PostgreSQL is still initialising | Wait 10–20 seconds and check again. See `docker logs hrm-infra-postgres-1` |
| The backend reports `password authentication failed` | The password in the connection string differs from `POSTGRES_PASSWORD` | Align the passwords, see section 5 |
| The backend reports `network hrm-net not found` | This file is not running | Run section 3 first |
| `docker compose` reports `The "xyz" variable is not set` | The password contains a `$` character | Wrap the value in single quotes when setting it in `.env` |
