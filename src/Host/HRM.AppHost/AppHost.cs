var builder = DistributedApplication.CreateBuilder(args);

// PostgreSQL 18.7 (không dùng latest). Dữ liệu lưu volume, kèm pgAdmin.
// Tên database "hrm" phải khớp với AddNpgsqlDataSource("hrm") bên HRM.Api.
var postgres = builder.AddPostgres("postgres")
    .WithImageTag("18.7")
    .WithDataVolume()
    .WithPgAdmin();

var hrmDb = postgres.AddDatabase("hrm");

// Redis 8.10.3 (không dùng latest), kèm RedisInsight.
// Tên "redis" phải khớp với AddRedisDistributedCache("redis") bên HRM.Api.
var redis = builder.AddRedis("redis")
    .WithImageTag("8.10.3")
    .WithDataVolume()
    .WithRedisInsight();

// ChromaDB: vector store cho RAG khi dev (ADR-019). Staging, production dùng Qdrant (docker-compose.yml).
var chroma = builder.AddContainer("chroma", "chromadb/chroma", "1.5.9")
    .WithHttpEndpoint(targetPort: 8000, name: "http")
    .WithVolume("hrm-chroma-data", "/data");

// hrm-api chạy Development: bật xác thực giả lập X-Dev-User-Id và tự áp migration (appsettings.Development.json).
// /health chỉ được map ở Development (ServiceDefaults), nên health check của dashboard dùng đường này.
var api = builder.AddProject<Projects.HRM_Api>("hrm-api")
    .WithReference(hrmDb)
    .WithReference(redis)
    .WithEnvironment("Ai__VectorStore__Provider", "Chroma")
    .WithEnvironment("Ai__VectorStore__Chroma__Endpoint", chroma.GetEndpoint("http"))
    .WithHttpHealthCheck("/health")
    .WaitFor(hrmDb)
    .WaitFor(redis);

// Stack quan sát bổ sung (LGTM) chạy bằng docker: `docker compose -f observability/docker-compose.yml up -d`.
// Khi đặt Observability:CollectorEndpoint (ví dụ http://localhost:4317), API gửi telemetry tới CẢ Aspire dashboard
// và OTel Collector → Loki / Tempo / Prometheus → Grafana (ADR-020).
var collectorEndpoint = builder.Configuration["Observability:CollectorEndpoint"];
if (!string.IsNullOrWhiteSpace(collectorEndpoint))
{
    api.WithEnvironment("OTEL_COLLECTOR_ENDPOINT", collectorEndpoint);
}

// Frontend React (Vite). vite.config.ts proxy /api tới hrm-api qua biến services__hrm-api__http__0.
builder.AddViteApp("hrm-web", "../../hrm-web")
    .WithReference(api)
    .WaitFor(api);

builder.Build().Run();
