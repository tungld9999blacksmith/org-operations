var builder = DistributedApplication.CreateBuilder(args);

// PostgreSQL 18.7 (không dùng latest). Dữ liệu lưu volume, kèm pgAdmin để xem DB.
// Tên database "hrm" phải khớp với AddNpgsqlDataSource("hrm") bên HRM.Api.
var postgres = builder.AddPostgres("postgres")
    .WithImageTag("18.7")
    .WithDataVolume()
    .WithPgAdmin();

var hrmDb = postgres.AddDatabase("hrm");

// Redis 8.10.3 (không dùng latest). Kèm RedisInsight để xem và thao tác dữ liệu.
// Tên "redis" phải khớp với AddRedisClient("redis") bên HRM.Api.
var redis = builder.AddRedis("redis")
    .WithImageTag("8.10.3")
    .WithDataVolume()
    .WithRedisInsight();

var api = builder.AddProject<Projects.HRM_Api>("hrm-api")
    .WithReference(hrmDb)
    .WithReference(redis)
    .WaitFor(hrmDb)
    .WaitFor(redis);

builder.AddProject<Projects.HRM_Web>("hrm-web")
    .WithReference(api)
    .WaitFor(api);

builder.Build().Run();
