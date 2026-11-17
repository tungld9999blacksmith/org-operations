# M1 — Onboarding: Requirements

> Design status: TARGET V1 · Implementation status: NOT STARTED · Draft 0.1 · 17/11/2026

[← Về README](../README.md) · Liên quan: [Danh mục đầu việc](02-checklist-catalog.md) · [OCR và AI check](03-ocr-ai-check.md) · [Business rules](../requirements/business-rules.md)

## 1. Phạm vi

**Bắt đầu:** ứng viên nhận offer và có ngày đi làm dự kiến.
**Kết thúc:** hoàn tất các đầu việc onboarding và chuyển sang đánh giá kết thúc thử việc.

| In-scope | Out-of-scope |
|---|---|
| Mẫu và hồ sơ onboarding; checklist cho HR, back-office, quản lý, buddy, nhân viên mới | Offer, đàm phán lương |
| Ticket thực hiện tự sinh tới back-office | Quản lý kho tài sản, cấp quyền tự động trên hệ thống IT |
| Cổng nhân viên mới: nộp hồ sơ, đọc thông tin, xác nhận | Assistant chat |
| OCR, AI kiểm tra, đối chiếu bản cứng – bản mềm | Kiểm tra lý lịch trên mạng (Q-05) |
| Thư và nhắc lịch; định hướng; đào tạo hội nhập; bài thu hoạch | Soạn nội dung khoá học |
| Kế hoạch hội nhập phòng ban, lộ trình 30-60-90 ngày | Đánh giá thử việc (ticket riêng) |
| Theo dõi trạng thái ký giấy tờ | Chữ ký số có giá trị pháp lý (Q-08) |

## 2. Actor

| Actor | Việc trong onboarding |
|---|---|
| **HR Onboarding** | Tạo hồ sơ, chốt checklist, gửi thông tin, điều phối các bên, tổ chức định hướng, dẫn nhân viên về phòng ban |
| **HR Admin** | Rà kết quả OCR, đối chiếu bản cứng, xác nhận hồ sơ |
| **C&B** | Hợp đồng, mã số thuế, BHXH, tài khoản lương |
| **IT** | Thiết bị, tài khoản, email, phần mềm, quyền truy cập |
| **Hành chính** | Chỗ ngồi, thẻ nhân viên, đồng phục, vé xe, văn phòng phẩm |
| **An ninh / Lễ tân** | Đăng ký ra vào, đón ngày đầu |
| **L&D** | Buổi đào tạo hội nhập, bài test |
| **Quản lý trực tiếp** | Kế hoạch hội nhập, giới thiệu, policy phòng ban, tài liệu, lộ trình, chỉ định buddy |
| **Buddy** | Kèm nhân viên mới |
| **Nhân viên mới** | Nộp hồ sơ, ký giấy tờ, tham gia các buổi, làm bài thu hoạch |
| **AI-Agent** | OCR, gợi ý, soạn nháp, cảnh báo. Không gửi, không duyệt, không xác nhận hợp lệ |

## 3. Các giai đoạn

| Giai đoạn | Thời gian | Kết quả cần có |
|---|---|---|
| **G0 Khởi tạo** | Ngay khi nhận offer | Hồ sơ onboarding, checklist đã chốt, các ticket back-office đã phát |
| **G1 Pre-boarding** | Đến D-1 | Nhân viên mới nộp bản mềm hồ sơ, nhận thông tin ngày đầu; thiết bị, tài khoản, thẻ, chỗ ngồi sẵn sàng; quản lý có kế hoạch hội nhập |
| **G2 Ngày đầu** | D0 | Đón, nộp và đối chiếu bản cứng, ký giấy tờ, nhận thiết bị, định hướng, bàn giao cho phòng ban |
| **G3 Tuần đầu** | D+1 → D+7 | Đào tạo hội nhập, policy phòng ban, tài liệu, làm quen, bài thu hoạch |
| **G4 Hội nhập** | D+8 → hết thử việc | Lộ trình 30-60-90, check-in định kỳ, bổ sung hồ sơ còn thiếu |
| **G5 Đóng** | Trước hạn thử việc | Đóng hồ sơ, chuyển sang đánh giá thử việc |

