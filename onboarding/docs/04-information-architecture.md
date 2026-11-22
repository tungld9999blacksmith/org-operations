# Information architecture

> Design status: TARGET V1
>
> Current implementation: PROTOTYPE ONLY ([module theo vai trò](../prototype/module/index.html))

```text
HRM · Onboarding
│
├── Public
│   └── Đăng nhập (SSO nhân viên · tài khoản tạm người mới)
│
└── Authenticated (app shell: header + sidebar thu gọn 64px / mở 3/12)
    ├── HR Onboarding
    │   ├── P-ONB-01 Tổng quan (sẵn sàng D-1, quá hạn)
    │   ├── P-ONB-02 Danh sách process (lọc trạng thái, cột Quá hạn)
    │   │   └── M-ONB-01 Tạo process (một người / nhiều người)
    │   ├── P-ONB-03 Soạn process
    │   │   ├── Checklist chuẩn bị (dropdown) → D-ONB-01 Việc chuẩn bị
    │   │   ├── Timeline chặng (stepper) → nội dung chặng, kết quả cần đạt
    │   │   ├── D-ONB-02 Người mới · D-ONB-03 Tạo ticket
    │   │   ├── M-ONB-02 Xem như người mới · M-ONB-03 Phát hành / lỗi
    │   │   ├── M-ONB-04 Chọn người đang bận · M-ONB-05 Tài liệu đã export
    │   │   └── Cột phải: tài liệu Đã import / Đã export · trợ lý (chờ Q-27)
    │   ├── P-ONB-04 Hồ sơ một người mới
    │   ├── P-ONB-07 Định hướng, đào tạo
    │   └── P-ONB-08 Mẫu onboarding
    ├── HR Admin
    │   ├── P-ONB-05 Hàng đợi kiểm tra giấy tờ
    │   └── P-ONB-06 Kiểm tra giấy tờ, OCR, đối chiếu bản gốc
    ├── Support staff / lead (nền tảng ticket M3)
    │   ├── P-ONB-09 Hộp ticket (Của tôi / Của phòng; Cần phản hồi / Đang làm / Đã xong)
    │   └── P-ONB-10 Chi tiết ticket thực hiện (modal ghi mã tài sản, cập nhật, từ chối)
    ├── Chung nhiều bên
    │   └── P-ONB-11 Màn theo dõi chung (giai đoạn, việc theo bên, kênh chung / nội bộ)
    ├── Người mới (cổng)
    │   ├── P-ONB-12 Trang chủ cổng (việc tiếp theo, việc cần làm)
    │   ├── P-ONB-13 Nộp hồ sơ · P-ONB-14 Thông tin cá nhân · P-ONB-15 Policy
    │   └── P-ONB-16 Lịch · P-ONB-17 Hợp đồng · P-ONB-18 Bài thu hoạch
    ├── Quản lý trực tiếp
    │   ├── P-ONB-20 Người mới của team
    │   └── P-ONB-19 Kế hoạch hội nhập
    └── 403 / 404
```

Routes: `/onboarding` `/onboarding/processes` `/onboarding/processes/:id?step=` `/onboarding/cases/:id` `/onboarding/review` `/onboarding/review/:caseId` `/onboarding/sessions` `/onboarding/templates` `/tickets?box=mine|dept` `/tickets/:id` `/onboarding/track/:caseId?channel=` `/portal` `/portal/documents` `/portal/profile` `/portal/policies` `/portal/schedule` `/portal/contracts` `/portal/assessments` `/team/onboarding` `/team/onboarding/:caseId/plan` `/403`.

Mã màn giữ theo hệ mã dự án: `P` trang · `D` drawer · `M` modal (tương ứng `SCR-xx` của template). Drawer và modal không có route riêng; trạng thái mở ghi ở query khi cần chia sẻ link (`?step=`, `?channel=`).

## Page permissions

| Page | Who can access |
|---|---|
| P-ONB-01, 02, 03, 07, 08 | `ONB_HR` (P-ONB-01, 02 chỉ xem: `ONB_HR_ADMIN`) |
| P-ONB-04 | `ONB_HR`, `ONB_HR_ADMIN`; `LINE_MANAGER` (team, không ảnh giấy tờ); `BUDDY` (hạn chế) |
| P-ONB-05, 06 | `ONB_HR_ADMIN`; `ONB_HR` chỉ xem |
| P-ONB-09, 10 | `SUPPORT_STAFF` (ticket của mình), `SUPPORT_LEAD` (ticket phòng), người nhận đích danh khác |
| P-ONB-11 | mọi vai trò có liên quan hồ sơ; người mới không thấy kênh nội bộ |
| P-ONB-12…18 | `NEW_HIRE` (own); `ONB_HR` xem thay (ghi log) |
| P-ONB-19, 20 | `LINE_MANAGER`; người mới, buddy, HR chỉ xem P-ONB-19 |

