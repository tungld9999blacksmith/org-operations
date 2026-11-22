import type { LibraryItem, Member, Outcome, Person, PrepTask, Process, Step, VariantDef } from "@/shared/process-engine/types"
import { addWorkingDays, normalize } from "@/shared/lib/dates"
import { uid } from "@/shared/lib/store"

/** Dữ liệu mẫu chuyển từ prototype offboarding hr.html ver-2. */

export const LEAVER = "Người nghỉ"
export const HR_NAME = "Mai Phương"

export const DEPTS = ["Phòng Nhân sự", "Phòng Kế toán", "Phòng Phát triển phần mềm", "Phòng Hạ tầng", "Phòng Kiểm thử", "Phòng Kinh doanh", "Phòng Vận hành"]
export const OWNER_DEPTS = ["Phòng Nhân sự", "Quản lý trực tiếp", "IT", "Hành chính", "An ninh", "Kế toán", "L&D", "C&B", "Pháp chế"]

export const MEMBERS: Member[] = (
  [
    ["Mai Phương", "Phòng Nhân sự", "HRBP"],
    ["Ngô Thị Lan Anh", "Phòng Nhân sự", "HRBP"],
    ["Phạm Minh Khoa", "IT", "Hỗ trợ kỹ thuật"],
    ["Đinh Công Sơn", "IT", "Hỗ trợ kỹ thuật"],
    ["Vũ Thị Hằng", "IT", "Quản trị hệ thống"],
    ["Nguyễn Thị Hoa", "Hành chính", "Hành chính"],
    ["Lương Văn Tú", "Hành chính", "Hành chính"],
    ["Trịnh Văn Hải", "An ninh", "Trưởng ca an ninh"],
    ["Đỗ Thị Thanh", "Kế toán", "Kế toán công nợ"],
    ["Bùi Quang Huy", "Kế toán", "Kế toán trưởng"],
    ["Trần Quốc Việt", "L&D", "Chuyên viên đào tạo"],
    ["Lê Thanh Mai", "C&B", "C&B"],
    ["Hoàng Mỹ Linh", "C&B", "C&B"],
    ["Nguyễn Hải Yến", "Pháp chế", "Chuyên viên pháp chế"],
  ] as const
).map(([name, dept, role]) => ({ name, dept, role }))

export const BUSY: Record<string, string> = {
  "Lê Thanh Mai": "Nghỉ phép 11/12 – 15/12",
  "Phạm Minh Khoa": "Bận 09:00 – 11:00 · triển khai hệ thống",
  "Đỗ Thị Thanh": "Bận chốt sổ ngày 12/12",
}

