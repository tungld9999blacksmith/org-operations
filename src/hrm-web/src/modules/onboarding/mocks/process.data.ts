import type { LibraryItem, Member, Outcome, Person, PrepTask, Process, Step, VariantDef } from "@/shared/process-engine/types"
import { uid } from "@/shared/lib/store"
import { normalize } from "@/shared/lib/dates"

/** Dữ liệu mẫu chuyển từ prototype HTML ver-2 (hr.html). */

export const NEW_HIRE = "Người mới"
export const HR_NAME = "Mai Phương"

export const OWNER_DEPTS = ["Phòng Nhân sự", "L&D", "IT", "Hành chính", "HR Admin", "C&B", "Phòng ban của người mới"]

export const MEMBERS: Member[] = (
  [
    ["Mai Phương", "Phòng Nhân sự", "HR Onboarding"],
    ["Ngô Thị Lan Anh", "Phòng Nhân sự", "HR Onboarding"],
    ["Trần Quốc Việt", "L&D", "Chuyên viên đào tạo"],
    ["Nguyễn Minh Thư", "L&D", "Chuyên viên đào tạo"],
    ["Phạm Minh Khoa", "IT", "Hỗ trợ kỹ thuật"],
    ["Đinh Công Sơn", "IT", "Hỗ trợ kỹ thuật"],
    ["Vũ Thị Hằng", "IT", "Quản trị hệ thống"],
    ["Nguyễn Thị Hoa", "Hành chính", "Hành chính"],
    ["Lương Văn Tú", "Hành chính", "Hành chính"],
    ["Đoàn Thu Hương", "HR Admin", "HR Admin"],
    ["Phan Ngọc Mai", "HR Admin", "HR Admin"],
    ["Lê Thanh Mai", "C&B", "C&B"],
    ["Hoàng Mỹ Linh", "C&B", "C&B"],
  ] as const
).map(([name, dept, role]) => ({ name, dept, role }))

export const BUSY: Record<string, string> = {
  "Lê Thanh Mai": "Nghỉ phép 30/11 – 02/12",
  "Phạm Minh Khoa": "Bận 10:30 – 12:00 · họp triển khai",
  "Trần Quốc Việt": "Bận 09:00 – 10:00 · lớp đào tạo khác",
  "Vũ Thị Hằng": "Bận cả ngày · bảo trì hệ thống",
}

export const VARIANTS: Record<string, VariantDef> = {
  it: {
    label: "Thiết bị và tài khoản theo người",
    columns: [
      { key: "laptop", label: "Thiết bị", kind: "select", options: ["Laptop văn phòng 16GB", "Laptop kỹ sư 32GB", 'Máy bàn thiết kế 27"'] },
      { key: "soft", label: "Phần mềm, quyền", kind: "text" },
    ],
    defaultValue: (col, p) => {
      const t = normalize(p.title)
      const d = p.dept
      if (col === "laptop") return /ky su|devops|du lieu/.test(t) ? "Laptop kỹ sư 32GB" : /thiet ke/.test(t) ? 'Máy bàn thiết kế 27"' : "Laptop văn phòng 16GB"
      return /Phát triển/.test(d) ? "GitLab, Jira, VPN" : /Hạ tầng/.test(d) ? "Quyền quản trị máy chủ (cần duyệt), VPN" : /Kiểm thử/.test(d) ? "Jira, TestRail" : /Kế toán/.test(d) ? "MISA" : /Nhân sự/.test(d) ? "eHiring, HRM" : "Office 365"
    },
  },
  hc: {
    label: "Hậu cần theo người",
    columns: [
      { key: "veh", label: "Gửi xe", kind: "select", options: ["Xe máy", "Ô tô", "Không gửi xe"] },
      { key: "size", label: "Size áo", kind: "select", options: ["S", "M", "L", "XL"] },
      { key: "seat", label: "Chỗ ngồi", kind: "text" },
    ],
    defaultValue: (col, p) => (col === "veh" ? p.extra?.veh ?? "Xe máy" : col === "size" ? p.extra?.size ?? "M" : p.dept ? `${p.dept.replace("Phòng ", "Khu ")} · tầng 5` : "Chưa xếp"),
  },
  docs: {
    label: "Giấy tờ thêm theo vị trí",
    columns: [{ key: "extra", label: "Giấy tờ thêm", kind: "text" }],
    defaultValue: (_c, p) => (/Kiểm thử/.test(p.dept) ? "Chứng chỉ ISTQB (nếu có)" : /Kế toán/.test(p.dept) ? "Chứng chỉ kế toán (nếu có)" : "—"),
  },
  dept: {
    label: "Hội nhập phòng ban theo người",
    columns: [
      { key: "dept", label: "Phòng ban", kind: "readonly" },
      { key: "mgr", label: "Quản lý", kind: "text" },
      { key: "buddy", label: "Buddy", kind: "text" },
      { key: "room", label: "Nơi gặp", kind: "text" },
    ],
    defaultValue: (col, p) =>
      col === "dept" ? p.dept || "Chưa chọn" : col === "mgr" ? p.manager : col === "buddy" ? p.buddy ?? "" : p.dept ? `Khu làm việc ${p.dept.replace("Phòng ", "")}` : "",
  },
}

