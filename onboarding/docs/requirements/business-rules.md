# Business Rules — HRM · Onboarding V1

> Design status: TARGET V1  
> Implementation status: NOT STARTED (prototype mô phỏng một phần)

Only rules confirmed by project documentation are catalogued here. Nguồn gốc: [hrm/requirements/business-rules.md](../../../requirements/business-rules.md) (BR-ONB-01…14, BR-DOC, BR-COM) và [onboarding-prd.md](../../onboarding-prd.md) mục 6 (BR-ONB-15…19, đề xuất). Căn cứ pháp lý cần Pháp chế xác nhận (Q-14). Số có ghi "cấu hình" là tham số.

## BR-ONB-01 — Một hồ sơ mở cho mỗi người mới

- **Source:** Vận hành · AC-UC-ONB-02
- **Related US:** US-ONB-18
- **Related API:** `publishProcess`
- **Rule:** Mỗi người mới có đúng một hồ sơ onboarding đang mở. Không tạo hồ sơ khi thiếu ngày đi làm, vị trí, phòng ban, quản lý trực tiếp.

## BR-ONB-02 — Mẫu theo ngày hiệu lực

- **Source:** Vận hành · AC-UC-ONB-01
- **Related US:** US-ONB-01
- **Related API:** `createProcess`, `updateTemplate`
- **Rule:** Chặng và đầu việc sinh từ mẫu có hiệu lực tại ngày tạo process. Đổi mẫu không ảnh hưởng process đang chạy.

## BR-ONB-03 — Hạn theo ngày làm việc so với D0

- **Source:** Vận hành · AC-UC-ONB-11
- **Related US:** US-ONB-34
- **Related API:** `changeProcessStartDate`
- **Rule:** Hạn tính theo ngày làm việc so với D0. Đổi D0 thì mọi hạn chưa xong dời theo và các bên được báo.

## BR-ONB-04 — Không áp dụng phải có lý do

- **Source:** Kiểm soát
- **Related US:** US-ONB-27
- **Related API:** `updatePrepTask`
- **Rule:** Đầu việc bắt buộc chỉ chuyển "Không áp dụng" khi HR ghi lý do.

## BR-ONB-05 — Ticket cấp phát cần đủ kết quả

- **Source:** Phục vụ thu hồi khi offboarding · AC-UC-ONB-03
- **Related US:** US-ONB-03
- **Related API:** `completeTicket`
- **Rule:** Ticket cấp phát chỉ "Hoàn thành" khi nhập đủ trường kết quả (mã tài sản cho từng người); kết quả ghi vào Sổ cấp phát.

## BR-ONB-06 — Sẵn sàng ngày đầu

- **Source:** Goal G1 · AC-UC-ONB-10
- **Related US:** US-ONB-04
- **Related API:** `getReadinessBoard`
- **Rule:** Hồ sơ "Sẵn sàng ngày đầu" khi mọi việc trong danh sách điều kiện D-1 ([checklist catalog mục 7](../../02-checklist-catalog.md)) đã xong.

## BR-ONB-07 — Nhắc và leo thang

- **Source:** Nền tảng ticket · AC-UC-ONB-10
- **Related US:** US-ONB-15
- **Related API:** (job nền) · `getReadinessBoard`
- **Rule:** Việc quá hạn: nhắc người giữ sau 24 giờ, báo trưởng bộ phận sau 48 giờ. Còn dưới 2 ngày làm việc trước D0 thì báo HR ngay (cấu hình).

## BR-ONB-08 — Ký hợp đồng trước khi làm việc

- **Source:** BLLĐ 2019 Đ.13, 14
- **Related US:** US-ONB-05
- **Related API:** `getCase`
- **Rule:** Hợp đồng thử việc / lao động phải ký trước khi bắt đầu làm việc; tới D0 chưa ghi nhận đã ký thì cảnh báo.

## BR-ONB-09 — Thời gian thử việc tối đa

- **Source:** BLLĐ 2019 Đ.25
- **Related US:** US-ONB-40
- **Related API:** `closeCase`
- **Rule:** Thử việc không vượt 180 ngày (quản lý doanh nghiệp), 60 ngày (cao đẳng trở lên), 30 ngày (trung cấp, công nhân kỹ thuật, nghiệp vụ), 6 ngày làm việc (công việc khác). Nhắc đánh giá trước hạn.

