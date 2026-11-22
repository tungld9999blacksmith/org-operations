# HRM · Offboarding

HRM · Offboarding giúp HR đưa một người hoặc một đợt người nghỉ việc từ lúc có đơn tới khi đóng hồ sơ theo một kế hoạch gắn với ngày làm việc cuối (LWD): bàn giao có xác nhận, thu hồi đủ theo Sổ cấp phát, khoá tài khoản đúng giờ, clearance không mặc định "không tồn", đầu vào quyết toán trong hạn luật định. Module dùng chung engine, Sổ cấp phát và nền tảng ticket với Onboarding, có cổng cho người nghỉ, màn cho người nhận bàn giao và màn tiến độ chung theo vai trò.

> Bộ tài liệu theo `docs-templates/templates`, làm tới **bước 7 – sẵn sàng code** (requirements, IA, C4 C1–C4 + arc42, database + API, cấu trúc thư mục, UML, traceability, specs). Stack chốt 22/11/2026: ASP.NET Core .NET 10 + React 19, một người làm. [Requirements gốc](01-requirements.md) giữ nguyên; bộ `docs/` dùng lại mã `F-OFB`, `UC-OFB`, `US-OFB`, `BR-OFB` và thêm `D-OFB-xx` cho **7 quyết định thiết kế đang chờ chốt** (chưa đưa vào backlog).

## 1. Requirements — INVEST, Use Cases, and Acceptance Criteria

Requirements define what HRM · Offboarding must do, who uses it, the value delivered, and the observable conditions of success. User stories are reviewed with INVEST and mapped to use cases and acceptance criteria.

### 1.1 Product mind map

![HRM mind map](../product-mindmap.svg)

### 1.2 INVEST requirements

The V1 backlog includes 25 user stories (Must 17 / 77 SP · Should 6 / 26 · Could 2 / 10) covering đơn nghỉ việc, hồ sơ theo LWD, bàn giao, thu hồi, clearance, quyết toán, giấy tờ, exit interview, tiến độ chung và trạng thái thời gian. Sáu story US-OFB-26…31 chờ quyết định D-OFB.

| Criterion       | Meaning in HRM · Offboarding |
| --------------- | ---------------------------- |
| **Independent** | Engine hồ sơ (US-OFB-14) dùng chung với Onboarding; story khác phụ thuộc ghi rõ |
| **Negotiable**  | Thời hạn luật định cố định; ngưỡng nhắc, Sắp đến hạn là cấu hình; D-OFB để ngoài backlog |
| **Valuable**    | Gắn GO1–GO5 hoặc nghĩa vụ pháp lý |
| **Estimable**   | Story point Fibonacci |
| **Small**       | Không story nào > 8 SP |
| **Testable**    | AC quan sát được, kèm mã lỗi và quy tắc ẩn thông tin |

```text
US-OFB-01, 02, 13              Đơn nghỉ việc, duyệt, rút đơn
US-OFB-03, 14, 15, 16, 22, 24  Hồ sơ theo LWD, chỉ định, ticket, kết quả, đổi LWD
US-OFB-05, 18, 19              Bàn giao
US-OFB-06, 07, 25              Thu hồi tài sản, khoá tài khoản
US-OFB-08, 09, 11              Clearance, quyết toán, giấy tờ
US-OFB-04, 17, 20              Cổng nghỉ việc, trợ lý, tiến độ chung
US-OFB-10, 21, 23              Thời gian, quá hạn, đóng hồ sơ
US-OFB-12                      Exit interview
```

The complete story-level review is maintained in [INVEST Requirements](docs/08-invest-requirements.md).

### 1.3 Use cases

```mermaid
flowchart TB
    subgraph roles["Actors"]
        direction LR
        hr(["HR / HRBP"])
        lv(["Người nghỉ"])
        mg(["Quản lý / Approver"])
        rc(["Người nhận bàn giao"])
        bo(["Back-office, C&B"])
    end

    subgraph system["HRM · Offboarding — System Boundary"]
        direction LR
        hrC["<b>HR</b><br/><br/>UC-OFB-02 · 07 · 08 · 09<br/>UC-OFB-10 · 11 · 14 · 15"]
        lvC["<b>Người nghỉ</b><br/><br/>UC-OFB-01 · 03 · 04 · 12 · 13"]
        mgC["<b>Quản lý / Approver</b><br/><br/>UC-OFB-01 · 03 · 13"]
        rcC["<b>Người nhận</b><br/><br/>UC-OFB-03 · 13"]
        boC["<b>Back-office, C&B</b><br/><br/>UC-OFB-04 · 05 · 06 · 07 · 12"]
    end

    hr --> hrC
    lv --> lvC
    mg --> mgC
    rc --> rcC
    bo --> boC

    classDef actor fill:#666,color:#fff,stroke:#333
    classDef primary fill:#1168bd,color:#fff,stroke:#0b4f9e
    class hr,lv,mg,rc,bo actor
    class hrC,lvC,mgC,rcC,boC primary
    style roles fill:#fff,stroke:#bbb,stroke-dasharray:5 5
    style system fill:#f8fbff,stroke:#1168bd,stroke-dasharray:5 5
```

