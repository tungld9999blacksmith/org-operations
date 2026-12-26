import type { IntakeSamples } from "@/shared/process-engine/config"

/** Sample intake results from the prototype (hr.html). All people are fictional. */
export const PEOPLE_DEPTS = ["Phòng Nhân sự", "Phòng Kế toán", "Phòng Phát triển phần mềm", "Phòng Hạ tầng", "Phòng Kiểm thử", "Phòng Thiết kế"]

export const INTAKE_SAMPLES: IntakeSamples = {
  system: {
    text: "Tìm thấy 2 ứng viên đã nhận offer, chưa thuộc process nào:",
    rows: [
      { name: "Lê Quang Vinh", title: "Kỹ sư dữ liệu", dept: "Phòng Phát triển phần mềm", manager: "Trần Thị Bình", source: "eHiring" },
      { name: "Trịnh Hoài An", title: "Chuyên viên kiểm thử", dept: "Phòng Kiểm thử", manager: "Phan Quốc Bảo", source: "eHiring" },
    ],
  },
  excel: [
    { name: "Vương Thảo Vy", title: "Chuyên viên hành chính", dept: "Phòng Nhân sự", source: "Excel" },
    { name: "Kiều Văn Đạt", title: "Kỹ sư hạ tầng", dept: "Phòng Hạ tầng", source: "Excel" },
    { name: "Mạc Ngọc Bích", title: "Kế toán viên", dept: "Phòng Kế toán", source: "Excel" },
  ],
  ocr: {
    file: "CV_Ta_Minh_Khoi.pdf",
    text: "• Email khoi.ta@example.com · 95%\n• Điện thoại 0912 000 111 · 93%\nPhòng ban chưa đọc được rõ (60%), bạn bổ sung sau khi thêm. Tệp CV lưu vào hồ sơ cá nhân, không vào thư viện chung.",
    rows: [{ name: "Tạ Minh Khôi", title: "Kỹ sư phần mềm", dept: "", source: "OCR", hint: "Họ tên 98% · Chức danh 91%" }],
  },
  paste: "Đào Minh Quân - Kỹ sư phần mềm - Phòng Phát triển phần mềm\nPhí Thu Hà - Chuyên viên kế toán - Phòng Kế toán",
}
