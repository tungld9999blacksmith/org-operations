import { RefreshCw } from "lucide-react"

import { StatusBadge } from "@/shared/components/status-badge"
import type { TrackerConfig } from "@/shared/journey-tracker/types"
import { OFB_PEOPLE, ofbTrackMessages, ofbTrackTasks } from "@/modules/offboarding/mocks/tracker.data"
import { OFB_TRACK_CLOCK } from "@/config/demo-clock.config"

/** Cấu hình màn tiến độ chung offboarding (P-OFB-08) cho hồ sơ OFB-2612-001. Việc, tin nhạy cảm chỉ vai trò priv (BR-OFB-12). */
export const ofbTrackerConfig: TrackerConfig = {
  id: "Offboarding › Tiến độ chung · OFB-2612-001",
  subject: "nv",
  hr: "hr",
  clock: OFB_TRACK_CLOCK,
  logDay: "18/11/2026",
  logStartMinutes: 10 * 60 + 5,
  P: OFB_PEOPLE,
  ROLE: {
    hr: { ch: ["chung", "noibo"], priv: true },
    nv: { ch: ["chung"], priv: true },
    nb: { ch: ["chung"], priv: false },
    ql: { ch: ["chung", "noibo"], priv: false },
    it: { ch: ["noibo", "chung"], priv: false },
    hc: { ch: ["noibo", "chung"], priv: false },
    kt: { ch: ["noibo", "chung"], priv: true },
    cb: { ch: ["noibo", "chung"], priv: true },
  },
  phases: [
    { k: 0, name: "Khởi tạo", date: "30/10 – 05/11" },
    { k: 1, name: "Bàn giao công việc", date: "06/11 – 14/12" },
    { k: 2, name: "Clearance, exit interview", date: "đến 11/12" },
    { k: 3, name: "Ngày làm việc cuối", date: "Thứ Ba 15/12" },
    { k: 4, name: "Quyết toán, giấy tờ", date: "16/12 – 04/01/2027" },
    { k: 5, name: "Đóng hồ sơ", date: "04/01/2027" },
  ],
  tasks: ofbTrackTasks,
  messages: ofbTrackMessages,
  seen: { chung: 5, noibo: 2 },
  pin: () => ({
    lwd: "Thứ Ba 15/12/2026",
    dev: "10:00 · Phòng IT, tầng 5",
    hc: "11:00 · Hành chính, tầng 1",
    sign: "15:00 · Phòng Nhân sự, tầng 4",
    lock: "17:30 · email chuyển tiếp 30 ngày về quản lý",
    contact: "Mai Phương (HRBP) · 0912 345 678",
    ver: "1",
    upd: "17/11/2026 16:40",
    ack: "",
  }),
  pinTitle: "Thông tin chính · ngày làm việc cuối",
  pinFields: [
    { key: "lwd", label: "Ngày cuối", strong: true, required: true },
    { key: "dev", label: "Trả thiết bị", required: true },
    { key: "hc", label: "Trả thẻ, đồ" },
    { key: "sign", label: "Ký giấy tờ", required: true },
    { key: "lock", label: "Khoá tài khoản" },
    { key: "contact", label: "Liên hệ" },
  ],
  pinNote: "Đổi LWD thì lịch thu hồi và giờ khoá tài khoản đổi theo.",
  pinPhase: 3,
  title: (me) => (me ? "Tiến độ nghỉ việc của bạn" : "Tiến độ offboarding · Lê Văn Đức"),
  description: (me) =>
    me
      ? "Theo dõi việc của bạn và những gì các bộ phận đang làm cho bạn. Có câu hỏi, gửi ở mục Trao đổi."
      : "OFB-2612-001 · Nhân viên xin nghỉ · Kỹ sư phần mềm · Phòng Phát triển phần mềm · Quản lý Trần Thị Bình · Người nhận Lê Minh Châu",
  status: <StatusBadge tone="processing" icon={RefreshCw}>Đang chạy</StatusBadge>,
  tag: (pin) => `LWD ${pin.lwd}`,
  groupOf: (o) => (["it", "hc"].includes(o) ? "IT, Hành chính" : ["hr", "cb"].includes(o) ? "Phòng Nhân sự, C&B" : o === "nv" ? "Người nghỉ" : o === "nb" ? "Người nhận bàn giao" : o === "kt" ? "Kế toán" : o === "ld" ? "L&D" : "Quản lý"),
  othersHeading: "Các bộ phận đang làm",
  othersWho: (p) => `${p.role} thực hiện`,
  subjectDoingLabel: "Đang làm",
  readyText: "đã xong",
  actions: (t) => (t.own === "nv" && t.ph === 3 ? { update: false, doneLabel: "Đánh dấu xong" } : { update: true, doneLabel: t.code === "KT-01" ? "Xác nhận" : "Hoàn thành" }),
  results: {
    "KT-01": { kind: "clearance", label: "Khoản và căn cứ", value: "Tạm ứng 3.000.000 đ · TU-1123" },
    "IT-02": { kind: "sel", label: "Tình trạng khi nhận lại", options: ["Tốt, đủ phụ kiện", "Hỏng, chuyển Kế toán", "Thiếu, chuyển Kế toán"] },
    "HC-01": { kind: "txt", label: "Đã thu hồi", value: "Thẻ NV-2019-0331, vé xe 29B1-123.45, 2 áo, tủ 14" },
    "IT-03": { kind: "txt", label: "Thời điểm khoá, chuyển tiếp", value: "Khoá 17:30 15/12; chuyển tiếp đến 14/01/2027" },
    "CB-01": { kind: "txt", label: "Số quyết định", value: "QĐ-NS-2026-1215" },
    "IT-01": { kind: "txt", label: "Đã chuyển", value: "maintainer payment-api, crm-sync; Vault ci-bot" },
    "CB-03": { kind: "txt", label: "Ngày thanh toán" },
  },
  updateDefault: { "IT-00": "Đã rà xong GitLab và Vault; còn Jira, Confluence. Dự kiến xong 16:00 hôm nay.", "NV-02": "Đã gửi 3/8 hạng mục; đang soạn mô tả kho mã crm-sync." },
  chNote: {
    chung: "Kênh chung: người nghỉ, người nhận bàn giao, HR, quản lý và các bộ phận cùng thấy.",
    noibo: "Kênh nội bộ: HR, quản lý và các bộ phận. Người nghỉ, người nhận không thấy. Tin về công nợ chỉ HR, C&B, Kế toán thấy.",
  },
  placeholder: {
    chung: "Nhập nội dung. Mọi bên, kể cả người nghỉ, sẽ thấy tin này.",
    noibo: "Nhập nội dung. Gõ @tên để nhắc một người. Người nghỉ không thấy kênh này.",
  },
  privacyNote: "Một số việc về công nợ, quyết toán, exit interview chỉ HR, C&B, Kế toán và người nghỉ xem được.",
  aiTip: ({ role, unansweredCount }) => {
    if (role === "hr")
      return {
        text: `2 việc có thể làm chậm bàn giao: IT-00 trễ 1 ngày (rà quyền ngoài Sổ cấp phát); hạng mục "Báo cáo nội bộ Q4" bị trả lại vì thiếu quyền kho dữ liệu. Kế toán đã ghi 1 khoản tồn, hạn chứng từ 10/12.${unansweredCount ? " Có câu hỏi của Đức chưa được trả lời." : ""}`,
        draft: "@Vũ Thị Hằng IT-00 đang trễ 1 ngày. Chị cập nhật giúp em danh sách quyền ngoài Sổ cấp phát trước 17:00 hôm nay để em chốt lịch thu hồi 15/12 nhé.",
        task: "IT-00",
        ch: "noibo",
        label: "Chèn nháp nhắc IT",
      }
    if (role === "ql")
      return {
        text: "Bàn giao: 1/8 hạng mục đã được nhận, 1 bị trả lại do thiếu quyền kho dữ liệu doanh thu cho Nguyễn Tuấn Anh. Bạn là người đề nghị IT cấp quyền.",
        draft: "@Vũ Thị Hằng chị đề nghị cấp quyền đọc kho dữ liệu doanh thu cho Nguyễn Tuấn Anh trước 10/12 để nhận bàn giao \"Báo cáo nội bộ Q4\" từ Đức.",
        task: "NV-02",
        ch: "noibo",
        label: "Chèn nháp đề nghị cấp quyền",
      }
    if (role === "nv") return { text: "Việc gần nhất của bạn: gửi nốt hạng mục bàn giao trước 03/12 và nộp chứng từ tạm ứng trước 10/12. Ngày 15/12 bạn chuyển tài liệu cá nhân trước 17:00.", link: "/my-offboarding", label: "Mở cổng nghỉ việc" }
    if (role === "nb") return { text: "Bạn còn 5 hạng mục chờ xác nhận, hạn 11/12. Buổi walkthrough Payment v2 lúc 14:00 ngày 24/11.", link: "/handover", label: "Mở màn nhận bàn giao" }
    if (role === "it")
      return {
        text: "IT-00 đang trễ 1 ngày. Ngày 15/12: nhận lại thiết bị 10:00, khoá tài khoản 17:30 và bật chuyển tiếp email 30 ngày (quản lý đã đề nghị, có log).",
        draft: "Đã rà xong quyền ngoài Sổ cấp phát: maintainer payment-api, crm-sync; ci-bot. Đã đưa vào ticket IT-01 và IT-03.",
        task: "IT-00",
        ch: "noibo",
        label: "Chèn nháp cập nhật",
      }
    if (role === "kt") return { text: 'Khoản tồn: tạm ứng 3.000.000 đ (TU-1123), chờ Đức nộp chứng từ trước 10/12. Quá hạn không phản hồi sẽ bị leo thang, không tự coi là "không tồn".' }
    if (role === "cb") return { text: "Ngày 15/12 15:00 bạn ký biên bản với Đức (thay Lê Thanh Mai đang nghỉ phép). Hạn thanh toán 04/01/2027." }
    return null
  },
  countdown: ({ role, visible }) => {
    const isDone = (s: string) => s === "xong" || s === "na" || s === "ton"
    const mine = visible.filter((t) => t.own === role && !isDone(t.st))
    const me = role === "nv"
    return (
      <div className="grid grid-cols-1 gap-3 md:grid-cols-3">
        <div className="rounded-xl border border-stroke2 bg-bg1 p-4">
          <div className="hrm-caption">Đến ngày làm việc cuối</div>
          <div className="hrm-title3">19 ngày làm việc</div>
          <div className="hrm-caption">Khoá tài khoản 17:30 ngày 15/12</div>
        </div>
        <div className="rounded-xl border border-stroke2 bg-bg1 p-4">
          <div className="hrm-caption">{me ? "Việc của bạn còn mở" : "Việc của tôi còn mở"}</div>
          <div className="hrm-title3">{mine.length}</div>
          <div className="hrm-caption">{mine.length ? `Gần nhất: ${me ? mine[0].nv : mine[0].name} · hạn ${mine[0].due}` : "Không có việc đang chờ bạn"}</div>
        </div>
        <div className="rounded-xl border border-stroke2 bg-bg1 p-4">
          <div className="hrm-caption">Tiến độ toàn hồ sơ</div>
          <div className="hrm-title3">{visible.filter((t) => isDone(t.st)).length}/{visible.length}</div>
          <div className="hrm-caption">Hạn thanh toán 04/01/2027 (LWD + 14 ngày làm việc)</div>
        </div>
      </div>
    )
  },
  initialPhase: 1,
}
