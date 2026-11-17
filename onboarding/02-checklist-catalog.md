# M1 — Onboarding: Danh mục đầu việc theo từng bên

> Design status: TARGET V1 · Implementation status: NOT STARTED · Draft 0.1 · 17/11/2026

[← Về README](../README.md) · [Requirements](01-requirements.md)

Đây là **mẫu gốc đề xuất**. HR chỉnh theo vị trí, phòng ban, địa điểm (F-ONB-01). Hạn tính theo ngày đi làm **D0**; D-5 là 5 ngày làm việc trước D0. Các mốc hạn là đề xuất, cần HR chốt (Q-03).

Ký hiệu: **BB** = bắt buộc · **TC** = tuỳ chọn · **Ticket** = sinh ticket thực hiện tới bên phụ trách.

## 1. HR Onboarding

| Mã | Đầu việc | Hạn | Loại | Đầu ra |
|---|---|---|---|---|
| HR-01 | Tạo và chốt hồ sơ onboarding | Ngay khi nhận offer | BB | Checklist, ticket đã phát |
| HR-02 | Gửi thư chào mừng và thông tin onboarding (ngày giờ, địa điểm, người đón, giấy tờ cần chuẩn bị, link cổng) | D-7 | BB | Thư đã gửi |
| HR-03 | Xác nhận lại ngày đi làm với nhân viên mới | D-3 | BB | Xác nhận |
| HR-04 | Gửi thư nhắc ngày đầu: chỗ gửi xe, trang phục, lịch ngày đầu | D-1 | BB | Thư đã gửi |
| HR-05 | Thông báo nhân sự mới cho phòng ban và các bên liên quan | D-1 | BB | Thông báo |
| HR-06 | Đón nhân viên, phát thẻ, hướng dẫn vị trí, chỗ gửi xe, khu vực chung | D0 | BB | Xác nhận |
| HR-07 | Tổ chức buổi định hướng: công ty, văn hoá, sơ đồ tổ chức, policy chung, phòng ban nào hỗ trợ việc gì | D0 – D+2 | BB | Điểm danh |
| HR-08 | Hướng dẫn ký giấy tờ: hợp đồng thử việc/hợp đồng lao động, cam kết bảo mật, nội quy | D0 | BB | Bản đã ký |
| HR-09 | Dẫn nhân viên về đúng phòng ban, bàn giao cho quản lý | D0 | BB | Xác nhận của quản lý |
| HR-10 | Tổ chức buổi đào tạo hội nhập (cùng L&D) | D+1 – D+7 | BB | Điểm danh, kết quả bài test |
| HR-11 | Kiểm tra hồ sơ còn thiếu, nhắc bổ sung | D+7, D+30 | BB | Hồ sơ đủ |
| HR-12 | Check-in với nhân viên mới | D+7, D+30 | TC | Ghi chú |
| HR-13 | Đóng hồ sơ, tạo nhắc đánh giá thử việc | Trước hạn thử việc 10 ngày | BB | Hồ sơ đóng |

## 2. HR Admin và C&B

| Mã | Đầu việc | Bên | Hạn | Loại | Đầu ra |
|---|---|---|---|---|---|
| AD-01 | Rà kết quả OCR, xác nhận thông tin hồ sơ bản mềm | HR Admin | D-2 | BB | Hồ sơ "Đã chấp nhận" |
| AD-02 | Đối chiếu bản cứng với bản mềm, trả bản gốc | HR Admin | D0 | BB | "Đã đối chiếu bản gốc" |
| AD-03 | Tạo hồ sơ nhân viên, cấp mã nhân viên | HR Admin | D-3 | BB | Mã nhân viên |
| CB-01 | Soạn hợp đồng thử việc / hợp đồng lao động | C&B | D-2 | BB · Ticket | Bản hợp đồng |
| CB-02 | Thu thập mã số thuế, người phụ thuộc, tài khoản nhận lương | C&B | D+7 | BB · Ticket | Dữ liệu C&B |
| CB-03 | Đăng ký tham gia BHXH, BHYT, BHTN | C&B | Theo hạn luật định | BB · Ticket | Xác nhận |
| CB-04 | Đưa nhân viên vào kỳ công, kỳ lương | C&B | D0 | BB · Ticket | Xác nhận |

## 3. Back-office

