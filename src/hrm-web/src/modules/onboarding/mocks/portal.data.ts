/** Sample data for the new hire portal (P-ONB-12…18), matching portal.html ver-2. Clock 17/11/2026 20:40. */
export const KEY_INFO = {
  time: "08:30, Wednesday 18/11/2026",
  place: "Lobby, floor 1, Building A, Hanoi",
  meet: "Mai Phương (HR) · 0912 345 678",
  park: "Basement B1, motorbike area, east gate. Show the day-one reminder email to the security guard to get a temporary pass.",
  bring: "Original citizen ID card and university degree for verification",
  dress: "Smart, business attire",
}
export const SRC_KEY = "Day-one information · version 2, updated 16/11/2026"

export type Contact = { k: string; ini: string; name: string; role: string; phone: string; mail: string; when: string }
export const CONTACTS: Contact[] = [
  { k: "hr", ini: "MP", name: "Mai Phương", role: "HR Onboarding", phone: "0912 345 678", mail: "phuong.mai@congty.vn", when: "Documents, day one, orientation schedule, anything you are unsure who to ask" },
  { k: "ql", ini: "LN", name: "Lê Hồng Nhung", role: "Direct manager", phone: "0903 222 118", mail: "nhung.le@congty.vn", when: "Work, probation goals, department schedule" },
  { k: "bd", ini: "TH", name: "Đỗ Thanh Hà", role: "Buddy", phone: "0936 410 552", mail: "ha.do@congty.vn", when: "Everyday matters: tools, ways of working, contacts in departments" },
  { k: "it", ini: "IT", name: "IT Helpdesk", role: "IT · Phạm Minh Khoa on duty", phone: "Extension 1900", mail: "it-helpdesk@congty.vn", when: "Laptop, accounts, email, wifi, software" },
  { k: "cb", ini: "LM", name: "Lê Thanh Mai", role: "C&B", phone: "0904 776 230", mail: "mai.le@congty.vn", when: "Salary, social insurance, tax, salary account" },
  { k: "lt", ini: "LT", name: "Building A reception", role: "Security, reception", phone: "024 3888 0101", mail: "—", when: "Building access, parking, visitors" },
]

export type PortalDocState = "chua" | "nop" | "doc" | "xem" | "no" | "ok"
export type PortalDoc = { k: string; name: string; st: PortalDocState; note: string }
export const DOCS: PortalDoc[] = [
  { k: "cccd", name: "Citizen ID card", st: "nop", note: "Submitted 13/11/2026 · Human Resources is reviewing it" },
  { k: "syll", name: "Curriculum vitae", st: "nop", note: "Submitted 13/11/2026 · under review" },
  { k: "bang", name: "University degree", st: "nop", note: "Submitted 13/11/2026 · under review" },
  { k: "ks", name: "Birth certificate", st: "no", note: "Submit later · due 18/12/2026" },
  { k: "sk", name: "Health certificate", st: "ok", note: "Accepted 15/11/2026" },
  { k: "anh", name: "ID photo 3×4", st: "ok", note: "Accepted 15/11/2026" },
  { k: "nh", name: "Bank account information", st: "nop", note: "Submitted 13/11/2026 · under review" },
  { k: "mst", name: "Personal tax code", st: "nop", note: "Submitted 13/11/2026 · under review" },
]
/** Sample OCR for a birth certificate uploaded by the new hire: [label, value, confidence, suggestion]. */
export const OCR: Record<string, [string, string, number, string?][]> = {
  ks: [
    ["Full name", "PHẠM THU TRANG", 99],
    ["Date of birth", "14/03/1995", 97],
    ["Place of birth", "Hai Hau, Nam Dinh", 93],
    ["Father’s full name", "Phạm Văn Hùng", 91],
    ["Mother’s full name", "", 72, "Vũ Thị Lan"],
  ],
}

export const POLICIES: { name: string; body: string[] }[] = [
  { name: "Labor regulations", body: ["Working hours 08:30 – 17:30, lunch break 12:00 – 13:00.", "Tell your manager before arriving late or leaving early; submit an explanation in the system the same day.", "Conduct subject to discipline and how it is handled."] },
  { name: "Information security policy", body: ["Use candidate and HR data only for assigned work.", "Do not move internal documents to personal email or devices.", "Tell IT immediately if you suspect an account is compromised."] },
  { name: "Attendance policy", body: ["Use your badge at the Building A gate when entering and leaving.", "Forgot to check in or out: create an explanation ticket within 2 working days.", "The attendance period closes on the last working day of the month."] },
  { name: "Leave policy", body: ["12 days of annual leave, plus 1 day for every 5 years of service.", "Request leave through a ticket in the application; the manager approves it.", "During probation, leave is calculated by months worked."] },
  { name: "Code of conduct", body: ["Respect colleagues, candidates and partners.", "Do not accept valuable gifts from candidates or partners.", "Report violations to Internal Inspection."] },
  { name: "Building safety guide", body: ["Emergency exits are at both ends of the corridor on every floor.", "Fire alarm assembly point: the front yard of Building A.", "Wear your employee badge inside the building."] },
]