export const REASONS = [
  "Nhân viên xin nghỉ",
  "Hết hạn hợp đồng, không gia hạn",
  "Không đạt thử việc",
  "Thoả thuận chấm dứt",
  "Công ty đơn phương chấm dứt, cắt giảm",
  "Nghỉ hưu",
  "Chuyển sang pháp nhân khác",
  "Tự ý bỏ việc",
]
export const CONTRACTS = ["HĐ không xác định thời hạn", "HĐ xác định thời hạn 12–36 tháng", "HĐ dưới 12 tháng", "Thử việc"]
/** Thời hạn báo trước theo loại hợp đồng (BR-OFB-01): [số ngày, "cal" ngày lịch | "biz" ngày làm việc]. */
export const NOTICE: Record<string, [number, "cal" | "biz"]> = {
  "HĐ không xác định thời hạn": [45, "cal"],
  "HĐ xác định thời hạn 12–36 tháng": [30, "cal"],
  "HĐ dưới 12 tháng": [3, "biz"],
  "Thử việc": [0, "cal"],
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
  ho: { label: "Bàn giao công việc theo người", columns: [txt("recv", "Người nhận bàn giao"), txt("items", "Hạng mục chính")], defaultValue: (c, p) => (c === "recv" ? p.extra?.recv || "Chưa chỉ định" : p.extra?.items || "Chưa lập danh mục") },
  debt: { label: "Clearance theo người", columns: [txt("debt", "Khoản tồn do bộ phận ghi")], defaultValue: (_c, p) => p.extra?.debt || "Chưa xác nhận" },
  asset: {
    label: "Thiết bị thu hồi theo người (Sổ cấp phát)",
    columns: [txt("dev", "Thiết bị"), sel("cond", "Tình trạng khi nhận lại", ["Chưa kiểm tra", "Tốt", "Hỏng, chuyển Kế toán", "Thiếu, chuyển Kế toán"])],
    defaultValue: (c, p) => (c === "dev" ? p.extra?.dev || (/ky su|devops/.test(normalize(p.title)) ? "Laptop kỹ sư 32GB" : "Laptop văn phòng 16GB") : "Chưa kiểm tra"),
  },
  hc: { label: "Thu hồi hậu cần theo người", columns: [txt("card", "Thẻ, vé xe"), txt("uni", "Đồng phục, tủ cá nhân")], defaultValue: (c, p) => (c === "card" ? p.extra?.card || "Thẻ nhân viên, vé xe máy" : p.extra?.uni || "Đồng phục, tủ cá nhân") },
  acc: {
    label: "Tài khoản, quyền cần khoá theo người",
    columns: [txt("acc", "Tài khoản, license"), sel("fwd", "Chuyển tiếp email", ["Không", "30 ngày, quản lý đề nghị", "60 ngày, quản lý đề nghị"])],
    defaultValue: (c, p) =>
      c === "fwd"
        ? p.extra?.fwd || "Không"
        : p.extra?.acc || (/Phát triển/.test(p.dept) ? "Email, GitLab, Jira, VPN" : /Hạ tầng/.test(p.dept) ? "Email, quyền quản trị máy chủ, VPN" : /Kế toán/.test(p.dept) ? "Email, MISA" : "Email, Office 365"),
  },
}

export const LIBRARY = (): LibraryItem[] => [
  { id: "d-resign", name: "Đơn nghỉ việc đã duyệt.pdf", type: "PDF", source: "Đơn nghỉ việc · đã duyệt 05/11/2026" },
  { id: "d-asset", name: "Sổ cấp phát (trích xuất).xlsx", type: "XLS", source: "Sổ cấp phát" },
  { id: "d-handover", name: "Mẫu biên bản bàn giao công việc.docx", type: "DOC", source: "Mẫu của Phòng Nhân sự" },
  { id: "d-decision", name: "Mẫu quyết định chấm dứt HĐLĐ.docx", type: "DOC", source: "Mẫu của C&B" },
  { id: "d-exit", name: "Bộ câu hỏi exit interview 2026.pdf", type: "PDF", source: "SharePoint · Offboarding" },
  { id: "d-policy", name: "Quy chế tài sản, bồi thường.pdf", type: "PDF", source: "Tải lên 10/11/2026" },
  { id: "d-folder", name: "Thư mục Offboarding 2026", type: "LINK", source: "SharePoint" },
]

