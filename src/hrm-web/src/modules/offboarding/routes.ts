import type { RouteObject } from "react-router-dom"

/** Route module Offboarding (lazy-load). */
export const offboardingRoutes: RouteObject[] = [
  { path: "offboarding", lazy: async () => ({ Component: (await import("./features/cases/presentation/case-list-page")).OfbCaseListPage }) },
  { path: "offboarding/cases/:caseId", lazy: async () => ({ Component: (await import("./features/cases/presentation/case-editor-page")).OfbCaseEditorPage }) },
  { path: "offboarding/track/:caseId", lazy: async () => ({ Component: (await import("./features/tracker/presentation/ofb-tracker-page")).OfbTrackerPage }) },
  { path: "my-offboarding", lazy: async () => ({ Component: (await import("./features/leaver-portal/presentation/leaver-portal-page")).LeaverPortalPage }) },
  { path: "handover", lazy: async () => ({ Component: (await import("./features/handover/presentation/handover-page")).HandoverPage }) },
]