export const LIBRARY = (): LibraryItem[] => [
  { id: "d-slide", name: "Slide định hướng hội nhập 2026.pptx", type: "PPT", source: "SharePoint · Onboarding" },
  { id: "d-handbook", name: "Sổ tay nhân viên v3.pdf", type: "PDF", source: "SharePoint · Onboarding" },
  { id: "d-policy", name: "Bộ policy, nội quy 2026.pdf", type: "PDF", source: "Tải lên 10/11/2026" },
  { id: "d-parking", name: "Hướng dẫn gửi xe Toà A.pdf", type: "PDF", source: "Hành chính" },
  { id: "d-map", name: "Sơ đồ tầng Toà A.png", type: "IMG", source: "Tải lên 05/11/2026" },
  { id: "d-welcome", name: "Mẫu thư chào mừng.docx", type: "DOC", source: "Mẫu của Phòng Nhân sự" },
  { id: "d-folder", name: "Thư mục Onboarding 2026", type: "LINK", source: "SharePoint" },
]

/** Kết quả cần đạt mẫu theo tên chặng (OUT_T của prototype). */
const OUTCOME_TEMPLATES: [RegExp, [string, string][]][] = [
  [/^ho so nguoi moi/, [["Đủ họ tên, chức danh, phòng ban, quản lý", HR_NAME]]],
  [/thu chao/, [["Gửi thư chào mừng tới từng người", HR_NAME], ["Đồng ý xử lý dữ liệu trên cổng", NEW_HIRE], ["Nộp bản mềm hồ sơ", NEW_HIRE]]],
  [/thiet bi va tai khoan/, [["Chuẩn bị máy theo cấu hình từng người", "IT"], ["Tạo email, tài khoản HRM, VPN", "IT"], ["Đối chiếu danh sách thiết bị với kế hoạch", HR_NAME]]],
  [/hau can/, [["In thẻ nhân viên", "Hành chính"], ["Đăng ký vé xe tháng", "Hành chính"], ["Chuẩn bị đồng phục đúng size", "Hành chính"], ["Xếp chỗ ngồi", "Hành chính"]]],
  [/don tai sanh/, [["Phát thẻ nhân viên", HR_NAME], ["Nhận thẻ, vào được cổng từ", NEW_HIRE]]],
  [/^dinh huong/, [["Tổ chức buổi định hướng", "Trần Quốc Việt"], ["Tham gia đủ buổi định hướng", NEW_HIRE]]],
  [/nhan thiet bi/, [["Bàn giao máy tính, ký biên bản bàn giao", "IT"], ["Nhận máy, đăng nhập được", NEW_HIRE], ["Bật xác thực hai lớp", NEW_HIRE]]],
  [/giay to/, [["Đối chiếu bản gốc, trả lại ngay", "HR Admin"], ["Lưu bản sao vào hồ sơ điện tử", "HR Admin"]]],
  [/hop dong/, [["Ký hợp đồng thử việc", "C&B"], ["Ký cam kết bảo mật", NEW_HIRE]]],
  [/phong ban/, [["Gặp quản lý trực tiếp", "Phòng ban của người mới"], ["Nhận buddy và lịch tuần đầu", NEW_HIRE]]],
  [/tuan dau/, [["Hoàn thành đào tạo hội nhập", "L&D"], ["Nộp bài thu hoạch", NEW_HIRE]]],
]

export function outcomesFor(title: string, fallbackOwner: string): Outcome[] {
  const t = normalize(title)
  const hit = OUTCOME_TEMPLATES.find(([re]) => re.test(t))
  const list = hit ? hit[1] : [[`Hoàn thành: ${title}`, fallbackOwner], ["Xác nhận đã tham gia hoặc đã nhận", NEW_HIRE]]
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
  full.outcomes = outcomesFor(full.kind === "people" ? "Hồ sơ người mới" : full.title, full.owner?.person || full.owner?.dept || HR_NAME)
  return full
}