Chi tiết theo hành động: [03-use-cases.md](03-use-cases.md#role--feature-matrix).

## Screen inventory

| Screen ID | Screen | Presentation | Related stories | Status |
|---|---|---|---|---|
| `P-ONB-01` | Tổng quan | Page | US-ONB-04, 15, 41 | Current mock and target |
| `P-ONB-02` | Danh sách process | Page | US-ONB-18, 41 | Current mock and target |
| `M-ONB-01` | Tạo process | Modal | US-ONB-18 | Current mock and target |
| `P-ONB-03` | Soạn process | Page | US-ONB-01, 02, 20, 21, 25, 27, 29, 34, 41 | Current mock and target |
| `D-ONB-01` | Việc chuẩn bị | Drawer | US-ONB-27, 33 | Current mock and target |
| `D-ONB-02` | Người mới | Drawer | US-ONB-18, 19 | Current mock and target |
| `D-ONB-03` | Tạo ticket | Drawer | US-ONB-24, 28 | Current mock and target |
| `M-ONB-02` | Xem như người mới | Modal | US-ONB-29 | Current mock and target |
| `M-ONB-03` | Phát hành / lỗi | Modal | US-ONB-29 | Current mock and target |
| `M-ONB-04` | Chọn người đang bận | Modal | US-ONB-21 | Current mock and target |
| `M-ONB-05` | Tài liệu đã export | Modal | US-ONB-28 | Current mock and target |
| `P-ONB-04` | Hồ sơ một người mới | Page | US-ONB-04, 40 | Current mock and target |
| `P-ONB-05` | Hàng đợi kiểm tra giấy tờ | Page | US-ONB-07 | Current mock and target |
| `P-ONB-06` | Kiểm tra giấy tờ, đối chiếu | Page | US-ONB-07, 08, 09 | Current mock and target |
| `P-ONB-07` | Định hướng, đào tạo | Page | US-ONB-13 | Current mock and target |
| `P-ONB-08` | Mẫu onboarding | Page | US-ONB-01 | Current mock and target |
| `P-ONB-09` | Hộp ticket | Page | US-ONB-22, 23, 41 | Current mock and target |
| `P-ONB-10` | Chi tiết ticket thực hiện | Page (panel) | US-ONB-03, 22, 25 | Current mock and target |
| `P-ONB-11` | Màn theo dõi chung | Page | US-ONB-31, 41 | Current mock and target |
| `P-ONB-12` | Trang chủ cổng | Page | US-ONB-05, 26 | Current mock and target |
| `P-ONB-13` | Nộp hồ sơ | Page | US-ONB-06 | Current mock and target |
| `P-ONB-14…18` | Thông tin, policy, lịch, hợp đồng, bài thu hoạch | Page | US-ONB-05, 12, 14, 17 | Current mock (gộp một trang) and target |
| `P-ONB-19, 20` | Kế hoạch hội nhập, người mới của team | Page | US-ONB-11, 12 | Target only |

## Requirement-to-screen mapping

| Requirement | Primary screen/action |
|---|---|
| US-ONB-18, 29 | `P-ONB-02` → `M-ONB-01` → `P-ONB-03` → `M-ONB-03` Phát hành |
| US-ONB-20 | `P-ONB-03` chặng → bật "khác nhau theo người" |
| US-ONB-21, 24 | `P-ONB-03` khối Phụ trách → `M-ONB-04` → `D-ONB-03` |
| US-ONB-22, 23, 03 | `P-ONB-09` → `P-ONB-10` Chấp nhận / Từ chối / Phân công / Ghi mã tài sản |
| US-ONB-25, 26 | `P-ONB-03` / `P-ONB-10` Done · `P-ONB-12` Xác nhận |
| US-ONB-27, 33 | `P-ONB-03` checklist → `D-ONB-01` lệnh agent |
| US-ONB-34 | `P-ONB-03` header đổi D0 |
| US-ONB-41, 04, 15 | `P-ONB-01`, `P-ONB-02` cột Quá hạn, stepper "!", `P-ONB-09` badge |
| US-ONB-06, 07, 08, 09 | `P-ONB-13` → `P-ONB-05` → `P-ONB-06` |
| US-ONB-31 | `P-ONB-11` kênh chung / nội bộ |

## Screen hierarchy

```mermaid
flowchart TB
    Login["Đăng nhập"] --> Shell["App shell theo vai trò"]
    Shell --> Dash["P-ONB-01 Tổng quan"]
    Shell --> List["P-ONB-02 Danh sách process"]
    List --> Create["M-ONB-01 Tạo process"]
    List --> Editor["P-ONB-03 Soạn process"]
    Editor --> Prep["D-ONB-01 Việc chuẩn bị"]
    Editor --> Person["D-ONB-02 Người mới"]
    Editor --> Ticket["D-ONB-03 Tạo ticket"]
    Editor --> Publish["M-ONB-03 Phát hành"]
    Shell --> Review["P-ONB-05 → P-ONB-06 Kiểm tra giấy tờ"]
    Shell --> Inbox["P-ONB-09 Hộp ticket → P-ONB-10"]
    Shell --> Track["P-ONB-11 Theo dõi chung"]
    Shell --> Portal["P-ONB-12 Cổng người mới → P-ONB-13…18"]
    Shell --> Team["P-ONB-20 → P-ONB-19 Kế hoạch hội nhập"]
    Shell --> Forbidden["403"]
```

## Primary task flows

```mermaid
flowchart LR
    A["P-ONB-02 Mở danh sách"] --> B["Lọc trạng thái / Quá hạn"] --> C["P-ONB-03 Mở process"]
    C --> D["Sửa chặng, chỉ định, tạo ticket"] --> E["Client validation"] --> F["API validation"]
    F -->|Success| G["Cập nhật stepper, timeStatus; toast"]
    F -->|Field error| D
    F -->|409 ASSIGNEE_BUSY| H["M-ONB-04 xác nhận người bận"]
    F -->|422 PUBLISH_VALIDATION_FAILED| I["M-ONB-03 danh sách lỗi"]
    F -->|401| J["Về đăng nhập"]
    F -->|403| K["403"]
```

| Flow | Người dùng | Màn hình | Story |
|---|---|---|---|
| TF-ONB-01 Lập đợt nhiều người, phát hành | HR | P-ONB-02 → M-ONB-01 → P-ONB-03 → M-ONB-02 → M-ONB-03 | 18, 19, 20, 29 |
| TF-ONB-02 Chỉ định người theo lịch rảnh | HR | P-ONB-03 → M-ONB-04 → D-ONB-03 | 21, 24 |
| TF-ONB-05 Nhận và hoàn thành ticket | Support | P-ONB-09 → P-ONB-10 | 03, 22, 23, 25 |
| TF-ONB-06 Người mới chuẩn bị trước ngày đầu | Người mới | P-ONB-12 → 13 → 15 → 16 | 05, 06, 17, 26 |
| TF-ONB-07 Rà quá hạn, sẵn sàng D-1 | HR | P-ONB-01 → P-ONB-03 | 04, 15, 41 |
| TF-ONB-10 Kiểm tra giấy tờ | HR Admin | P-ONB-05 → P-ONB-06 | 07, 08, 09 |

Toàn bộ TF-ONB-01…10: [information-architecture.md](../information-architecture.md#6-luồng-nhiệm-vụ-chính).

## UI/UX state contract

| State | Required behavior |
|---|---|
| Initial loading | Skeleton theo bố cục thật; khối AI hiện "Đang soạn…" |
| Empty | Câu giải thích + hành động tiếp theo (vd. "Chưa có process. Chọn một kiểu ở trên để tạo.") |
| Validation error | Viền đỏ, thông báo dưới ô, focus ô lỗi đầu tiên; drawer/modal không đóng |
| API error | Thông báo ngắn, mã tham chiếu (`traceId`), nút thử lại; giữ dữ liệu đã nhập |
| Unauthorized | Về đăng nhập, giữ URL quay lại |
| Forbidden | Trang 403; trong trang thì ẩn khối, không hiện dạng khoá |
| Saving | Nút chính hiện đang lưu, khoá bấm lặp |
| Success | Toast ngắn nói kết quả và ai được báo |
| Destructive confirmation | Modal nêu hệ quả (gỡ người → thu hồi; mở lại kết quả → ghi log); nút xác nhận ghi đúng hành động |
| Time status | Badge có chữ: Đúng hạn (`draft`), Sắp đến hạn (`pending`), Quá hạn (`overdue`), Xong đúng hạn (`done`), Xong trễ (`returned`); stepper thêm "!" đỏ khi quá hạn |
| AI | Khối "Gợi ý của AI" màu sapphire, nút Áp dụng / Bỏ qua |
| Read-only | Process Hoàn tất: khoá mọi ô, ẩn Phát hành |

Bảng trạng thái nghiệp vụ (process, phụ trách chặng, kết quả, ticket, giấy tờ): [information-architecture.md mục 7.2](../information-architecture.md#72-trạng-thái-nghiệp-vụ-và-hiển-thị).

## Responsive and accessibility rules

- Bảng rộng (danh sách process, theo người) cuộn ngang trong khung, cột đầu cố định; < 1000 px hộp ticket chuyển một cột.
- Drawer/modal: bẫy focus, Esc đóng, trả focus về nút mở; stepper là `tablist`, phím mũi tên chuyển chặng.
- Mọi ô có nhãn; trạng thái có chữ, không chỉ màu; ngày `dd/mm/yyyy`, giờ 24h; cổng người mới dùng được ở 360 px.

## Screen-to-API mapping

| Screen | API operations |
|---|---|
| P-ONB-01 | `getReadinessBoard` |
| P-ONB-02, M-ONB-01 | `listProcesses`, `createProcess` |
| P-ONB-03 | `getProcess`, `updateProcess`, `changeProcessStartDate`, `createStep`, `updateStep`, `deleteStep`, `setStepVariants`, `createOutcome`, `completeOutcome`, `reopenOutcome`, `publishProcess` |
| D-ONB-01 | `createPrepTask`, `updatePrepTask`, `requestAiSuggestion`, `applyAiSuggestion` |
| D-ONB-02 | `addProcessPeople`, `importProcessPeople`, `updateProcessPerson`, `removeProcessPerson` |
| D-ONB-03, M-ONB-04 | `listAssigneeAvailability`, `assignStep`, `createStepTicket` |
| Cột tài liệu, M-ONB-05 | `listLibraryItems`, `uploadLibraryItem`, `listExportedDocuments` |
| P-ONB-04 | `getCase`, `createMailDraft`, `sendMail`, `closeCase` |
| P-ONB-05, 06 | `listReviewQueue`, `getDocumentReview`, `confirmDocumentField`, `acceptDocument`, `requestDocumentSupplement`, `verifyOriginalDocument` |
| P-ONB-07 | `createSession`, `recordAttendance` |
| P-ONB-08 | `listTemplates`, `createTemplate`, `updateTemplate` |
| P-ONB-09, 10 | `listMyTickets`, `acceptTicket`, `declineTicket`, `dispatchTicket`, `postTicketProgress`, `completeOutcome`, `completeTicket` |
| P-ONB-11 | `getCase`, `listTrackMessages`, `postTrackMessage`, `pinTrackMessage` |
| P-ONB-12…18 | `getMyPortal`, `recordConsent`, `uploadDocument`, `updateDocumentFields`, `submitDocuments`, `acknowledgePolicy`, `acknowledgeOutcome` |
| P-ONB-19, 20 | `getIntegrationPlan`, `updateIntegrationPlan` |

## Current UI versus target V1

- P-ONB-01, 04, 07, 08 đã ở app shell v2 (prototype ver-2, bản React).
- Prototype giả lập phía bên kia (liên kết "Giả lập: …"), đồng hồ demo cố định; mục tiêu dùng đồng hồ máy chủ và `timeStatus` từ API.
- Chat trợ lý (P-ONB-03) và hỏi đáp trên cổng (P-ONB-12) chờ Q-27; nếu giữ BR-COM-04 thì thay bằng nút "Kiểm tra kế hoạch" và FAQ.
- Thẻ "Việc tiếp theo" trên cổng chưa là yêu cầu chính thức (F-ONB-29 OPEN).
- TODO trước khi tích hợp API: chốt ngưỡng Sắp đến hạn; chốt nguồn lịch rảnh (Q-28); màu badge ticket thực hiện (DS-01).

## Hiện thực React (hrm-web)

Bản React của prototype ver-2 nằm ở `hrm/src/hrm-web/src`, dữ liệu mẫu, chưa gọi API.

| Màn | Route | Component |
|---|---|---|
| P-ONB-01 | `/onboarding` | `features/onboarding/pages/onboarding-dashboard-page.tsx` |
| P-ONB-02, M-ONB-01 | `/onboarding/processes` | `process-list-page.tsx` |
| P-ONB-03 | `/onboarding/processes/:processId` | `process-editor-page.tsx` → `features/process-engine/components/process-editor.tsx` |
| P-ONB-04 | `/onboarding/cases/:caseId` | `case-detail-page.tsx` |
| P-ONB-05, 06 | `/onboarding/review` | `document-review-page.tsx` |
| P-ONB-07 | `/onboarding/sessions` | `sessions-page.tsx` |
| P-ONB-08 | `/onboarding/templates` | `templates-page.tsx` |
| P-ONB-09, 10 | `/tickets` | `ticket-inbox-page.tsx` |
| P-ONB-11 | `/onboarding/track/:caseId` | `onb-tracker-page.tsx` → `features/tracker/journey-tracker.tsx` |
| P-ONB-12…18 | `/portal` | `new-hire-portal-page.tsx` |

Màn soạn process và màn theo dõi chung dùng chung với Offboarding (ADR-009): `features/process-engine` (cấu hình `onboarding-config.ts`) và `features/tracker` (cấu hình `onboarding-tracker-config.tsx`).
