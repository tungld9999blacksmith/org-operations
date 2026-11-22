# Acceptance Criteria — HRM · Onboarding V1

> Design status: TARGET V1
>
> Implementation status: PROTOTYPE ONLY

These criteria describe the target product behavior. Authorization and business rules must be enforced in the API, not only in the UI.

Mỗi mục `AC-UC-ONB-xx` khớp số với `UC-ONB-xx`. Mã lỗi theo [API contract](api/openapi.yaml). Story-level Given/When/Then (`AC-ONB-xx.y`) ở [user-stories.md](../user-stories.md).

## AC-UC-ONB-01 — Quản lý mẫu onboarding

- Chỉ `ONB_HR` gọi `createTemplate`, `updateTemplate`; vai trò khác nhận `403`.
- Thiếu tên, ngày hiệu lực, hoặc chặng không có bên phụ trách → `400` kèm lỗi từng trường. Trùng tên + vị trí + ngày hiệu lực → `409`.
- Lưu thành công → `201`/`200`, tạo phiên bản mới; process đã tạo trước đó giữ phiên bản cũ (BR-ONB-02); ghi audit `TEMPLATE_VERSIONED`.

## AC-UC-ONB-02 — Khởi tạo hồ sơ onboarding

- Hồ sơ chỉ được tạo trong `publishProcess`; không có endpoint tạo hồ sơ rời.
- Người mới đã có hồ sơ đang mở → `publishProcess` trả `422` với lỗi `CASE_ALREADY_OPEN` cho người đó (BR-ONB-01).
- Phát hành thành công → mỗi người mới có đúng một hồ sơ trạng thái `PREPARING`; audit `CASE_CREATED`.

## AC-UC-ONB-03 — Thực hiện ticket back-office

- Chỉ người được giao hoặc trưởng bộ phận của phòng nhận ticket gọi `completeOutcome`, `postTicketProgress`, `completeTicket`; người khác `403`.
- Ticket cấp phát thiếu mã tài sản cho bất kỳ người mới nào → `completeTicket` trả `422` `ASSET_CODE_REQUIRED` (BR-ONB-05). Ticket còn kết quả chưa done của bên mình → `422` `OUTCOMES_OPEN`.
- Thành công → `200`, ticket `DONE`, bản ghi Sổ cấp phát cho từng người, audit `TICKET_COMPLETED`; HR thấy chặng cập nhật.

## AC-UC-ONB-04 — Người mới nộp hồ sơ

- Chỉ `NEW_HIRE` với hồ sơ của mình gọi `uploadDocument`, `submitDocuments`; hồ sơ người khác → `404` (không lộ sự tồn tại). HR, HR Admin nộp thay thì audit ghi "nộp thay".
- Chưa có bản ghi đồng ý → `uploadDocument` trả `409` `CONSENT_REQUIRED` (BR-DOC-01). Tệp khác PDF/JPG/PNG hoặc > 10 MB → `400`.
- Thành công → `201`; OCR chạy, trả độ tin cậy từng trường; trường dưới ngưỡng để trống (BR-DOC-02); `submitDocuments` chuyển giấy tờ sang `SUBMITTED`.

## AC-UC-ONB-05 — HR Admin kiểm tra hồ sơ

- Chỉ `ONB_HR_ADMIN` gọi `confirmDocumentField`, `acceptDocument`, `requestDocumentSupplement`; HR Onboarding chỉ đọc; AI không có quyền.
- Còn trường định danh chưa xác nhận hoặc cờ `INCONSISTENT` chưa xử lý → `acceptDocument` trả `422` `UNRESOLVED_FLAGS` (BR-DOC-03, 04). Yêu cầu bổ sung thiếu lý do → `400`.
- Thành công → giấy tờ `ACCEPTED` hoặc `NEEDS_SUPPLEMENT`; lưu giá trị OCR gốc và giá trị cuối (BR-DOC-11); mọi lần xem ảnh ghi log (NFR-SEC-03).

## AC-UC-ONB-06 — Đối chiếu bản cứng

