using System.Text.Json;
using System.Text.Json.Serialization;
using HRM.IdentityAccess;
using HRM.Organization;
using HRM.Assets;
using HRM.TicketManagement;
using HRM.Onboarding;
using HRM.Offboarding;
using HRM.Notifications;
using HRM.Assistant;
using HRM.ComplianceInspection;
using HRM.TeamsIntegration;
using HRM.Platform.AI;
using HRM.Platform.Infrastructure;
using HRM.Platform.Persistence;

var builder = WebApplication.CreateBuilder(args);

// Aspire: OpenTelemetry (log, metric, trace → Aspire dashboard và/hoặc OTel Collector → LGTM), health check, resilience.
builder.AddServiceDefaults();

// PostgreSQL ("hrm") và Redis ("redis": IConnectionMultiplexer + IDistributedCache) khớp AppHost và docker-compose.
builder.AddNpgsqlDataSource("hrm");
builder.AddRedisDistributedCache("redis");

builder.Services.AddOpenApi();

// Enum trong JSON theo tên API: NewHire ↔ NEW_HIRE, Batch ↔ BATCH (openapi.yaml).
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseUpper)));

// Hạ tầng dùng chung (xác thực, người gọi, pipeline validation, Problem Details), rồi từng module tự đăng ký service của mình.
builder.Services.AddPlatform(builder.Configuration, builder.Environment);
builder.Services
    .AddIdentityAccessModule()
    .AddOrganizationModule()
    .AddAssetsModule()
    .AddTicketManagementModule()
    .AddOnboardingModule(builder.Configuration)
    .AddOffboardingModule()
    .AddNotificationsModule()
    .AddAssistantModule()
    .AddComplianceInspectionModule()
    .AddTeamsIntegrationModule();

// AI: IChatClient (M.E.AI), Semantic Kernel, ChromaDB, MCP server. Tắt khi Ai:Enabled = false.
builder.AddHrmAi(
    typeof(OnboardingModule).Assembly,
    typeof(OffboardingModule).Assembly,
    typeof(TicketManagementModule).Assembly,
    typeof(AssistantModule).Assembly);

// Sprint 1 còn lại: IdentityAccess (vai trò từ CSDL HRM, ADR-016), AddHostedService<OutboxDispatcher>(), job nhắc việc (ADR-015).

var app = builder.Build();

// Mã tương quan trước hết để log và Problem Details của mọi request đều có X-Correlation-Id.
app.UseHrmCorrelation();

app.MapDefaultEndpoints();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Lỗi → Problem Details (errorCode, traceId).
app.UseHrmErrorHandling();

// Tạo/cập nhật schema theo migration EF Core trước khi nhận request (Database:MigrateOnStartup).
if (app.Configuration.GetValue<bool>("Database:MigrateOnStartup"))
{
    await app.Services.ApplyHrmMigrationsAsync();
}

app.UseHttpsRedirection();

// Phục vụ tĩnh chỉ cần khi có wwwroot (chạy cục bộ không có SPA trong image API).
app.UseDefaultFiles();
app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

// Mọi route API dưới /api/v1; mỗi module map route của mình.
var api = app.MapGroup("/api/v1");
api.MapIdentityAccessEndpoints();
api.MapOrganizationEndpoints();
api.MapAssetsEndpoints();
api.MapTicketManagementEndpoints();
api.MapOnboardingEndpoints();
api.MapOffboardingEndpoints();
api.MapNotificationsEndpoints();
api.MapAssistantEndpoints();
api.MapComplianceInspectionEndpoints();
api.MapTeamsIntegrationEndpoints();
// Teams Bot Service gọi /api/messages (ngoài /api/v1) — map trong TeamsIntegration khi bật Teams:Enabled.

// Giao thức AI: MCP (/mcp) khi Ai:Mcp:Enabled; A2A khi bật agent.
app.MapHrmAi();

// Route phía client (React Router) trả về index.html khi SPA có trong wwwroot (chạy cục bộ thường không có).
if (app.Environment.WebRootFileProvider.GetFileInfo("index.html").Exists)
{
    app.MapFallbackToFile("index.html");
}

app.Run();

/// <summary>Cho WebApplicationFactory trong HRM.IntegrationTests.</summary>
public partial class Program;
