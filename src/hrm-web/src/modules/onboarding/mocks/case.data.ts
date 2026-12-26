import { addWorkingDays } from "@/shared/lib/dates"
import { DEMO_TODAY } from "@/config/demo-clock.config"

/** Hồ sơ onboarding từng người (bảng tổng quan, P-ONB-04). Dữ liệu mẫu từ prototype ver-2. */

export const SIDES = { hr: "HR Onboarding", ad: "HR Admin và C&B", bo: "Back-office", ql: "Quản lý và buddy", nv: "Nhân viên mới", ld: "L&D" } as const
export type Side = keyof typeof SIDES
export type TaskState = "chua" | "danglam" | "cho" | "xong" | "na"

/** [mã, bên, tên, hạn theo ngày làm việc so với D0, bắt buộc, sinh ticket] */
const T: [string, Side, string, number, boolean, boolean][] = [
  ["HR-02", "hr", "Gửi thư chào mừng và thông tin onboarding", -7, true, false],
  ["HR-03", "hr", "Xác nhận lại ngày đi làm", -3, true, false],
  ["HR-04", "hr", "Gửi thư nhắc ngày đầu: gửi xe, trang phục, lịch", -1, true, false],
  ["HR-05", "hr", "Thông báo nhân sự mới cho phòng ban", -1, true, false],
  ["HR-06", "hr", "Đón, phát thẻ, hướng dẫn vị trí và chỗ gửi xe", 0, true, false],
  ["HR-08", "hr", "Hướng dẫn ký hợp đồng, cam kết bảo mật, nội quy", 0, true, false],
  ["HR-09", "hr", "Dẫn về phòng ban, bàn giao cho quản lý", 0, true, false],
  ["HR-07", "hr", "Buổi định hướng: công ty, policy, phòng ban hỗ trợ", 2, true, false],
  ["HR-10", "hr", "Đào tạo hội nhập (cùng L&D)", 7, true, false],
  ["HR-11", "hr", "Kiểm tra hồ sơ còn thiếu, nhắc bổ sung", 7, true, false],
  ["AD-01", "ad", "Rà kết quả OCR, xác nhận hồ sơ bản mềm", -2, true, false],
  ["AD-02", "ad", "Đối chiếu bản cứng, trả bản gốc", 0, true, false],
  ["AD-03", "ad", "Tạo hồ sơ nhân viên, cấp mã nhân viên", -3, true, false],
  ["CB-01", "ad", "Soạn hợp đồng thử việc", -2, true, true],
  ["CB-02", "ad", "Thu mã số thuế, người phụ thuộc, tài khoản lương", 7, true, true],
  ["CB-04", "ad", "Đưa vào kỳ công, kỳ lương", 0, true, true],
  ["IT-01", "bo", "Chuẩn bị laptop theo cấu hình vị trí", -2, true, true],
  ["IT-02", "bo", "Tạo tài khoản, email, nhóm quyền", -1, true, true],
  ["IT-03", "bo", "Cài phần mềm, cấp license theo vị trí", -1, false, true],
  ["IT-04", "bo", "Bàn giao thiết bị, hướng dẫn bảo mật", 0, true, true],
  ["HC-01", "bo", "Bố trí chỗ ngồi", -2, true, true],
  ["HC-02", "bo", "Làm thẻ nhân viên, thẻ ra vào", -1, true, true],
  ["HC-03", "bo", "Cấp đồng phục theo size đã khai", 0, false, true],
  ["HC-04", "bo", "Đăng ký vé xe, chỗ gửi xe", -1, false, true],
  ["AN-01", "bo", "Đăng ký ra vào toà nhà, báo lễ tân", -1, true, true],
  ["QL-01", "ql", "Chỉ định buddy", -5, true, false],
  ["QL-02", "ql", "Xác nhận thiết bị, phần mềm, quyền cho vị trí", -5, true, false],
  ["QL-03", "ql", "Lập kế hoạch hội nhập, lộ trình 30-60-90", -1, true, false],
  ["QL-04", "ql", "Giới thiệu nhân viên mới với team", 0, true, false],
  ["QL-05", "ql", "Hướng dẫn policy và cách làm việc của phòng", 3, true, false],
  ["QL-07", "ql", "Check-in 1-1 tuần đầu", 7, true, false],
  ["NV-01", "nv", "Đồng ý xử lý dữ liệu cá nhân", -5, true, false],
  ["NV-02", "nv", "Nộp bản mềm hồ sơ cá nhân", -3, true, false],
  ["NV-03", "nv", "Khai liên hệ khẩn cấp, size đồng phục, biển số xe", -3, true, false],
  ["NV-05", "nv", "Ký hợp đồng, cam kết bảo mật, nội quy", 0, true, false],
  ["NV-06", "nv", "Đọc và xác nhận policy, nội quy", 3, true, false],
  ["NV-09", "nv", "Hoàn thành bài thu hoạch định hướng", 5, true, false],
  ["LD-01", "ld", "Xếp lịch đào tạo hội nhập theo đợt", -3, true, false],
  ["LD-02", "ld", "Gán khoá hội nhập và bài test trên LMS", 0, true, false],
]
/** Điều kiện sẵn sàng ngày đầu (BR-ONB-06). */
export const READY_CODES = ["HR-02", "HR-03", "AD-01", "AD-03", "CB-01", "IT-01", "IT-02", "HC-01", "HC-02", "AN-01", "QL-01", "QL-03", "NV-02"]