- Chỉ `ONB_HR_ADMIN` gọi `verifyOriginalDocument`; vai trò khác `403`.
- Giấy tờ chưa `ACCEPTED` → `409`. Thiếu xác nhận "đã trả bản gốc" → `400` (BR-DOC-06).
- Thành công → `200`, giấy tờ `ORIGINAL_VERIFIED`, ghi người, thời điểm, chênh lệch (nếu có).

## AC-UC-ONB-07 — Gửi thông tin onboarding

- Chỉ `ONB_HR` gọi `sendMail`; `createMailDraft` trả nháp có `aiGenerated` khi AI soạn. Hệ thống không bao giờ tự gửi (BR-ONB-10).
- Thiếu địa điểm hoặc người đón ở chặng ngày đầu → `422` `MISSING_FIRST_DAY_INFO`. Email người nhận sai định dạng → `400`.
- Gửi thành công → `202`, thư vào tài liệu Đã export với người tạo và cờ AI (BR-ONB-19); link trong thư không chứa dữ liệu cá nhân (NFR-SEC-05).

## AC-UC-ONB-08 — Định hướng, đào tạo hội nhập

- `ONB_HR` và L&D (`SUPPORT_STAFF` phòng L&D) gọi `createSession`, `recordAttendance`; vai trò khác `403`.
- Gán người mới không thuộc process đang chạy → `400`. Buổi trùng phòng, trùng giờ → `409`.
- Thành công → điểm danh gắn hồ sơ; người vắng được đánh dấu để xếp buổi sau; bài thu hoạch không đạt mở lượt làm lại theo cấu hình (BR-ONB-13).

## AC-UC-ONB-09 — Kế hoạch hội nhập phòng ban

- Chỉ `LINE_MANAGER` của người mới gọi `updateIntegrationPlan`; người mới, buddy, HR chỉ đọc qua `getIntegrationPlan`.
- Mốc check-in ngoài thời gian thử việc → `400`.
- Thành công → `200`; người mới thấy lộ trình trên cổng. Chưa có kế hoạch tại D-1 → nhắc quản lý, sau đó báo trưởng phòng.

## AC-UC-ONB-10 — Theo dõi và can thiệp

- `getReadinessBoard` chỉ trả process trong phạm vi của người gọi; `ONB_HR` thấy tất cả.
- Mỗi chặng, kết quả, việc chuẩn bị, ticket trong phản hồi có `timeStatus` ∈ `ON_TRACK`, `DUE_SOON`, `OVERDUE`, `DONE_ON_TIME`, `DONE_LATE` và `dueAt`, do backend tính theo đồng hồ máy chủ (BR-ONB-20).
- Việc quá hạn → nhắc người giữ sau 24 giờ, báo trưởng bộ phận sau 48 giờ; còn dưới 2 ngày làm việc trước D0 thì báo HR ngay (BR-ONB-07). Mức sẵn sàng D-1 = mọi điều kiện D-1 xong (BR-ONB-06).

## AC-UC-ONB-11 — Đổi ngày, huỷ onboarding

- Chỉ `ONB_HR` gọi `changeProcessStartDate`, `removeProcessPerson`; vai trò khác `403`.
- D0 mới trong quá khứ → `400`. Process `DONE` → `409`.
- Đổi D0 thành công → mọi hạn chưa xong dời theo ngày làm việc (BR-ONB-03); phản hồi liệt kê người phụ trách bận ở lịch mới; thông báo các bên. Gỡ người → ticket mở đóng, sinh ticket thu hồi cho thứ đã cấp; hồ sơ `CANCELLED` khi thu hồi xong (BR-ONB-12).

## AC-UC-ONB-12 — Đóng hồ sơ

- Chỉ `ONB_HR` gọi `closeCase`.
- Còn đầu việc bắt buộc chưa xong hoặc giấy tờ bắt buộc thiếu → `422` `CLOSE_CONDITIONS_NOT_MET` kèm danh sách (BR-ONB-14).
- Thành công → hồ sơ `CLOSED`, tạo nhắc đánh giá thử việc trước hạn thử việc (BR-ONB-09); process `DONE` khi mọi hồ sơ đóng.