For detailed actors, permissions, and business flows, see [Actors, roles, and use cases](docs/03-use-cases.md).

### 1.4 Roles and permissions

| Capability | HR | Người nghỉ | Quản lý | Người nhận | C&B | Back-office |
| ---------- | -- | ---------- | ------- | ---------- | --- | ----------- |
| Gửi / rút đơn | On behalf | Own | No (chờ D-OFB-01) | No | No | No |
| Duyệt đơn | Step | No | Step | No | No | No |
| Lập, phát hành, đổi LWD, đóng hồ sơ | Yes | No | No | No | No | No |
| Lập bàn giao / xác nhận hạng mục / xác nhận hoàn tất | View | Own | Hoàn tất | Own items | No | No |
| Thu tài sản, khoá tài khoản | View | No | Chuyển tiếp email | No | No | Assigned |
| Clearance | View | View own | No | No | Yes | Assigned |
| Đầu vào quyết toán | View | Own (sau khi chốt) | No | No | Yes | No |
| Exit interview | Tổng hợp | Own | No | No | No | No |

The backend must enforce role, data scope and the privacy filter; hiding frontend controls serves UI/UX only.

## 2. Information Architecture, Screen Hierarchy, and UI/UX

### 2.1 Information architecture

```text
Public
└── Đăng nhập (SSO · tài khoản tạm sau LWD — OPEN)

Authenticated
├── HR: Hồ sơ offboarding · Soạn hồ sơ · Đơn nghỉ việc · Exit interview · Mẫu
├── Người nghỉ: Cổng nghỉ việc
├── Người nhận: Nhận bàn giao
├── Chung: Tiến độ chung
├── Back-office: Hộp ticket (nền tảng M3)
├── C&B: Đầu vào quyết toán
└── 403 / 404
```

### 2.2 Screen hierarchy

HR đi từ danh sách hồ sơ (theo LWD, có cột Quá hạn và hạn thanh toán) vào màn soạn giống Onboarding nhưng stepper theo LWD. Người nghỉ làm mọi việc trên cổng nghỉ việc; người nhận làm trên màn nhận bàn giao; mọi bên gặp nhau ở tiến độ chung, nơi thông tin riêng tư được lọc theo vai trò.

Detailed screen IDs, user flows, screen states, accessibility rules, and API mappings are maintained in [Information Architecture](docs/04-information-architecture.md).

### 2.3 Current UI prototype

