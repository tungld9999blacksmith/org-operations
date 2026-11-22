# Acceptance Criteria — HRM · Offboarding V1

> Design status: TARGET V1
>
> Implementation status: PROTOTYPE ONLY

These criteria describe the target product behavior. Authorization and business rules must be enforced in the API, not only in the UI.

Mỗi mục `AC-UC-OFB-xx` khớp số với `UC-OFB-xx`. Mã lỗi theo [API contract](api/openapi.yaml). Operation ticket thực hiện (`acceptTicket`, `declineTicket`, `dispatchTicket`, `completeTicket`) và AI (`requestAiSuggestion`, `applyAiSuggestion`) dùng chung, định nghĩa ở [Onboarding API](../../onboarding/docs/api/openapi.yaml).

## AC-UC-OFB-01 — Gửi và duyệt đơn nghỉ việc

- `createResignationRequest`, `withdrawResignationRequest` chỉ `LEAVER` với hồ sơ của mình (HR tạo thay phải có căn cứ, ghi log). `decideResignationRequest` chỉ người duyệt ở bước hiện tại; người duyệt là chính người nghỉ → `403` (BR-OFB-03).
- `calculateEarliestLastWorkingDay` trả LWD sớm nhất theo loại hợp đồng: 45 ngày (không xác định thời hạn), 30 ngày (12–36 tháng), 3 ngày làm việc (< 12 tháng), 0 (thử việc) (BR-OFB-01, 02). Ngày mong muốn sớm hơn mà `agreedEarlier=false` → `422` `NOTICE_PERIOD_NOT_MET`.
- Duyệt bước cuối → `200`, LWD chốt, sinh yêu cầu tạo hồ sơ cho HR. Rút đơn khi công ty đồng ý → đơn `WITHDRAWN`, hồ sơ (nếu có) `CANCELLED`, ticket thu hồi đóng (BR-OFB-04).

## AC-UC-OFB-02 — Khởi tạo hồ sơ offboarding

- Chỉ `OFB_HR` gọi `createOffboarding`.
- Người nghỉ đã có hồ sơ đang mở → `409` `CASE_ALREADY_OPEN`.
- Thành công → `201`; mỗi hạng mục Sổ cấp phát chưa trả của người nghỉ thành một hạng mục thu hồi; hạng mục thêm tay ghi người thêm (BR-OFB-05).

## AC-UC-OFB-03 — Bàn giao công việc

- `createHandoverItem`, `updateHandoverItem`, `sendHandoverItems`: `LEAVER` (own) hoặc `LINE_MANAGER` lập thay. `respondHandoverItem`: chỉ người nhận của hạng mục. `confirmHandoverComplete`: chỉ `LINE_MANAGER`. Sai → `403`.
- Hỏi lại hoặc trả lại thiếu nội dung → `400`. `confirmHandoverComplete` khi còn hạng mục chưa "Đã nhận" → `422` `HANDOVER_ITEMS_OPEN`.
- Thành công → trạng thái hạng mục ghi người, thời điểm; người nghỉ và quản lý thấy hạng mục bị hỏi lại / trả lại. **OPEN (D-OFB-04):** nếu chốt bảo mật, API không nhận trường `link`, `details`.

## AC-UC-OFB-04 — Hoàn trả tài sản

- `recordAssetReturn` chỉ người được giao ticket thu hồi hoặc trưởng bộ phận của phòng nhận.
- Thiếu `condition` → `400`. Hạng mục đã trả → `409`.
- Thành công → hạng mục Sổ cấp phát có `returnedAt`, tình trạng; `MISSING` / `DAMAGED` tạo yêu cầu cho Kế toán, không có số tiền tự tính (BR-OFB-14). **OPEN (D-OFB-06):** bằng chứng hai bên.

## AC-UC-OFB-05 — Thu hồi quyền truy cập

- `completeAccessRevocation` chỉ IT được giao; `requestMailForwarding` chỉ `LINE_MANAGER`.
- Chuyển tiếp email thiếu ngày hết hạn hoặc quá 30 ngày (cấu hình) → `400` (BR-OFB-07).
- Ticket khoá có `scheduledAt` = cuối ngày LWD; đổi LWD → `scheduledAt` đổi, IT được báo. Sau LWD còn tài khoản chưa khoá → cảnh báo HR và trưởng bộ phận IT trong ≤ 5 phút (BR-OFB-06).

## AC-UC-OFB-06 — Clearance

- `submitClearance` chỉ bộ phận được yêu cầu (Kế toán, L&D, Hành chính, IT).
- Ghi khoản tồn thiếu `amount` hoặc `basis` → `400`.
- Thành công → khoản tồn vào đầu vào quyết toán. Quá hạn không trả lời → leo thang; trạng thái vẫn `NO_RESPONSE`, không thành `NONE_OUTSTANDING` (BR-OFB-08).

## AC-UC-OFB-07 — Quyết toán và giấy tờ

- `getSettlementInput` cho `CB_STAFF`, `OFB_HR`; `LEAVER` chỉ xem phần của mình sau khi C&B chốt; vai trò khác `403`. `sendSettlementInput` chỉ `CB_STAFF`.
- Còn clearance `NO_RESPONSE` → `sendSettlementInput` trả `422` `CLEARANCE_INCOMPLETE`; khoản `DISPUTED` tách riêng, không chặn (BR-OFB-09).
- Mọi số (ngày công, phép chưa nghỉ, khấu trừ) do backend tính, có nguồn (BR-OFB-12, 13). `issueOffboardingDocument` chỉ `OFB_HR`; nội dung AI phải được HR áp dụng trước khi phát hành.

