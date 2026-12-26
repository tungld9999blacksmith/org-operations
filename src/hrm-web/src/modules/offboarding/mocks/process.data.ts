import type { LibraryItem, Member, Outcome, Person, PrepTask, Process, Step, VariantDef } from "@/shared/process-engine/types"
import { addWorkingDays, normalize } from "@/shared/lib/dates"
import { uid } from "@/shared/lib/store"

/** Sample data ported from the offboarding prototype hr.html ver-2. */

export const LEAVER = "Leaver"
export const HR_NAME = "Mai Phương"

export const DEPTS = ["Human Resources", "Accounting", "Software Development", "Infrastructure", "Quality Assurance", "Sales", "Operations"]
export const OWNER_DEPTS = ["Human Resources", "Direct manager", "IT", "Administration", "An ninh", "Accounting", "L&D", "C&B", "Legal"]

export const MEMBERS: Member[] = (
  [
    ["Mai Phương", "Human Resources", "HRBP"],
    ["Ngô Thị Lan Anh", "Human Resources", "HRBP"],
    ["Phạm Minh Khoa", "IT", "Technical Support"],
    ["Đinh Công Sơn", "IT", "Technical Support"],
    ["Vũ Thị Hằng", "IT", "System Administrator"],
    ["Nguyễn Thị Hoa", "Administration", "Administration"],
    ["Lương Văn Tú", "Administration", "Administration"],
    ["Trịnh Văn Hải", "An ninh", "Security Shift Lead"],
    ["Đỗ Thị Thanh", "Accounting", "Accounts receivable accountant"],
    ["Bùi Quang Huy", "Accounting", "Chief Accountant"],
    ["Trần Quốc Việt", "L&D", "Training Specialist"],
    ["Lê Thanh Mai", "C&B", "C&B"],
    ["Hoàng Mỹ Linh", "C&B", "C&B"],
    ["Nguyễn Hải Yến", "Legal", "Legal Specialist"],
  ] as const
).map(([name, dept, role]) => ({ name, dept, role }))

export const BUSY: Record<string, string> = {
  "Lê Thanh Mai": "On leave 11/12 – 15/12",
  "Phạm Minh Khoa": "Busy 09:00 – 11:00 · system deployment",
  "Đỗ Thị Thanh": "Busy with month-end closing on 12/12",
}

export const REASONS = [
  "Employee resignation",
  "Contract expired, not renewed",
  "Probation not passed",
  "Mutual termination",
  "Unilateral termination by the company, downsizing",
  "Retirement",
  "Transfer to another legal entity",
  "Job abandonment",
]
export const CONTRACTS = ["Indefinite-term contract", "Fixed-term contract, 12–36 months", "Contract under 12 months", "Probation"]
/** Notice period by contract type (BR-OFB-01): [number of days, "cal" calendar days | "biz" working days]. */
export const NOTICE: Record<string, [number, "cal" | "biz"]> = {
  "Indefinite-term contract": [45, "cal"],
  "Fixed-term contract, 12–36 months": [30, "cal"],
  "Contract under 12 months": [3, "biz"],
  "Probation": [0, "cal"],
}
export function earliestLWD(submit: Date, contract: string): Date {
  const [n, k] = NOTICE[contract] ?? [45, "cal"]
  if (k === "biz") return addWorkingDays(submit, n)
  const r = new Date(submit)
  r.setDate(r.getDate() + n)
  return r
}

const sel = (key: string, label: string, options: string[]) => ({ key, label, kind: "select" as const, options })
const txt = (key: string, label: string) => ({ key, label, kind: "text" as const })

