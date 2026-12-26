import type { IntakeSamples } from "@/shared/process-engine/config"

/** Sample intake results for the offboarding editor. All people are fictional. */
export const PEOPLE_DEPTS = ["Phòng Nhân sự", "Phòng Kế toán", "Phòng Phát triển phần mềm", "Phòng Hạ tầng", "Phòng Kiểm thử", "Phòng Thiết kế", "Phòng Kinh doanh", "Phòng Vận hành"]

export const INTAKE_SAMPLES: IntakeSamples = {
  system: {
    text: "Tìm thấy 1 đơn nghỉ việc đã duyệt, chưa thuộc hồ sơ nào:",
    rows: [{ name: "Tống Gia Hân", title: "Chuyên viên thiết kế", dept: "Phòng Thiết kế", manager: "Nguyễn Đức Hùng", source: "Đơn nghỉ việc" }],
  },
  excel: [
    { name: "Lưu Bá Tùng", title: "Kỹ sư hạ tầng", dept: "Phòng Hạ tầng", source: "Excel" },
    { name: "Châu Mỹ Duyên", title: "Kế toán viên", dept: "Phòng Kế toán", source: "Excel" },
  ],
  ocr: {
    file: "Don_nghi_viec_Tong_Gia_Han.pdf",
    text: "• Ngày gửi đơn và lý do nghỉ cần HR kiểm tra lại trên bản gốc.\nPhòng ban chưa đọc được rõ, bạn bổ sung sau khi thêm.",
    rows: [{ name: "Tống Gia Hân", title: "Chuyên viên thiết kế", dept: "", source: "OCR", hint: "Họ tên 97% · Chức danh 90%" }],
  },
  paste: "Lưu Bá Tùng - Kỹ sư hạ tầng - Phòng Hạ tầng\nChâu Mỹ Duyên - Kế toán viên - Phòng Kế toán",
}
