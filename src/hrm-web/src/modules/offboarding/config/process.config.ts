import type { ProcessConfig } from "@/shared/process-engine/config"
import { lateSteps, stepDate, stepTime } from "@/shared/process-engine/engine"
import { BUSY, CONTRACTS, earliestLWD, HR_NAME, LEAVER, MEMBERS, NOTICE, OWNER_DEPTS, REASONS, VARIANTS } from "@/modules/offboarding/mocks/process.data"
import { INTAKE_SAMPLES, PEOPLE_DEPTS } from "@/modules/offboarding/mocks/intake.data"
import { OFB_CLOCK } from "@/config/demo-clock.config"
import { fmtDate, fromIso, normalize, WEEKDAY_SHORT } from "@/shared/lib/dates"
import { TIME_STATUS_LABEL } from "@/shared/lib/time-status"

/** Process engine configuration for Offboarding (LWD anchor, ADR-009). */
export const offboardingConfig: ProcessConfig = {
  module: "offboarding",
  anchorLabel: "Last working day (LWD)",
  anchorShort: "LWD",
  peopleLabel: LEAVER,
  personNoun: "leavers",
  hrName: HR_NAME,
  clock: OFB_CLOCK,
  members: MEMBERS,
  ownerDepts: OWNER_DEPTS,
  busy: BUSY,
  variants: VARIANTS,
  ticketTemplates: [
    { key: "thuhoi", label: "Recover devices and assets", body: () => "Please take back the devices and assets of the leavers below according to the asset ledger, record their condition on receipt and update the ledger. If anything is missing or damaged, record it and forward it to Accounting; the system does not calculate compensation." },
    { key: "khoa", label: "Lock accounts, access", body: () => "Please lock the email and system accounts and revoke the licenses of the leavers below no later than the end of the LWD (BR-OFB-06). Transfer ownership of documents and groups to the direct manager." },
    { key: "clear", label: "Confirm debts (clearance)", body: () => 'Please confirm "no outstanding debt", or record the outstanding item with evidence, for the leavers below. An overdue request without a reply is escalated; it is not treated as clear by default (BR-OFB-08).' },
    { key: "chung", label: "General request", body: (t) => `Please help carry out "${t}" for the leavers below.` },
  ],
  dayOptions: [-15, -10, -8, -5, -3, -2, -1, 0, 1, 3, 5, 10, 14],
  groupOf: (s, anchor) => (s.kind === "people" ? "Getting started" : s.offset < 0 ? "Before the last day" : s.offset === 0 ? `LWD · ${WEEKDAY_SHORT[anchor.getDay()]} ${fmtDate(anchor)}` : "After the last day"),
  listPath: "/offboarding",
  peopleDepts: PEOPLE_DEPTS,
  intakeSources: [
    { kind: "system", label: "Import from approved resignation requests" },
    { kind: "excel", label: "Upload Excel, CSV" },
    { kind: "ocr", label: "Scan PDF, image (OCR)" },
    { kind: "paste", label: "Paste text" },
  ],
  intakeSamples: INTAKE_SAMPLES,
  assistantSuggestions: ["Check conflicts", "Summarize the plan", "Which steps are overdue?"],
  peopleStepTitle: "Leaver profiles",
  personFields: [
    { key: "reason", label: "Reason for leaving", options: REASONS },
    { key: "contract", label: "Contract type", options: CONTRACTS },
    { key: "submit", label: "Request date (yyyy-mm-dd)" },
    { key: "recv", label: "Handover recipient" },
  ],
  personSummary: (x, p) => {
    const rs = x.extra?.reason || p.reason || REASONS[0]
    if (rs !== "Employee resignation") return `Reason "${rs}": the employee notice period does not apply.${rs === "Job abandonment" ? " Revoke access immediately (BR-OFB-06)." : ""}`
    const ct = x.extra?.contract || CONTRACTS[0]
    const sub = x.extra?.submit ? fromIso(x.extra.submit) : new Date(2026, 10, 14)
    const e = earliestLWD(sub, ct)
    const lwd = fromIso(p.anchorDate)
    const [n, k] = NOTICE[ct]
    return `Notice of ${n} ${k === "biz" ? "working days" : "days"} under ${ct} (BR-OFB-01). Request sent ${fmtDate(sub)}, earliest LWD ${fmtDate(e)}. ${lwd < e ? `LWD ${fmtDate(lwd)} is earlier than allowed; both sides must agree and record it.` : `LWD ${fmtDate(lwd)} is valid.`}`
  },
  extraPublishChecks: (p) => {
    const k = p.steps.find((s) => /^Lock accounts/.test(s.title))
    return k ? [] : ["The account lock step is missing (BR-OFB-06)."]
  },
  assistant: (p, q) => {
    const t = normalize(q)
    if (/conflict|check/.test(t)) {
      const issues = [
        ...p.steps.filter((s) => s.owner?.state === "declined").map((s) => `• "${s.title}": ${s.owner!.person} declined (${s.owner!.reason}).`),
        ...p.steps.filter((s) => s.owner?.state === "none").map((s) => `• "${s.title}": ticket not sent yet.`),
        ...p.steps.filter((s) => s.owner?.person && BUSY[s.owner.person]).map((s) => `• "${s.title}": ${s.owner!.person} — ${BUSY[s.owner!.person!]}.`),
      ]
      return { text: issues.join("\n") || "No conflicts found. Every step has a person in charge.", source: "Step timeline, availability entered in HRM" }
    }
    if (/overdue|\blate\b|delay/.test(t)) {
      const late = lateSteps(p, offboardingConfig)
      return { text: late.length ? late.map((s) => `• ${s.title} · ${TIME_STATUS_LABEL[stepTime(p, s, offboardingConfig).status]} · ${fmtDate(stepDate(p, s))}`).join("\n") : "No steps are overdue.", source: "Deadlines and time status calculated by the system" }
    }
    if (/summar|plan/.test(t))
      return {
        text: `${p.name}: LWD ${fmtDate(fromIso(p.anchorDate))} · ${p.people.length} people: ${p.people.map((x) => x.name).join(", ")}.\nLWD:\n${p.steps.filter((s) => s.offset === 0).map((s) => `• ${s.start} ${s.title}`).join("\n")}`,
        source: "Step timeline",
      }
    return { text: 'I cannot handle this request in the prototype yet. Try: "check conflicts", "which steps are overdue", "summarize the plan".' }
  },
}