```mermaid
flowchart LR
    A["Nhận offer"] --> B["G0 Tạo hồ sơ<br/>từ mẫu"]
    B --> C["Phát ticket<br/>back-office"]
    B --> D["Mời nhân viên mới<br/>vào cổng"]
    B --> E["Giao việc<br/>cho quản lý"]
    D --> F["Nộp bản mềm<br/>OCR + AI check"]
    C --> G{"D-1: sẵn sàng?"}
    F --> G
    E --> G
    G -- "Chưa" --> H["Cảnh báo HR,<br/>leo thang"]
    H --> G
    G -- "Rồi" --> I["D0: đón, đối chiếu<br/>bản cứng, ký, định hướng"]
    I --> J["Tuần đầu:<br/>đào tạo, bài thu hoạch"]
    J --> K["30-60-90,<br/>check-in"]
    K --> L["Đóng hồ sơ →<br/>Đánh giá thử việc"]
    B -. "Không đến nhận việc" .-> X["Huỷ: thu hồi mọi ticket"]
```

## 4. Features

| ID | Tính năng | Mô tả | Giai đoạn phát hành |
|---|---|---|---|
| F-ONB-01 | Mẫu onboarding | Bộ đầu việc chuẩn theo vị trí, phòng ban, địa điểm, loại hợp đồng; có ngày hiệu lực | P1 |
| F-ONB-02 | Khởi tạo hồ sơ onboarding | Tạo từ dữ liệu offer hoặc thủ công; sinh checklist, tính hạn theo ngày đi làm | P1 |
| F-ONB-03 | Checklist đa bên | Mỗi đầu việc có người phụ trách, hạn, bằng chứng; xem theo hồ sơ hoặc theo người | P1 |
| F-ONB-04 | Ticket back-office tự sinh | Thiết bị, tài khoản, thẻ, đồng phục, vé xe, chỗ ngồi; ghi vào Sổ cấp phát khi xong | P1 |
| F-ONB-05 | Cổng nhân viên mới | Trước ngày đi làm: xem thông tin ngày đầu, nộp hồ sơ, đọc và xác nhận policy | P2 |
| F-ONB-06 | OCR và AI kiểm tra hồ sơ | Trích xuất, phân loại, kiểm tra đầy đủ và nhất quán | P2 |
| F-ONB-07 | Đối chiếu bản cứng – bản mềm | HR Admin xác nhận bản gốc khớp bản đã nộp | P2 |
| F-ONB-08 | Thư và nhắc lịch | Thư chào mừng, thông tin ngày đầu, nhắc hạn; AI soạn nháp, HR gửi | P1 |
| F-ONB-09 | Định hướng và đào tạo hội nhập | Lịch buổi, danh sách tham dự, điểm danh | P3 |
| F-ONB-10 | Bài thu hoạch, bài test | Gán sau mỗi buổi, ghi nhận kết quả | P3 |
| F-ONB-11 | Kế hoạch hội nhập phòng ban | Giới thiệu, policy phòng ban, tài liệu, buddy, lộ trình 30-60-90 | P3 |
| F-ONB-12 | Theo dõi ký giấy tờ | Danh sách giấy tờ phải ký, trạng thái, bản đã ký | P3 |
| F-ONB-13 | Bảng theo dõi của HR | Tiến độ theo hồ sơ, theo bên; việc trễ; mức sẵn sàng D-1 | P1 |
| F-ONB-14 | Xử lý no-show, đổi ngày | Đổi ngày đi làm thì dời hạn; không đến thì huỷ và thu hồi | P3 |
| F-ONB-15 | Đóng hồ sơ, chuyển thử việc | Kiểm tra điều kiện đóng, tạo nhắc đánh giá thử việc | P3 |

## 5. Use cases