## AC-UC-ONB-13 — Lập và phát hành process

- Chỉ `ONB_HR` gọi `createProcess`, `updateProcess`, `createStep`, `updateStep`, `setStepVariants`, `createPrepTask`, `publishProcess`.
- `publishProcess` trả `422` `PUBLISH_VALIDATION_FAILED` với danh sách lỗi khi: không có người mới đủ họ tên, chức danh, phòng ban; chặng thiếu địa điểm; chặng đang bị từ chối (BR-ONB-16).
- Thành công → `200`, process `RUNNING`; ticket còn lại được gửi kèm bảng theo người (BR-ONB-18); cổng mở; hồ sơ tạo (AC-UC-ONB-02). AI kiểm tra xung đột chỉ trả gợi ý (`requestAiSuggestion`), không đổi dữ liệu cho tới `applyAiSuggestion`.

## AC-UC-ONB-14 — Chỉ định phụ trách chặng

- `assignStep` chỉ `ONB_HR`. `acceptTicket`, `declineTicket` chỉ người nhận đích danh; `dispatchTicket` chỉ trưởng bộ phận phòng nhận. Sai người → `403`.
- Chọn người đang bận trong khung giờ chặng mà thiếu `confirmBusy=true` → `409` `ASSIGNEE_BUSY`. Từ chối thiếu lý do → `400`. Phản hồi ticket đã đóng → `409`.
- Chấp nhận / phân công → chặng `ACCEPTED` / `DEPT_ASSIGNED`. Từ chối → chặng `DECLINED` ("Cần xử lý"), HR được báo. Quá hạn chấp nhận (mặc định 17:00 ngày làm việc kế tiếp) → nhắc, rồi báo HR (BR-ONB-17).

## AC-UC-ONB-15 — Tạo ticket tuỳ chỉnh

- Chỉ `ONB_HR` gọi `createStepTicket`.
- Thiếu tiêu đề, mô tả, người nhận; `sendEmail=true` mà email sai → `400`.
- Thành công → `201`; ticket (và email nếu chọn) tạo; mục Đã export ghi `createdBy`, `aiGenerated` (BR-ONB-19). Mô tả AI chỉ vào ticket khi HR bấm Tạo.

## AC-UC-ONB-16 — Kết quả cần đạt

- `completeOutcome`: bên được giao, trưởng bộ phận của bên đó, hoặc `ONB_HR` (ghi `onBehalf=true`). `acknowledgeOutcome`: chỉ `NEW_HIRE` với kết quả giao "Người mới" của chính mình. `reopenOutcome`: chỉ `ONB_HR`. Sai → `403`.
- Đánh done kết quả đã done → `409`. Mở lại thiếu lý do → `400`.
- Thành công → ghi người, vai trò, thời điểm (BR-ONB-15); `timeStatus` thành `DONE_ON_TIME` hoặc `DONE_LATE`; chặng xong khi mọi kết quả xong.

## AC-UC-ONB-17 — Nhập người mới từ nguồn

- Chỉ `ONB_HR` gọi `importProcessPeople`, `addProcessPeople`.
- Tệp sai định dạng → `400`. Người trùng (cùng email hoặc số CCCD) → bỏ qua, trả trong `skipped`.
- Thành công → `200` với danh sách đã thêm, nguồn, trường tin cậy thấp để trống (BR-DOC-02).

## AC-UC-ONB-18 — Trao đổi trên màn theo dõi chung

- `postTrackMessage` kênh `INTERNAL` bởi `NEW_HIRE` → `403`; `listTrackMessages` không trả tin nội bộ cho người mới. `pinTrackMessage` chỉ `ONB_HR`.
- Tin rỗng hoặc > 2.000 ký tự → `400`.
- Thành công → `201`, tin lưu theo hồ sơ, có audit (BR-COM-03).

## Definition of Ready for Step 7

A backend work item is ready only when it names its API operation, application service, repository dependencies, authorization rule, validation/error outcomes, time-status impact, and unit-test cases.
