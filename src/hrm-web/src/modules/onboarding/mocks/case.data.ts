import { addWorkingDays } from "@/shared/lib/dates"
import { DEMO_TODAY } from "@/config/demo-clock.config"

/** Onboarding cases per person (overview table, P-ONB-04). Sample data from the ver-2 prototype. */

export const SIDES = { hr: "HR Onboarding", ad: "HR Admin and C&B", bo: "Back-office", ql: "Manager and buddy", nv: "New employee", ld: "L&D" } as const
export type Side = keyof typeof SIDES
export type TaskState = "chua" | "danglam" | "cho" | "xong" | "na"

/** [code, party, name, deadline in working days relative to D0, required, creates a ticket] */
const T: [string, Side, string, number, boolean, boolean][] = [
  ["HR-02", "hr", "Send the welcome letter and onboarding information", -7, true, false],
  ["HR-03", "hr", "Reconfirm the start date", -3, true, false],
  ["HR-04", "hr", "Send the day-one reminder: parking, dress code, schedule", -1, true, false],
  ["HR-05", "hr", "Announce the new employee to the department", -1, true, false],
  ["HR-06", "hr", "Welcome, hand out the badge, show the seat and parking", 0, true, false],
  ["HR-08", "hr", "Guide signing of the contract, confidentiality agreement and regulations", 0, true, false],
  ["HR-09", "hr", "Take the new hire to the department, hand over to the manager", 0, true, false],
  ["HR-07", "hr", "Orientation session: company, policies, support departments", 2, true, false],
  ["HR-10", "hr", "Integration training (with L&D)", 7, true, false],
  ["HR-11", "hr", "Check for missing documents, send reminders", 7, true, false],
  ["AD-01", "ad", "Review OCR results, confirm digital documents", -2, true, false],
  ["AD-02", "ad", "Verify paper documents, return originals", 0, true, false],
  ["AD-03", "ad", "Create the employee record, assign the employee code", -3, true, false],
  ["CB-01", "ad", "Draft the probation contract", -2, true, true],
  ["CB-02", "ad", "Collect tax code, dependents, salary account", 7, true, true],
  ["CB-04", "ad", "Add to the attendance and payroll periods", 0, true, true],
  ["IT-01", "bo", "Prepare a laptop with the position’s configuration", -2, true, true],
  ["IT-02", "bo", "Create accounts, email, permission groups", -1, true, true],
  ["IT-03", "bo", "Install software, assign licenses by position", -1, false, true],
  ["IT-04", "bo", "Hand over devices, explain security rules", 0, true, true],
  ["HC-01", "bo", "Arrange a seat", -2, true, true],
  ["HC-02", "bo", "Make the employee badge and access card", -1, true, true],
  ["HC-03", "bo", "Issue the uniform in the size provided", 0, false, true],
  ["HC-04", "bo", "Register the parking pass and space", -1, false, true],
  ["AN-01", "bo", "Register building access, notify reception", -1, true, true],
  ["QL-01", "ql", "Assign a buddy", -5, true, false],
  ["QL-02", "ql", "Confirm devices, software and permissions for the position", -5, true, false],
  ["QL-03", "ql", "Create the integration plan, 30-60-90 roadmap", -1, true, false],
  ["QL-04", "ql", "Introduce the new employee to the team", 0, true, false],
  ["QL-05", "ql", "Explain department policies and ways of working", 3, true, false],
  ["QL-07", "ql", "First-week 1-1 check-in", 7, true, false],
  ["NV-01", "nv", "Consent to personal data processing", -5, true, false],
  ["NV-02", "nv", "Submit digital copies of personal documents", -3, true, false],
  ["NV-03", "nv", "Provide emergency contact, uniform size, license plate", -3, true, false],
  ["NV-05", "nv", "Sign the contract, confidentiality agreement and regulations", 0, true, false],
  ["NV-06", "nv", "Read and confirm policies and regulations", 3, true, false],
  ["NV-09", "nv", "Complete the orientation quiz", 5, true, false],
  ["LD-01", "ld", "Schedule integration training by batch", -3, true, false],
  ["LD-02", "ld", "Assign the integration course and test on the LMS", 0, true, false],
]
/** Day-one readiness conditions (BR-ONB-06). */
export const READY_CODES = ["HR-02", "HR-03", "AD-01", "AD-03", "CB-01", "IT-01", "IT-02", "HC-01", "HC-02", "AN-01", "QL-01", "QL-03", "NV-02"]