| ID | Use case | Actor chính | Luồng chính | Ngoại lệ | Vai trò AI |
|---|---|---|---|---|---|
| UC-ONB-01 | Quản lý mẫu onboarding | HR | Tạo mẫu → thêm đầu việc (bên phụ trách, hạn theo D, bắt buộc/tuỳ chọn, có sinh ticket không) → đặt ngày hiệu lực | Hồ sơ đang chạy giữ mẫu cũ | Gợi ý đầu việc còn thiếu so với mẫu cùng nhóm vị trí |
| UC-ONB-02 | Khởi tạo hồ sơ onboarding | HR | Chọn ứng viên đã nhận offer → hệ thống chọn mẫu → HR chỉnh checklist → chốt → hệ thống phát ticket, mời nhân viên, giao việc quản lý | Thiếu quản lý trực tiếp: không cho chốt · Ngày đi làm < số ngày chuẩn bị tối thiểu: cảnh báo việc sẽ trễ | Tóm tắt các điểm khác so với mẫu |
| UC-ONB-03 | Thực hiện ticket back-office | IT, Hành chính, An ninh, C&B | Nhận ticket → thực hiện → nhập kết quả (mã tài sản, tên tài khoản…) → hoàn thành → ghi Sổ cấp phát | Không thực hiện được: trả về kèm lý do, HR quyết | — |
| UC-ONB-04 | Nhân viên mới nộp hồ sơ | Nhân viên mới | Vào cổng → đồng ý xử lý dữ liệu → tải từng giấy tờ → xem thông tin đã trích xuất → sửa nếu sai → gửi | Ảnh mờ, sai loại giấy tờ: yêu cầu tải lại · Chọn "bổ sung sau" với giấy tờ được phép nợ | OCR, phân loại, gợi ý giá trị |
| UC-ONB-05 | HR kiểm tra hồ sơ | HR Admin | Mở hồ sơ → xem bảng đầy đủ và các cờ → xác nhận trường tin cậy thấp → chấp nhận hoặc yêu cầu bổ sung từng giấy tờ | Bất nhất giữa giấy tờ: phải xử lý trước khi chấp nhận | Chỉ ra chỗ bất nhất, thiếu, hết hạn |
| UC-ONB-06 | Đối chiếu bản cứng | HR Admin | Ngày D0 nhận bản cứng → đối chiếu với bản mềm → đánh dấu "đã đối chiếu bản gốc" → trả bản gốc không được giữ | Bản cứng khác bản mềm: quét lại, chạy lại OCR, ghi chênh lệch | So sánh bản quét mới với bản đã nộp, đánh dấu trường khác |
| UC-ONB-07 | Gửi thông tin onboarding | HR | Chọn mẫu thư → hệ thống điền dữ liệu → HR xem, sửa → gửi; lịch nhắc tự chạy | Thiếu dữ liệu bắt buộc (địa điểm, người đón): không cho gửi | Soạn nháp, chỉnh giọng văn |
| UC-ONB-08 | Tổ chức định hướng và đào tạo hội nhập | HR, L&D | Tạo buổi → gán nhân viên mới → điểm danh → gán bài thu hoạch → ghi kết quả | Vắng: xếp buổi sau · Không đạt: làm lại | Gợi ý xếp buổi theo danh sách người vào trong tuần |
| UC-ONB-09 | Lập và thực hiện kế hoạch hội nhập phòng ban | Quản lý, Buddy | Nhận việc → chọn buddy → lập kế hoạch từ mẫu phòng ban → thực hiện → check-in D+7, D+30, D+60 | Quản lý không lập trước D-1: nhắc, leo thang trưởng phòng | Soạn nháp lộ trình 30-60-90 từ JD và mẫu phòng ban |
| UC-ONB-10 | Theo dõi và can thiệp | HR | Xem bảng theo dõi → lọc việc trễ → nhắc, giao lại, leo thang | — | Tóm tắt rủi ro từng hồ sơ |
| UC-ONB-11 | Đổi ngày, huỷ onboarding | HR | Đổi ngày: dời hạn, báo các bên · Huỷ: đóng ticket đang mở, tạo ticket thu hồi cho thứ đã cấp | Đã cấp tài khoản: bắt buộc có ticket thu hồi | — |
| UC-ONB-12 | Đóng hồ sơ | HR | Kiểm tra điều kiện đóng → đóng → tạo nhắc đánh giá thử việc | Còn việc bắt buộc: không cho đóng | — |

## 6. User stories (I.N.V.E.S.T)

