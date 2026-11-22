# Information architecture

> Design status: TARGET V1
>
> Current implementation: PROTOTYPE ONLY ([module theo vai trò](../prototype/module/index.html))

```text
HRM · Offboarding
│
├── Public
│   └── Đăng nhập (SSO nhân viên · tài khoản tạm sau LWD — OPEN)
│
└── Authenticated (app shell: header + sidebar thu gọn 64px / mở 3/12)
    ├── HR
    │   ├── P-OFB-01 Hồ sơ offboarding (theo LWD, lọc trạng thái, cột Quá hạn, hạn thanh toán)
    │   │   └── M-OFB-01 Tạo hồ sơ (một người / nhiều người / theo lý do)
    │   ├── P-OFB-02 Soạn hồ sơ
    │   │   ├── Checklist chuẩn bị → D-OFB-01 Việc chuẩn bị
    │   │   ├── Timeline chặng theo LWD (Trước ngày cuối · LWD · Sau ngày cuối)
    │   │   ├── D-OFB-02 Người nghỉ (hợp đồng, thời hạn báo trước) · D-OFB-03 Tạo ticket
    │   │   ├── M-OFB-02 Xem như người nghỉ · M-OFB-03 Phát hành / lỗi · M-OFB-04 Đóng hồ sơ
    │   │   └── Cột phải: Đã import / Đã export · trợ lý (chờ Q-27)
    │   ├── P-OFB-03 Đơn nghỉ việc (chờ chốt LWD)
    │   ├── P-OFB-04 Exit interview (báo cáo tổng hợp)
    │   └── P-OFB-05 Mẫu offboarding
    ├── Người nghỉ
    │   └── P-OFB-06 Cổng nghỉ việc (việc trước LWD, bàn giao, tài sản, clearance, exit interview, lịch ngày cuối, giấy tờ, quyết toán)
    ├── Người nhận bàn giao
    │   └── P-OFB-07 Nhận bàn giao (hạng mục, buổi chuyển giao, quyền sẽ chuyển)
    ├── Chung nhiều bên
    │   └── P-OFB-08 Tiến độ chung (6 giai đoạn, việc theo bên, kênh chung / nội bộ)
    ├── Back-office (nền tảng ticket M3)
    │   └── P-OFB-09 Hộp ticket thu hồi, khoá tài khoản, clearance (dùng P-ONB-09/10)
    ├── C&B
    │   └── P-OFB-10 Đầu vào quyết toán
    └── 403 / 404
```

Routes: `/offboarding` `/offboarding/cases/:id?step=` `/offboarding/resignations` `/offboarding/exit-interviews` `/offboarding/templates` `/my-offboarding` `/handover/:caseId` `/offboarding/track/:caseId?channel=` `/tickets?box=` `/offboarding/cases/:id/settlement` `/403`.

Mã màn: `P` trang · `D` drawer · `M` modal.

## Page permissions

| Page | Who can access |
|---|---|
| P-OFB-01, 02, 03, 05 | `OFB_HR`; P-OFB-03 thêm `LINE_MANAGER`, `APPROVER` (bước của mình) |
| P-OFB-04 | `OFB_HR` (chỉ tổng hợp) |
| P-OFB-06 | `LEAVER` (own); `OFB_HR` xem thay (log) |
| P-OFB-07 | `HANDOVER_RECEIVER` (hạng mục của mình); `LINE_MANAGER` xem |
| P-OFB-08 | Mọi bên của hồ sơ; khối công nợ, quyết toán, exit interview ẩn với người không có quyền |
| P-OFB-09 | `SUPPORT_STAFF`, `SUPPORT_LEAD`, `CB_STAFF` |
| P-OFB-10 | `CB_STAFF`, `OFB_HR`; `LEAVER` xem phần của mình sau khi chốt (trên P-OFB-06) |

## Screen inventory

| Screen ID | Screen | Presentation | Related stories | Status |
|---|---|---|---|---|
| `P-OFB-01` | Hồ sơ offboarding | Page | US-OFB-10, 14, 21 | Current mock and target |
| `M-OFB-01` | Tạo hồ sơ | Modal | US-OFB-14 | Current mock and target |
| `P-OFB-02` | Soạn hồ sơ | Page | US-OFB-03, 06, 14, 15, 16, 21, 22 | Current mock and target |
| `D-OFB-01` | Việc chuẩn bị | Drawer | US-OFB-14 | Current mock and target |
| `D-OFB-02` | Người nghỉ | Drawer | US-OFB-01, 14 | Current mock and target |
| `D-OFB-03` | Tạo ticket | Drawer | US-OFB-15, 24 | Current mock and target |
| `M-OFB-02` | Xem như người nghỉ | Modal | US-OFB-04 | Current mock and target |
| `M-OFB-03` | Phát hành / lỗi | Modal | US-OFB-14 | Current mock and target |
| `M-OFB-04` | Đóng hồ sơ | Modal | US-OFB-23 | Current mock and target |
| `P-OFB-03` | Đơn nghỉ việc | Page | US-OFB-01, 02, 13 | Target only |
| `P-OFB-04` | Exit interview | Page | US-OFB-12 | Target only |
| `P-OFB-05` | Mẫu offboarding | Page | US-OFB-14 | Target only |
| `P-OFB-06` | Cổng nghỉ việc | Page | US-OFB-04, 13, 17, 18 | Current mock and target |
| `P-OFB-07` | Nhận bàn giao | Page | US-OFB-05, 19 | Current mock and target (nội dung chờ D-OFB-04) |
| `P-OFB-08` | Tiến độ chung | Page | US-OFB-07, 08, 20, 21, 25 | Current mock and target |
| `P-OFB-09` | Hộp ticket | Page | US-OFB-06, 08, 25 | Target (mẫu đã có ở Onboarding) |
| `P-OFB-10` | Đầu vào quyết toán | Page | US-OFB-09 | Target only |

