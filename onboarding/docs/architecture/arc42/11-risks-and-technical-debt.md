# 11. Risks and Technical Debt

## 11.1 Architecture Risk

| ID | Risk | Consequence | Direction |
| -- | ---- | ----------- | --------- |
| R-01 | ~~Frontend stack and DBMS not decided~~ | — | Decided 2026-11-22: React, PostgreSQL (ADR-001, 004) |
| R-02 | Depends on the M3 ticket platform, which has no execution ticket type yet | Onboarding cannot assign work | Prioritize the execution ticket type in M3 P1 |
| R-03 | No reliable source of availability (Q-28) | The wrong person is assigned | In V1 the calendar is entered in HRM; the recipient can still decline |
| R-04 | The assistant chat contradicts BR-COM-04 (Q-27) | F-ONB-23, 25 must be dropped | Every assistant feature has an alternative with buttons and forms |
| R-05 | The place of OCR/AI processing is not decided (Q-15) | OCR cannot be deployed | The AI Gateway allows a change of provider; manual entry always works |
| R-06 | The threshold for "Due soon"and working days vs working hours are not decided | Wrong alerts, loss of trust | Configurable threshold; the proposed default is stated clearly |
| R-07 | The new hire portal is open to the Internet | Attack surface | Temporary accounts, rate limits, own data only |
| R-08 | One developer (bus factor 1) | Slow progress, knowledge lost during absence | Documents are the source of truth; ADRs record the reasons; automated tests; each sprint finishes a running vertical slice |
| R-09 | Large scope (61 + 53 operations) for the capacity of one person | V1 is late | P1 Must first; P2/P3 later; cut by [09-step-7-readiness](../../09-step-7-readiness.md) |
| R-10 | IdP not decided (ADR-016) | No sign-in in the real environment | Mock IdP in development; OIDC configuration kept separate |
| R-11 | API, background jobs, and SPA share one process (ADR-015) | Heavy jobs (OCR) slow down the API | Queue with limited parallelism; split off `hrm-worker` when needed |

## 11.2 Technical Debt

| ID | Debt | Notes |
| -- | ---- | ----- |
| TD-01 | The prototype uses a fake clock, and sample data differs between screens | For demos only |
| TD-02 | ~~Screens P-ONB-01, 04, 07, 08 still have the v1 layout~~ | Fixed in prototype ver-2 and the React version |
| TD-03 | Old documents (PRD, user stories, IA) exist in parallel with the template docs | Merge when V1 is final |
| TD-04 | `hrm-web` uses a mock store (`src/lib/store.ts`) | Replace with TanStack Query by `operationId` in each sprint |
| TD-05 | `HRM.Api/Program.cs` still has the sample endpoint `/weatherforecast` | Delete in Sprint 1 |
| TD-06 | ~~`HRM.Web` (Blazor) still in the AppHost~~ — removed 2026-11-22 (ADR-018), old code in `_to_delete/src-legacy-2026-11-22` | Closed |

## 11.3 Decision Status

| Topic | Status |
| ----- | ------ |
| Backend ASP.NET Core modular monolith | Accepted (ADR-002) |
| Frontend React | Accepted (ADR-001) |
| PostgreSQL | Accepted (ADR-004) |
| EF Core, MediatR, one container, testing | Accepted (ADR-013, 014, 015, 017) |
| IdP; AWS S3 production region | OPEN (ADR-016); ADR-008 is accepted, the region waits for Q-15 |
| Ticket through M3 | Accepted |
| Time status in the backend | Accepted; threshold OPEN |
| Assistant chat | OPEN (Q-27) |