const OUTCOME_TEMPLATES: [RegExp, [string, string][]][] = [
  [/^ho so nguoi nghi/, [["Đủ lý do nghỉ, loại hợp đồng, quản lý; LWD đã chốt", HR_NAME]]],
  [/^phap che/, [["Rà soát căn cứ, ý kiến bằng văn bản", "Pháp chế"]]],
  [/^thong bao nghi viec/, [["Gửi thông báo tới team và các bên", HR_NAME], ["Thống nhất lịch bàn giao", "Quản lý trực tiếp"]]],
  [/huu tri/, [["Hoàn tất hồ sơ hưởng lương hưu", "C&B"], ["Nộp giấy tờ cá nhân", LEAVER]]],
  [/lap danh muc ban giao/, [["Chỉ định người nhận bàn giao", "Quản lý trực tiếp"], ["Lập danh mục: việc, tài liệu, đầu mối, quyền quản trị", LEAVER]]],
  [/tam ung/, [["Xác nhận không tồn, hoặc ghi khoản tồn kèm chứng từ", "Kế toán"]]],
  [/cam ket dao tao/, [["Xác nhận cam kết đào tạo còn hiệu lực hoặc không có", "L&D"]]],
  [/^exit interview/, [["Phỏng vấn, ghi nhận (chỉ tổng hợp ẩn danh)", HR_NAME], ["Tham gia hoặc từ chối", LEAVER]]],
  [/^xac nhan ban giao/, [["Người nhận xác nhận từng hạng mục", "Quản lý trực tiếp"], ["Quản lý xác nhận bàn giao hoàn tất", "Quản lý trực tiếp"]]],
  [/^hoan tra thiet bi/, [["Nhận lại thiết bị, ghi tình trạng", "IT"], ["Cập nhật Sổ cấp phát", "IT"], ["Bàn giao thiết bị, nhận biên bản", LEAVER]]],
  [/^thu hoi the/, [["Thu thẻ nhân viên, thẻ ra vào", "Hành chính"], ["Huỷ vé xe tháng", "Hành chính"], ["Nhận lại đồng phục, tủ cá nhân", "Hành chính"]]],
  [/^ky bien ban/, [["Phát hành quyết định chấm dứt HĐLĐ", "C&B"], ["Ký biên bản bàn giao, nhận quyết định", LEAVER]]],
  [/^khoa tai khoan/, [["Khoá email, tài khoản hệ thống cuối ngày LWD", "IT"], ["Thu hồi license", "IT"], ["Chuyển quyền sở hữu tài liệu, nhóm cho quản lý", "IT"]]],
  [/chuyen tiep email/, [["Bật chuyển tiếp có thời hạn, ghi log", "IT"]]],
  [/phap nhan moi/, [["Chốt tài sản, tài khoản được giữ lại", HR_NAME], ["Gửi hồ sơ sang HR pháp nhân mới", HR_NAME]]],
  [/quyet toan/, [["Gom công đến LWD, phép chưa nghỉ, khoản khấu trừ đã xác nhận", "C&B"], ["Chuyển Payroll", "C&B"]]],
  [/^thanh toan/, [["Thanh toán trong 14 ngày làm việc (BR-OFB-10)", "C&B"], ["Trả sổ BHXH đã xác nhận, giấy tờ gốc", "C&B"], ["Nhận giấy tờ", LEAVER]]],
]

export function outcomesFor(title: string, fallbackOwner: string): Outcome[] {
  const t = normalize(title)
  const hit = OUTCOME_TEMPLATES.find(([re]) => re.test(t))
  const list = hit ? hit[1] : [[`Hoàn thành: ${title}`, fallbackOwner], ["Xác nhận đã hoàn tất phần của mình", LEAVER]]
  return list.map(([text, who]) => ({ id: uid("o"), text, who, done: null, acks: {} }))
}

type StepSeed = Omit<Step, "id" | "values" | "outcomes" | "end" | "deadlineOnly" | "variant" | "docs"> & { id?: string; end?: string; deadlineOnly?: boolean; variant?: string | null; docs?: string[] }
export const step = (s: StepSeed): Step => {
  const full: Step = { end: "", deadlineOnly: false, variant: null, docs: [], ...s, id: s.id ?? uid("s"), values: {}, outcomes: [] }
  full.outcomes = outcomesFor(full.kind === "people" ? "Hồ sơ người nghỉ" : full.title, full.owner?.person || full.owner?.dept || HR_NAME)
  return full
}
const dept = (d: string, demo: boolean, demoState: "none" | "sent", person: string) => (demo ? { mode: "dept" as const, dept: d, state: demoState } : { mode: "dept" as const, dept: d, state: "deptAssigned" as const, person })

