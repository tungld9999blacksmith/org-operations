import type { LibraryItem, Member, Outcome, Person, PrepTask, Process, Step, VariantDef } from "@/shared/process-engine/types"
import { uid } from "@/shared/lib/store"
import { normalize } from "@/shared/lib/dates"

/** Sample data ported from the ver-2 HTML prototype (hr.html). */

export const NEW_HIRE = "New hire"
export const HR_NAME = "Mai Phương"

export const OWNER_DEPTS = ["Human Resources", "L&D", "IT", "Administration", "HR Admin", "C&B", "The new hire’s department"]

export const MEMBERS: Member[] = (
  [
    ["Mai Phương", "Human Resources", "HR Onboarding"],
    ["Ngô Thị Lan Anh", "Human Resources", "HR Onboarding"],
    ["Trần Quốc Việt", "L&D", "Training Specialist"],
    ["Nguyễn Minh Thư", "L&D", "Training Specialist"],
    ["Phạm Minh Khoa", "IT", "Technical Support"],
    ["Đinh Công Sơn", "IT", "Technical Support"],
    ["Vũ Thị Hằng", "IT", "System Administrator"],
    ["Nguyễn Thị Hoa", "Administration", "Administration"],
    ["Lương Văn Tú", "Administration", "Administration"],
    ["Đoàn Thu Hương", "HR Admin", "HR Admin"],
    ["Phan Ngọc Mai", "HR Admin", "HR Admin"],
    ["Lê Thanh Mai", "C&B", "C&B"],
    ["Hoàng Mỹ Linh", "C&B", "C&B"],
  ] as const
).map(([name, dept, role]) => ({ name, dept, role }))

export const BUSY: Record<string, string> = {
  "Lê Thanh Mai": "On leave 30/11 – 02/12",
  "Phạm Minh Khoa": "Busy 10:30 – 12:00 · deployment meeting",
  "Trần Quốc Việt": "Busy 09:00 – 10:00 · another training class",
  "Vũ Thị Hằng": "Busy all day · system maintenance",
}

export const VARIANTS: Record<string, VariantDef> = {
  it: {
    label: "Devices and accounts per person",
    columns: [
      { key: "laptop", label: "Device", kind: "select", options: ["Office laptop 16GB", "Engineering laptop 32GB", 'Design desktop 27"'] },
      { key: "soft", label: "Software, permissions", kind: "text" },
    ],
    defaultValue: (col, p) => {
      const t = normalize(p.title)
      const d = p.dept
      if (col === "laptop") return /engineer|devops|data/.test(t) ? "Engineering laptop 32GB" : /design/.test(t) ? 'Design desktop 27"' : "Office laptop 16GB"
      return /Development/.test(d) ? "GitLab, Jira, VPN" : /Infrastructure/.test(d) ? "Server admin rights (approval needed), VPN" : /Quality/.test(d) ? "Jira, TestRail" : /Accounting/.test(d) ? "MISA" : /Human Resources/.test(d) ? "eHiring, HRM" : "Office 365"
    },
  },
  hc: {
    label: "Logistics per person",
    columns: [
      { key: "veh", label: "Parking", kind: "select", options: ["Motorbike", "Car", "No parking"] },
      { key: "size", label: "Shirt size", kind: "select", options: ["S", "M", "L", "XL"] },
      { key: "seat", label: "Seat", kind: "text" },
    ],
    defaultValue: (col, p) => (col === "veh" ? p.extra?.veh ?? "Motorbike" : col === "size" ? p.extra?.size ?? "M" : p.dept ? `${p.dept.replace("Department ", "Khu ")} · floor 5` : "Not arranged"),
  },
  docs: {
    label: "Extra documents by position",
    columns: [{ key: "extra", label: "Extra documents", kind: "text" }],
    defaultValue: (_c, p) => (/Quality/.test(p.dept) ? "ISTQB certificate (if any)" : /Accounting/.test(p.dept) ? "Accounting certificate (if any)" : "—"),
  },
  dept: {
    label: "Department integration per person",
    columns: [
      { key: "dept", label: "Department", kind: "readonly" },
      { key: "mgr", label: "Manager", kind: "text" },
      { key: "buddy", label: "Buddy", kind: "text" },
      { key: "room", label: "Meeting place", kind: "text" },
    ],
    defaultValue: (col, p) =>
      col === "dept" ? p.dept || "Not selected" : col === "mgr" ? p.manager : col === "buddy" ? p.buddy ?? "" : p.dept ? `Work area ${p.dept.replace("Department ", "")}` : "",
  },
}

