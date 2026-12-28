import { createBrowserRouter, Navigate } from "react-router-dom"

import { AppShell } from "@/app/app-shell"
import { CaseDetailPage } from "@/features/onboarding/pages/case-detail-page"
import { DocumentReviewPage } from "@/features/onboarding/pages/document-review-page"
import { NewHirePortalPage } from "@/features/onboarding/pages/new-hire-portal-page"
import { OnbProcessEditorPage } from "@/features/onboarding/pages/process-editor-page"
import { OnbTrackerPage } from "@/features/onboarding/pages/onb-tracker-page"
import { OnboardingDashboardPage } from "@/features/onboarding/pages/onboarding-dashboard-page"
import { ProcessListPage } from "@/features/onboarding/pages/process-list-page"
import { SessionsPage } from "@/features/onboarding/pages/sessions-page"
import { TemplatesPage } from "@/features/onboarding/pages/templates-page"
import { TicketInboxPage } from "@/features/onboarding/pages/ticket-inbox-page"
import { HandoverPage } from "@/features/offboarding/pages/handover-page"
import { LeaverPortalPage } from "@/features/offboarding/pages/leaver-portal-page"
import { OfbCaseEditorPage } from "@/features/offboarding/pages/case-editor-page"
import { OfbCaseListPage } from "@/features/offboarding/pages/case-list-page"
import { OfbTrackerPage } from "@/features/offboarding/pages/ofb-tracker-page"

/** Page routes. Screen codes (P-ONB-xx, P-OFB-xx) follow docs/04-information-architecture.md of each module. */
export const router = createBrowserRouter([
  {
    element: <AppShell />,
    children: [
      { index: true, element: <Navigate to="/onboarding" replace /> },
      { path: "onboarding", element: <OnboardingDashboardPage /> },
      { path: "onboarding/cases/:caseId", element: <CaseDetailPage /> },
      { path: "onboarding/processes", element: <ProcessListPage /> },
      { path: "onboarding/processes/:processId", element: <OnbProcessEditorPage /> },
      { path: "onboarding/review", element: <DocumentReviewPage /> },
      { path: "onboarding/sessions", element: <SessionsPage /> },
      { path: "onboarding/templates", element: <TemplatesPage /> },
      { path: "onboarding/track/:caseId", element: <OnbTrackerPage /> },
      { path: "portal", element: <NewHirePortalPage /> },
      { path: "tickets", element: <TicketInboxPage /> },
      { path: "offboarding", element: <OfbCaseListPage /> },
      { path: "offboarding/cases/:caseId", element: <OfbCaseEditorPage /> },
      { path: "offboarding/track/:caseId", element: <OfbTrackerPage /> },
      { path: "my-offboarding", element: <LeaverPortalPage /> },
      { path: "handover", element: <HandoverPage /> },
      { path: "*", element: <Navigate to="/onboarding" replace /> },
    ],
  },
])
