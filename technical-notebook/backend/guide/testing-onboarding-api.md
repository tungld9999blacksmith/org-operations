# Test the Onboarding API by hand over HTTP

This document replaces the article "test a module through Swagger with a mocked EV system" of EV Care. HRM has no Swagger UI, no vehicle maker mocks, and no Firebase Emulator. Tests use real HTTP with simulated headers that act as a user (ADR-016 is not finished, see [security-pii.md](security-pii.md) section 6).

Purpose: check the end-to-end business flow on the running API with a real database. This is a manual test that complements [testing.md](testing.md) (unit) and `IntegrationTests` when it exists.

## 1. Preparation

1. The infrastructure is running ([RUN_LOCAL_DEBUG_INFRA.md](../../RUN_LOCAL_DEBUG_INFRA.md)).
2. The API is running, in one of three ways:
   - Visual Studio 2026, profile `http-infra`, port 5145;
   - `dotnet run --project Host\HRM.Api --launch-profile http-infra`;
   - container: `docker compose up -d` in `hrm/src`, port 5145.
3. Check:

   ```powershell
   curl http://localhost:5145/health        # 200
   ```

   If `503`, PostgreSQL or Redis is not ready.

## 2. Act as a user

In `Development`, three headers determine the caller:

| Header | Example value | Meaning |
|---|---|---|
| `X-Dev-User-Id` | `1` | User id, positive number. Missing or invalid → `401` |
| `X-Dev-Roles` | `ONB_HR` | `ONB_HR`: read and write. `ONB_HR_ADMIN`: read only |
| `Content-Type` | `application/json; charset=utf-8` | Required when there is a body; `charset` keeps Vietnamese text intact |

Permission table:

| Action | `ONB_HR` | `ONB_HR_ADMIN` | No headers |
|---|---|---|---|
| Read (GET) | 200 | 200 | 401 |
| Write (POST, PATCH, PUT, DELETE) | 2xx | 403 `ACCESS_DENIED` | 401 |

## 3. Send requests on Windows

PowerShell 5.1 and 7 both work. Text with diacritics must be sent as UTF-8 bytes, otherwise the marks are corrupted:

```powershell
$base = "http://localhost:5145/api/v1/onboarding"
$hr   = @{ "X-Dev-User-Id" = "1"; "X-Dev-Roles" = "ONB_HR" }

function Send-Json($method, $url, $body) {
    $json  = $body | ConvertTo-Json -Depth 6
    $bytes = [System.Text.Encoding]::UTF8.GetBytes($json)
    Invoke-RestMethod -Method $method -Uri $url -Headers $hr `
        -ContentType "application/json; charset=utf-8" -Body $bytes
}
```

Try an error call (use `Invoke-WebRequest` to see the status code):

```powershell
try { Invoke-RestMethod -Uri "$base/processes" -Headers @{} } catch { $_.Exception.Response.StatusCode.value__ }   # 401
```

With curl in Git Bash, use a JSON file to keep UTF-8:

```bash
curl -s -w "\n[%{http_code}]\n" -X POST "$BASE/processes" \
  -H "X-Dev-User-Id: 1" -H "X-Dev-Roles: ONB_HR" \
  -H "Content-Type: application/json; charset=utf-8" \
  --data-binary @create-process.json
