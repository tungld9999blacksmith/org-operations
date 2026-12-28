import type { ProcessConfig } from "@/features/process-engine/config"
import { lateSteps, stepDate, stepTime } from "@/features/process-engine/engine"
import { BUSY, HR_NAME, MEMBERS, NEW_HIRE, OWNER_DEPTS, VARIANTS } from "@/features/onboarding/data/process-data"
import { ONB_CLOCK } from "@/app/demo-clock"
import { fmtDate, normalize, WEEKDAY_SHORT } from "@/lib/dates"
import { TIME_STATUS_LABEL } from "@/lib/time-status"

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
  intakeSources: ["Import from eHiring", "Upload Excel, CSV", "Scan PDF, image (OCR)", "Paste text"],
  peopleStepTitle: "New hire profiles",
  assistant: (p, q) => {
    const t = normalize(q)
    if (/xung dot|kiem tra/.test(t)) {
      const declined = p.steps.filter((s) => s.owner?.state === "declined")
      const none = p.steps.filter((s) => s.owner?.state === "none")
      const busy = p.steps.filter((s) => s.owner?.person && BUSY[s.owner.person])
      return {
        text:
          [
            ...declined.map((s) => `• "${s.title}": ${s.owner!.person} declined (${s.owner!.reason}).`),
            ...none.map((s) => `• "${s.title}": ticket not sent yet.`),
            ...busy.map((s) => `• "${s.title}": ${s.owner!.person} — ${BUSY[s.owner!.person!]}.`),
          ].join("\n") || "No schedule conflicts and no steps without an assignee.",
        source: "Step timeline, availability entered in HRM",
      }
    }
    if (/qua han|tre|cham/.test(t)) {
      const late = lateSteps(p, onboardingConfig)
      return {
        text: late.length ? late.map((s) => `• ${s.title} · ${TIME_STATUS_LABEL[stepTime(p, s, onboardingConfig).status]} · ${fmtDate(stepDate(p, s))}`).join("\n") : "No steps are overdue.",
        source: "Deadlines and time status calculated by the system",
      }
    }
    if (/tom tat|ke hoach/.test(t))
      return {
        text: `${p.name}: ${p.people.length} new hires, ${p.steps.length - 1} steps, start date ${fmtDate(new Date(p.anchorDate))}.\n${p.steps.filter((s) => s.offset === 0).map((s) => `• ${s.start} ${s.title}`).join("\n")}`,
        source: "Step timeline",
      }
    return {
      text: "I cannot handle this request in the prototype yet. Try: \"check conflicts\", \"which steps are overdue\", \"summarize the plan\".",
    }
  },
}
