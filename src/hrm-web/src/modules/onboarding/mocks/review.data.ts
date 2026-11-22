/** Kết quả OCR mẫu cho màn kiểm tra giấy tờ (P-ONB-06). kind: 1 định danh (luôn xác nhận), 0 thường, 2 văn bản tự do. */
export type OcrField = { key: string; label: string; value: string; confidence: number; kind: 0 | 1 | 2; box: { l: number; t: number; w: number; h: number } }
export type ReviewDoc = { code: string; name: string; fields: OcrField[] }

/** Ngưỡng tự điền (cấu hình, chờ Q-06). */
export const AUTO_FILL_THRESHOLD = 85

const F = (key: string, label: string, value: string, confidence: number, kind: 0 | 1 | 2, box: [number, number, number, number]): OcrField => ({
  key,
  label,
  value,
  confidence,
  kind,
  box: { l: box[0], t: box[1], w: box[2], h: box[3] },
})

export const REVIEW: Record<string, ReviewDoc[]> = {
  "ONB-2611-014": [
    {
      code: "DOC-01",
      name: "CCCD",
      fields: [
        F("hoTen", "Họ và tên", "PHẠM THU TRANG", 99, 1, [40, 22, 40, 9]),
        F("so", "Số định danh", "001195012345", 98, 1, [40, 34, 34, 9]),
        F("dob", "Ngày sinh", "14/03/1995", 97, 1, [40, 46, 22, 9]),
        F("gt", "Giới tính", "Nữ", 99, 0, [66, 46, 12, 9]),
        F("que", "Quê quán", "Xã Hải Hậu, Nam Định", 90, 0, [40, 58, 44, 9]),
        F("tru", "Nơi thường trú", "Số 12 ngõ 45 Hào Nam, Ô Chợ Dừa, Đống Đa, Hà Nội", 72, 0, [40, 70, 56, 12]),
        F("han", "Có giá trị đến", "14/03/2035", 96, 0, [6, 86, 26, 8]),
      ],
    },
    {
      code: "DOC-03",
      name: "Bằng đại học",
      fields: [
        F("hoTen", "Họ và tên", "Phạm Thu Trang", 98, 1, [40, 30, 36, 9]),
        F("dob", "Ngày sinh", "14/08/1995", 94, 1, [40, 42, 22, 9]),
        F("truong", "Trường", "Trường Đại học Kinh tế Quốc dân", 92, 0, [40, 14, 54, 10]),
        F("nganh", "Ngành", "Quản trị nhân lực", 95, 0, [40, 54, 34, 9]),
        F("xl", "Xếp loại", "Khá", 89, 0, [40, 66, 14, 9]),
        F("nam", "Năm tốt nghiệp", "2017", 97, 0, [60, 66, 14, 9]),
        F("sh", "Số hiệu bằng", "KTQD-17-04512", 81, 0, [6, 86, 30, 8]),
      ],
    },
    {
      code: "DOC-02",
      name: "Sơ yếu lý lịch",
      fields: [
        F("hoTen", "Họ và tên", "Phạm Thu Trang", 99, 1, [40, 16, 36, 9]),
        F("dob", "Ngày sinh", "14/03/1995", 96, 1, [40, 28, 22, 9]),
        F("dc", "Địa chỉ liên hệ", "Số 12 ngõ 45 Hào Nam, Đống Đa, Hà Nội", 88, 0, [40, 40, 54, 9]),
        F("qt", "Quá trình công tác", "", 0, 2, [6, 56, 88, 36]),
      ],
    },
    {
      code: "DOC-10",
      name: "Tài khoản ngân hàng",
      fields: [
        F("chu", "Chủ tài khoản", "PHAM THU TRANG", 97, 1, [40, 24, 36, 9]),
        F("stk", "Số tài khoản", "19034567890123", 96, 1, [40, 36, 40, 9]),
        F("nh", "Ngân hàng", "Techcombank", 99, 0, [40, 48, 30, 9]),
        F("cn", "Chi nhánh", "Hoàn Kiếm", 79, 0, [40, 60, 24, 9]),
      ],
    },
  ],
  "ONB-2611-011": [
    {
      code: "DOC-03",
      name: "Bằng đại học",
      fields: [
        F("hoTen", "Họ và tên", "Nguyễn Hoàng Nam", 99, 1, [40, 30, 38, 9]),
        F("dob", "Ngày sinh", "22/07/1999", 97, 1, [40, 42, 22, 9]),
        F("truong", "Trường", "Đại học Bách khoa Hà Nội", 96, 0, [40, 14, 50, 10]),
        F("nganh", "Ngành", "Kỹ thuật phần mềm", 95, 0, [40, 54, 34, 9]),
        F("xl", "Xếp loại", "Giỏi", 93, 0, [40, 66, 14, 9]),
        F("nam", "Năm tốt nghiệp", "2021", 98, 0, [60, 66, 14, 9]),
        F("sh", "Số hiệu bằng", "BK-21-08877", 90, 0, [6, 86, 30, 8]),
      ],
    },
  ],
}

export type ReviewFlag = { id: string; title: string; detail: string; ai: string; docs: string[]; options: string[] }

/** Cờ bất nhất. AI không dùng từ "giả mạo" (BR-DOC-08). */
export const FLAGS: Record<string, ReviewFlag[]> = {
  "ONB-2611-014": [
    {
      id: "dob",
      title: "Bất nhất ngày sinh",
      detail: "CCCD và sơ yếu lý lịch ghi 14/03/1995; bằng đại học ghi 14/08/1995.",
      ai: "2 trên 3 giấy tờ ghi 14/03/1995. Có thể OCR đọc nhầm số 3 thành 8, hoặc bằng in sai. Đối chiếu bản gốc bằng đại học ngày D0.",
      docs: ["DOC-01", "DOC-03", "DOC-02"],
      options: ["14/03/1995 (CCCD, sơ yếu lý lịch)", "14/08/1995 (bằng đại học)"],
    },
  ],
}