/** Chặng mẫu (tplSteps của prototype). demo = đợt 01/12 có chặng chưa chỉ định, bị từ chối. */
export function templateSteps(demo: boolean): Step[] {
  return [
    step({ id: uid("s-people"), kind: "people", title: "Hồ sơ người mới", offset: -10, place: "", personAction: "", owner: null }),
    step({ title: "Gửi thư chào mừng, mời vào cổng nhân viên mới", offset: -7, start: "09:00", place: "Email và cổng nhân viên mới", personAction: "Đọc thư, đồng ý xử lý dữ liệu, nộp bản mềm hồ sơ trước D-3", owner: { mode: "person", dept: "Phòng Nhân sự", person: HR_NAME, state: "accepted" }, docs: ["d-welcome"] }),
    step({ title: "Chuẩn bị thiết bị và tài khoản", offset: -2, start: "17:00", deadlineOnly: true, place: "Phòng IT, tầng 5 Toà A", personAction: "Không cần làm gì; theo dõi trạng thái trên cổng", owner: { mode: "dept", dept: "IT", state: demo ? "none" : "deptAssigned", person: demo ? undefined : "Phạm Minh Khoa" }, variant: "it" }),
    step({ title: "Chuẩn bị hậu cần: thẻ, vé xe, đồng phục, chỗ ngồi", offset: -2, start: "17:00", deadlineOnly: true, place: "Hành chính, tầng 1 Toà A", personAction: "Khai biển số xe và size áo trên cổng", owner: { mode: "dept", dept: "Hành chính", state: demo ? "none" : "deptAssigned", person: demo ? undefined : "Nguyễn Thị Hoa" }, docs: ["d-parking"], variant: "hc" }),
    step({ title: "Đón tại sảnh, phát thẻ", offset: 0, start: "08:30", end: "09:00", place: "Sảnh tầng 1, Toà A", personAction: "Có mặt đúng giờ, mang bản gốc CCCD và bằng cấp", owner: { mode: "person", dept: "Phòng Nhân sự", person: HR_NAME, state: "accepted" }, docs: ["d-map"] }),
    step({ title: "Định hướng hội nhập", offset: 0, start: "09:00", end: "11:00", place: "Phòng Sen, tầng 3 Toà A", personAction: "Tham gia buổi định hướng; bài thu hoạch mở sau buổi", owner: { mode: "person", dept: "L&D", person: "Trần Quốc Việt", state: demo ? "pending" : "accepted" }, docs: ["d-slide", "d-handbook"] }),
    step({ title: "Nhận thiết bị, đổi mật khẩu lần đầu", offset: 0, start: "11:00", end: "11:30", place: "Phòng IT, tầng 5 Toà A", personAction: "Nhận laptop, đăng nhập, bật xác thực hai lớp", owner: { mode: "dept", dept: "IT", state: demo ? "sent" : "deptAssigned", person: demo ? undefined : "Đinh Công Sơn" }, variant: "it" }),
    step({ title: "Nộp và đối chiếu giấy tờ bản cứng, bản mềm", offset: 0, start: "11:30", end: "12:00", place: "Phòng Nhân sự, tầng 4 Toà A", personAction: "Mang bản gốc để đối chiếu; HR trả lại ngay", owner: { mode: "person", dept: "HR Admin", person: "Đoàn Thu Hương", state: "accepted" }, variant: "docs" }),
    step({
      title: "Ký hợp đồng thử việc, cam kết bảo mật",
      offset: 0,
      start: "13:30",
      end: "14:00",
      place: "Phòng Nhân sự, tầng 4 Toà A",
      personAction: "Đọc và ký hợp đồng",
      owner: demo ? { mode: "person", dept: "C&B", person: "Lê Thanh Mai", state: "declined", reason: "Nghỉ phép 30/11 – 02/12" } : { mode: "person", dept: "C&B", person: "Hoàng Mỹ Linh", state: "accepted" },
    }),
    step({ title: "Hội nhập phòng ban: gặp quản lý và buddy", offset: 0, start: "14:30", end: "16:00", place: "Theo phòng ban của từng người", personAction: "Gặp quản lý, buddy; nhận lịch tuần đầu", owner: { mode: "dept", dept: "Phòng ban của người mới", state: demo ? "sent" : "deptAssigned", person: demo ? undefined : "Quản lý từng phòng" }, variant: "dept" }),
    step({ title: "Tuần đầu: đào tạo hội nhập, bài thu hoạch", offset: 3, start: "13:30", end: "16:30", place: "Phòng Sen, tầng 3 Toà A", personAction: "Hoàn thành bài thu hoạch trước D+5", owner: { mode: "dept", dept: "L&D", state: demo ? "none" : "deptAssigned", person: demo ? undefined : "Nguyễn Minh Thư" }, docs: ["d-policy"] }),
  ]
}

