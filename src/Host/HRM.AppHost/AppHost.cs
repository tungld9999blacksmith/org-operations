var builder = DistributedApplication.CreateBuilder(args);

// PostgreSQL 18.7 (do not use latest). Data is stored in a volume, with pgAdmin.
// The database name "hrm" must match AddNpgsqlDataSource("hrm") in HRM.Api.
var postgres = builder.AddPostgres("postgres")
    .WithImageTag("18.7")
    .WithDataVolume()
    .WithPgAdmin();

var hrmDb = postgres.AddDatabase("hrm");

// Redis 8.10.3 (do not use latest), with RedisInsight.
// The name "redis" must match AddRedisDistributedCache("redis") in HRM.Api.
var redis = builder.AddRedis("redis")
    .WithImageTag("8.10.3")
    .WithDataVolume()
    .WithRedisInsight();

// ChromaDB: vector store for RAG in development (ADR-019). Staging and production use Qdrant (docker-compose.yml).
var chroma = builder.AddContainer("chroma", "chromadb/chroma", "1.5.9")
    .WithHttpEndpoint(targetPort: 8000, name: "http")
    .WithVolume("hrm-chroma-data", "/data");

// hrm-api runs in Development: enables simulated authentication with X-Dev-User-Id and applies migrations automatically (appsettings.Development.json).
// /health is mapped only in Development (ServiceDefaults), so the dashboard health check uses this path.
var api = builder.AddProject<Projects.HRM_Api>("hrm-api")
    .WithReference(hrmDb)
    .WithReference(redis)
    .WithEnvironment("Ai__VectorStore__Provider", "Chroma")
    .WithEnvironment("Ai__VectorStore__Chroma__Endpoint", chroma.GetEndpoint("http"))
    .WithHttpHealthCheck("/health")
    .WaitFor(hrmDb)
    .WaitFor(redis);

// The additional observability stack (LGTM) runs with docker: `docker compose -f observability/docker-compose.yml up -d`.
// When Observability:CollectorEndpoint is set (for example http://localhost:4317), the API sends telemetry to BOTH the Aspire dashboard
// and OTel Collector → Loki / Tempo / Prometheus → Grafana (ADR-020).
var collectorEndpoint = builder.Configuration["Observability:CollectorEndpoint"];
if (!string.IsNullOrWhiteSpace(collectorEndpoint))
{
    api.WithEnvironment("OTEL_COLLECTOR_ENDPOINT", collectorEndpoint);
}

// React frontend (Vite). vite.config.ts proxies /api to hrm-api through the services__hrm-api__http__0 variable.
builder.AddViteApp("hrm-web", "../../hrm-web")
    .WithReference(api)
    .WaitFor(api);

builder.Build().Run();
