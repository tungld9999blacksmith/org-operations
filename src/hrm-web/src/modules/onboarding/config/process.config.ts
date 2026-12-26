import type { ProcessConfig } from "@/shared/process-engine/config"
import { BUSY, HR_NAME, MEMBERS, NEW_HIRE, OWNER_DEPTS, VARIANTS } from "@/modules/onboarding/mocks/process.data"
import { INTAKE_SAMPLES, PEOPLE_DEPTS } from "@/modules/onboarding/mocks/intake.data"
import { onboardingAgentDraft, onboardingAssistant } from "@/modules/onboarding/services/process.assistant"
import { ONB_CLOCK } from "@/config/demo-clock.config"
import { fmtDate, WEEKDAY_SHORT } from "@/shared/lib/dates"

/** Process engine configuration for Onboarding (D0 anchor). */
export const onboardingConfig: ProcessConfig = {
  module: "onboarding",
  anchorLabel: "Start date",
  anchorShort: "D",
  peopleLabel: NEW_HIRE,
  personNoun: "new hire",
  hrName: HR_NAME,
  clock: ONB_CLOCK,
  members: MEMBERS,
  ownerDepts: OWNER_DEPTS,
  busy: BUSY,
  variants: VARIANTS,
  ticketTemplates: [
    { key: "thietbi", label: "Provide devices and accounts", body: () => "Please prepare devices and accounts for the new hires below according to each person’s configuration." },
    { key: "haucan", label: "Logistics: badge, parking pass, uniform", body: () => "Please prepare employee badges, monthly parking passes, uniforms and seats for the new hires below." },
    { key: "buoi", label: "Lead a session or activity", body: (t) => `Please take charge of "${t}" for the new hires below; prepare the content and the room before the start time.` },
    { key: "chung", label: "General request", body: (t) => `Please help carry out "${t}" for the new hires below.` },
  ],
  dayOptions: [-10, -7, -5, -3, -2, -1, 0, 1, 2, 3, 4, 5],
  groupOf: (s, anchor) =>
    s.kind === "people" ? "Getting started" : s.offset < 0 ? "Before day one" : s.offset === 0 ? `Day one · ${WEEKDAY_SHORT[anchor.getDay()]} ${fmtDate(anchor)}` : "First week",
  listPath: "/onboarding/processes",
  peopleDepts: PEOPLE_DEPTS,
  intakeSources: [
    { kind: "system", label: "Import from eHiring" },
    { kind: "excel", label: "Upload Excel, CSV" },
    { kind: "ocr", label: "Scan PDF, image (OCR)" },
    { kind: "paste", label: "Paste text" },
  ],
  intakeSamples: INTAKE_SAMPLES,
  assistantSuggestions: ["Check conflicts", "Move orientation to 09:30", "Add a step to receive the monthly parking pass", "Summarize the plan for the manager"],
  peopleStepTitle: "New hire profiles",
  personFields: [
    { key: "level", label: "Level", section: "basic", placeholder: "For example: Junior, Senior" },
    { key: "workEmail", label: "Company email", section: "contact", placeholder: "Provided by IT in the devices and accounts step" },
    { key: "contract", label: "Contract type", section: "contact", options: ["2-month probation", "1-month probation", "Permanent", "Freelancer"] },
  ],
  assistant: (p, q, ctx) => onboardingAssistant(onboardingConfig, p, q, ctx),
  agentDraft: onboardingAgentDraft,
}