const PREP: [string, boolean, string, number][] = [
  ["Nhập đủ hồ sơ người mới, xác nhận ngày đi làm", true, HR_NAME, -10],
  ["Chuẩn bị thư chào mừng", true, HR_NAME, -8],
  ["Cập nhật slide buổi định hướng", false, "Trần Quốc Việt", -10],
  ["Đặt phòng họp Sen tầng 3", true, "Nguyễn Thị Hoa", -5],
  ["Chuẩn bị bộ policy, nội quy cần đọc", false, "Đoàn Thu Hương", -12],
  ["Xác nhận quản lý và buddy của từng người", false, "Phòng ban của người mới", -5],
  ["Kiểm tra ticket hậu cần đã được nhận", false, HR_NAME, -3],
  ["Gửi lịch ngày đầu cho quản lý các phòng", false, HR_NAME, -1],
  ["Đọc sổ tay nhân viên trước ngày đầu", false, NEW_HIRE, -2],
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
    name: "Đợt 01/12/2026 · Khối Công nghệ",
    type: "multi",
    anchorDate: "2026-12-01",
    status: "draft",
    updatedAt: "17/11/2026 16:40",
    demo: true,
    people: [
      person("Nguyễn Hoàng Nam", "Kỹ sư phần mềm", "Phòng Phát triển phần mềm", "Trần Thị Bình", "eHiring", { buddy: "Lê Minh Châu" }),
      person("Hồ Ngọc Ánh", "Kỹ sư kiểm thử", "Phòng Kiểm thử", "Phan Quốc Bảo", "eHiring"),
      person("Bùi Đức Mạnh", "Kỹ sư DevOps", "Phòng Hạ tầng", "Ngô Đức Hùng", "eHiring", { extra: { veh: "Ô tô", size: "L" } }),
    ],
  },
  { id: "PRC-2611-014", name: "Onboarding Phạm Thu Trang", type: "single", anchorDate: "2026-11-18", status: "running", updatedAt: "17/11/2026 08:20", people: [person("Phạm Thu Trang", "Chuyên viên tuyển dụng", "Phòng Nhân sự", "Lê Hồng Nhung", "eHiring", { buddy: "Đỗ Thanh Hà" })] },
  { id: "PRC-2611-015", name: "Onboarding Đặng Quốc Huy", type: "single", anchorDate: "2026-11-18", status: "running", updatedAt: "16/11/2026 17:05", people: [person("Đặng Quốc Huy", "Kế toán thuế", "Phòng Kế toán", "Võ Thị Hạnh", "eHiring")] },
  { id: "PRC-2611-009", name: "Onboarding Trương Gia Bảo", type: "single", anchorDate: "2026-11-17", status: "running", updatedAt: "17/11/2026 09:00", people: [person("Trương Gia Bảo", "Thiết kế UI", "Phòng Thiết kế", "Trần Thị Bình", "eHiring")] },
  {
    id: "PRC-2610-031",
    name: "Đợt 03/11/2026 · Vận hành Hải Phòng",
    type: "multi",
    anchorDate: "2026-11-03",
    status: "done",
    updatedAt: "14/11/2026 10:00",
    people: [person("Lý Minh Khang", "Nhân viên vận hành", "Phòng Hạ tầng", "Ngô Đức Hùng", "Excel"), person("Cao Văn Lực", "Nhân viên vận hành", "Phòng Hạ tầng", "Ngô Đức Hùng", "Excel")],
  },
  { id: "PRC-2611-020", name: "Onboarding Ngô Thị Lan Anh", type: "single", anchorDate: "2026-11-25", status: "draft", updatedAt: "17/11/2026 15:12", people: [person("Ngô Thị Lan Anh", "Chuyên viên C&B", "Phòng Nhân sự", "", "eHiring")] },
]
