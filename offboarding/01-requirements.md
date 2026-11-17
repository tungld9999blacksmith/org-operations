# M2 — Offboarding: Requirements

> Design status: TARGET V1 · Implementation status: NOT STARTED · Draft 0.1 · 17/11/2026

[← Về README](../README.md) · [Business rules](../requirements/business-rules.md) · Dùng chung engine và Sổ cấp phát với [Onboarding](../onboarding/01-requirements.md)

## 1. Phạm vi

**Bắt đầu:** có sự kiện chấm dứt hợp đồng (đơn nghỉ việc được gửi, hoặc HR khởi tạo).
**Kết thúc:** bàn giao xong, thu hồi đủ, giấy tờ đã trả, quyết toán đã chuyển Payroll, hồ sơ đóng.

| In-scope | Out-of-scope |
|---|---|
| Đơn nghỉ việc và luồng duyệt; tính ngày làm việc cuối (LWD) | Quyết định kỷ luật sa thải (quy trình riêng, chỉ nhận kết quả) |
| Hồ sơ offboarding theo lý do nghỉ | Tính lương, trợ cấp thôi việc (Payroll / C&B) |
| Bàn giao công việc; hoàn trả tài sản; thu hồi quyền | Nộp hồ sơ BHXH lên cơ quan bảo hiểm |
| Xác nhận công nợ các bộ phận (clearance) | Thu hồi quyền tự động trên hệ thống IT (V1 qua ticket) |
| Bộ giấy tờ nghỉ việc; gom đầu vào quyết toán | Chữ ký số có giá trị pháp lý (Q-08) |
| Exit interview; thông báo; bảng theo dõi | Đánh giá "có tuyển lại không" (Q-12) |

## 2. Lý do nghỉ và khác biệt xử lý

| Lý do | Ai khởi tạo | Điểm khác |
|---|---|---|
| Nhân viên xin nghỉ | Nhân viên | Kiểm tra thời hạn báo trước; có luồng duyệt và giữ người |
| Hết hạn hợp đồng, không gia hạn | HR | Nhắc trước ngày hết hạn; không cần đơn |
| Không đạt thử việc | Quản lý → HR | Thời gian ngắn; checklist rút gọn |
| Thoả thuận chấm dứt | HR | LWD theo thoả thuận |
| Công ty đơn phương chấm dứt, cắt giảm | HR (có quyết định) | Cần căn cứ; Pháp chế tham gia |
| Nghỉ hưu | HR | Thêm thủ tục hưu trí |
| Chuyển sang pháp nhân khác trong tập đoàn | HR hai bên | Offboarding bên đi + onboarding bên đến; có thể giữ một phần tài sản, tài khoản (Q-11) |
| Nhân viên tự ý bỏ việc | Quản lý → HR | Thu hồi quyền ngay; bàn giao do quản lý chỉ định người làm thay |

## 3. Actor

| Actor | Việc trong offboarding |
|---|---|
| **Nhân viên nghỉ việc** | Nộp đơn, bàn giao công việc, hoàn trả tài sản, ký biên bản, exit interview |
| **Quản lý trực tiếp** | Duyệt đơn, chỉ định người nhận bàn giao, xác nhận bàn giao xong |
| **Người nhận bàn giao** | Nhận và xác nhận từng hạng mục |
| **Trưởng phòng / Giám đốc** | Duyệt theo cấp |
| **HR / HRBP** | Điều phối, exit interview, giấy tờ, đóng hồ sơ |
| **C&B** | Công, phép chưa nghỉ, BHXH, quyết toán |
| **IT, Hành chính, An ninh** | Thu hồi thiết bị, tài khoản, thẻ, vé xe, đồng phục |
| **Kế toán** | Xác nhận tạm ứng, công nợ |
| **L&D** | Xác nhận cam kết đào tạo còn hiệu lực |
| **AI-Agent** | Soạn nháp, tóm tắt, chỉ ra thứ còn mở. Không duyệt, không xác nhận |