## Requirement-to-screen mapping

| Requirement | Primary screen/action |
|---|---|
| US-OFB-14 | `P-OFB-01` → `M-OFB-01` → `P-OFB-02` → `M-OFB-03` |
| US-OFB-15, 24 | `P-OFB-02` khối Phụ trách → `D-OFB-03` |
| US-OFB-18 | `P-OFB-06` bàn giao → gửi người nhận |
| US-OFB-05, 19 | `P-OFB-07` xác nhận / hỏi lại / trả lại, đặt buổi |
| US-OFB-06, 07, 25 | `P-OFB-09` ticket · `P-OFB-08` hoàn thành có kết quả |
| US-OFB-08 | `P-OFB-08` / `P-OFB-09` clearance có khoản tồn |
| US-OFB-09 | `P-OFB-10` |
| US-OFB-21, 10 | `P-OFB-01` cột Quá hạn, hạn thanh toán · stepper "!" |
| US-OFB-22 | `P-OFB-02` header đổi LWD |
| US-OFB-23 | `P-OFB-02` → `M-OFB-04` |

## Screen hierarchy

```mermaid
flowchart TB
    Login["Đăng nhập"] --> Shell["App shell theo vai trò"]
    Shell --> List["P-OFB-01 Hồ sơ offboarding"]
    List --> Create["M-OFB-01 Tạo hồ sơ"]
    List --> Editor["P-OFB-02 Soạn hồ sơ"]
    Editor --> Leaver["D-OFB-02 Người nghỉ"]
    Editor --> Ticket["D-OFB-03 Tạo ticket"]
    Editor --> Publish["M-OFB-03 Phát hành"]
    Editor --> Close["M-OFB-04 Đóng hồ sơ"]
    Shell --> Resign["P-OFB-03 Đơn nghỉ việc"]
    Shell --> Portal["P-OFB-06 Cổng nghỉ việc"]
    Shell --> Handover["P-OFB-07 Nhận bàn giao"]
    Shell --> Track["P-OFB-08 Tiến độ chung"]
    Shell --> Inbox["P-OFB-09 Hộp ticket"]
    Shell --> Settle["P-OFB-10 Đầu vào quyết toán"]
    Shell --> Forbidden["403"]
```

## Primary task flows

```mermaid
flowchart LR
    A["Đơn được duyệt / HR tạo"] --> B["P-OFB-02 Soạn theo LWD"] --> C["Chỉ định, ticket"] --> D["Phát hành"]
    D --> E["Người nghỉ: bàn giao, trả tài sản"]
    D --> F["Back-office: thu hồi, khoá, clearance"]
    E --> G["Người nhận xác nhận → quản lý xác nhận"]
    F --> H["LWD: khoá tài khoản 23:59"]
    G --> I["C&B: đầu vào quyết toán ≤ LWD+14 ngày làm việc"]
    H --> I --> J["M-OFB-04 Đóng / Đóng có tồn đọng"]
```

| Flow | Người dùng | Màn hình | Story |
|---|---|---|---|
| TF-OFB-01 Lập và phát hành hồ sơ | HR | P-OFB-01 → M-OFB-01 → P-OFB-02 → M-OFB-03 | 14, 15 |
| TF-OFB-02 Bàn giao | Người nghỉ → Người nhận → Quản lý | P-OFB-06 → P-OFB-07 → P-OFB-08 | 18, 05, 19 |
| TF-OFB-03 Thu hồi, khoá, clearance | Back-office | P-OFB-09 → P-OFB-08 | 06, 08, 25 |
| TF-OFB-04 Rà quá hạn trước LWD | HR | P-OFB-01 → P-OFB-02 | 21, 10 |
| TF-OFB-05 Quyết toán, đóng | C&B → HR | P-OFB-10 → M-OFB-04 | 09, 23 |

## UI/UX state contract