export const LIBRARY = (): LibraryItem[] => [
  { id: "d-slide", name: "Orientation slides 2026.pptx", type: "PPT", source: "SharePoint · Onboarding" },
  { id: "d-handbook", name: "Employee handbook v3.pdf", type: "PDF", source: "SharePoint · Onboarding" },
  { id: "d-policy", name: "Policies and regulations 2026.pdf", type: "PDF", source: "Uploaded 10/11/2026" },
  { id: "d-parking", name: "Building A parking guide.pdf", type: "PDF", source: "Administration" },
  { id: "d-map", name: "Building A floor plan.png", type: "IMG", source: "Uploaded 05/11/2026" },
  { id: "d-welcome", name: "Welcome letter template.docx", type: "DOC", source: "Human Resources template" },
  { id: "d-folder", name: "Onboarding 2026 folder", type: "LINK", source: "SharePoint" },
]

/** Default expected results by step name (OUT_T of the prototype). */
const OUTCOME_TEMPLATES: [RegExp, [string, string][]][] = [
  [/^new hire profiles/, [["Full name, job title, department and manager complete", HR_NAME]]],
  [/welcome letter/, [["Send the welcome letter to each person", HR_NAME], ["Consent to data processing in the portal", NEW_HIRE], ["Submit digital copies of documents", NEW_HIRE]]],
  [/devices and accounts/, [["Prepare laptops with each person’s configuration", "IT"], ["Create email, HRM account, VPN", "IT"], ["Check the device list against the plan", HR_NAME]]],
  [/logistics/, [["Print employee badges", "Administration"], ["Register monthly parking passes", "Administration"], ["Prepare uniforms in the right sizes", "Administration"], ["Arrange seats", "Administration"]]],
  [/welcome in the lobby/, [["Hand out employee badges", HR_NAME], ["Receive the badge and pass the access gate", NEW_HIRE]]],
  [/^orientation/, [["Run the orientation session", "Trần Quốc Việt"], ["Attend the full orientation session", NEW_HIRE]]],
  [/receive devices/, [["Hand over laptops, sign the handover minutes", "IT"], ["Receive the laptop and sign in successfully", NEW_HIRE], ["Turn on two-factor authentication", NEW_HIRE]]],
  [/documents/, [["Verify originals, return them immediately", "HR Admin"], ["Save copies to the electronic case", "HR Admin"]]],
  [/contract/, [["Sign probation contract", "C&B"], ["Sign the confidentiality agreement", NEW_HIRE]]],
  [/^department integration/, [["Meet the direct manager", "The new hire’s department"], ["Meet the buddy and receive the first-week schedule", NEW_HIRE]]],
  [/^first week/, [["Complete integration training", "L&D"], ["Submit the quiz", NEW_HIRE]]],
]

export function outcomesFor(title: string, fallbackOwner: string): Outcome[] {
  const t = normalize(title)
  const hit = OUTCOME_TEMPLATES.find(([re]) => re.test(t))
  const list = hit ? hit[1] : [[`Complete: ${title}`, fallbackOwner], ["Confirm attendance or receipt", NEW_HIRE]]
  return list.map(([text, who]) => ({ id: uid("o"), text, who, done: null, acks: {} }))
}

type StepSeed = Omit<Step, "id" | "values" | "outcomes" | "start" | "end" | "deadlineOnly" | "variant" | "docs"> & {
  id?: string
  start?: string
  end?: string
  deadlineOnly?: boolean
  variant?: string | null
  docs?: string[]
}

const step = (s: StepSeed): Step => {
  const full: Step = { start: "", end: "", deadlineOnly: false, variant: null, docs: [], ...s, id: s.id ?? uid("s"), values: {}, outcomes: [] }
  full.outcomes = outcomesFor(full.kind === "people" ? "New hire profiles" : full.title, full.owner?.person || full.owner?.dept || HR_NAME)
  return full
}

