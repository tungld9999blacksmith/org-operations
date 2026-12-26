/** Dữ liệu mẫu cổng người mới (P-ONB-12…18), khớp portal.html ver-2. Đồng hồ 17/11/2026 20:40. */
export const KEY_INFO = {
  time: "08:30, Thứ Tư 18/11/2026",
  place: "Sảnh tầng 1, Toà A, Hà Nội",
  meet: "Mai Phương (HR) · 0912 345 678",
  park: "Hầm B1, khu xe máy, cổng phía Đông. Đưa email nhắc ngày đầu cho bảo vệ để nhận vé tạm.",
  bring: "Bản gốc CCCD, bằng đại học để đối chiếu",
  dress: "Lịch sự, công sở",
}
export const SRC_KEY = "Thông tin ngày đầu · phiên bản 2, cập nhật 16/11/2026"

export type Contact = { k: string; ini: string; name: string; role: string; phone: string; mail: string; when: string }
export const CONTACTS: Contact[] = [
  { k: "hr", ini: "MP", name: "Mai Phương", role: "HR Onboarding", phone: "0912 345 678", mail: "phuong.mai@congty.vn", when: "Giấy tờ, ngày đầu, lịch định hướng, mọi việc chưa rõ hỏi ai" },
  { k: "ql", ini: "LN", name: "Lê Hồng Nhung", role: "Quản lý trực tiếp", phone: "0903 222 118", mail: "nhung.le@congty.vn", when: "Công việc, mục tiêu thử việc, lịch làm việc của phòng" },
  { k: "bd", ini: "TH", name: "Đỗ Thanh Hà", role: "Buddy", phone: "0936 410 552", mail: "ha.do@congty.vn", when: "Việc hằng ngày: công cụ, cách làm, đầu mối các phòng" },
  { k: "it", ini: "IT", name: "IT Helpdesk", role: "IT · Phạm Minh Khoa trực", phone: "Máy lẻ 1900", mail: "it-helpdesk@congty.vn", when: "Laptop, tài khoản, email, wifi, phần mềm" },
  { k: "cb", ini: "LM", name: "Lê Thanh Mai", role: "C&B", phone: "0904 776 230", mail: "mai.le@congty.vn", when: "Lương, bảo hiểm xã hội, thuế, tài khoản nhận lương" },
  { k: "lt", ini: "LT", name: "Lễ tân Toà A", role: "An ninh, lễ tân", phone: "024 3888 0101", mail: "—", when: "Ra vào toà nhà, gửi xe, khách đến" },
]

export type PortalDocState = "chua" | "nop" | "doc" | "xem" | "no" | "ok"
export type PortalDoc = { k: string; name: string; st: PortalDocState; note: string }
export const DOCS: PortalDoc[] = [
  { k: "cccd", name: "CCCD / Căn cước", st: "nop", note: "Đã nộp 13/11/2026 · Phòng Nhân sự đang kiểm tra" },
  { k: "syll", name: "Sơ yếu lý lịch", st: "nop", note: "Đã nộp 13/11/2026 · đang kiểm tra" },
  { k: "bang", name: "Bằng đại học", st: "nop", note: "Đã nộp 13/11/2026 · đang kiểm tra" },
  { k: "ks", name: "Giấy khai sinh", st: "no", note: "Bổ sung sau · hạn 18/12/2026" },
  { k: "sk", name: "Giấy khám sức khoẻ", st: "ok", note: "Đã chấp nhận 15/11/2026" },
  { k: "anh", name: "Ảnh thẻ 3×4", st: "ok", note: "Đã chấp nhận 15/11/2026" },
  { k: "nh", name: "Thông tin tài khoản ngân hàng", st: "nop", note: "Đã nộp 13/11/2026 · đang kiểm tra" },
  { k: "mst", name: "Mã số thuế cá nhân", st: "nop", note: "Đã nộp 13/11/2026 · đang kiểm tra" },
]
/** OCR mẫu khi người mới tải giấy khai sinh: [nhãn, giá trị, độ tin cậy, gợi ý]. */
export const OCR: Record<string, [string, string, number, string?][]> = {
  ks: [
    ["Họ và tên", "PHẠM THU TRANG", 99],
    ["Ngày sinh", "14/03/1995", 97],
    ["Nơi sinh", "Hải Hậu, Nam Định", 93],
    ["Họ tên cha", "Phạm Văn Hùng", 91],
    ["Họ tên mẹ", "", 72, "Vũ Thị Lan"],
  ],
}

export const POLICIES: { name: string; body: string[] }[] = [
  { name: "Nội quy lao động", body: ["Giờ làm việc 08:30 – 17:30, nghỉ trưa 12:00 – 13:00.", "Báo quản lý trước khi đi muộn hoặc về sớm; giải trình trên hệ thống trong ngày.", "Các hành vi bị xử lý kỷ luật và quy trình xử lý."] },
  { name: "Quy chế bảo mật thông tin", body: ["Dữ liệu ứng viên và nhân sự chỉ dùng cho công việc được giao.", "Không chuyển tài liệu nội bộ ra email hoặc thiết bị cá nhân.", "Báo IT ngay khi nghi ngờ lộ tài khoản."] },
  { name: "Quy chế chấm công", body: ["Chấm công bằng thẻ ở cổng Toà A khi vào và khi ra.", "Quên chấm: tạo ticket giải trình trong 2 ngày làm việc.", "Kỳ công chốt vào ngày làm việc cuối của tháng."] },
  { name: "Chính sách nghỉ phép", body: ["12 ngày phép năm, cộng 1 ngày mỗi 5 năm làm việc.", "Xin nghỉ qua ticket trên ứng dụng, quản lý duyệt.", "Trong thời gian thử việc, phép được tính theo tháng làm việc."] },
  { name: "Quy tắc ứng xử", body: ["Tôn trọng đồng nghiệp, ứng viên và đối tác.", "Không nhận quà có giá trị từ ứng viên hoặc đối tác.", "Báo Thanh tra nội bộ khi thấy sai phạm."] },
  { name: "Hướng dẫn an toàn toà nhà", body: ["Lối thoát hiểm ở hai đầu hành lang mỗi tầng.", "Điểm tập trung khi có báo cháy: sân trước Toà A.", "Đeo thẻ nhân viên khi ở trong toà nhà."] },
]