| Mã | Đầu việc | Bên | Hạn | Loại | Đầu ra (ghi Sổ cấp phát) |
|---|---|---|---|---|---|
| IT-01 | Chuẩn bị thiết bị làm việc theo cấu hình vị trí | IT | D-2 | BB · Ticket | Mã tài sản |
| IT-02 | Tạo tài khoản, email, nhóm phân quyền theo vị trí | IT | D-1 | BB · Ticket | Tên tài khoản, nhóm quyền |
| IT-03 | Cài phần mềm, cấp license theo vị trí | IT | D-1 | TC · Ticket | Danh sách license |
| IT-04 | Bàn giao thiết bị, hướng dẫn bảo mật, đổi mật khẩu lần đầu | IT | D0 | BB · Ticket | Biên bản bàn giao |
| HC-01 | Bố trí chỗ ngồi | Hành chính | D-2 | BB · Ticket | Vị trí chỗ ngồi |
| HC-02 | Làm thẻ nhân viên, thẻ ra vào | Hành chính | D-1 | BB · Ticket | Số thẻ |
| HC-03 | Cấp đồng phục (theo size nhân viên khai trên cổng) | Hành chính | D0 | TC · Ticket | Số lượng, size |
| HC-04 | Đăng ký vé xe / chỗ gửi xe | Hành chính | D-1 | TC · Ticket | Số vé, biển số |
| HC-05 | Cấp văn phòng phẩm, tủ cá nhân | Hành chính | D0 | TC · Ticket | Danh mục |
| AN-01 | Đăng ký ra vào toà nhà, báo lễ tân ngày đầu | An ninh / Lễ tân | D-1 | BB · Ticket | Xác nhận |

## 4. Quản lý trực tiếp và Buddy

| Mã | Đầu việc | Bên | Hạn | Loại | Đầu ra |
|---|---|---|---|---|---|
| QL-01 | Chỉ định buddy | Quản lý | D-5 | BB | Tên buddy |
| QL-02 | Xác nhận yêu cầu thiết bị, phần mềm, quyền truy cập cho vị trí | Quản lý | D-5 | BB | Đầu vào cho IT-01…03 |
| QL-03 | Lập kế hoạch hội nhập: tài liệu onboarding, lộ trình 30-60-90, lịch tuần đầu | Quản lý | D-1 | BB | Kế hoạch |
| QL-04 | Giới thiệu nhân viên mới với team | Quản lý | D0 | BB | Xác nhận |
| QL-05 | Buổi hướng dẫn policy và cách làm việc của phòng ban | Quản lý | D0 – D+3 | BB | Xác nhận |
| QL-06 | Giao việc đầu tiên, giải thích mục tiêu thử việc | Quản lý | D+1 – D+5 | BB | Mục tiêu thử việc |
| QL-07 | Check-in 1-1 | Quản lý | D+7, D+30, D+60 | BB | Ghi chú |
| BD-01 | Dẫn đi làm quen, giới thiệu các đầu mối, công cụ làm việc | Buddy | D0 – D+5 | BB | Xác nhận |
| BD-02 | Hỗ trợ hằng ngày, phản hồi cho quản lý | Buddy | D+1 – D+30 | TC | Ghi chú |

## 5. Nhân viên mới

| Mã | Đầu việc | Hạn | Loại | Đầu ra |
|---|---|---|---|---|
| NV-01 | Đồng ý xử lý dữ liệu cá nhân cho mục đích nhân sự | Trước khi nộp hồ sơ | BB | Bản ghi đồng ý |
| NV-02 | Nộp bản mềm hồ sơ cá nhân (danh mục ở [03-ocr-ai-check.md](03-ocr-ai-check.md) mục 2) | D-3 | BB | Giấy tờ "Đã nộp" |
| NV-03 | Khai thông tin bổ sung: liên hệ khẩn cấp, size đồng phục, biển số xe, tài khoản ngân hàng | D-3 | BB | Dữ liệu |
| NV-04 | Mang bản cứng hồ sơ để đối chiếu | D0 | BB | "Đã đối chiếu bản gốc" |
| NV-05 | Ký hợp đồng, cam kết bảo mật, nội quy và các điều khoản | D0 | BB | Bản đã ký |
| NV-06 | Đọc và xác nhận policy, nội quy | D+3 | BB | Xác nhận từng văn bản |
| NV-07 | Tham gia buổi định hướng, đúng giờ | Theo lịch | BB | Điểm danh |
| NV-08 | Tham gia buổi đào tạo hội nhập | Theo lịch | BB | Điểm danh |
| NV-09 | Hoàn thành bài thu hoạch, bài test | 3 ngày sau mỗi buổi | BB | Kết quả đạt |
| NV-10 | Nhận thiết bị, ký biên bản bàn giao | D0 | BB | Biên bản |
| NV-11 | Bổ sung giấy tờ còn nợ | Theo hạn từng giấy tờ | BB | Hồ sơ đủ |

## 6. L&D

| Mã | Đầu việc | Hạn | Loại | Đầu ra |
|---|---|---|---|---|
| LD-01 | Xếp lịch buổi đào tạo hội nhập theo đợt nhân viên vào | D-3 | BB | Lịch |
| LD-02 | Gán khoá hội nhập và bài test trên LMS | D0 | BB | Khoá đã gán |
| LD-03 | Ghi nhận kết quả, báo HR trường hợp không đạt | D+10 | BB | Kết quả |

## 7. Điều kiện "Sẵn sàng ngày đầu" (kiểm tra tại D-1)

Hồ sơ chuyển sang **Sẵn sàng ngày đầu** khi các việc sau hoàn thành: HR-02, HR-03, AD-01, AD-03, CB-01, IT-01, IT-02, HC-01, HC-02, AN-01, QL-01, QL-03, NV-02. Thiếu một việc thì hồ sơ hiện **Chưa sẵn sàng** kèm tên người đang giữ (BR-ONB-06).