## 4. Luồng chính

```mermaid
flowchart TD
    A["Nhân viên gửi đơn nghỉ việc<br/>(hoặc HR khởi tạo)"] --> B["Code: tính thời hạn báo trước,<br/>LWD sớm nhất"]
    B --> C["Quản lý trao đổi, duyệt"]
    C --> D["Trưởng phòng / HR duyệt,<br/>chốt LWD"]
    D --> E["Tạo hồ sơ offboarding<br/>từ mẫu + Sổ cấp phát"]
    E --> F["Bàn giao công việc"]
    E --> G["Ticket thu hồi tài sản"]
    E --> H["Lịch thu hồi quyền<br/>(theo LWD)"]
    E --> I["Clearance: Kế toán,<br/>L&D, Hành chính, IT"]
    E --> J["Exit interview"]
    F --> K{"LWD: đủ điều kiện?"}
    G --> K
    I --> K
    K -- "Còn mở" --> L["Cảnh báo HR,<br/>ghi nhận tồn đọng"]
    K -- "Đủ" --> M["Khoá tài khoản, thẻ<br/>tại LWD"]
    L --> M
    M --> N["C&B: gom đầu vào quyết toán,<br/>chốt BHXH"]
    N --> O["Giấy tờ: quyết định, biên bản,<br/>trả giấy tờ gốc"]
    O --> P["Đóng hồ sơ<br/>(trong hạn luật định)"]
    C -. "Nhân viên rút đơn" .-> X["Huỷ: thu hồi mọi ticket,<br/>giữ nguyên quyền"]
```

## 5. Features

| ID | Tính năng | Mô tả |
|---|---|---|
| F-OFB-01 | Đơn nghỉ việc và duyệt | Form lý do, ngày mong muốn; code tính thời hạn báo trước và LWD sớm nhất; luồng duyệt trên nền tảng ticket; rút đơn |
| F-OFB-02 | Hồ sơ offboarding | Sinh từ mẫu theo lý do nghỉ; danh sách thu hồi lấy từ Sổ cấp phát |
| F-OFB-03 | Bàn giao công việc | Danh mục việc đang làm, tài liệu, đầu mối, quyền quản trị; người nhận xác nhận từng hạng mục |
| F-OFB-04 | Hoàn trả tài sản | Ticket thu hồi theo từng tài sản; ghi tình trạng; thiếu/hỏng chuyển Kế toán |
| F-OFB-05 | Thu hồi quyền truy cập | Lịch khoá tài khoản, email, thẻ, vé xe theo LWD; đổi LWD thì lịch đổi theo |
| F-OFB-06 | Clearance | Từng bộ phận xác nhận "không còn công nợ" hoặc ghi khoản tồn |
| F-OFB-07 | Đầu vào quyết toán | Gom công đến LWD, phép chưa nghỉ, khoản khấu trừ đã xác nhận; chuyển C&B / Payroll |
| F-OFB-08 | Bộ giấy tờ nghỉ việc | Quyết định/thông báo chấm dứt, biên bản bàn giao, xác nhận công tác; AI soạn nháp từ mẫu; theo dõi ký và trả giấy tờ gốc |
| F-OFB-09 | Exit interview | Bộ câu hỏi, ghi nhận; báo cáo tổng hợp ẩn danh |
| F-OFB-10 | Thông báo | Thư tới nhân viên, team, các bên liên quan; HR bấm gửi |
| F-OFB-11 | Bảng theo dõi | Hồ sơ theo LWD, việc trễ, hạn quyết toán |
| F-OFB-12 | AI hỗ trợ | Tóm tắt bàn giao; chỉ ra việc, tài sản, quyền còn mở; tổng hợp lý do nghỉ |

## 6. Use cases

