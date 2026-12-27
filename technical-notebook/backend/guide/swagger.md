# API documentation: OpenAPI, .http files, and the contract

HRM generates the OpenAPI document with `Microsoft.AspNetCore.OpenApi`. Unlike FastAPI in EV Care, **HRM does not install Swagger UI or Scalar**: the runtime only serves the JSON file. This document replaces the article "Swagger UI" of EV Care.

## 1. Documentation sources

| Source | Location | Used to |
|---|---|---|
| OpenAPI runtime | `http://localhost:5145/openapi/v1.json` (Development only) | Generate TypeScript (`tools/api_sync`), import into Postman |
| Original contract | [openapi.yaml](../../../onboarding/docs/api/openapi.yaml) | Source of truth for paths, bodies, error codes, roles |
| API description | [onboarding/docs/api/README.md](../../../onboarding/docs/api/README.md) | Error format, paging, error codes, AI policy |
| Sample request file | [HRM.Api.http](../../../src/Host/HRM.Api/HRM.Api.http) | Send quickly from Visual Studio 2026 |
| Endpoint Explorer | Visual Studio 2026 → Endpoints Explorer | Lists the running routes |

The original contract and the runtime can differ. There is no CI comparison yet; when you add an endpoint, update both.

## 2. Turn on and read OpenAPI

```powershell
# The API is running in Development
curl http://localhost:5145/openapi/v1.json -o openapi.json
```

In `Program.cs`: `if (app.Environment.IsDevelopment()) app.MapOpenApi();`. In other environments the endpoint does not exist (this is not an error).

The operation name in the JSON is the `operationId` set with `.WithName(...)`. For example `publishProcess`, `createStep`. Each endpoint has `WithTags("Processes")` for grouping.

## 3. Try calls from Visual Studio 2026

File `Host/HRM.Api/HRM.Api.http`:

```http
@HRM.Api_HostAddress = http://localhost:5145

GET {{HRM.Api_HostAddress}}/health

###

GET {{HRM.Api_HostAddress}}/openapi/v1.json
Accept: application/json
```

Add requests with the sample below. The simulated headers are required for the Onboarding endpoints:

```http
GET {{HRM.Api_HostAddress}}/api/v1/onboarding/processes?page=1&pageSize=20
X-Dev-User-Id: 1
X-Dev-Roles: ONB_HR
```

Open the file and press **Send Request** above each block. The result appears next to it.

## 4. Authentication

| Environment | How to sign in |
|---|---|
| Development | Header `X-Dev-User-Id` and `X-Dev-Roles` (xem [testing-onboarding-api.md](testing-onboarding-api.md)) |
| Staging, production | JWT from OIDC; configure `Authentication:Authority`, `Authentication:Audience` (ADR-016) |

There is no button "Authorize" like in Swagger UI. Send the token by hand in the header `Authorization: Bearer <token>`.

## 5. Error format

Every endpoint returns Problem Details (`application/problem+json`), not the envelope `{"error": {...}}` used by EV Care:

```json
{
  "type": "https://hrm.example/problems/conflict",
  "title": "The status does not allow this action",
  "status": 409,
  "detail": "The process has already been published.",
  "errorCode": "BUSINESS_CONFLICT",
  "traceId": "00-9c1d-03"
}
```

Details of the `errorCode` and the HTTP mapping are in [api.md](api.md) section "Errors".

Header `traceId` comes from `Activity.Current` when OpenTelemetry is on. Send the `traceId` to the support person to look it up in Grafana ([observability](../../observability/observability-usage.md)).

## 6. Generate TypeScript for the frontend

The frontend does not write models by hand. The tool `tools/api_sync` reads `/openapi/v1.json` and generates `hrm-web/src/shared/api/generated/api-models.ts`. The process is in [CLAUDE.md](../../../CLAUDE.md) section 12.1 and [DEV_GUIDE.md](../../DEV_GUIDE.md) section 7.

## 7. Document a new endpoint

- Put `.WithName(operationId)` matches `openapi.yaml`.
- Put `.WithTags(...)`.
- Describe the summary and responses with `.Produces<T>(...)` and `.ProducesProblem(...)` when needed. This part is still missing in the current code.
- Update `openapi.yaml` in the same change.