Prototype: [module theo vai trò](prototype/module/index.html) (dropdown "Xem với vai trò", 8 vai trò).
Bản React: `hrm/src/hrm-web` (route và component: [docs/04-information-architecture.md](docs/04-information-architecture.md#hiện-thực-react-hrm-web)).

#### Hồ sơ offboarding (HR)

![Hồ sơ offboarding](docs/images/hr/01-cases.png)

#### Soạn hồ sơ — stepper theo LWD, chặng quá hạn (HR)

![Soạn hồ sơ](docs/images/hr/01b-case-editor.png)

#### Cổng nghỉ việc

![Cổng nghỉ việc](docs/images/leaving-employee/01-portal.png)

#### Nhận bàn giao

![Nhận bàn giao](docs/images/handover-receiver/01-handover.png)

#### Tiến độ chung

![Tiến độ chung](docs/images/common/01-tracker.png)

## 3. C4 Architecture

This README presents only C1–C3. C4 Level 4 and detailed UML belong to step 6 and are not written yet.

### C1 — System Context

```mermaid
flowchart LR
    hr(["HR"])
    lv(["Người nghỉ, người nhận"])
    bo(["Quản lý, back-office, C&B"])
    sys["HRM · Offboarding<br/><i>[Software System]</i><br/>LWD, bàn giao, thu hồi, clearance, quyết toán"]
    ext["SSO · Email/Teams · Payroll · AI<br/><i>[External]</i>"]
    hr -- "lập, điều phối, đóng" --> sys
    lv -- "bàn giao, xác nhận" --> sys
    bo -- "duyệt, thu hồi, clearance" --> sys
    sys -- "xác thực, thông báo, file quyết toán" --> ext
    style sys fill:#1168bd,color:#fff
    style ext fill:#999,color:#fff
```

### C2 — Container

Dùng chung container HRM với Onboarding: React SPA → `hrm-api` (ASP.NET Core, job nền trong cùng tiến trình) → PostgreSQL `hrm` + Redis + kho tệp; Worker xuất file quyết toán cho Payroll. Xem [C2](docs/architecture/c4/02-container.md).

### C3 — Component

```mermaid
flowchart LR
    api["HTTP API"] --> pf["Privacy Filter"]
    api --> res["Resignation"]
    api --> plan["Offboarding Planning"]
    api --> ho["Handover"]
    api --> rec["Recovery"]
    api --> set["Clearance & Settlement"]
    plan --> clk["Due & Time Status"]
    rec --> led["Asset Ledger"]
    plan --> tk["Ticket M3"]
    style pf fill:#0b4f9e,color:#fff
    style plan fill:#0b4f9e,color:#fff
    style rec fill:#0b4f9e,color:#fff
```

Complete documentation: [C4 Architecture](docs/architecture/c4/README.md) and [arc42 Architecture Handbook](docs/architecture/arc42/README.md).

## 4. Database Diagrams and API Contract

### 4.1 Database diagrams

```mermaid
erDiagram
    ofb_resignation_request ||--o| ofb_leaver : approved_into
    ofb_process ||--o{ ofb_leaver : includes
    ofb_process ||--o{ ofb_step : has
    ofb_leaver ||--o{ ofb_handover_item : hands_over
    ofb_leaver ||--o{ ofb_return_item : returns
    ofb_leaver ||--o{ ofb_clearance : clears
    ofb_leaver ||--o| ofb_settlement_input : settles
    ofb_process {
        bigint id PK
        date last_working_day
        date payment_due_date
        varchar status
    }
    ofb_clearance {
        bigint id PK
        bigint leaver_id FK
        varchar status
        bigint amount
    }
```

See the [detailed database diagram](docs/DATABASE.md) and [data model](docs/05-data-model.md). PostgreSQL 18, schema `hrm`, EF Core migrations (ADR-004, ADR-013); SQL sinh từ migration ở Sprint 1.

### 4.2 OpenAPI API documentation

```text
48 paths
53 operations (+ ticket, lịch rảnh, AI dùng chung từ Onboarding API)
Bearer JWT (SSO)
RFC 7807 Problem Details; 422 kèm mã BR vi phạm
```

- [OpenAPI specification](docs/api/openapi.yaml)
- [API documentation and sample calls](docs/api/README.md)

## 5. Frontend and Backend Folder Structures

Xem [Folder structure](docs/07-folder-structure.md): React SPA `hrm/src/hrm-web` (feature folder, `VITE_API_MODE` mock/http) và modular monolith `hrm/src/HRM.slnx` (`HRM.Api`, `HRM.Onboarding`, `HRM.Offboarding`, `HRM.TicketManagement`, …).

## 6. Detailed Class and Sequence Design

Xem [UML](docs/architecture/uml/README.md) (class, sequence, API traceability) và [C4 Code](docs/architecture/c4/04-code.md). Truy vết: [master-traceability](docs/traceability/master-traceability.md). Kế hoạch code: [09-step-7-readiness](docs/09-step-7-readiness.md); spec chi tiết: [specs](docs/specs/README.md) (Sprint 5–6: FEAT-OFB-001, FEAT-OFB-002).

## Documentation

- Requirements: [Scope](docs/01-scope.md), [Features](docs/02-features.md), [Use cases](docs/03-use-cases.md), [INVEST backlog](docs/08-invest-requirements.md), [Acceptance criteria](docs/06-acceptance-criteria.md).
- Requirements catalogs: [Business rules](docs/requirements/business-rules.md) and [Non-functional requirements](docs/requirements/non-functional-requirements.md).
- UI/UX: [Information architecture](docs/04-information-architecture.md), [Screenshots](docs/images/README.md).
- Architecture: [C4](docs/architecture/c4/README.md), [arc42](docs/architecture/arc42/README.md).
- Database: [Data model](docs/05-data-model.md), [ER diagram](docs/DATABASE.md).
- API contract: [OpenAPI specification](docs/api/openapi.yaml) and [API documentation](docs/api/README.md).
- Bước 5–7: [Folder structure](docs/07-folder-structure.md), [UML](docs/architecture/uml/README.md), [Master traceability](docs/traceability/master-traceability.md), [Step 7 readiness](docs/09-step-7-readiness.md), [Specs](docs/specs/README.md).

## Project Progress

- [x] Define scope, goals, and user roles
- [x] Write the feature list and use cases
- [x] Write user stories following INVEST
- [x] Write acceptance criteria and business rules
- [x] Write non-functional requirements (ngưỡng còn đề xuất)
- [x] Design the information architecture and screen permissions
- [x] Design the screen hierarchy, task flows, and UI states
- [x] Build the UI prototype for each role (chưa có: đơn nghỉ việc, exit interview, quyết toán, hộp ticket)
- [x] Convert ver-2 prototype to React UI components and pages (`hrm/src/hrm-web`, mock data)
- [x] Design the C4 System Context, Container, Component
- [x] Write the arc42 documentation (stack chốt: ASP.NET Core + React + PostgreSQL)
- [x] Design the database schema and data relationships (thiết kế, chưa có SQL)
- [x] Write the API documentation in OpenAPI
- [ ] Chốt 7 quyết định D-OFB-01…07
- [x] Design the frontend and backend folder structures
- [x] Design class diagrams and sequence diagrams
- [x] Create traceability between requirements, screens, API, and database
- [x] Write detailed specs (Sprint 5–6: FEAT-OFB-001, FEAT-OFB-002)
- [ ] Build the backend and APIs
- [ ] Write unit tests and API integration tests
- [ ] Connect the frontend to the API
