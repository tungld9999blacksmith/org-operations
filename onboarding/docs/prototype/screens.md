# Screens of the React Prototype — Onboarding

> Design status: TARGET V1 · Implementation status: PROTOTYPE ONLY (React screens in `src/hrm-web`; mock data by default. With `VITE_API_MODE=http` only the process list, process creation, process loading and templates call the API)

This file maps the routes that exist in code to the screen IDs of the information architecture. Screen purpose, hierarchy and page permissions are owned by [04-information-architecture.md](../04-information-architecture.md); roles per action by [permissions.md](../permissions.md). Screenshots are in [images/](../images/README.md).

Source: `src/hrm-web/src/modules/onboarding/routes.ts` and `src/hrm-web/src/modules/tickets/routes.ts` (read 2026-12-27). Every page is lazy-loaded.

## 1. Routes

| Route | Component (`features/…/presentation`) | Screen ID | Roles that may open it | Screenshot |
|---|---|---|---|---|
| `/onboarding` | `dashboard/onboarding-dashboard-page` → `OnboardingDashboardPage` | P-ONB-01 | `ONB_HR`; `ONB_HR_ADMIN` read only | [01-dashboard](../images/hr-onboarding/01-dashboard.png) |
| `/onboarding/processes` | `processes/process-list-page` → `ProcessListPage` | P-ONB-02, M-ONB-01 | `ONB_HR`; `ONB_HR_ADMIN` read only | [02-processes](../images/hr-onboarding/02-processes.png) |
| `/onboarding/processes/:processId` | `processes/process-editor-page` → `OnbProcessEditorPage` | P-ONB-03, D-ONB-01…03, M-ONB-02…05 | `ONB_HR` | [02b-process-editor](../images/hr-onboarding/02b-process-editor.png) |
| `/onboarding/cases/:caseId` | `cases/case-detail-page` → `CaseDetailPage` | P-ONB-04 | `ONB_HR`, `ONB_HR_ADMIN`, `LINE_MANAGER` (team, no document images), `BUDDY` (limited) | — |
| `/onboarding/review` | `document-review/document-review-page` → `DocumentReviewPage` | P-ONB-05, P-ONB-06 | `ONB_HR_ADMIN`; `ONB_HR` read only | [01-document-review](../images/hr-admin/01-document-review.png) |
| `/onboarding/sessions` | `sessions/sessions-page` → `SessionsPage` | P-ONB-07 | `ONB_HR`, L&D (`SUPPORT_STAFF`) | — |
| `/onboarding/templates` | `templates/templates-page` → `TemplatesPage` | P-ONB-08 | `ONB_HR` | — |
| `/onboarding/track/:caseId` | `tracker/onb-tracker-page` → `OnbTrackerPage` | P-ONB-11 | Every role linked to the case; `NEW_HIRE` without the internal channel | [01-tracker](../images/common/01-tracker.png) |
| `/portal` | `new-hire-portal/new-hire-portal-page` → `NewHirePortalPage` | P-ONB-12…18 (one page today) | `NEW_HIRE` (own); `ONB_HR` on behalf, logged | [01-portal](../images/new-hire/01-portal.png) |
| `/tickets` *(tickets module)* | ticket inbox | P-ONB-09, P-ONB-10 | `SUPPORT_STAFF`, `SUPPORT_LEAD`, `LINE_MANAGER` | [01-ticket-inbox](../images/back-office/01-ticket-inbox.png) |

## 2. Screens without a route yet

| Screen ID | Screen | Status |
|---|---|---|
| P-ONB-19 | Integration plan | Target only |
| P-ONB-20 | New hires of the team | Target only |

## 3. Gaps between prototype and target

- Role checks happen nowhere in the prototype: every route opens for every user. The target hides routes per [§ Page permissions](../04-information-architecture.md#page-permissions) and the API enforces them.
- The portal shows P-ONB-12…18 as one page; the target splits it (see [04-information-architecture § Current UI versus target V1](../04-information-architecture.md#current-ui-versus-target-v1)).
- Data comes from `mocks/` through in-memory stores (`services/process.store.ts`, `case.store.ts`, `review.store.ts`). Changes are lost on reload. Publishing a mock process creates one case per person in `case.store.ts`.
- Assistant answers and intake results (eHiring, Excel, OCR) are samples from `mocks/intake.data.ts` and `services/process.assistant.ts`. Uploaded files are not read. See [data-dictionary.md](data-dictionary.md).