/** Template steps (tplSteps of the prototype). demo = batch 01/12 with unassigned and declined steps. */
export function templateSteps(demo: boolean): Step[] {
  return [
    step({ id: uid("s-people"), kind: "people", title: "New hire profiles", offset: -10, place: "", personAction: "", owner: null }),
    step({ title: "Send the welcome letter, invite to the new hire portal", offset: -7, start: "09:00", place: "Email and new hire portal", personAction: "Read the letter, consent to data processing, submit digital documents before D-3", owner: { mode: "person", dept: "Human Resources", person: HR_NAME, state: "accepted" }, docs: ["d-welcome"] }),
    step({ title: "Prepare devices and accounts", offset: -2, start: "17:00", deadlineOnly: true, place: "IT Department, floor 5, Building A", personAction: "Nothing to do; follow the status in the portal", owner: { mode: "dept", dept: "IT", state: demo ? "none" : "deptAssigned", person: demo ? undefined : "Phạm Minh Khoa" }, variant: "it" }),
    step({ title: "Prepare logistics: badge, parking pass, uniform, seat", offset: -2, start: "17:00", deadlineOnly: true, place: "Administration, floor 1, Building A", personAction: "Provide the license plate and shirt size in the portal", owner: { mode: "dept", dept: "Administration", state: demo ? "none" : "deptAssigned", person: demo ? undefined : "Nguyễn Thị Hoa" }, docs: ["d-parking"], variant: "hc" }),
    step({ title: "Welcome in the lobby, hand out badges", offset: 0, start: "08:30", end: "09:00", place: "Lobby, floor 1, Building A", personAction: "Arrive on time with the original citizen ID card and degrees", owner: { mode: "person", dept: "Human Resources", person: HR_NAME, state: "accepted" }, docs: ["d-map"] }),
    step({ title: "Orientation", offset: 0, start: "09:00", end: "11:00", place: "Sen Room, floor 3, Building A", personAction: "Attend orientation; the quiz opens afterwards", owner: { mode: "person", dept: "L&D", person: "Trần Quốc Việt", state: demo ? "pending" : "accepted" }, docs: ["d-slide", "d-handbook"] }),
    step({ title: "Receive devices, change the first-time password", offset: 0, start: "11:00", end: "11:30", place: "IT Department, floor 5, Building A", personAction: "Receive the laptop, sign in, turn on two-factor authentication", owner: { mode: "dept", dept: "IT", state: demo ? "sent" : "deptAssigned", person: demo ? undefined : "Đinh Công Sơn" }, variant: "it" }),
    step({ title: "Submit and verify paper and digital documents", offset: 0, start: "11:30", end: "12:00", place: "Human Resources, floor 4, Building A", personAction: "Bring originals for verification; HR returns them immediately", owner: { mode: "person", dept: "HR Admin", person: "Đoàn Thu Hương", state: "accepted" }, variant: "docs" }),
    step({
      title: "Sign the probation contract and confidentiality agreement",
      offset: 0,
      start: "13:30",
      end: "14:00",
      place: "Human Resources, floor 4, Building A",
      personAction: "Read and sign the contract",
      owner: demo ? { mode: "person", dept: "C&B", person: "Lê Thanh Mai", state: "declined", reason: "On leave 30/11 – 02/12" } : { mode: "person", dept: "C&B", person: "Hoàng Mỹ Linh", state: "accepted" },
    }),
    step({ title: "Department integration: meet the manager and buddy", offset: 0, start: "14:30", end: "16:00", place: "In each person’s department", personAction: "Meet the manager and buddy; receive the first-week schedule", owner: { mode: "dept", dept: "The new hire’s department", state: demo ? "sent" : "deptAssigned", person: demo ? undefined : "Manager of each department" }, variant: "dept" }),
    step({ title: "First week: integration training, quiz", offset: 3, start: "13:30", end: "16:30", place: "Sen Room, floor 3, Building A", personAction: "Complete the quiz before D+5", owner: { mode: "dept", dept: "L&D", state: demo ? "none" : "deptAssigned", person: demo ? undefined : "Nguyễn Minh Thư" }, docs: ["d-policy"] }),
  ]
}

