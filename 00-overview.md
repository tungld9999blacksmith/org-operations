# Tổng quan — Cụm nghiệp vụ quản lý của HR

> Design status: TARGET V1 · Implementation status: NOT STARTED · Draft 0.1 · 17/11/2026

[← Back to README](README.md)

## 1. Nguồn yêu cầu

| Nguồn | Nội dung dùng cho cụm này |
|---|---|
| Mindmap "AI in HR" | Nhánh **Thủ tục** (Nhập liệu và trích xuất; Đối chiếu và xác minh), nhánh **Quản lý** (chưa có mục con), ý tưởng rời **Onboarding**, **Back office** |
| Biên bản họp 15/11/2026 | Mục 5 (OCR hồ sơ), mục 6 (Onboarding đẩy sang back-office), mục 2 (bỏ assistant chat, tạo ticket bằng form) |
| Spec ticket v2.0 | Nền tảng duyệt, nguyên tắc AI-1…AI-5, phân quyền |
| UC-08 Thanh tra | Xử lý sai phạm quy trình, phiếu điều chỉnh |
| Ghi chú của anh Tùng (17/11) | Chi tiết Onboarding đa bên, OCR + AI check hồ sơ bản cứng, đầu việc Offboarding |

Cụm này lấp nhánh **Quản lý** đang trống trên mindmap và gắn hai ý tưởng rời **Onboarding**, **Back office** vào đúng chỗ.

## 2. Bốn module và cách chúng nối nhau

```mermaid
flowchart LR
    TD["Tuyển dụng<br/>(ngoài cụm)"] -- "Ứng viên nhận offer" --> ONB
    subgraph CUM["Cụm nghiệp vụ quản lý HR"]
        ONB["M1 Onboarding"]
        OFB["M2 Offboarding"]
        TK["M3 Xử lý ticket<br/>(nền tảng duyệt + việc back-office)"]
        TT["M4 Thanh tra<br/>(vi phạm, giải trình công)"]
    end
    ONB -- "Sinh ticket cấp thiết bị,<br/>tài khoản, thẻ, đồng phục" --> TK
    OFB -- "Sinh ticket thu hồi,<br/>xác nhận công nợ" --> TK
    ONB -- "Sổ tài sản, quyền đã cấp" --> OFB
    TK -- "Ticket quá hạn, sai quy trình" --> TT
    ONB -. "Phản ánh" .-> TT
    OFB -. "Phản ánh" .-> TT
    ONB -- "Hồ sơ nhân viên" --> HS["Hồ sơ nhân sự"]
    OFB -- "Đầu vào quyết toán" --> PAY["Payroll (ngoài cụm)"]
    ONB -- "Khoá hội nhập, bài test" --> LMS["LMS (ngoài cụm)"]
```

| Liên kết | Ý nghĩa nghiệp vụ |
|---|---|
| Onboarding → Ticket | HR không tự cấp thiết bị hay tài khoản. Mỗi đầu việc của back-office là một ticket có người nhận, hạn, trạng thái |
| Onboarding → Offboarding | Những gì đã cấp lúc vào (tài sản, tài khoản, thẻ, vé xe) là danh sách phải thu hồi lúc ra. Hai module dùng chung **Sổ cấp phát** |
| Ticket → Thanh tra | Ticket bị treo, làm sai quy trình là đầu vào của Thanh tra (như UC-08) |
| On/Offboarding → Thanh tra | Nhân viên có thể phản ánh: chậm ký hợp đồng, chậm quyết toán, giữ giấy tờ gốc |

## 3. Mô hình dùng chung cho Onboarding và Offboarding

Hai module có cùng một khung, chỉ khác nội dung:

| Khái niệm | Giải thích | Onboarding | Offboarding |
|---|---|---|---|
| **Hồ sơ (Case)** | Một lần vào/ra của một nhân viên | Hồ sơ onboarding | Hồ sơ offboarding |
| **Mẫu (Template)** | Bộ đầu việc chuẩn theo vị trí, phòng ban, địa điểm, loại hợp đồng | Mẫu onboarding | Mẫu offboarding theo lý do nghỉ |
| **Đầu việc (Task)** | Một việc có người phụ trách, hạn, bằng chứng hoàn thành | Gửi mail chào mừng, nộp CCCD… | Bàn giao việc, trả laptop… |
| **Ticket thực hiện** | Đầu việc giao cho back-office, chạy trên nền tảng ticket | Cấp laptop, tạo tài khoản | Thu hồi laptop, khoá tài khoản |
| **Mốc (Milestone)** | Thời điểm kiểm soát | D-7, D-1, D0, D+7, D+30, hết thử việc | Ngày duyệt đơn, ngày làm việc cuối (LWD), LWD+14 ngày làm việc |
| **Sổ cấp phát** | Danh sách tài sản và quyền của một nhân viên | Ghi khi cấp | Đối chiếu khi thu hồi |

Thiết kế một engine "Hồ sơ – Mẫu – Đầu việc" cho cả hai module. Không dựng hai hệ thống riêng.

## 4. Vai trò AI trong cụm

Applies the AI-1…AI-5 principles of the ticket spec and the decision from the 15/11 meeting (**no chat assistant**, actions done through forms).

| Task | AI does | Code does | Human does |
|---|---|---|---|
| Hồ sơ giấy tờ | OCR, phân loại giấy tờ, gợi ý giá trị trường, chỉ ra chỗ bất nhất | So khớp theo quy tắc, tính độ đầy đủ, kiểm tra hạn | HR xác nhận từng trường độ tin cậy thấp; quyết định hợp lệ |
| Checklist | Gợi ý đầu việc bổ sung theo vị trí | Sinh checklist từ mẫu, tính hạn, nhắc, leo thang | HR chỉnh và chốt checklist |
| Thư, thông báo, văn bản | Soạn nháp | Điền dữ liệu vào mẫu | HR sửa và bấm gửi |
| Bàn giao | Tóm tắt biên bản, chỉ ra việc/tài sản/quyền còn mở | Đối chiếu Sổ cấp phát | Quản lý và người nhận xác nhận |
| Quyết toán | Giải thích con số | Tính công, phép chưa nghỉ | C&B xác nhận |

AI **không**: gửi thư thay HR, đánh dấu hồ sơ hợp lệ, duyệt ticket, kết luận giấy tờ giả, quyết định cho nghỉ hay giữ người.

## 5. Điểm cần lưu ý ngay

1. **Kiểm tra lý lịch trên mạng** (họp 15/11, mục 6) chưa đưa vào V1, chờ ý kiến Pháp chế. Xem [open-questions.md](open-questions.md) Q-05.
2. **Dữ liệu cá nhân**: từ 01/01/2026 áp dụng Luật Bảo vệ dữ liệu cá nhân số 91/2025/QH15 và Nghị định 356/2025/NĐ-CP, không chỉ Nghị định 13/2023 như biên bản họp ghi. Ảnh CCCD, sơ yếu lý lịch, giấy khám sức khoẻ cần được Pháp chế rà theo luật mới.
3. **Tạo ticket qua chat** đã bị bỏ ở buổi họp, nhưng spec ticket v2.0 còn US-04 (AI tạo đơn từ câu nói). Cần chốt lại, xem [ticket/README.md](ticket/README.md).
4. Mọi căn cứ pháp lý trong bộ tài liệu là bản BA tổng hợp, **cần Pháp chế xác nhận** trước khi chốt.