export const VARIANTS: Record<string, VariantDef> = {
  ho: { label: "Work handover per person", columns: [txt("recv", "Handover recipient"), txt("items", "Main items")], defaultValue: (c, p) => (c === "recv" ? p.extra?.recv || "Not assigned" : p.extra?.items || "List not created") },
  debt: { label: "Clearance per person", columns: [txt("debt", "Outstanding items recorded by departments")], defaultValue: (_c, p) => p.extra?.debt || "Not confirmed" },
  asset: {
    label: "Devices to recover per person (asset ledger)",
    columns: [txt("dev", "Device"), sel("cond", "Condition on return", ["Not checked", "Good", "Damaged, forwarded to Accounting", "Missing, forwarded to Accounting"])],
    defaultValue: (c, p) => (c === "dev" ? p.extra?.dev || (/engineer|devops/.test(normalize(p.title)) ? "Engineering laptop 32GB" : "Office laptop 16GB") : "Not checked"),
  },
  hc: { label: "Logistics recovery per person", columns: [txt("card", "Badge, parking pass"), txt("uni", "Uniform, personal locker")], defaultValue: (c, p) => (c === "card" ? p.extra?.card || "Employee badge, motorbike parking pass" : p.extra?.uni || "Uniform, personal locker") },
  acc: {
    label: "Accounts and access to lock per person",
    columns: [txt("acc", "Accounts, licenses"), sel("fwd", "Email forwarding", ["No", "30 days, requested by the manager", "60 days, requested by the manager"])],
    defaultValue: (c, p) =>
      c === "fwd"
        ? p.extra?.fwd || "No"
        : p.extra?.acc || (/Development/.test(p.dept) ? "Email, GitLab, Jira, VPN" : /Infrastructure/.test(p.dept) ? "Email, server admin rights, VPN" : /Accounting/.test(p.dept) ? "Email, MISA" : "Email, Office 365"),
  },
}

export const LIBRARY = (): LibraryItem[] => [
  { id: "d-resign", name: "Approved resignation request.pdf", type: "PDF", source: "Resignation request · approved 05/11/2026" },
  { id: "d-asset", name: "Asset ledger (extract).xlsx", type: "XLS", source: "Asset ledger" },
  { id: "d-handover", name: "Work handover minutes template.docx", type: "DOC", source: "Human Resources template" },
  { id: "d-decision", name: "Contract termination decision template.docx", type: "DOC", source: "C&B template" },
  { id: "d-exit", name: "Exit interview questions 2026.pdf", type: "PDF", source: "SharePoint · Offboarding" },
  { id: "d-policy", name: "Asset and compensation policy.pdf", type: "PDF", source: "Uploaded 10/11/2026" },
  { id: "d-folder", name: "Offboarding 2026 folder", type: "LINK", source: "SharePoint" },
]

const OUTCOME_TEMPLATES: [RegExp, [string, string][]][] = [
  [/^leaver profiles/, [["Reason for leaving, contract type and manager complete; LWD confirmed", HR_NAME]]],
  [/^legal/, [["Review the legal basis, written opinion", "Legal"]]],
  [/^announce the departure/, [["Send the announcement to the team and other parties", HR_NAME], ["Agree on the handover schedule", "Direct manager"]]],
  [/^retirement/, [["Complete the pension file", "C&B"], ["Submit personal documents", LEAVER]]],
  [/create the handover list/, [["Assign the handover recipient", "Direct manager"], ["Create the list: tasks, documents, contacts, admin rights", LEAVER]]],
  [/advances/, [["Confirm clear, or record outstanding items with documents", "Accounting"]]],
  [/training commitment/, [["Confirm whether a training commitment is in effect", "L&D"]]],
  [/^exit interview/, [["Interview and record (anonymous aggregation only)", HR_NAME], ["Attend or decline", LEAVER]]],
  [/^confirm the handover/, [["Recipient confirms each item", "Direct manager"], ["Manager confirms the handover is complete", "Direct manager"]]],
  [/^return devices/, [["Take back devices, record their condition", "IT"], ["Update the asset ledger", "IT"], ["Hand over devices, receive the minutes", LEAVER]]],
  [/^collect badge/, [["Collect employee badge and access card", "Administration"], ["Cancel the monthly parking pass", "Administration"], ["Take back uniform and personal locker", "Administration"]]],
  [/^sign the (handover )?minutes/, [["Issue the contract termination decision", "C&B"], ["Sign the handover minutes, receive the decision", LEAVER]]],
  [/^lock accounts/, [["Lock email and system accounts at the end of the LWD", "IT"], ["Revoke licenses", "IT"], ["Transfer ownership of documents and groups to the manager", "IT"]]],
  [/email forwarding|forward email/, [["Turn on time-limited forwarding, write a log", "IT"]]],
  [/new legal entity/, [["Finalize the assets and accounts to keep", HR_NAME], ["Send the case to HR of the new legal entity", HR_NAME]]],
  [/settlement/, [["Collect attendance up to the LWD, unused leave and confirmed deductions", "C&B"], ["Send to Payroll", "C&B"]]],
  [/^pay\b/, [["Pay within 14 working days (BR-OFB-10)", "C&B"], ["Return the confirmed social insurance book and original documents", "C&B"], ["Receive documents", LEAVER]]],
]