## BR-ONB-10 — Chỉ người bấm gửi

- **Source:** AI-1 · AC-UC-ONB-07, 15
- **Related US:** US-ONB-10, 24
- **Related API:** `sendMail`, `createStepTicket`
- **Rule:** Thư, email, thông báo chỉ được gửi khi HR bấm gửi. Dữ liệu trong thư do hệ thống điền từ process.

## BR-ONB-11 — Quyền theo nhóm vị trí

- **Source:** Least privilege
- **Related US:** US-ONB-02
- **Related API:** `createStepTicket`
- **Rule:** Quyền truy cập cấp theo nhóm quyền của vị trí; quyền ngoài nhóm cần quản lý đề nghị và bên sở hữu hệ thống đồng ý.

## BR-ONB-12 — Huỷ phải thu hồi

- **Source:** Kiểm soát tài sản, quyền · AC-UC-ONB-11
- **Related US:** US-ONB-16
- **Related API:** `removeProcessPerson`
- **Rule:** Huỷ onboarding đóng mọi ticket đang mở; mỗi thứ đã cấp sinh một ticket thu hồi. Hồ sơ chỉ "Đã huỷ" khi ticket thu hồi xong.

## BR-ONB-13 — Ngưỡng đạt bài thu hoạch

- **Source:** Đào tạo hội nhập · AC-UC-ONB-08
- **Related US:** US-ONB-13, 14
- **Related API:** `recordAttendance`
- **Rule:** Bài thu hoạch có ngưỡng đạt (cấu hình). Không đạt được làm lại; quá số lần cho phép thì báo HR và quản lý.

## BR-ONB-14 — Điều kiện đóng hồ sơ

- **Source:** Vận hành · AC-UC-ONB-12
- **Related US:** US-ONB-40
- **Related API:** `closeCase`
- **Rule:** Hồ sơ chỉ đóng khi mọi đầu việc bắt buộc xong, không còn giấy tờ bắt buộc thiếu, đã tạo nhắc đánh giá thử việc.

## BR-ONB-15 — Ai được đánh done kết quả cần đạt

- **Source:** Q-29 · AC-UC-ONB-16
- **Related US:** US-ONB-25, 26
- **Related API:** `completeOutcome`, `acknowledgeOutcome`, `reopenOutcome`
- **Status:** ACCEPTED (phạm vi người mới chờ Q-29)
- **Rule:** Kết quả được đánh done bởi bên được giao, HR, hoặc người mới (với việc người mới đã nhận). Luôn ghi người, vai trò, thời điểm; HR đánh thay ghi rõ.

## BR-ONB-16 — Điều kiện phát hành

- **Source:** UC-ONB-13 · AC-UC-ONB-13
- **Related US:** US-ONB-29
- **Related API:** `publishProcess`
- **Status:** ACCEPTED
- **Rule:** Process chỉ phát hành khi có ít nhất một người mới đủ họ tên, chức danh, phòng ban; mọi chặng có địa điểm; không chặng nào đang bị từ chối.

## BR-ONB-17 — Hạn chấp nhận ticket

- **Source:** UC-ONB-14 · AC-UC-ONB-14
- **Related US:** US-ONB-21, 22
- **Related API:** `acceptTicket`, `declineTicket`, `dispatchTicket`
- **Status:** ACCEPTED
- **Rule:** Ticket tới người cụ thể phải được chấp nhận trước hạn (mặc định 17:00 ngày làm việc kế tiếp, cấu hình). Quá hạn thì nhắc, sau đó báo HR.

## BR-ONB-18 — Bảng giá trị theo người đi kèm ticket

- **Source:** F-ONB-19 · AC-UC-ONB-13
- **Related US:** US-ONB-20
- **Related API:** `setStepVariants`, `createStepTicket`
- **Status:** ACCEPTED
- **Rule:** Giá trị "khác nhau theo người" do HR nhập hoặc lấy từ mẫu theo vị trí; ticket của chặng đó luôn kèm bảng giá trị theo người.

## BR-ONB-19 — Tài liệu đã export ghi người tạo

- **Source:** BR-COM-02 · AC-UC-ONB-15
- **Related US:** US-ONB-28
- **Related API:** `listExportedDocuments`
- **Status:** ACCEPTED
- **Rule:** Tài liệu đã export ghi người tạo và cờ "có AI"; nội dung AI chỉ vào Đã export khi HR gửi hoặc bấm Áp dụng.