| ID | Use case | Actor chính | Luồng chính | Ngoại lệ | Vai trò AI |
|---|---|---|---|---|---|
| UC-OFB-01 | Gửi và duyệt đơn nghỉ việc | Nhân viên, Quản lý | Chọn lý do, ngày mong muốn → hệ thống hiện LWD sớm nhất theo loại hợp đồng → gửi → Quản lý → Trưởng phòng → HR chốt LWD | Ngày mong muốn sớm hơn thời hạn báo trước: cần thoả thuận, ghi rõ · Rút đơn trước LWD: cần công ty đồng ý | Tóm tắt cho người duyệt: việc đang giữ, tài sản, cam kết còn hiệu lực |
| UC-OFB-02 | Khởi tạo hồ sơ offboarding | HR | Đơn được duyệt hoặc HR tạo → chọn mẫu theo lý do → hệ thống nạp Sổ cấp phát → HR chốt → phát ticket, lịch thu hồi | Sổ cấp phát trống (nhân viên vào trước khi có hệ thống): HR và quản lý kê khai bổ sung | Gợi ý hạng mục có thể bị sót theo vị trí |
| UC-OFB-03 | Bàn giao công việc | Nhân viên, Người nhận, Quản lý | Quản lý chỉ định người nhận → nhân viên lập danh mục → người nhận xác nhận từng hạng mục → quản lý xác nhận hoàn tất | Chưa có người nhận: quản lý tạm nhận · Nhân viên không hợp tác: quản lý lập thay | Soạn nháp danh mục từ mô tả công việc; tóm tắt biên bản |
| UC-OFB-04 | Hoàn trả tài sản | Nhân viên, IT, Hành chính | Ticket theo từng tài sản → bên nhận kiểm tra, ghi tình trạng → cập nhật Sổ cấp phát | Thiếu hoặc hỏng: ghi nhận, chuyển Kế toán xác định khoản bồi thường theo quy chế | — |
| UC-OFB-05 | Thu hồi quyền truy cập | IT, An ninh | Hệ thống tạo ticket có giờ thực hiện gắn với LWD → IT khoá → xác nhận | Nghỉ ngay (bỏ việc, sa thải): thu hồi tức thì · Cần giữ email chuyển tiếp: quản lý đề nghị, có thời hạn | Chỉ ra quyền chưa nằm trong Sổ cấp phát nhưng có dấu vết trong ticket cũ |
| UC-OFB-06 | Clearance | Kế toán, L&D, Hành chính, IT | Mỗi bộ phận nhận yêu cầu → xác nhận "không tồn" hoặc ghi khoản tồn kèm căn cứ | Quá hạn không trả lời: leo thang; **không** tự coi là "không tồn" | — |
| UC-OFB-07 | Quyết toán và giấy tờ | C&B, HR | Code gom đầu vào → C&B kiểm tra → chuyển Payroll → HR phát hành giấy tờ, trả giấy tờ gốc | Còn tranh chấp khoản khấu trừ: tách riêng, không chặn phần không tranh chấp | Soạn nháp văn bản; giải thích con số |
| UC-OFB-08 | Exit interview | HR | Gửi bộ câu hỏi → phỏng vấn → ghi nhận | Nhân viên từ chối: ghi nhận, không chặn | Tổng hợp xu hướng theo phòng ban (ẩn danh, đủ cỡ mẫu) |
| UC-OFB-09 | Đóng hồ sơ | HR | Kiểm tra điều kiện → đóng → chuyển trạng thái nhân viên | Còn tồn đọng: đóng có điều kiện, ghi rõ khoản tồn và người theo dõi | — |

## 7. User stories (I.N.V.E.S.T)