| State | Required behavior |
|---|---|
| Initial loading | Skeleton theo bố cục; khối AI "Đang soạn…" |
| Empty | Câu giải thích + hành động (vd. "Chưa có hạng mục bàn giao. Thêm việc đang làm, tài liệu, quyền quản trị.") |
| Validation error | Viền đỏ, thông báo dưới ô, focus ô lỗi đầu tiên |
| API error | Thông báo ngắn, `traceId`, nút thử lại; giữ dữ liệu |
| Unauthorized | Về đăng nhập |
| Forbidden | Trang 403; khối riêng tư ẩn, không hiện dạng khoá |
| Saving | Nút chính hiện đang lưu, khoá bấm lặp |
| Success | Toast nói kết quả và ai được báo |
| Destructive confirmation | Đóng có tồn đọng, trả lại hạng mục, rút đơn: modal nêu hệ quả |
| Time status | Đúng hạn / Sắp đến hạn / Quá hạn / Xong đúng hạn / Xong trễ; người nghỉ thấy "Đang chậm" cho việc của bên khác |
| Countdown | Header hồ sơ: số ngày làm việc tới LWD, giờ khoá tài khoản, hạn thanh toán |
| Read-only | Hồ sơ đã đóng: khoá mọi ô |

## Responsive and accessibility rules

- Bảng hồ sơ cuộn ngang, cột đầu cố định; cổng nghỉ việc và nhận bàn giao dùng được ở 360 px.
- Drawer/modal bẫy focus, Esc đóng; stepper là `tablist`.
- Trạng thái có chữ; số tiền định dạng `1.000.000 đ`; ngày `dd/mm/yyyy`, giờ 24h.

## Screen-to-API mapping

| Screen | API operations |
|---|---|
| P-OFB-01, M-OFB-01 | `listOffboardings`, `createOffboarding` |
| P-OFB-02 | `getOffboarding`, `updateOffboarding`, `changeLastWorkingDay`, `createOffboardingStep`, `updateOffboardingStep`, `deleteOffboardingStep`, `createOffboardingOutcome`, `completeOffboardingOutcome`, `reopenOffboardingOutcome`, `publishOffboarding` |
| D-OFB-01 | `createOffboardingPrepTask`, `updateOffboardingPrepTask` |
| D-OFB-02 | `addLeavers`, `updateLeaver`, `calculateEarliestLastWorkingDay` |
| D-OFB-03 | `assignOffboardingStep`, `createOffboardingStepTicket` (+ `listAssigneeAvailability` dùng chung) |
| Cột tài liệu | `listOffboardingLibrary`, `listOffboardingExports` |
| M-OFB-04 | `closeOffboarding` |
| P-OFB-03 | `createResignationRequest`, `getResignationRequest`, `decideResignationRequest`, `withdrawResignationRequest` |
| P-OFB-04 | `recordExitInterview`, `getExitInterviewReport` |
| P-OFB-06 | `getMyOffboarding`, `createHandoverItem`, `updateHandoverItem`, `sendHandoverItems`, `recordExitInterview` |
| P-OFB-07 | `getMyHandoverInbox`, `respondHandoverItem`, `scheduleHandoverSession`, `postOffboardingMessage` (báo nhận đủ cho quản lý) |
| P-OFB-08 | `getOffboardingTracker`, `postOffboardingTaskProgress`, `listOffboardingMessages`, `postOffboardingMessage`, `confirmHandoverComplete`, `submitClearance` |
| P-OFB-09 | `listReturnItems`, `recordAssetReturn`, `listAccessRevocations`, `completeAccessRevocation`, `requestMailForwarding`, `listClearances`, `submitClearance` (+ ticket ops dùng chung) |
| P-OFB-10 | `getSettlementInput`, `sendSettlementInput`, `createOffboardingDocumentDraft`, `issueOffboardingDocument`, `recordDocumentSigned` |

## Current UI versus target V1

- P-OFB-03, 04, 05, 09, 10 chưa dựng.
- Màn nhận bàn giao hiện link, tên hệ thống, gợi ý từ Jira/Teams/Outlook — sẽ đổi nếu D-OFB-04 chốt bảo mật.
- Trợ lý trên cổng nghỉ việc và nhận bàn giao chờ Q-27 / D-OFB-07.
- Đồng hồ demo khác nhau giữa màn HR (17/11) và tiến độ chung (18/11); dữ liệu mẫu không liên thông.

## Hiện thực React (hrm-web)

Bản React của prototype ver-2 nằm ở `hrm/src/hrm-web/src`, dữ liệu mẫu, chưa gọi API.

| Màn | Route | Component |
|---|---|---|
| P-OFB-01 | `/offboarding` | `features/offboarding/pages/case-list-page.tsx` |
| P-OFB-02 | `/offboarding/cases/:caseId` | `case-editor-page.tsx` → `features/process-engine/components/process-editor.tsx` |
| P-OFB-06 | `/my-offboarding` | `leaver-portal-page.tsx` |
| P-OFB-07 | `/handover` | `handover-page.tsx` |
| P-OFB-08 | `/offboarding/track/:caseId` | `ofb-tracker-page.tsx` → `features/tracker/journey-tracker.tsx` |

Engine dùng chung với Onboarding (ADR-009): cấu hình `offboarding-config.ts` (mốc LWD, chặng theo lý do nghỉ, thời hạn báo trước BR-OFB-01) và `offboarding-tracker-config.tsx` (quyền xem `priv`, BR-OFB-12).
