import type { RouteObject } from "react-router-dom"

/* Loaded up front so the sidebar badge for document review is right on every page. */
import "@/modules/onboarding/services/case.store"

/** Onboarding module routes. Each page is lazy loaded (code splitting per screen). */
export const onboardingRoutes: RouteObject[] = [
  { path: "onboarding", lazy: async () => ({ Component: (await import("./features/dashboard/presentation/onboarding-dashboard-page")).OnboardingDashboardPage }) },
  { path: "onboarding/cases/:caseId", lazy: async () => ({ Component: (await import("./features/cases/presentation/case-detail-page")).CaseDetailPage }) },
  { path: "onboarding/processes", lazy: async () => ({ Component: (await import("./features/processes/presentation/process-list-page")).ProcessListPage }) },
  { path: "onboarding/processes/:processId", lazy: async () => ({ Component: (await import("./features/processes/presentation/process-editor-page")).OnbProcessEditorPage }) },
  { path: "onboarding/review", lazy: async () => ({ Component: (await import("./features/document-review/presentation/document-review-page")).DocumentReviewPage }) },
  { path: "onboarding/sessions", lazy: async () => ({ Component: (await import("./features/sessions/presentation/sessions-page")).SessionsPage }) },
  { path: "onboarding/templates", lazy: async () => ({ Component: (await import("./features/templates/presentation/templates-page")).TemplatesPage }) },
  { path: "onboarding/track/:caseId", lazy: async () => ({ Component: (await import("./features/tracker/presentation/onb-tracker-page")).OnbTrackerPage }) },
  { path: "portal", lazy: async () => ({ Component: (await import("./features/new-hire-portal/presentation/new-hire-portal-page")).NewHirePortalPage }) },
]