| ID | User story | Acceptance criteria | INVEST |
|---|---|---|---|
| US-OFB-01 | Là **nhân viên**, tôi muốn nộp đơn nghỉ việc và biết ngày làm việc cuối sớm nhất | Given hợp đồng không xác định thời hạn, When gửi đơn ngày 01/12, Then hệ thống hiện LWD sớm nhất theo thời hạn báo trước 45 ngày; chọn ngày sớm hơn thì báo "cần thoả thuận với công ty" | Đạt |
| US-OFB-02 | Là **quản lý**, tôi muốn thấy bối cảnh khi duyệt đơn nghỉ | Given đơn của nhân viên, When mở, Then thấy việc đang phụ trách, tài sản đang giữ, phép còn lại, cam kết đào tạo; có tóm tắt gắn nhãn "AI gợi ý" | Đạt |
| US-OFB-03 | Là **HR**, tôi muốn hồ sơ offboarding tự lấy danh sách phải thu hồi | Given Sổ cấp phát có laptop, thẻ, 3 tài khoản, vé xe, When tạo hồ sơ, Then có đủ 6 đầu việc thu hồi tương ứng | Đạt |
| US-OFB-04 | Là **nhân viên nghỉ việc**, tôi muốn có một danh sách rõ ràng các việc phải làm trước ngày cuối | Given hồ sơ đã chốt, When mở, Then thấy việc của mình (bàn giao, hoàn trả, ký), hạn và trạng thái | Đạt |
| US-OFB-05 | Là **người nhận bàn giao**, tôi muốn xác nhận từng hạng mục | Given danh mục 8 hạng mục, When xác nhận 7 và trả lại 1 kèm lý do, Then bàn giao chưa hoàn tất; quản lý thấy hạng mục còn mở | Đạt |
| US-OFB-06 | Là **nhân viên IT**, tôi muốn nhận ticket thu hồi có thời điểm rõ ràng | Given LWD 15/01, Then ticket khoá tài khoản có giờ thực hiện cuối ngày 15/01; LWD đổi sang 20/01 thì ticket đổi theo và tôi được báo | Đạt |
| US-OFB-07 | Là **HR**, tôi muốn được cảnh báo nếu sau LWD còn tài khoản mở | Given LWD đã qua, ticket khoá tài khoản chưa xong, Then cảnh báo HR và trưởng bộ phận IT ngay | Đạt |
| US-OFB-08 | Là **kế toán**, tôi muốn xác nhận công nợ của người nghỉ việc | Given yêu cầu clearance, When ghi "còn tạm ứng 5.000.000đ" kèm chứng từ, Then khoản này vào đầu vào quyết toán; không trả lời trong hạn thì bị leo thang, không tự thành "không tồn" | Đạt |
| US-OFB-09 | Là **C&B**, tôi muốn có bảng đầu vào quyết toán đã gom sẵn | Given hồ sơ đủ clearance, Then thấy công đến LWD, phép chưa nghỉ, khoản khấu trừ đã xác nhận; mỗi con số có nguồn; số do code tính | I: cần US-OFB-08 |
| US-OFB-10 | Là **HR**, tôi muốn theo dõi hạn quyết toán | Given LWD 15/01, Then bảng theo dõi hiện hạn thanh toán (14 ngày làm việc) và cảnh báo khi còn 3 ngày | Đạt |
| US-OFB-11 | Là **HR**, tôi muốn có giấy tờ nghỉ việc soạn sẵn | Given mẫu "Quyết định chấm dứt HĐLĐ", Then dữ liệu do hệ thống điền; HR sửa, phát hành; theo dõi trạng thái ký và ngày trả giấy tờ gốc | Đạt |
| US-OFB-12 | Là **HR**, tôi muốn ghi nhận exit interview và xem xu hướng | Given 20 exit interview của một khối, Then có tổng hợp lý do theo nhóm; phòng ban dưới 5 người nghỉ không hiện riêng | Đạt |
| US-OFB-13 | Là **nhân viên**, tôi muốn rút đơn khi đổi ý | Given đơn đã duyệt, chưa tới LWD, When xin rút và công ty đồng ý, Then hồ sơ huỷ, ticket thu hồi đóng, quyền giữ nguyên | Đạt |