const PREP: [string, boolean, string, number][] = [
  ["Complete new hire profiles, confirm the start date", true, HR_NAME, -10],
  ["Prepare the welcome letter", true, HR_NAME, -8],
  ["Update the orientation slides", false, "Trần Quốc Việt", -10],
  ["Book Sen Room on floor 3", true, "Nguyễn Thị Hoa", -5],
  ["Prepare the policies and regulations to read", false, "Đoàn Thu Hương", -12],
  ["Confirm each person’s manager and buddy", false, "The new hire’s department", -5],
  ["Check that logistics tickets have been accepted", false, HR_NAME, -3],
  ["Send the day-one schedule to department managers", false, HR_NAME, -1],
  ["Read the employee handbook before day one", false, NEW_HIRE, -2],
]
export const prepTasks = (allDone: boolean): PrepTask[] =>
  PREP.map(([text, done, who, offset]) => ({ id: uid("c"), text, done: allDone || done, who, offset, stepId: null, notes: [], docs: [] }))

export const person = (name: string, title: string, dept: string, manager: string, source: string, extra?: Partial<Person>): Person => ({
  id: uid("p"),
  name,
  title,
  dept,
  manager,
  source,
  ...extra,
})

export type OnbProcessSeed = Omit<Process, "steps" | "prep" | "library" | "exported"> & { demo?: boolean }

export const PROCESS_SEEDS: OnbProcessSeed[] = [
  {
    id: "PRC-2612-001",
    name: "Batch 01/12/2026 · Technology Division",
    type: "multi",
    anchorDate: "2026-12-01",
    status: "draft",
    updatedAt: "17/11/2026 16:40",
    demo: true,
    people: [
      person("Nguyễn Hoàng Nam", "Software Engineer", "Software Development", "Trần Thị Bình", "eHiring", { buddy: "Lê Minh Châu" }),
      person("Hồ Ngọc Ánh", "Test Engineer", "Quality Assurance", "Phan Quốc Bảo", "eHiring"),
      person("Bùi Đức Mạnh", "DevOps Engineer", "Infrastructure", "Ngô Đức Hùng", "eHiring", { extra: { veh: "Car", size: "L" } }),
    ],
  },
  { id: "PRC-2611-014", name: "Onboarding Phạm Thu Trang", type: "single", anchorDate: "2026-11-18", status: "running", updatedAt: "17/11/2026 08:20", people: [person("Phạm Thu Trang", "Recruitment Specialist", "Human Resources", "Lê Hồng Nhung", "eHiring", { buddy: "Đỗ Thanh Hà" })] },
  { id: "PRC-2611-015", name: "Onboarding Đặng Quốc Huy", type: "single", anchorDate: "2026-11-18", status: "running", updatedAt: "16/11/2026 17:05", people: [person("Đặng Quốc Huy", "Tax Accountant", "Accounting", "Võ Thị Hạnh", "eHiring")] },
  { id: "PRC-2611-009", name: "Onboarding Trương Gia Bảo", type: "single", anchorDate: "2026-11-17", status: "running", updatedAt: "17/11/2026 09:00", people: [person("Trương Gia Bảo", "UI Design", "Design", "Trần Thị Bình", "eHiring")] },
  {
    id: "PRC-2610-031",
    name: "Batch 03/11/2026 · Operations Hai Phong",
    type: "multi",
    anchorDate: "2026-11-03",
    status: "done",
    updatedAt: "14/11/2026 10:00",
    people: [person("Lý Minh Khang", "Operations Staff", "Infrastructure", "Ngô Đức Hùng", "Excel"), person("Cao Văn Lực", "Operations Staff", "Infrastructure", "Ngô Đức Hùng", "Excel")],
  },
  { id: "PRC-2611-020", name: "Onboarding Ngô Thị Lan Anh", type: "single", anchorDate: "2026-11-25", status: "draft", updatedAt: "17/11/2026 15:12", people: [person("Ngô Thị Lan Anh", "C&B Specialist", "Human Resources", "", "eHiring")] },
]
