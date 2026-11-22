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

var builder = WebApplication.CreateBuilder(args);

// Aspire: OpenTelemetry (log, metric, trace → Aspire dashboard và/hoặc OTel Collector → LGTM), health check, resilience.
builder.AddServiceDefaults();

// PostgreSQL ("hrm") và Redis ("redis": IConnectionMultiplexer + IDistributedCache) khớp AppHost và docker-compose.
builder.AddNpgsqlDataSource("hrm");
builder.AddRedisDistributedCache("redis");

builder.Services.AddOpenApi();

// Hạ tầng dùng chung, rồi từng module tự đăng ký service của mình.
builder.Services.AddPlatform(builder.Configuration);
builder.Services
    .AddIdentityAccessModule()
    .AddOrganizationModule()
    .AddAssetsModule()
    .AddTicketManagementModule()
    .AddOnboardingModule()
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

// Sprint 1: AddAuthentication().AddJwtBearer(...) (ADR-016), AddAuthorization(), ProblemDetails,
// AddHostedService<OutboxDispatcher>() và các job nhắc việc (ADR-015).

var app = builder.Build();

app.MapDefaultEndpoints();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// SPA React build ra wwwroot (Dockerfile stage "web").
app.UseDefaultFiles();
app.UseStaticFiles();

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

// Route phía client (React Router) trả về index.html.
app.MapFallbackToFile("index.html");

app.Run();

/// <summary>Cho WebApplicationFactory trong HRM.IntegrationTests.</summary>
public partial class Program;