/** Chặng mẫu theo lý do nghỉ (tplSteps của prototype; BR-OFB-02, 06). */
export function templateSteps(demo: boolean, reason: string): Step[] {
  const S: Step[] = [
    step({ id: uid("s-people"), kind: "people", title: "Hồ sơ người nghỉ", offset: -15, start: "", place: "", personAction: "", owner: null }),
    step({ title: "Thông báo nghỉ việc tới team và các bên", offset: -10, start: "09:00", place: "Email nội bộ", personAction: "Thống nhất lịch bàn giao với quản lý", owner: { mode: "person", dept: "Phòng Nhân sự", person: HR_NAME, state: "accepted" } }),
    step({ title: "Chỉ định người nhận, lập danh mục bàn giao", offset: -8, start: "17:00", deadlineOnly: true, place: "Tại phòng ban", personAction: "Lập danh mục việc đang làm, tài liệu, đầu mối, mật khẩu dùng chung, quyền quản trị", owner: dept("Quản lý trực tiếp", demo, "sent", "Quản lý trực tiếp"), docs: ["d-handover"], variant: "ho" }),
    step({ title: "Clearance: tạm ứng, công nợ", offset: -3, start: "17:00", deadlineOnly: true, place: "Phòng Kế toán, tầng 4 Toà A", personAction: "Hoàn ứng hoặc nộp chứng từ còn thiếu", owner: dept("Kế toán", demo, "none", "Đỗ Thị Thanh"), variant: "debt" }),
    step({ title: "Clearance: cam kết đào tạo", offset: -3, start: "17:00", deadlineOnly: true, place: "L&D", personAction: "Không cần làm gì nếu không có cam kết đào tạo", owner: dept("L&D", demo, "none", "Trần Quốc Việt") }),
    step({ title: "Exit interview", offset: -2, start: "14:00", end: "14:45", place: "Phòng Lan, tầng 3 Toà A", personAction: "Tham gia trao đổi; có thể từ chối, không ảnh hưởng thủ tục", owner: { mode: "person", dept: "Phòng Nhân sự", person: HR_NAME, state: "accepted" }, docs: ["d-exit"] }),
    step({ title: "Xác nhận bàn giao hoàn tất", offset: -1, start: "17:00", deadlineOnly: true, place: "Tại phòng ban", personAction: "Cùng người nhận rà từng hạng mục", owner: dept("Quản lý trực tiếp", demo, "sent", "Quản lý trực tiếp"), docs: ["d-handover"], variant: "ho" }),
    step({ title: "Hoàn trả thiết bị", offset: 0, start: "10:00", end: "10:30", place: "Phòng IT, tầng 5 Toà A", personAction: "Sao lưu dữ liệu cá nhân, mang thiết bị và sạc", owner: dept("IT", demo, "none", "Đinh Công Sơn"), docs: ["d-asset"], variant: "asset" }),
    step({ title: "Thu hồi thẻ, vé xe, đồng phục, tủ cá nhân", offset: 0, start: "11:00", end: "11:30", place: "Hành chính, tầng 1 Toà A", personAction: "Dọn tủ cá nhân, mang thẻ và vé xe", owner: dept("Hành chính", demo, "sent", "Nguyễn Thị Hoa"), variant: "hc" }),
    step({
      title: "Ký biên bản bàn giao, nhận quyết định chấm dứt",
      offset: 0,
      start: "15:00",
      end: "15:30",
      place: "Phòng Nhân sự, tầng 4 Toà A",
      personAction: "Đọc và ký; nhận bản sao quyết định",
      owner: demo ? { mode: "person", dept: "C&B", person: "Lê Thanh Mai", state: "declined", reason: "Nghỉ phép 11/12 – 15/12" } : { mode: "person", dept: "C&B", person: "Hoàng Mỹ Linh", state: "accepted" },
      docs: ["d-decision"],
    }),
    step({ title: "Khoá tài khoản, email, thu hồi license", offset: 0, start: "17:30", deadlineOnly: true, place: "Hệ thống IT", personAction: "Chuyển tài liệu cá nhân ra ngoài trước 17:00", owner: { mode: "person", dept: "IT", person: "Vũ Thị Hằng", state: demo ? "pending" : "accepted" }, variant: "acc" }),
    step({ title: "Gom đầu vào quyết toán, chốt BHXH", offset: 5, start: "17:00", deadlineOnly: true, place: "C&B", personAction: "Xem bảng quyết toán trên cổng, phản hồi nếu có sai lệch", owner: dept("C&B", demo, "none", "Hoàng Mỹ Linh") }),
    step({ title: "Thanh toán, trả giấy tờ gốc, xác nhận BHXH", offset: 14, start: "17:00", deadlineOnly: true, place: "Phòng Nhân sự, tầng 4 Toà A", personAction: "Nhận sổ BHXH đã xác nhận và giấy tờ gốc", owner: { mode: "person", dept: "C&B", person: "Hoàng Mỹ Linh", state: demo ? "none" : "accepted" } }),
  ]
  if (reason === "Nghỉ hưu")
    S.splice(2, 0, step({ title: "Thủ tục hưu trí với BHXH", offset: -5, start: "17:00", deadlineOnly: true, place: "C&B", personAction: "Nộp giấy tờ cá nhân cho thủ tục hưởng lương hưu", owner: { mode: "dept", dept: "C&B", state: "none" } }))
  if (reason === "Công ty đơn phương chấm dứt, cắt giảm")
    S.splice(1, 0, step({ title: "Pháp chế rà soát căn cứ chấm dứt", offset: -15, start: "17:00", deadlineOnly: true, place: "Pháp chế", personAction: "", owner: { mode: "dept", dept: "Pháp chế", state: "none" }, docs: ["d-decision"] }))
  if (reason === "Chuyển sang pháp nhân khác")
    S.splice(S.length - 2, 0, step({ title: "Bàn giao sang pháp nhân mới, giữ tài sản theo thoả thuận", offset: 0, start: "16:00", end: "16:30", place: "Phòng Nhân sự, tầng 4 Toà A", personAction: "Nhận lịch onboarding bên pháp nhân mới", owner: { mode: "person", dept: "Phòng Nhân sự", person: HR_NAME, state: "none" } }))
  if (reason === "Tự ý bỏ việc") {
    const k = S.find((x) => /^Khoá tài khoản/.test(x.title))!
    k.offset = -15
    k.personAction = "Thu hồi quyền ngay khi xác nhận bỏ việc (BR-OFB-06)"
  }
  return S
}