| ID | User story | Acceptance criteria | INVEST |
|---|---|---|---|
| US-ONB-01 | Là **HR**, tôi muốn tạo hồ sơ onboarding từ mẫu để không phải lập lại danh sách việc cho từng người | Given ứng viên vị trí "Kỹ sư phần mềm" tại Hà Nội, ngày đi làm 01/12, When tạo hồ sơ, Then hệ thống chọn đúng mẫu, sinh checklist, mỗi đầu việc có người phụ trách và hạn tính từ 01/12 | Đạt |
| US-ONB-02 | Là **HR**, tôi muốn hệ thống tự phát ticket cho back-office khi chốt hồ sơ | Given checklist có "Cấp laptop", "Tạo tài khoản", "Làm thẻ", When bấm Chốt, Then mỗi việc thành một ticket tới đúng bộ phận, có đủ họ tên, vị trí, ngày đi làm, yêu cầu cụ thể, hạn | I: cần US-ONB-01 |
| US-ONB-03 | Là **nhân viên IT**, tôi muốn nhận ticket cấp thiết bị đủ thông tin và ghi lại mã tài sản khi giao | Given ticket "Cấp laptop", When hoàn thành, Then bắt buộc nhập mã tài sản; Sổ cấp phát của nhân viên có thêm dòng này | Đạt |
| US-ONB-04 | Là **HR**, tôi muốn biết trước ngày đi làm một ngày nhân viên đã sẵn sàng chưa | Given D-1, When mở bảng theo dõi, Then mỗi hồ sơ hiện Sẵn sàng / Chưa sẵn sàng kèm danh sách việc bắt buộc chưa xong và người đang giữ | Đạt |
| US-ONB-05 | Là **nhân viên mới**, tôi muốn biết trước ngày đầu cần đến đâu, lúc nào, gặp ai, gửi xe ở đâu, mang gì | Given hồ sơ đã chốt, When mở cổng, Then thấy giờ, địa điểm, người đón, chỗ gửi xe, danh sách bản cứng cần mang, lịch tuần đầu | Đạt |
| US-ONB-06 | Là **nhân viên mới**, tôi muốn nộp bản mềm hồ sơ trước để ngày đầu không mất thời gian | Given danh sách giấy tờ bắt buộc, When tải ảnh CCCD, Then hệ thống nhận đúng loại, hiện thông tin trích xuất để tôi xem và sửa; tôi thấy còn thiếu giấy tờ nào | Đạt |
| US-ONB-07 | Là **HR Admin**, tôi muốn thông tin được điền sẵn từ giấy tờ và chỉ phải rà những chỗ không chắc | Given hồ sơ đã nộp, When mở màn hình kiểm tra, Then trường tin cậy cao đã điền; trường dưới ngưỡng để trống kèm gợi ý và ảnh vùng tương ứng; tôi xác nhận từng trường | I: cần US-ONB-06 |
| US-ONB-08 | Là **HR Admin**, tôi muốn được cảnh báo khi thông tin giữa các giấy tờ không khớp | Given ngày sinh trên CCCD khác trên sơ yếu lý lịch, Then có cờ "Bất nhất" chỉ rõ hai nguồn; không cho đánh dấu hồ sơ hợp lệ khi cờ chưa xử lý | Đạt |
| US-ONB-09 | Là **HR Admin**, tôi muốn ghi nhận đã đối chiếu bản gốc | Given nhân viên mang bản cứng ngày D0, When tôi đánh dấu "Đã đối chiếu bản gốc" cho bằng đại học, Then lưu người, thời điểm; giấy tờ gốc thuộc loại không được giữ thì ghi "Đã trả bản gốc" | Đạt |
| US-ONB-10 | Là **HR**, tôi muốn có thư onboarding soạn sẵn để chỉ cần kiểm tra rồi gửi | Given mẫu "Thư chào mừng", When chọn hồ sơ, Then tên, vị trí, ngày giờ, địa điểm, người đón do hệ thống điền; phần AI chỉnh có nhãn "AI gợi ý"; thư chỉ đi khi tôi bấm Gửi | Đạt |
| US-ONB-11 | Là **quản lý**, tôi muốn có mẫu kế hoạch hội nhập để chuẩn bị nhanh cho người mới | Given nhân viên mới sắp vào team, When mở việc "Lập kế hoạch hội nhập", Then có mẫu: buổi giới thiệu, policy phòng ban, tài liệu, buddy, lộ trình 30-60-90; tôi sửa và lưu trước D-1 | Đạt |
| US-ONB-12 | Là **nhân viên mới**, tôi muốn thấy lộ trình những ngày tới của mình | Given quản lý đã lưu kế hoạch, When mở cổng, Then thấy lịch tuần đầu, mục tiêu 30-60-90, tên buddy, tài liệu cần đọc | I: cần US-ONB-11 |
| US-ONB-13 | Là **HR / L&D**, tôi muốn điểm danh buổi định hướng và gán bài thu hoạch | Given buổi định hướng có 8 người, When điểm danh 7 người, Then 7 người nhận bài thu hoạch có hạn; người vắng được xếp buổi kế tiếp | Đạt |
| US-ONB-14 | Là **nhân viên mới**, tôi muốn làm bài thu hoạch và biết kết quả | Given bài test 10 câu, ngưỡng đạt 80%, When nộp 7/10, Then báo chưa đạt và cho làm lại; đạt thì đầu việc tự hoàn thành | Đạt |
| US-ONB-15 | Là **HR**, tôi muốn việc trễ hạn tự được nhắc và leo thang | Given ticket cấp laptop quá hạn, Then nhắc người giữ sau 24 giờ, báo trưởng bộ phận sau 48 giờ, và báo HR ngay nếu còn dưới 2 ngày làm việc trước D0 | Đạt |
| US-ONB-16 | Là **HR**, tôi muốn huỷ onboarding gọn khi ứng viên không đến | Given đã cấp tài khoản và làm thẻ, When báo "không nhận việc", Then ticket đang mở bị đóng, có ticket thu hồi cho từng thứ đã cấp, hồ sơ chuyển "Đã huỷ" | Đạt |
| US-ONB-17 | Là **nhân viên mới**, tôi muốn đọc và xác nhận các policy, nội quy trên hệ thống | Given danh sách policy bắt buộc, When mở từng văn bản và bấm "Đã đọc và hiểu", Then lưu thời điểm; chưa mở văn bản thì không bấm được | Đạt |