export type AgendaItem = { at: Date; end: string; where: string; who: string; what: string; bring: string }
const AG = (h: number, m: number, end: string, where: string, who: string, what: string, bring: string): AgendaItem => ({ at: new Date(2026, 10, 18, h, m), end, where, who, what, bring })
/** Lịch ngày đầu do HR lập; "việc tiếp theo" chọn bằng code từ lịch này, AI chỉ diễn đạt. */
export const AGENDA: AgendaItem[] = [
  AG(8, 30, "09:00", "Sảnh tầng 1, Toà A", "Mai Phương (HR) · 0912 345 678", "Gặp HR, nhận thẻ nhân viên, xem chỗ gửi xe", "Bản gốc CCCD, bằng đại học"),
  AG(9, 0, "11:00", "Phòng Sen, tầng 3 Toà A", "Trần Quốc Việt (L&D)", "Buổi định hướng hội nhập", "Sổ ghi chép"),
  AG(11, 0, "11:30", "Phòng IT, tầng 5 Toà A", "Phạm Minh Khoa (IT) · máy lẻ 1900", "Nhận laptop, đổi mật khẩu lần đầu, bật xác thực hai lớp", "Điện thoại để xác thực"),
  AG(11, 30, "12:00", "Phòng Nhân sự, tầng 4 Toà A", "Đoàn Thu Hương (HR Admin)", "Đối chiếu bản gốc giấy tờ, nhận lại ngay", "Bản gốc CCCD, bằng đại học"),
  AG(13, 30, "14:00", "Phòng Nhân sự, tầng 4 Toà A", "Lê Thanh Mai (C&B)", "Ký hợp đồng thử việc, cam kết bảo mật", "—"),
  AG(14, 30, "16:00", "Phòng Nhân sự, tầng 4 Toà A", "Lê Hồng Nhung (quản lý), Đỗ Thanh Hà (buddy)", "Về phòng, gặp quản lý và buddy, nhận lịch tuần đầu", "—"),
]

export const JOURNEY: [string, string, string, "done" | "cur" | ""][] = [
  ["Khởi tạo hồ sơ", "06/11/2026", "Phòng Nhân sự mở hồ sơ, gửi lời mời vào cổng", "done"],
  ["Chuẩn bị trước ngày đầu", "06/11 – 17/11", "Bạn nộp hồ sơ; công ty chuẩn bị máy, tài khoản, thẻ, chỗ ngồi", "cur"],
  ["Ngày đầu", "18/11/2026", "Gặp HR, định hướng, nhận máy, ký hợp đồng, gặp team", ""],
  ["Tuần đầu", "19/11 – 25/11", "Đào tạo hội nhập, đọc policy, bài thu hoạch, check-in với quản lý", ""],
  ["Hội nhập 30-60-90", "26/11 – 06/01/2027", "Làm theo lộ trình, buddy hỗ trợ, check-in mốc 30 và 60 ngày", ""],
  ["Hoàn tất onboarding", "06/01/2027", "Chuyển sang đánh giá kết thúc thử việc", ""],
]

export const SUGGESTIONS = ["Việc tiếp theo của tôi là gì?", "Ngày mai mấy giờ có mặt?", "Gửi xe ở đâu?", "Cần mang giấy tờ gì?", "Có cần mang laptop không?", "Tôi còn phải làm gì?", "Liên hệ ai khi cần?", "Lương trả ngày nào?"]

/** First week, 30-60-90 goals and personal details shown on the portal. */
export const FIRST_WEEK: [string, string][] = [
  ["T5 19", "Làm quen công cụ tuyển dụng (eHiring), đọc quy trình tuyển dụng"],
  ["T6 20", "Đào tạo hội nhập: quy trình nội bộ, 13:30"],
  ["T2 23", "Hướng dẫn policy của phòng · hạn xác nhận policy, nội quy"],
  ["T3 24", "Theo buddy dự 2 buổi phỏng vấn"],
  ["T4 25", "Check-in 1-1 với quản lý · hạn bài thu hoạch"],
]
export const GOALS: [string, string][] = [
  ["30 ngày", "Nắm quy trình tuyển dụng, tự sàng lọc CV cho 2 vị trí"],
  ["60 ngày", "Phụ trách trọn 1 vị trí từ đăng tin đến offer"],
  ["90 ngày", "Đề xuất 1 cải tiến cho quy trình tuyển dụng"],
]
/** Shown on the schedule only; it is not a task, so the "next step" card skips it. */
export const LUNCH = AG(12, 0, "13:00", "Căng tin tầng 2, Toà A", "Cùng team", "Ăn trưa cùng team", "—")

export type PersonalInfo = { eName: string; eRel: string; ePhone: string; vehicle: string; plate: string; size: string; addr: string }
export const PERSONAL_INFO: PersonalInfo = {
  eName: "Phạm Văn Hùng",
  eRel: "Bố",
  ePhone: "0987 654 321",
  vehicle: "Xe máy",
  plate: "29X1-234.56",
  size: "M",
  addr: "Số 12 ngõ 45 Hào Nam, Ô Chợ Dừa, Đống Đa, Hà Nội",
}