## AC-UC-OFB-08 — Exit interview

- `recordExitInterview`: `OFB_HR` hoặc `LEAVER` (own). `getExitInterviewReport`: chỉ `OFB_HR`; `LINE_MANAGER` → `403`.
- Người nghỉ từ chối → ghi `DECLINED`, không chặn đóng hồ sơ.
- Báo cáo chỉ tổng hợp; nhóm < 5 người gộp vào "Khác" (BR-OFB-16).

## AC-UC-OFB-09 — Đóng hồ sơ

- Chỉ `OFB_HR` gọi `closeOffboarding`.
- Thiếu điều kiện BR-OFB-15 và `withOutstanding=false` → `422` `CLOSE_CONDITIONS_NOT_MET` kèm danh sách. `withOutstanding=true` mà thiếu người theo dõi → `400`.
- Thành công → `CLOSED` hoặc `CLOSED_WITH_OUTSTANDING`; trạng thái nhân viên đổi; audit.

## AC-UC-OFB-10 — Lập và phát hành hồ sơ theo LWD

- Chỉ `OFB_HR` gọi `createOffboarding`, `addLeavers`, `createOffboardingStep`, `updateOffboardingStep`, `createOffboardingPrepTask`, `publishOffboarding`.
- `publishOffboarding` trả `422` `PUBLISH_VALIDATION_FAILED` khi: người nghỉ thiếu lý do, loại hợp đồng, quản lý; LWD sớm hơn LWD sớm nhất mà không có thoả thuận; chặng thiếu địa điểm; chặng đang bị từ chối (BR-OFB-19).
- Thành công → `RUNNING`; ticket gửi; cổng nghỉ việc, màn nhận bàn giao mở; mọi `dueAt` tính theo LWD.

## AC-UC-OFB-11 — Chỉ định phụ trách, tạo ticket

- `assignOffboardingStep`, `createOffboardingStepTicket` chỉ `OFB_HR`. Phản hồi ticket theo AC-UC-ONB-14 (dùng chung).
- Người bận thiếu `confirmBusy=true` → `409` `ASSIGNEE_BUSY`. Thiếu tiêu đề, mô tả, email sai → `400`.
- Thành công → `201`; ticket kèm danh sách người nghỉ và kết quả cần đạt; mục Đã export ghi người tạo, cờ AI. Quá hạn chấp nhận → nhắc, báo HR (BR-OFB-20).

## AC-UC-OFB-12 — Kết quả cần đạt

- `completeOffboardingOutcome`: bên được giao, trưởng bộ phận, `LEAVER` (việc của mình), `OFB_HR` (ghi đánh thay). `reopenOffboardingOutcome`: chỉ `OFB_HR`.
- Done lại kết quả đã done → `409`; mở lại thiếu lý do → `400`.
- Thành công → ghi người, vai trò, thời điểm (BR-OFB-18); `timeStatus` thành `DONE_ON_TIME` / `DONE_LATE`.

## AC-UC-OFB-13 — Tiến độ chung, trao đổi

- `getOffboardingTracker` trả theo vai trò: `LEAVER`, `HANDOVER_RECEIVER` không nhận kênh nội bộ, khoản công nợ, quyết toán, exit interview; việc của bên khác quá hạn hiện "Đang chậm" với người nghỉ.
- `postOffboardingTaskProgress` chỉ chủ việc; % ngoài 0–100 → `400`; hoàn thành thiếu kết quả khi việc yêu cầu kết quả → `400`.
- `postOffboardingMessage` kênh `INTERNAL` bởi `LEAVER` → `403`; thành công → `201`, audit.

## AC-UC-OFB-14 — Theo dõi quá hạn và can thiệp

- `listOffboardings` hỗ trợ `?timeStatus=OVERDUE`; mỗi chặng, kết quả, việc, ticket có `dueAt`, `timeStatus` do backend tính (BR-OFB-17).
- Hồ sơ trả `paymentDueDate` = LWD + 14 ngày làm việc; còn ≤ 3 ngày làm việc mà chưa gửi đầu vào quyết toán → cảnh báo HR (BR-OFB-10).
- Nhắc người giữ sau 24 giờ quá hạn, báo trưởng bộ phận sau 48 giờ (cấu hình).

## AC-UC-OFB-15 — Đổi LWD

- Chỉ `OFB_HR` gọi `changeLastWorkingDay`.
- LWD trong quá khứ → `400`; sớm hơn LWD sớm nhất mà không có thoả thuận → `422` `NOTICE_PERIOD_NOT_MET`; hồ sơ đã đóng → `409`.
- Thành công → mọi hạn chưa xong, giờ khoá tài khoản, hạn thanh toán tính lại; phản hồi liệt kê người phụ trách bận ở lịch mới; IT và các bên được báo.

## Definition of Ready for Step 7

A backend work item is ready only when it names its API operation, application service, repository dependencies, authorization and privacy rule, validation/error outcomes, time-status impact, and unit-test cases.