export type AgendaItem = { at: Date; end: string; where: string; who: string; what: string; bring: string }
const AG = (h: number, m: number, end: string, where: string, who: string, what: string, bring: string): AgendaItem => ({ at: new Date(2026, 10, 18, h, m), end, where, who, what, bring })
/** Day-one schedule created by HR; "next task" is chosen by code from this schedule, AI only phrases it. */
export const AGENDA: AgendaItem[] = [
  AG(8, 30, "09:00", "Lobby, floor 1, Building A", "Mai Phương (HR) · 0912 345 678", "Meet HR, receive the employee badge, see the parking area", "Original citizen ID card and university degree"),
  AG(9, 0, "11:00", "Sen Room, floor 3, Building A", "Trần Quốc Việt (L&D)", "Orientation session", "Notebook"),
  AG(11, 0, "11:30", "IT Department, floor 5, Building A", "Phạm Minh Khoa (IT) · extension 1900", "Receive the laptop, change the first-time password, turn on two-factor authentication", "Phone for authentication"),
  AG(11, 30, "12:00", "Human Resources, floor 4, Building A", "Đoàn Thu Hương (HR Admin)", "Verify original documents, returned immediately", "Original citizen ID card and university degree"),
  AG(13, 30, "14:00", "Human Resources, floor 4, Building A", "Lê Thanh Mai (C&B)", "Sign the probation contract and confidentiality agreement", "—"),
  AG(14, 30, "16:00", "Human Resources, floor 4, Building A", "Lê Hồng Nhung (manager), Đỗ Thanh Hà (buddy)", "Go to the department, meet your manager and buddy, receive the first-week schedule", "—"),
]

export const JOURNEY: [string, string, string, "done" | "cur" | ""][] = [
  ["Case setup", "06/11/2026", "Human Resources opens the case and sends the portal invitation", "done"],
  ["Preparation before day one", "06/11 – 17/11", "You submit documents; the company prepares the laptop, accounts, badge and seat", "cur"],
  ["Day one", "18/11/2026", "Meet HR, attend orientation, receive the laptop, sign the contract, meet the team", ""],
  ["First week", "19/11 – 25/11", "Integration training, policies, quiz, check-in with the manager", ""],
  ["30-60-90 integration", "26/11 – 06/01/2027", "Follow the roadmap with buddy support; check-ins at 30 and 60 days", ""],
  ["Onboarding completed", "06/01/2027", "Move on to the end-of-probation review", ""],
]

export const SUGGESTIONS = ["What is my next task?", "What time do I arrive tomorrow?", "Where do I park?", "Which documents do I bring?", "Do I need to bring a laptop?", "What do I still have to do?", "Who do I contact if needed?", "When is salary paid?"]

/** First week, 30-60-90 goals and personal details shown on the portal. */
export const FIRST_WEEK: [string, string][] = [
  ["T5 19", "Get to know the recruitment tool (eHiring), read the recruitment procedure"],
  ["T6 20", "Integration training: internal procedures, 13:30"],
  ["T2 23", "Department policy guide · deadline to confirm policies and regulations"],
  ["T3 24", "Join 2 interviews with your buddy"],
  ["T4 25", "1-1 check-in with the manager · quiz deadline"],
]
export const GOALS: [string, string][] = [
  ["30 days", "Learn the recruitment procedure, screen CVs for 2 positions independently"],
  ["60 days", "Own 1 position from job posting to offer"],
  ["90 days", "Propose 1 improvement to the recruitment procedure"],
]
/** Shown on the schedule only; it is not a task, so the "next step" card skips it. */
export const LUNCH = AG(12, 0, "13:00", "Canteen, floor 2, Building A", "With the team", "Lunch with the team", "—")

export type PersonalInfo = { eName: string; eRel: string; ePhone: string; vehicle: string; plate: string; size: string; addr: string }
export const PERSONAL_INFO: PersonalInfo = {
  eName: "Phạm Văn Hùng",
  eRel: "Father",
  ePhone: "0987 654 321",
  vehicle: "Motorbike",
  plate: "29X1-234.56",
  size: "M",
  addr: "12 Lane 45 Hao Nam, O Cho Dua, Dong Da, Hanoi",
}
