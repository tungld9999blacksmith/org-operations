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

// Aspire: OpenTelemetry (logs, metrics, traces → Aspire dashboard and/or OTel Collector → LGTM), health checks, resilience.
builder.AddServiceDefaults();

// PostgreSQL ("hrm") and Redis ("redis": IConnectionMultiplexer + IDistributedCache) match AppHost and docker-compose.
builder.AddNpgsqlDataSource("hrm");
builder.AddRedisDistributedCache("redis");

builder.Services.AddOpenApi();

// Enum trong JSON theo tên API: NewHire ↔ NEW_HIRE, Batch ↔ BATCH (openapi.yaml).
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseUpper)));

// Shared infrastructure (authentication, caller, validation pipeline, Problem Details), then each module registers its own services.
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

// AI: IChatClient (M.E.AI), Semantic Kernel, ChromaDB, MCP server. Disabled when Ai:Enabled = false.
builder.AddHrmAi(
    typeof(OnboardingModule).Assembly,
    typeof(OffboardingModule).Assembly,
    typeof(TicketManagementModule).Assembly,
    typeof(AssistantModule).Assembly);

// Remaining Sprint 1 items: IdentityAccess (roles from the HRM database, ADR-016), AddHostedService<OutboxDispatcher>(), reminder job (ADR-015).

var app = builder.Build();

// The correlation id comes first, so logs and Problem Details of every request include X-Correlation-Id.
app.UseHrmCorrelation();

app.MapDefaultEndpoints();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Errors → Problem Details (errorCode, traceId).
app.UseHrmErrorHandling();

// One-off migration run used by deployments/scripts/deploy.sh: apply EF Core migrations, then exit
// without serving requests (arc42 §7.4: production migrates before starting the new version).
if (args.Contains("--migrate-only"))
{
    await app.Services.ApplyHrmMigrationsAsync();
    app.Logger.LogInformation("Migrations applied (--migrate-only); exiting.");
    return;
}

// Creates/updates the schema from EF Core migrations before accepting requests (Database:MigrateOnStartup).
if (app.Configuration.GetValue<bool>("Database:MigrateOnStartup"))
{
    await app.Services.ApplyHrmMigrationsAsync();
}

app.UseHttpsRedirection();

// Static file serving is needed only when wwwroot exists (local runs have no SPA in the API image).
app.UseDefaultFiles();
app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

// All API routes are under /api/v1; each module maps its own routes.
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
// Teams Bot Service calls /api/messages (outside /api/v1) — mapped in TeamsIntegration when Teams:Enabled is on.

// AI protocols: MCP (/mcp) when Ai:Mcp:Enabled; A2A when the agent is enabled.
app.MapHrmAi();

// Client-side routes (React Router) return index.html when the SPA is in wwwroot (usually absent in local runs).
if (app.Environment.WebRootFileProvider.GetFileInfo("index.html").Exists)
{
    app.MapFallbackToFile("index.html");
}

app.Run();

/// <summary>Cho WebApplicationFactory trong HRM.IntegrationTests.</summary>
public partial class Program;