```

## 4. Test flow

Each step states the expected status code. A step that does not match is a bug to report.

### 4.1 Create and read a process

| # | Action | Expected |
|---|---|---|
| 1 | `POST /processes` with `type=BATCH`, `startDate` after today, one new hire with complete information | `201`, `status = DRAFT`, `code` in the form `PRC-yymm-nnn` |
| 2 | `GET /processes?page=1&pageSize=5` | `200`, has `items` and `meta` |
| 3 | `GET /processes/{id}` | `200`, `people` has one element |
| 4 | `PATCH /processes/{id}` with `version` old (for example 999) | `409 BUSINESS_CONFLICT` |
| 5 | `PATCH /processes/{id}` with `version` correct | `200`, `version` increases |

Sample body for step 1:

```json
{
  "type": "BATCH",
  "name": "Batch 01/12/2026 · Technology Division",
  "startDate": "2026-12-01",
  "people": [
    { "fullName": "Nguyễn Hoàng Nam", "email": "nam.nguyen@example.vn", "jobTitle": "Software engineer", "departmentId": 31, "source": "MANUAL" }
  ]
}
```

### 4.2 New hires and steps

| # | Action | Expected |
|---|---|---|
| 6 | `POST /processes/{id}/people` with the second person | `200`, `added` has one element |
| 7 | `POST /processes/{id}/people` with the same email as the first person | `400 VALIDATION_FAILED`, `errors` for `people[0].email` |
| 8 | `POST /processes/{id}/steps` without `location` | `201`, `location = null` |
| 9 | `POST /processes/{id}/steps` with `startTime = "11am"` | `400`, message `StartTime must use the HH:mm format, for example 11:30.` |
| 10 | `PUT /processes/{id}/steps/999999` | `404 RESOURCE_NOT_FOUND` |
| 11 | `PUT /processes/{id}/steps/{stepId}` with `location` | `200`, `location` has a value |

Step body:

```json
{
  "title": "Receive laptop, first password change",
  "phase": "DAY1",
  "dayOffset": 0,
  "startTime": "11:00",
  "endTime": "11:30",
  "location": "5th floor · IT desk"
}
```

### 4.3 Values per person and prep tasks

| # | Action | Expected |
|---|---|---|
| 12 | `PUT /processes/{id}/steps/{stepId}/variants` with `kind = DEVICE` | `200`, `hasVariants = true` |
| 13 | `POST /processes/{id}/prep-tasks` with `dueOffset = -1` | `201`, has `dueAt` and `timeStatus` |
| 14 | `PATCH /prep-tasks/{id}` with `notApplicableReason = ""` | `400`, `errors.notApplicableReason` |
| 15 | `PATCH /prep-tasks/{id}` with `notApplicableReason = "Uses a loaner laptop"` | `200`, `done = true` |

### 4.4 Publish (BR-ONB-16, BR-ONB-01)

| # | Action | Expected |
|---|---|---|
| 16 | `POST /processes/{id}/publish` when a step has no location | `422 PUBLISH_VALIDATION_FAILED`, `violations[]` has `rule = BR-ONB-16` |
| 17 | Edit the steps so that they all have a location, then publish | `200`, `status = RUNNING` |
| 18 | Publish again | `409 BUSINESS_CONFLICT` |
| 19 | `POST /processes/{id}/start-date` with a new date | `200`, the `dueAt` move with it |
| 20 | Create a second process with the same email, add a step with a location, publish | `409 CASE_ALREADY_OPEN`, `errors.email` |

### 4.5 Permissions and rules after publishing

| # | Action | Expected |
|---|---|---|
| 21 | `GET /processes/{id}` with `ONB_HR_ADMIN` | `200` |
| 22 | `POST /processes` with `ONB_HR_ADMIN` | `403 ACCESS_DENIED` |
| 23 | `POST /processes/{id}/people/{personId}/remove` after publishing | `409` (removal after publishing is not supported yet, BR-ONB-12) |
| 24 | `GET /processes` without headers | `401` |

On 2026-11-23, steps 1–6 and 8–24 ran on real infrastructure and matched. Step 7 (duplicate email when adding a new hire) has not run on real infrastructure; step 24 (no headers) was checked separately and returned `401`.

## 5. Check the database

After each flow, check the real data:

```powershell
docker exec hrm-infra-postgres-1 psql -U hrm -d hrm -c "select id, code, status, start_date from hrm.onb_process order by id;"
docker exec hrm-infra-postgres-1 psql -U hrm -d hrm -c "select process_id, status from hrm.onb_case;"
```

Statuses in the DB use C# names (`Running`, `Preparing`), not `RUNNING`. See [database.md](database.md).

## 6. When results do not match

| Symptom | Common cause | How to fix |
|---|---|---|
| `401` even with headers | Missing `X-Dev-User-Id`, or not in Development | Check `ASPNETCORE_ENVIRONMENT`, `Authentication:DevHeader:Enabled` |
| `400` with garbled Vietnamese | Sent without `charset=utf-8` | Use `--data-binary @file` or `[Encoding]::UTF8.GetBytes` |
| `500` | PostgreSQL stopped or migration not applied | See the API log; check `docker compose -f docker-compose.infra.yml ps` |
| `409` at step 4 | stale `version` | Reload the process and get the new `version` |
| Step 20 does not return `409` | The first process is not published, or the email differs | Check that step 17 returned `RUNNING` and the emails are the same |

## 7. Record the results

When the test is done, write in a file in the backend guide folder or in the session notes: date, commit, which step failed, and the `traceId` (if any). `traceId` is used to find the trace in Grafana ([observability](../../observability/observability-usage.md)).