export function outcomesFor(title: string, fallbackOwner: string): Outcome[] {
  const t = normalize(title)
  const hit = OUTCOME_TEMPLATES.find(([re]) => re.test(t))
  const list = hit ? hit[1] : [[`Complete: ${title}`, fallbackOwner], ["Confirm that your part is done", LEAVER]]
  return list.map(([text, who]) => ({ id: uid("o"), text, who, done: null, acks: {} }))
}

type StepSeed = Omit<Step, "id" | "values" | "outcomes" | "end" | "deadlineOnly" | "variant" | "docs"> & { id?: string; end?: string; deadlineOnly?: boolean; variant?: string | null; docs?: string[] }
export const step = (s: StepSeed): Step => {
  const full: Step = { end: "", deadlineOnly: false, variant: null, docs: [], ...s, id: s.id ?? uid("s"), values: {}, outcomes: [] }
  full.outcomes = outcomesFor(full.kind === "people" ? "Leaver profiles" : full.title, full.owner?.person || full.owner?.dept || HR_NAME)
  return full
}
const dept = (d: string, demo: boolean, demoState: "none" | "sent", person: string) => (demo ? { mode: "dept" as const, dept: d, state: demoState } : { mode: "dept" as const, dept: d, state: "deptAssigned" as const, person })