const PREP: [string, boolean, string, number][] = [
  ["Xác nhận đơn đã duyệt, chốt LWD", true, HR_NAME, -10],
  ["Trích Sổ cấp phát: thiết bị, thẻ, tài khoản", true, HR_NAME, -8],
  ["Soạn nháp quyết định chấm dứt HĐLĐ", false, "C&B", -10],
  ["Đối chiếu số ngày phép còn lại", false, "C&B", -5],
  ["Hỏi quản lý có cần giữ chuyển tiếp email", true, HR_NAME, -12],
  ["Chuẩn bị bộ câu hỏi exit interview", false, HR_NAME, -5],
  ["Kiểm tra tài sản ngoài Sổ cấp phát", false, "Quản lý trực tiếp", -3],
  ["Lập danh mục việc đang làm", false, LEAVER, -1],
]
export const prepTasks = (allDone: boolean): PrepTask[] => PREP.map(([text, done, who, offset]) => ({ id: uid("c"), text, done: allDone || done, who, offset, stepId: null, notes: [], docs: [] }))

const person = (name: string, title: string, d: string, manager: string, source: string, extra: Record<string, string>): Person => ({ id: uid("p"), name, title, dept: d, manager, source, extra })

export type OfbProcessSeed = Omit<Process, "steps" | "prep" | "library" | "exported"> & { demo?: boolean }
export const PROCESS_SEEDS: OfbProcessSeed[] = [
  {
    id: "OFB-2612-001",
    name: "Nghỉ việc · Lê Văn Đức",
    type: "single",
    reason: "Nhân viên xin nghỉ",
    anchorDate: "2026-12-15",
    status: "draft",
    updatedAt: "17/11/2026 16:40",
    demo: true,
    people: [
      person("Lê Văn Đức", "Kỹ sư phần mềm", "Phòng Phát triển phần mềm", "Trần Thị Bình", "Đơn nghỉ việc", {
        reason: "Nhân viên xin nghỉ",
        contract: "HĐ không xác định thời hạn",
        submit: "2026-10-30",
        leave: "4,5",
        dev: 'Laptop kỹ sư 32GB (TS-0412), màn hình 27" (TS-0977)',
        acc: "Email, GitLab (maintainer), Jira, VPN, tài khoản dịch vụ CI",
        fwd: "30 ngày, quản lý đề nghị",
        recv: "Lê Minh Châu",
        items: "3 dự án, 2 kho mã, pipeline CI",
        card: "Thẻ nhân viên, vé xe máy 29B1-123.45",
        uni: "2 áo đồng phục, tủ số 14",
      }),
    ],
  },
  {
    id: "OFB-2612-004",
    name: "Hết hạn HĐ 31/12/2026 · Vận hành Hải Phòng",
    type: "multi",
    reason: "Hết hạn hợp đồng, không gia hạn",
    anchorDate: "2026-12-31",
    status: "draft",
    updatedAt: "17/11/2026 11:05",
    people: [person("Lý Minh Khang", "Nhân viên vận hành", "Phòng Vận hành", "Ngô Đức Hùng", "Excel", { contract: "HĐ dưới 12 tháng" }), person("Cao Văn Lực", "Nhân viên vận hành", "Phòng Vận hành", "Ngô Đức Hùng", "Excel", { contract: "HĐ dưới 12 tháng" })],
  },
  { id: "OFB-2611-012", name: "Nghỉ việc · Phạm Quỳnh Anh", type: "single", reason: "Nhân viên xin nghỉ", anchorDate: "2026-11-20", status: "running", updatedAt: "17/11/2026 08:20", people: [person("Phạm Quỳnh Anh", "Chuyên viên kinh doanh", "Phòng Kinh doanh", "Đặng Văn Toàn", "Đơn nghỉ việc", { contract: "HĐ xác định thời hạn 12–36 tháng", submit: "2026-10-20" })] },
  { id: "OFB-2611-010", name: "Không đạt thử việc · Vũ Đức Tài", type: "single", reason: "Không đạt thử việc", anchorDate: "2026-11-19", status: "running", updatedAt: "16/11/2026 17:05", people: [person("Vũ Đức Tài", "Chuyên viên dữ liệu", "Phòng Phát triển phần mềm", "Trần Thị Bình", "Quản lý đề xuất", { contract: "Thử việc" })] },
  { id: "OFB-2612-007", name: "Chuyển pháp nhân · Đỗ Minh Quân", type: "single", reason: "Chuyển sang pháp nhân khác", anchorDate: "2026-12-31", status: "draft", updatedAt: "15/11/2026 10:30", people: [person("Đỗ Minh Quân", "Trưởng nhóm kiểm thử", "Phòng Kiểm thử", "Phan Quốc Bảo", "Nhập tay", { contract: "HĐ không xác định thời hạn" })] },
  { id: "OFB-2611-006", name: "Nghỉ hưu · Nguyễn Văn Bình", type: "single", reason: "Nghỉ hưu", anchorDate: "2026-11-13", status: "done", updatedAt: "14/11/2026 10:00", people: [person("Nguyễn Văn Bình", "Kế toán viên", "Phòng Kế toán", "Bùi Quang Huy", "Nhập tay", { contract: "HĐ không xác định thời hạn" })] },
]