/** `required`: must be present before the case closes; `deferrable`: the new hire may submit it later. */
export type DocType = { code: string; name: string; required: boolean; deferrable: boolean }
export const DOC_TYPES: DocType[] = [
  { code: "DOC-01", name: "Citizen ID card", required: true, deferrable: false },
  { code: "DOC-02", name: "Curriculum vitae", required: true, deferrable: true },
  { code: "DOC-03", name: "Highest degree", required: true, deferrable: true },
  { code: "DOC-05", name: "Birth certificate", required: true, deferrable: true },
  { code: "DOC-06", name: "Health certificate", required: true, deferrable: true },
  { code: "DOC-07", name: "ID photo", required: true, deferrable: false },
  { code: "DOC-10", name: "Bank account", required: true, deferrable: true },
  { code: "DOC-09", name: "Personal tax code", required: false, deferrable: true },
]
export type DocState = "chua" | "nop" | "bs" | "no" | "ok" | "goc"
export type CaseState = "nhap" | "chuanbi" | "sansang" | "hoinhap" | "dong" | "huy"

export type OnbCase = {
  id: string
  processId: string
  name: string
  position: string
  dept: string
  location: string
  manager: string
  buddy: string
  contract: string
  d0: Date
  state: CaseState
  template: string
  st: Record<string, TaskState>
  docs: Record<string, DocState>
  deferredDue?: Record<string, string>
  /** System flags on submitted documents, keyed by document code. */
  docFlags?: Record<string, string>
  mail: Partial<Record<LetterKey, string>>
  cancel?: string
  /** Newest first. */
  history?: HistoryEntry[]
}
export type LetterKey = "welcome" | "firstday" | "policy"
export type HistoryEntry = { who: string; what: string; at: string }

const D = (d: number, m: number) => new Date(2026, m - 1, d)
export const CASES: OnbCase[] = [
  { id: "ONB-2611-014", processId: "PRC-2611-014", name: "Phạm Thu Trang", position: "Recruitment Specialist", dept: "Human Resources", location: "Hanoi · Building A", manager: "Lê Hồng Nhung", buddy: "Đỗ Thanh Hà", contract: "60-day probation", d0: D(18, 11), state: "chuanbi", template: "Office Division · Hanoi · v2", st: { "AD-01": "cho", "IT-01": "danglam", "IT-02": "danglam", "QL-03": "xong", "HC-02": "xong", "AN-01": "xong", "HR-05": "xong", "HC-04": "na", "IT-03": "na" }, docs: { "DOC-01": "nop", "DOC-02": "nop", "DOC-03": "nop", "DOC-05": "no", "DOC-06": "ok", "DOC-07": "ok", "DOC-10": "nop", "DOC-09": "nop" }, deferredDue: { "DOC-05": "18/12/2026" }, docFlags: { "DOC-01": "1 field below the confidence threshold", "DOC-03": "Date of birth does not match the citizen ID card" }, mail: { welcome: "09/11/2026 09:02" }, history: [
    { who: "System", what: "reminded IT · Phạm Minh Khoa: IT-01 is 1 day overdue", at: "17/11/2026 08:00" },
    { who: "Building A reception", what: "completed AN-01 building access registration", at: "16/11/2026 16:20" },
    { who: "Phạm Thu Trang", what: "submitted 6 documents in the new hire portal; AI added 2 flags", at: "13/11/2026 21:14" },
    { who: "Lê Hồng Nhung", what: "assigned buddy Đỗ Thanh Hà (QL-01)", at: "11/11/2026 10:05" },
    { who: "Mai Phương", what: "sent the welcome letter (HR-02)", at: "09/11/2026 09:02" },
    { who: "Mai Phương", what: "finalized the case from template Office Division · Hanoi · v2; issued 12 tickets", at: "06/11/2026 15:30" },
  ] },
  { id: "ONB-2611-015", processId: "PRC-2611-015", name: "Đặng Quốc Huy", position: "Tax Accountant", dept: "Accounting", location: "Ho Chi Minh City · Saigon Building", manager: "Võ Thị Hạnh", buddy: "Phan Minh Tâm", contract: "60-day probation", d0: D(18, 11), state: "sansang", template: "Office Division · Ho Chi Minh City · v2", st: {}, docs: { "DOC-01": "ok", "DOC-02": "ok", "DOC-03": "ok", "DOC-05": "ok", "DOC-06": "ok", "DOC-07": "ok", "DOC-10": "ok", "DOC-09": "ok" }, mail: { welcome: "09/11/2026 08:55", firstday: "17/11/2026 08:30" } },
  { id: "ONB-2611-011", processId: "PRC-2612-001", name: "Nguyễn Hoàng Nam", position: "Software Engineer", dept: "Software Development", location: "Hanoi · Building A", manager: "Trần Thị Bình", buddy: "Lê Minh Châu", contract: "60-day probation", d0: D(1, 12), state: "chuanbi", template: "Technology Division · Hanoi · v3", st: { "QL-01": "xong", "QL-02": "xong", "NV-01": "xong", "NV-02": "xong", "NV-03": "xong", "AD-01": "cho", "IT-01": "chua", "IT-02": "danglam", "CB-01": "danglam" }, docs: { "DOC-01": "ok", "DOC-02": "ok", "DOC-03": "nop", "DOC-05": "chua", "DOC-06": "no", "DOC-07": "ok", "DOC-10": "ok", "DOC-09": "chua" }, deferredDue: { "DOC-06": "31/12/2026" }, mail: {} },
  { id: "ONB-2611-009", processId: "PRC-2611-009", name: "Trương Gia Bảo", position: "UI Design", dept: "Software Development", location: "Hanoi · Building A", manager: "Trần Thị Bình", buddy: "Hoàng Thu Hà", contract: "60-day probation", d0: D(17, 11), state: "hoinhap", template: "Technology Division · Hanoi · v3", st: {}, docs: { "DOC-01": "goc", "DOC-02": "goc", "DOC-03": "goc", "DOC-05": "ok", "DOC-06": "ok", "DOC-07": "ok", "DOC-10": "ok", "DOC-09": "ok" }, mail: { welcome: "06/11/2026 09:10", firstday: "16/11/2026 08:30" } },
  { id: "ONB-2610-031", processId: "PRC-2610-031", name: "Lý Minh Khang", position: "Operations Staff", dept: "Infrastructure", location: "Hai Phong · Factory", manager: "Ngô Đức Hùng", buddy: "Đinh Quang Vinh", contract: "30-day probation", d0: D(3, 11), state: "hoinhap", template: "Operations · Hai Phong · v1", st: { "HR-11": "danglam" }, docs: { "DOC-01": "goc", "DOC-02": "goc", "DOC-03": "no", "DOC-05": "goc", "DOC-06": "ok", "DOC-07": "ok", "DOC-10": "ok", "DOC-09": "ok" }, deferredDue: { "DOC-03": "03/12/2026" }, mail: { welcome: "27/10/2026 09:00", firstday: "02/11/2026 08:30" } },
  { id: "ONB-2611-017", processId: "PRC-2612-001", name: "Hồ Ngọc Ánh", position: "Test Engineer", dept: "Quality Assurance", location: "Hanoi · Building A", manager: "Trần Thị Bình", buddy: "", contract: "60-day probation", d0: D(8, 12), state: "nhap", template: "Technology Division · Hanoi · v3", st: {}, docs: {}, mail: {} },
  { id: "ONB-2611-012", processId: "", name: "Vũ Đức Tài", position: "Data Specialist", dept: "Software Development", location: "Hanoi · Building A", manager: "Trần Thị Bình", buddy: "", contract: "60-day probation", d0: D(24, 11), state: "huy", template: "Technology Division · Hanoi · v3", st: {}, docs: {}, mail: {}, cancel: "The candidate declined the job on 13/11/2026" },
]