/** Template steps by reason for leaving (tplSteps of the prototype; BR-OFB-02, 06). */
export function templateSteps(demo: boolean, reason: string): Step[] {
  const S: Step[] = [
    step({ id: uid("s-people"), kind: "people", title: "Leaver profiles", offset: -15, start: "", place: "", personAction: "", owner: null }),
    step({ title: "Announce the departure to the team and other parties", offset: -10, start: "09:00", place: "Internal email", personAction: "Agree on the handover schedule with the manager", owner: { mode: "person", dept: "Human Resources", person: HR_NAME, state: "accepted" } }),
    step({ title: "Assign recipients, create the handover list", offset: -8, start: "17:00", deadlineOnly: true, place: "In the department", personAction: "List current tasks, documents, contacts, shared passwords and admin rights", owner: dept("Direct manager", demo, "sent", "Direct manager"), docs: ["d-handover"], variant: "ho" }),
    step({ title: "Clearance: advances, debts", offset: -3, start: "17:00", deadlineOnly: true, place: "Accounting, floor 4, Building A", personAction: "Repay the advance or submit missing documents", owner: dept("Accounting", demo, "none", "Đỗ Thị Thanh"), variant: "debt" }),
    step({ title: "Clearance: training commitments", offset: -3, start: "17:00", deadlineOnly: true, place: "L&D", personAction: "Nothing to do if you have no training commitment", owner: dept("L&D", demo, "none", "Trần Quốc Việt") }),
    step({ title: "Exit interview", offset: -2, start: "14:00", end: "14:45", place: "Lan Room, floor 3, Building A", personAction: "Join the conversation; you can decline without affecting your offboarding", owner: { mode: "person", dept: "Human Resources", person: HR_NAME, state: "accepted" }, docs: ["d-exit"] }),
    step({ title: "Confirm the handover is complete", offset: -1, start: "17:00", deadlineOnly: true, place: "In the department", personAction: "Review each item with the recipient", owner: dept("Direct manager", demo, "sent", "Direct manager"), docs: ["d-handover"], variant: "ho" }),
    step({ title: "Return devices", offset: 0, start: "10:00", end: "10:30", place: "IT Department, floor 5, Building A", personAction: "Back up personal data, bring the devices and charger", owner: dept("IT", demo, "none", "Đinh Công Sơn"), docs: ["d-asset"], variant: "asset" }),
    step({ title: "Collect badge, parking pass, uniform and personal locker", offset: 0, start: "11:00", end: "11:30", place: "Administration, floor 1, Building A", personAction: "Clear the personal locker, bring the badge and parking pass", owner: dept("Administration", demo, "sent", "Nguyễn Thị Hoa"), variant: "hc" }),
    step({
      title: "Sign the handover minutes, receive the termination decision",
      offset: 0,
      start: "15:00",
      end: "15:30",
      place: "Human Resources, floor 4, Building A",
      personAction: "Read and sign; receive a copy of the decision",
      owner: demo ? { mode: "person", dept: "C&B", person: "Lê Thanh Mai", state: "declined", reason: "On leave 11/12 – 15/12" } : { mode: "person", dept: "C&B", person: "Hoàng Mỹ Linh", state: "accepted" },
      docs: ["d-decision"],
    }),
    step({ title: "Lock accounts and email, revoke licenses", offset: 0, start: "17:30", deadlineOnly: true, place: "IT systems", personAction: "Move personal files out before 17:00", owner: { mode: "person", dept: "IT", person: "Vũ Thị Hằng", state: demo ? "pending" : "accepted" }, variant: "acc" }),
    step({ title: "Collect settlement input, finalize social insurance", offset: 5, start: "17:00", deadlineOnly: true, place: "C&B", personAction: "Review the settlement statement in the portal and report any errors", owner: dept("C&B", demo, "none", "Hoàng Mỹ Linh") }),
    step({ title: "Pay, return original documents, confirm social insurance", offset: 14, start: "17:00", deadlineOnly: true, place: "Human Resources, floor 4, Building A", personAction: "Receive the confirmed social insurance book and original documents", owner: { mode: "person", dept: "C&B", person: "Hoàng Mỹ Linh", state: demo ? "none" : "accepted" } }),
  ]
  if (reason === "Retirement")
    S.splice(2, 0, step({ title: "Retirement procedure with the social insurance agency", offset: -5, start: "17:00", deadlineOnly: true, place: "C&B", personAction: "Submit personal documents for the pension procedure", owner: { mode: "dept", dept: "C&B", state: "none" } }))
  if (reason === "Unilateral termination by the company, downsizing")
    S.splice(1, 0, step({ title: "Legal reviews the basis for termination", offset: -15, start: "17:00", deadlineOnly: true, place: "Legal", personAction: "", owner: { mode: "dept", dept: "Legal", state: "none" }, docs: ["d-decision"] }))
  if (reason === "Transfer to another legal entity")
    S.splice(S.length - 2, 0, step({ title: "Hand over to the new legal entity, keep assets as agreed", offset: 0, start: "16:00", end: "16:30", place: "Human Resources, floor 4, Building A", personAction: "Receive the onboarding schedule from the new legal entity", owner: { mode: "person", dept: "Human Resources", person: HR_NAME, state: "none" } }))
  if (reason === "Job abandonment") {
    const k = S.find((x) => /^Lock accounts/.test(x.title))!
    k.offset = -15
    k.personAction = "Revoke access as soon as job abandonment is confirmed (BR-OFB-06)"
  }
  return S
}

const PREP: [string, boolean, string, number][] = [
  ["Confirm the approved request, finalize the LWD", true, HR_NAME, -10],
  ["Extract the asset ledger: devices, badge, accounts", true, HR_NAME, -8],
  ["Draft the contract termination decision", false, "C&B", -10],
  ["Reconcile the remaining leave days", false, "C&B", -5],
  ["Ask the manager whether email forwarding is needed", true, HR_NAME, -12],
  ["Prepare the exit interview questions", false, HR_NAME, -5],
  ["Check for assets outside the asset ledger", false, "Direct manager", -3],
  ["List current tasks", false, LEAVER, -1],
]
export const prepTasks = (allDone: boolean): PrepTask[] => PREP.map(([text, done, who, offset]) => ({ id: uid("c"), text, done: allDone || done, who, offset, stepId: null, notes: [], docs: [] }))