## 8. Checklist mẫu

| Mã | Đầu việc | Bên | Hạn (theo LWD) | Loại |
|---|---|---|---|---|
| OF-01 | Chỉ định người nhận bàn giao | Quản lý | Trong 3 ngày từ khi duyệt | BB |
| OF-02 | Lập danh mục bàn giao: việc đang làm, tài liệu, đầu mối, mật khẩu hệ thống dùng chung, quyền quản trị | Nhân viên | LWD-10 | BB |
| OF-03 | Nhận và xác nhận bàn giao | Người nhận | LWD-2 | BB |
| OF-04 | Xác nhận bàn giao hoàn tất | Quản lý | LWD-1 | BB |
| OF-05 | Thu hồi thiết bị làm việc | IT | LWD | BB · Ticket |
| OF-06 | Khoá tài khoản, email, thu hồi license | IT | LWD (cuối ngày) | BB · Ticket |
| OF-07 | Chuyển quyền sở hữu tài liệu, nhóm, kho dữ liệu | IT + Quản lý | LWD | BB · Ticket |
| OF-08 | Thu hồi thẻ nhân viên, thẻ ra vào, vé xe, đồng phục, tủ cá nhân | Hành chính / An ninh | LWD | BB · Ticket |
| OF-09 | Xác nhận tạm ứng, công nợ | Kế toán | LWD-3 | BB · Ticket |
| OF-10 | Xác nhận cam kết đào tạo, khoản hoàn trả (nếu có) | L&D | LWD-3 | BB · Ticket |
| OF-11 | Chốt công, phép chưa nghỉ | C&B | LWD+3 | BB · Ticket |
| OF-12 | Chốt và trả sổ BHXH, báo giảm lao động | C&B | Theo hạn luật định | BB · Ticket |
| OF-13 | Phát hành quyết định/thông báo chấm dứt, biên bản bàn giao | HR | LWD | BB |
| OF-14 | Trả giấy tờ gốc công ty đang giữ; cấp xác nhận công tác nếu được yêu cầu | HR | LWD | BB |
| OF-15 | Exit interview | HR | LWD-3 | TC |
| OF-16 | Thông báo cho team và đối tác liên quan | Quản lý / HR | LWD-5 | TC |
| OF-17 | Chuyển đầu vào quyết toán sang Payroll | C&B | Trong hạn luật định | BB |
| OF-18 | Đóng hồ sơ | HR | Sau OF-17 | BB |

## 9. Trạng thái

**Hồ sơ offboarding:** Chờ duyệt → Đang bàn giao → Chờ quyết toán → Đã đóng. Nhánh phụ: Đã huỷ (rút đơn), Đóng có tồn đọng.

## 10. Phân quyền

| Chức năng | Nhân viên nghỉ | Quản lý | Người nhận | HR | C&B | Back-office / Kế toán | AI-Agent |
|---|---|---|---|---|---|---|---|
| Gửi, rút đơn | Own | — | — | Tạo thay (có căn cứ) | — | — | — |
| Duyệt đơn | — | Step | — | Step | — | — | **Không** |
| Xem hồ sơ offboarding | Việc của mình | Nhân viên của mình | Phần bàn giao | All | Phần C&B | Ticket của mình | Theo quyền người dùng |
| Xác nhận bàn giao | Lập | Xác nhận cuối | Xác nhận hạng mục | Xem | — | — | Tóm tắt |
| Xác nhận clearance | — | — | — | Xem | ✓ | ✓ | **Không** |
| Xem đầu vào quyết toán | Phần của mình (sau khi chốt) | — | — | Xem | ✓ | — | Chỉ giải thích |
| Xem lý do nghỉ, exit interview | Own | Lý do trên đơn | — | ✓ | — | — | Chỉ tổng hợp ẩn danh |

Quản lý **không** xem nội dung exit interview của nhân viên mình.