## 7. Trạng thái

**Hồ sơ onboarding:** Nháp → Đang chuẩn bị → Sẵn sàng ngày đầu → Đang hội nhập → Đã đóng. Nhánh phụ: Đã huỷ.

**Đầu việc:** Chưa bắt đầu → Đang làm → Chờ xác nhận → Hoàn thành. Nhánh phụ: Trễ hạn (cờ), Không áp dụng (cần lý do), Trả về.

**Giấy tờ:** Chưa nộp → Đã nộp (bản mềm) → Cần bổ sung / Đã chấp nhận → Đã đối chiếu bản gốc. Nhánh phụ: Bổ sung sau (có hạn).

Màu badge dùng bảng trạng thái ở [CLAUDE.md](../../CLAUDE.md) mục 3; trạng thái mới cần thống nhất trước khi dựng UI.

## 8. Phân quyền

| Chức năng | Nhân viên mới | Quản lý | Buddy | HR Onboarding | HR Admin | C&B | Back-office | AI-Agent |
|---|---|---|---|---|---|---|---|---|
| Quản lý mẫu | — | — | — | ✓ | — | — | — | Gợi ý |
| Tạo, chốt, huỷ hồ sơ | — | — | — | ✓ | — | — | — | — |
| Xem tiến độ hồ sơ | Việc của mình | Nhân viên của mình | Nhân viên được kèm | All | All | Phần C&B | Ticket của mình | Theo quyền người dùng |
| Nộp giấy tờ | Own | — | — | Thay mặt (có ghi log) | Thay mặt | — | — | — |
| Xem ảnh giấy tờ | Own | — | — | ✓ | ✓ | Giấy tờ C&B cần | — | Đã che dữ liệu nhạy cảm |
| Xác nhận hồ sơ, đối chiếu bản gốc | — | — | — | — | ✓ | — | — | **Không** |
| Gửi thư onboarding | — | — | — | ✓ | — | — | — | Soạn nháp |
| Lập kế hoạch hội nhập | Xem | ✓ | Xem | Xem | — | — | — | Soạn nháp |
| Thực hiện ticket | — | — | — | — | — | Ticket C&B | Ticket của bộ phận | — |

Quản lý **không** xem ảnh giấy tờ cá nhân, giấy khám sức khoẻ, lý lịch của nhân viên mới.