const OWNER: Record<string, (c: OnbCase) => string> = {
  IT: () => "IT · Phạm Minh Khoa",
  HC: () => "Administration · Nguyễn Thị Hoa",
  AN: () => "Building A reception",
  CB: () => "C&B · Lê Thanh Mai",
  AD: () => "HR Admin · Đoàn Thu Hương",
  HR: () => "HR · Mai Phương",
  QL: (c) => c.manager,
  NV: (c) => c.name,
  LD: () => "L&D · Trần Quốc Việt",
}

export type CaseTask = { code: string; side: Side; name: string; required: boolean; ticket: boolean; ticketId: string; offset: number; due: Date; state: TaskState; owner: string; late: boolean }

function defaultState(c: OnbCase, offset: number, due: Date): TaskState {
  if (c.state === "nhap" || c.state === "huy") return "chua"
  if (c.state === "hoinhap" || c.state === "dong") return due <= DEMO_TODAY ? "xong" : "chua"
  if (c.state === "sansang") return offset <= -1 ? "xong" : "chua"
  return due < DEMO_TODAY ? "xong" : "chua"
}

export function caseTasks(c: OnbCase): CaseTask[] {
  return T.map(([code, side, name, offset, required, ticket]) => {
    const due = addWorkingDays(c.d0, offset)
    const state = c.st[code] ?? defaultState(c, offset, due)
    return { code, side, name, required, ticket, ticketId: ticket ? `TH-${c.id.slice(4, 8)}-${code}` : "", offset, due, state, owner: OWNER[code.split("-")[0]](c), late: !["xong", "na"].includes(state) && due < DEMO_TODAY && c.state !== "huy" }
  })
}

export function caseStats(c: OnbCase) {
  const ts = caseTasks(c)
  const req = ts.filter((t) => t.required && t.state !== "na")
  const done = req.filter((t) => t.state === "xong").length
  const missing = ts.filter((t) => READY_CODES.includes(t.code) && t.state !== "xong" && t.state !== "na")
  const readiness = READY_CODES.flatMap((code) => ts.filter((t) => t.code === code))
  return { tasks: ts, readiness, pct: req.length ? Math.round((done / req.length) * 100) : 0, done, total: req.length, late: ts.filter((t) => t.late).length, missing, ready: missing.length === 0 }
}