const person = (name: string, title: string, d: string, manager: string, source: string, extra: Record<string, string>): Person => ({ id: uid("p"), name, title, dept: d, manager, source, extra })

export type OfbProcessSeed = Omit<Process, "steps" | "prep" | "library" | "exported"> & { demo?: boolean }
export const PROCESS_SEEDS: OfbProcessSeed[] = [
  {
    id: "OFB-2612-001",
    name: "Resignation · Lê Văn Đức",
    type: "single",
    reason: "Employee resignation",
    anchorDate: "2026-12-15",
    status: "draft",
    updatedAt: "17/11/2026 16:40",
    demo: true,
    people: [
      person("Lê Văn Đức", "Software Engineer", "Software Development", "Trần Thị Bình", "Resignation request", {
        reason: "Employee resignation",
        contract: "Indefinite-term contract",
        submit: "2026-10-30",
        leave: "4,5",
        dev: 'Engineering laptop 32GB (TS-0412), monitor 27" (TS-0977)',
        acc: "Email, GitLab (maintainer), Jira, VPN, CI service account",
        fwd: "30 days, requested by the manager",
        recv: "Lê Minh Châu",
        items: "3 projects, 2 repositories, CI pipeline",
        card: "Employee badge, motorbike parking pass 29B1-123.45",
        uni: "2 uniform shirts, locker no. 14",
      }),
    ],
  },
  {
    id: "OFB-2612-004",
    name: "Contract expiry 31/12/2026 · Operations Hai Phong",
    type: "multi",
    reason: "Contract expired, not renewed",
    anchorDate: "2026-12-31",
    status: "draft",
    updatedAt: "17/11/2026 11:05",
    people: [person("Lý Minh Khang", "Operations Staff", "Operations", "Ngô Đức Hùng", "Excel", { contract: "Contract under 12 months" }), person("Cao Văn Lực", "Operations Staff", "Operations", "Ngô Đức Hùng", "Excel", { contract: "Contract under 12 months" })],
  },
  { id: "OFB-2611-012", name: "Resignation · Phạm Quỳnh Anh", type: "single", reason: "Employee resignation", anchorDate: "2026-11-20", status: "running", updatedAt: "17/11/2026 08:20", people: [person("Phạm Quỳnh Anh", "Sales Specialist", "Sales", "Đặng Văn Toàn", "Resignation request", { contract: "Fixed-term contract, 12–36 months", submit: "2026-10-20" })] },
  { id: "OFB-2611-010", name: "Probation not passed · Vũ Đức Tài", type: "single", reason: "Probation not passed", anchorDate: "2026-11-19", status: "running", updatedAt: "16/11/2026 17:05", people: [person("Vũ Đức Tài", "Data Specialist", "Software Development", "Trần Thị Bình", "Proposed by the manager", { contract: "Probation" })] },
  { id: "OFB-2612-007", name: "Entity transfer · Đỗ Minh Quân", type: "single", reason: "Transfer to another legal entity", anchorDate: "2026-12-31", status: "draft", updatedAt: "15/11/2026 10:30", people: [person("Đỗ Minh Quân", "QA Lead", "Quality Assurance", "Phan Quốc Bảo", "Manual entry", { contract: "Indefinite-term contract" })] },
  { id: "OFB-2611-006", name: "Retirement · Nguyễn Văn Bình", type: "single", reason: "Retirement", anchorDate: "2026-11-13", status: "done", updatedAt: "14/11/2026 10:00", people: [person("Nguyễn Văn Bình", "Accountant", "Accounting", "Bùi Quang Huy", "Manual entry", { contract: "Indefinite-term contract" })] },
]