/** `required`: must be present before the case closes; `deferrable`: the new hire may submit it later. */
export type DocType = { code: string; name: string; required: boolean; deferrable: boolean }
export const DOC_TYPES: DocType[] = [
  { code: "DOC-01", name: "CCCD / Căn cước", required: true, deferrable: false },
  { code: "DOC-02", name: "Sơ yếu lý lịch", required: true, deferrable: true },
  { code: "DOC-03", name: "Bằng cấp cao nhất", required: true, deferrable: true },
  { code: "DOC-05", name: "Giấy khai sinh", required: true, deferrable: true },
  { code: "DOC-06", name: "Giấy khám sức khoẻ", required: true, deferrable: true },
  { code: "DOC-07", name: "Ảnh thẻ", required: true, deferrable: false },
  { code: "DOC-10", name: "Tài khoản ngân hàng", required: true, deferrable: true },
  { code: "DOC-09", name: "Mã số thuế cá nhân", required: false, deferrable: true },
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
  { id: "ONB-2611-014", processId: "PRC-2611-014", name: "Phạm Thu Trang", position: "Chuyên viên tuyển dụng", dept: "Phòng Nhân sự", location: "Hà Nội · Toà A", manager: "Lê Hồng Nhung", buddy: "Đỗ Thanh Hà", contract: "Thử việc 60 ngày", d0: D(18, 11), state: "chuanbi", template: "Khối văn phòng · Hà Nội · v2", st: { "AD-01": "cho", "IT-01": "danglam", "IT-02": "danglam", "QL-03": "xong", "HC-02": "xong", "AN-01": "xong", "HR-05": "xong", "HC-04": "na", "IT-03": "na" }, docs: { "DOC-01": "nop", "DOC-02": "nop", "DOC-03": "nop", "DOC-05": "no", "DOC-06": "ok", "DOC-07": "ok", "DOC-10": "nop", "DOC-09": "nop" }, deferredDue: { "DOC-05": "18/12/2026" }, docFlags: { "DOC-01": "1 trường dưới ngưỡng tin cậy", "DOC-03": "Bất nhất ngày sinh với CCCD" }, mail: { welcome: "09/11/2026 09:02" }, history: [
    { who: "Hệ thống", what: "nhắc IT · Phạm Minh Khoa: IT-01 trễ hạn 1 ngày", at: "17/11/2026 08:00" },
    { who: "Lễ tân Toà A", what: "hoàn thành AN-01 đăng ký ra vào", at: "16/11/2026 16:20" },
    { who: "Phạm Thu Trang", what: "nộp 6 giấy tờ trên cổng nhân viên mới; AI gắn 2 cờ", at: "13/11/2026 21:14" },
    { who: "Lê Hồng Nhung", what: "chỉ định buddy Đỗ Thanh Hà (QL-01)", at: "11/11/2026 10:05" },
    { who: "Mai Phương", what: "gửi thư chào mừng (HR-02)", at: "09/11/2026 09:02" },
    { who: "Mai Phương", what: "chốt hồ sơ từ mẫu Khối văn phòng · Hà Nội · v2; phát 12 ticket", at: "06/11/2026 15:30" },
  ] },
  { id: "ONB-2611-015", processId: "PRC-2611-015", name: "Đặng Quốc Huy", position: "Kế toán thuế", dept: "Phòng Kế toán", location: "TP.HCM · Toà Sài Gòn", manager: "Võ Thị Hạnh", buddy: "Phan Minh Tâm", contract: "Thử việc 60 ngày", d0: D(18, 11), state: "sansang", template: "Khối văn phòng · TP.HCM · v2", st: {}, docs: { "DOC-01": "ok", "DOC-02": "ok", "DOC-03": "ok", "DOC-05": "ok", "DOC-06": "ok", "DOC-07": "ok", "DOC-10": "ok", "DOC-09": "ok" }, mail: { welcome: "09/11/2026 08:55", firstday: "17/11/2026 08:30" } },
  { id: "ONB-2611-011", processId: "PRC-2612-001", name: "Nguyễn Hoàng Nam", position: "Kỹ sư phần mềm", dept: "Phòng Phát triển phần mềm", location: "Hà Nội · Toà A", manager: "Trần Thị Bình", buddy: "Lê Minh Châu", contract: "Thử việc 60 ngày", d0: D(1, 12), state: "chuanbi", template: "Khối Công nghệ · Hà Nội · v3", st: { "QL-01": "xong", "QL-02": "xong", "NV-01": "xong", "NV-02": "xong", "NV-03": "xong", "AD-01": "cho", "IT-01": "chua", "IT-02": "danglam", "CB-01": "danglam" }, docs: { "DOC-01": "ok", "DOC-02": "ok", "DOC-03": "nop", "DOC-05": "chua", "DOC-06": "no", "DOC-07": "ok", "DOC-10": "ok", "DOC-09": "chua" }, deferredDue: { "DOC-06": "31/12/2026" }, mail: {} },
  { id: "ONB-2611-009", processId: "PRC-2611-009", name: "Trương Gia Bảo", position: "Thiết kế UI", dept: "Phòng Phát triển phần mềm", location: "Hà Nội · Toà A", manager: "Trần Thị Bình", buddy: "Hoàng Thu Hà", contract: "Thử việc 60 ngày", d0: D(17, 11), state: "hoinhap", template: "Khối Công nghệ · Hà Nội · v3", st: {}, docs: { "DOC-01": "goc", "DOC-02": "goc", "DOC-03": "goc", "DOC-05": "ok", "DOC-06": "ok", "DOC-07": "ok", "DOC-10": "ok", "DOC-09": "ok" }, mail: { welcome: "06/11/2026 09:10", firstday: "16/11/2026 08:30" } },
  { id: "ONB-2610-031", processId: "PRC-2610-031", name: "Lý Minh Khang", position: "Nhân viên vận hành", dept: "Phòng Hạ tầng", location: "Hải Phòng · Nhà máy", manager: "Ngô Đức Hùng", buddy: "Đinh Quang Vinh", contract: "Thử việc 30 ngày", d0: D(3, 11), state: "hoinhap", template: "Vận hành · Hải Phòng · v1", st: { "HR-11": "danglam" }, docs: { "DOC-01": "goc", "DOC-02": "goc", "DOC-03": "no", "DOC-05": "goc", "DOC-06": "ok", "DOC-07": "ok", "DOC-10": "ok", "DOC-09": "ok" }, deferredDue: { "DOC-03": "03/12/2026" }, mail: { welcome: "27/10/2026 09:00", firstday: "02/11/2026 08:30" } },
  { id: "ONB-2611-017", processId: "PRC-2612-001", name: "Hồ Ngọc Ánh", position: "Kỹ sư kiểm thử", dept: "Phòng Kiểm thử", location: "Hà Nội · Toà A", manager: "Trần Thị Bình", buddy: "", contract: "Thử việc 60 ngày", d0: D(8, 12), state: "nhap", template: "Khối Công nghệ · Hà Nội · v3", st: {}, docs: {}, mail: {} },
  { id: "ONB-2611-012", processId: "", name: "Vũ Đức Tài", position: "Chuyên viên dữ liệu", dept: "Phòng Phát triển phần mềm", location: "Hà Nội · Toà A", manager: "Trần Thị Bình", buddy: "", contract: "Thử việc 60 ngày", d0: D(24, 11), state: "huy", template: "Khối Công nghệ · Hà Nội · v3", st: {}, docs: {}, mail: {}, cancel: "Ứng viên báo không nhận việc ngày 13/11/2026" },
]

const OWNER: Record<string, (c: OnbCase) => string> = {
  IT: () => "IT · Phạm Minh Khoa",
  HC: () => "Hành chính · Nguyễn Thị Hoa",
  AN: () => "Lễ tân Toà A",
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
