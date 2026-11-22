import { RefreshCw } from "lucide-react"

import { StatusBadge } from "@/shared/components/status-badge"
import type { TrackerConfig } from "@/shared/journey-tracker/types"
import { ONB_PEOPLE, onbTrackMessages, onbTrackTasks } from "@/modules/onboarding/mocks/tracker.data"

const all = { ch: ["chung", "noibo"] as const, priv: true }
const back = { ch: ["noibo", "chung"] as const, priv: true }

/** Cấu hình màn theo dõi chung onboarding (P-ONB-11) cho hồ sơ ONB-2611-014. */
export const onbTrackerConfig: TrackerConfig = {
  id: "Onboarding › Theo dõi chung · ONB-2611-014",
  subject: "nv",
  hr: "hr",
  clock: new Date(2026, 10, 17, 12, 10),
  logDay: "17/11/2026",
  logStartMinutes: 12 * 60 + 10,
  P: ONB_PEOPLE,
  ROLE: {
    hr: { ch: [...all.ch], priv: true },
    nv: { ch: ["chung"], priv: false },
    ql: { ch: [...all.ch], priv: true },
    ad: { ch: [...all.ch], priv: true },
    it: { ch: [...back.ch], priv: true },
    hc: { ch: [...back.ch], priv: true },
    cb: { ch: [...back.ch], priv: true },
    ld: { ch: [...back.ch], priv: true },
  },
  phases: [
    { k: 0, name: "Khởi tạo hồ sơ", date: "06/11/2026" },
    { k: 1, name: "Chuẩn bị trước ngày đầu", date: "06/11 – 17/11" },
    { k: 2, name: "Ngày đầu", date: "Thứ Tư 18/11" },
    { k: 3, name: "Tuần đầu", date: "19/11 – 25/11" },
    { k: 4, name: "Hội nhập 30-60-90", date: "26/11 – 06/01/2027" },
    { k: 5, name: "Đóng hồ sơ", date: "06/01/2027" },
  ],
  tasks: onbTrackTasks,
  messages: onbTrackMessages,
  seen: { chung: 6, noibo: 5 },
  pin: () => ({
    time: "08:30, Thứ Tư 18/11/2026",
    place: "Sảnh tầng 1, Toà A, Hà Nội",
    meet: "Mai Phương (HR) · 0912 345 678",
    park: "Hầm B1, khu xe máy, cổng phía Đông",
    bring: "Bản gốc CCCD, bằng đại học",
    dress: "Lịch sự, công sở",
    ver: "2",
    upd: "16/11/2026 15:10",
    ack: "",
  }),
  pinTitle: "Thông tin chính · ngày đầu",
  pinFields: [
    { key: "time", label: "Giờ có mặt", strong: true, required: true },
    { key: "place", label: "Địa điểm", required: true },
    { key: "meet", label: "Người đón", required: true },
    { key: "park", label: "Gửi xe" },
    { key: "bring", label: "Mang theo" },
    { key: "dress", label: "Trang phục" },
  ],
  pinNote: "Mọi bên xem cùng một nội dung.",
  pinPhase: 2,
  title: (me) => (me ? "Hành trình onboarding của bạn" : "Hành trình onboarding · Phạm Thu Trang"),
  description: (me) =>
    me
      ? "Theo dõi những việc bạn cần làm và những gì công ty đang chuẩn bị cho bạn. Có câu hỏi, hãy gửi ở mục Trao đổi."
      : "ONB-2611-014 · Chuyên viên tuyển dụng · Phòng Nhân sự · Hà Nội · Quản lý Lê Hồng Nhung · Buddy Đỗ Thanh Hà",
  status: (
    <StatusBadge tone="processing" icon={RefreshCw}>
      Đang chuẩn bị
    </StatusBadge>
  ),
  tag: (pin) => `Đi làm ${pin.time.split(", ")[1] ?? pin.time}`,
  groupOf: (o) => (["it", "hc", "an"].includes(o) ? "Back-office" : ["hr", "ad", "cb"].includes(o) ? "Phòng Nhân sự" : o === "nv" ? "Nhân viên mới" : o === "ld" ? "L&D" : "Quản lý và buddy"),
  othersHeading: "Công ty đang chuẩn bị cho bạn",
  othersWho: () => "Công ty chuẩn bị",
  subjectDoingLabel: "Đang chuẩn bị",
  readyText: "đã sẵn sàng",
  actions: (t) =>
    t.own === "it" || t.own === "hc"
      ? { update: true, doneLabel: "Hoàn thành" }
      : t.own === "nv"
        ? t.code === "NV-04" || t.code === "NV-05"
          ? { update: false, doneLabel: "", note: "Làm vào ngày đầu" }
          : { update: false, doneLabel: "Đánh dấu xong" }
        : { update: false, doneLabel: "Xong" },
  results: {
    "IT-01": { kind: "txt", label: "Mã tài sản" },
    "IT-02": { kind: "txt", label: "Tên tài khoản" },
    "IT-04": { kind: "txt", label: "Ghi chú bàn giao" },
    "HC-03": { kind: "txt", label: "Số lượng, size" },
    "HC-04": { kind: "txt", label: "Số vé xe" },
  },
  updateDefault: { "IT-01": "Đã nhận laptop từ kho lúc 11:50, đang cài phần mềm. Dự kiến bàn giao 08:30 sáng 18/11." },
  chNote: {
    chung: "Kênh chung: nhân viên mới, HR, quản lý, buddy và back-office cùng thấy.",
    noibo: "Kênh nội bộ: chỉ HR, quản lý, buddy và back-office. Nhân viên mới không thấy.",
  },
  placeholder: {
    chung: "Nhập nội dung. Mọi bên, kể cả nhân viên mới, sẽ thấy tin này.",
    noibo: "Nhập nội dung. Gõ @tên để nhắc một người. Nhân viên mới không thấy kênh này.",
  },
  aiTip: ({ role, pin, unansweredCount }) =>
    unansweredCount > 0 && (role === "hr" || role === "ql")
      ? {
          text: "Câu hỏi của Phạm Thu Trang lúc 09:05 chưa được trả lời. Thông tin chính đã có chỗ gửi xe; IT đã chuẩn bị máy nên Trang không cần mang laptop.",
          draft: `Chào Trang, em gửi xe máy ở ${pin.park}; đưa email nhắc ngày đầu cho bảo vệ để nhận vé tạm. Em không cần mang laptop cá nhân, IT đã chuẩn bị máy cho em. Hẹn em ${pin.time.split(",")[0]} ở ${pin.place.split(",")[0].toLowerCase()}.`,
          task: "HR-06",
          ch: "chung",
          label: "Chèn nháp trả lời",
        }
      : null,
  initialPhase: 1,
}