## BR-ONB-20 — Trạng thái thời gian do hệ thống tính

- **Source:** Yêu cầu 18/11/2026 ("hệ thống check theo thời gian, hiển thị quá hạn") · AC-UC-ONB-10
- **Related US:** US-ONB-41
- **Related API:** mọi phản hồi có `timeStatus`; `getReadinessBoard`
- **Status:** OPEN (ngưỡng)
- **Rule:** Mỗi chặng, kết quả cần đạt, việc chuẩn bị, ticket có hạn (`dueAt`) và trạng thái: Đúng hạn, Sắp đến hạn, Quá hạn, Xong đúng hạn, Xong trễ. Trạng thái do backend tính theo đồng hồ máy chủ, cuộn lên chặng → process; AI không tính.
- **Execution:** Hạn chặng có giờ = giờ kết thúc; chặng chỉ có hạn = 17:30 ngày hạn. "Sắp đến hạn" đề xuất: còn ≤ 1 ngày làm việc (việc có hạn trong ngày) hoặc ≤ 2 giờ (việc có giờ cụ thể); chờ HR chốt và tính theo ngày làm việc hay giờ làm việc.

## BR-DOC-01 … BR-DOC-12 — Hồ sơ giấy tờ, OCR, AI check

| ID | Rule | Related US | Related API |
|---|---|---|---|
| BR-DOC-01 | Phải đồng ý xử lý dữ liệu (nêu rõ OCR/AI) trước khi tải giấy tờ; lưu bản ghi đồng ý (Luật 91/2025/QH15; NĐ 356/2025) | US-ONB-06 | `recordConsent`, `uploadDocument` |
| BR-DOC-02 | Trường dưới ngưỡng tin cậy không tự điền | US-ONB-07, 19 | `uploadDocument`, `importProcessPeople` |
| BR-DOC-03 | Trường định danh luôn cần HR Admin xác nhận | US-ONB-07 | `confirmDocumentField` |
| BR-DOC-04 | Chỉ "Đã chấp nhận" khi không còn cờ Bất nhất; xử lý cờ phải ghi cách giải quyết | US-ONB-08 | `acceptDocument` |
| BR-DOC-05 | Chỉ HR Admin đánh dấu hợp lệ và "Đã đối chiếu bản gốc"; AI không có quyền | US-ONB-09 | `verifyOriginalDocument` |
| BR-DOC-06 | Không giữ bản chính; ghi "Đã trả bản gốc" (BLLĐ 2019 Đ.17) | US-ONB-09 | `verifyOriginalDocument` |
| BR-DOC-07 | Giấy tờ được phép nợ có hạn bổ sung (đề xuất 30 ngày, cấu hình) | US-ONB-06 | `submitDocuments` |
| BR-DOC-08 | AI không dùng từ "giả mạo"; hiển thị "Cần kiểm tra bản gốc" | US-ONB-08 | `getDocumentReview` |
| BR-DOC-09 | Sức khoẻ chỉ lưu kết luận đủ/không đủ; không gửi bệnh lý cho AI | US-ONB-06 | `uploadDocument` |
| BR-DOC-10 | Sửa thông tin sau khi chấp nhận cần giấy tờ chứng minh, HR Admin duyệt; lưu giá trị cũ | US-ONB-07 | `updateDocumentFields` |
| BR-DOC-11 | Lưu giá trị OCR ban đầu và giá trị cuối | US-ONB-07 | `confirmDocumentField` |
| BR-DOC-12 | Hồ sơ ứng viên không nhận việc được xoá/lưu theo thời hạn quy định (Q-07) | US-ONB-16 | `removeProcessPerson` |

## BR-COM-01 … BR-COM-04 — Dùng chung (tham chiếu)

| ID | Rule | Ghi chú |
|---|---|---|
| BR-COM-01 | Áp dụng AI-1…AI-5 của spec ticket | |
| BR-COM-02 | Nội dung AI có nhãn "Gợi ý của AI", nút Áp dụng / Bỏ qua, ghi log | `requestAiSuggestion`, `applyAiSuggestion` |
| BR-COM-03 | Mọi thao tác trên hồ sơ, giấy tờ, Sổ cấp phát ghi audit log | |
| BR-COM-04 | Không có assistant chat | **Mâu thuẫn với prototype** — Q-27 |
