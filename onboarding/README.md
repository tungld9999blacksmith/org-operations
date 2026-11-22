# HRM · Onboarding

HRM · Onboarding giúp HR Onboarding đưa người mới từ lúc nhận offer tới hết tuần đầu theo một kế hoạch có giờ, có chặng, có người phụ trách, để người mới sẵn sàng làm việc ngay ngày đầu. Module gom lập kế hoạch cho một người hoặc cả đợt, giao việc qua ticket có chấp nhận/từ chối, kết quả cần đạt cho từng bên, trạng thái thời gian và quá hạn do hệ thống tính, cổng người mới, OCR và kiểm tra giấy tờ.

> Bộ tài liệu theo `docs-templates/templates`, làm tới **bước 7 – sẵn sàng code** (requirements, IA, C4 C1–C4 + arc42, database + API, cấu trúc thư mục, UML, traceability, specs). Stack chốt 22/11/2026: ASP.NET Core .NET 10 + React 19, một người làm. Tài liệu cũ ([scope](scope.md), [PRD](onboarding-prd.md), [user stories](user-stories.md), [INVEST](invest-requirements.md), [IA](information-architecture.md), [requirements gốc](01-requirements.md)) giữ nguyên; bộ `docs/` dùng lại mã của chúng (`F-ONB`, `UC-ONB`, `US-ONB`, `BR-ONB`, `P/D/M-ONB`).

## 1. Requirements — INVEST, Use Cases, and Acceptance Criteria

Requirements define what HRM · Onboarding must do, who uses it, the value delivered, and the observable conditions of success. User stories are reviewed with INVEST and mapped to use cases and acceptance criteria.

### 1.1 Product mind map

![HRM mind map](../product-mindmap.svg)

### 1.2 INVEST requirements

The V1 backlog includes 36 user stories (Must 17 / 83 SP · Should 12 / 57 · Could 6 / 26 · Won't 1 / 5) covering lập kế hoạch, điều phối, thời gian và quá hạn, hồ sơ giấy tờ, trải nghiệm các bên, AI hỗ trợ và truy vết.

| Criterion       | Meaning in HRM · Onboarding |
| --------------- | --------------------------- |
| **Independent** | Engine process (US-ONB-18) là nền; story khác chỉ phụ thuộc engine hoặc một story ghi rõ |
| **Negotiable**  | Ngưỡng nhắc, Sắp đến hạn, độ tin cậy OCR, hạn chấp nhận là cấu hình |
| **Valuable**    | Mỗi story gắn goal G1–G8 hoặc một rủi ro kiểm soát |
| **Estimable**   | Story point Fibonacci; story 8 SP có cách tách |
| **Small**       | Không story nào > 8 SP |
| **Testable**    | AC quan sát được, kèm mã lỗi API |

```text
US-ONB-01, 18, 20, 27, 34          Lập kế hoạch (process, chặng, khác nhau theo người, checklist, đổi D0)
US-ONB-02, 03, 15, 16, 21–26, 29   Điều phối (ticket, chỉ định, chấp nhận/từ chối, kết quả cần đạt, phát hành)
US-ONB-04, 41                      Thời gian (sẵn sàng D-1, trạng thái thời gian, quá hạn)
US-ONB-06–10                       Hồ sơ, giấy tờ, thư
US-ONB-05, 11–14, 17, 31, 32       Trải nghiệm các bên
US-ONB-19, 30, 33                  AI hỗ trợ
US-ONB-28, 40                      Truy vết, đóng hồ sơ
```

The complete story-level review is maintained in [INVEST Requirements](docs/08-invest-requirements.md).

### 1.3 Use cases

```mermaid
flowchart TB
    subgraph roles["Actors"]
        direction LR
        hr(["HR Onboarding"])
        adm(["HR Admin"])
        nh(["Người mới"])
        mg(["Quản lý / Buddy"])
        so(["Support staff / lead"])
    end

    subgraph system["HRM · Onboarding — System Boundary"]
        direction LR
        hrC["<b>HR Onboarding</b><br/><br/>UC-ONB-01 · 07 · 08 · 10 · 11 · 12<br/>UC-ONB-13 · 14 · 15 · 17"]
        admC["<b>HR Admin</b><br/><br/>UC-ONB-05 · 06"]
        nhC["<b>Người mới</b><br/><br/>UC-ONB-04 · 16 · 18"]
        mgC["<b>Quản lý / Buddy</b><br/><br/>UC-ONB-09 · 16 · 18"]
        soC["<b>Support staff / lead</b><br/><br/>UC-ONB-03 · 14 · 16 · 18"]
    end

    hr --> hrC
    adm --> admC
    nh --> nhC
    mg --> mgC
    so --> soC

    classDef actor fill:#666,color:#fff,stroke:#333
    classDef primary fill:#1168bd,color:#fff,stroke:#0b4f9e
    class hr,adm,nh,mg,so actor
    class hrC,admC,nhC,mgC,soC primary
    style roles fill:#fff,stroke:#bbb,stroke-dasharray:5 5
    style system fill:#f8fbff,stroke:#1168bd,stroke-dasharray:5 5
```

For detailed actors, permissions, and business flows, see [Actors, roles, and use cases](docs/03-use-cases.md).

### 1.4 Roles and permissions

| Capability | HR | HR Admin | Người mới | Quản lý | Support staff / lead |
| ---------- | -- | -------- | --------- | ------- | -------------------- |
| Lập, phát hành, đổi D0 process | Yes | No | No | No | No |
| Chỉ định, tạo ticket | Yes | No | No | No | No |
| Chấp nhận / từ chối / phân công ticket | No | No | No | Own | Own / own dept |
| Đánh done kết quả cần đạt | All | Assigned | Own (xác nhận) | Assigned | Assigned / dept |
| Nộp giấy tờ | On behalf | On behalf | Own | No | No |
| Xác nhận giấy tờ, đối chiếu bản gốc | No | Yes | No | No | No |
| Xem ảnh giấy tờ | Yes | Yes | Own | No | C&B: phần cần |
| Theo dõi chung, kênh nội bộ | Yes | Yes | Kênh chung | Yes | Yes |

The backend must enforce role plus data scope (Own / Team / Mentee / Assigned / Dept / All); hiding frontend controls serves UI/UX only.

## 2. Information Architecture, Screen Hierarchy, and UI/UX

### 2.1 Information architecture

```text
Public
└── Đăng nhập (SSO · tài khoản tạm người mới)

Authenticated
├── HR Onboarding: Tổng quan · Danh sách process · Soạn process · Hồ sơ · Định hướng · Mẫu
├── HR Admin: Hàng đợi kiểm tra · Kiểm tra giấy tờ, đối chiếu
├── Support staff / lead: Hộp ticket · Chi tiết ticket thực hiện
├── Chung: Màn theo dõi chung
├── Người mới: Cổng (việc tiếp theo, nộp hồ sơ, policy, lịch, hợp đồng, bài thu hoạch)
├── Quản lý: Người mới của team · Kế hoạch hội nhập
└── 403 / 404
```

### 2.2 Screen hierarchy

HR đi từ danh sách process vào màn soạn: checklist chuẩn bị ở trên, timeline chặng dạng stepper ở giữa, tài liệu và trợ lý ở cột phải; chỉ định, tạo ticket, người mới mở bằng drawer. Back-office làm việc trong hộp ticket; người mới chỉ thấy cổng của mình; mọi bên gặp nhau ở màn theo dõi chung.

Detailed screen IDs, user flows, screen states, accessibility rules, and API mappings are maintained in [Information Architecture](docs/04-information-architecture.md).

### 2.3 Current UI prototype

Prototype: [module theo vai trò](prototype/module/index.html) (dropdown "Xem với vai trò", 8 vai trò).
Bản React: `hrm/src/hrm-web` (route và component: [docs/04-information-architecture.md](docs/04-information-architecture.md#hiện-thực-react-hrm-web)).

#### Danh sách process (HR)

![Danh sách process](docs/images/hr-onboarding/02-processes.png)

#### Soạn process — stepper có chặng quá hạn (HR)

![Soạn process](docs/images/hr-onboarding/02b-process-editor.png)

#### Hộp ticket (IT)

![Hộp ticket](docs/images/back-office/01-ticket-inbox.png)

#### Cổng người mới

![Cổng người mới](docs/images/new-hire/01-portal.png)

#### Màn theo dõi chung

![Theo dõi chung](docs/images/common/01-tracker.png)

## 3. C4 Architecture

This README presents only C1–C3. C4 Level 4 and detailed UML belong to step 6 and are not written yet.

### C1 — System Context

```mermaid
flowchart LR
    hr(["HR, HR Admin"])
    nh(["Người mới"])
    so(["Quản lý, support"])
    sys["HRM · Onboarding<br/><i>[Software System]</i><br/>Kế hoạch theo chặng, ticket, hạn, hồ sơ người mới"]
    ext["SSO · Email/Teams · eHiring · OCR/AI<br/><i>[External]</i>"]
    hr -- "lập, phát hành, kiểm tra" --> sys
    nh -- "nộp hồ sơ, xác nhận" --> sys
    so -- "nhận ticket, đánh done" --> sys
    sys -- "xác thực, thông báo, OCR" --> ext
    style sys fill:#1168bd,color:#fff
    style ext fill:#999,color:#fff
```

### C2 — Container

```mermaid
flowchart TB
    user(["Người dùng"])
    subgraph platform["HRM [Software System Boundary]"]
        web["React SPA<br/><i>hrm-web</i>"]
        api["HRM Backend API<br/><i>ASP.NET Core</i>"]
        worker["Worker<br/><i>.NET</i>"]
        db[("Database<br/><i>PostgreSQL, schema hrm</i>")]
        fs[("File Storage<br/><i>mã hoá</i>")]
    end
    user --> web -- "REST / JSON" --> api
    api --> db
    worker --> db
    api --> fs
    style web fill:#1168bd,color:#fff
    style api fill:#1168bd,color:#fff
    style worker fill:#1168bd,color:#fff
    style db fill:#1168bd,color:#fff
    style fs fill:#1168bd,color:#fff
```

### C3 — Component

```mermaid
flowchart LR
    api["HTTP API"] --> iam["Identity & Access"]
    api --> plan["Onboarding Planning"]
    api --> asg["Assignment & Outcomes"]
    api --> tk["Ticket Platform M3"]
    api --> docs["Case Documents"]
    plan --> clk["Due & Time Status"]
    asg --> clk
    tk --> clk
    docs --> ai["AI Gateway"]
    tk --> led["Asset Ledger"]
    style clk fill:#0b4f9e,color:#fff
    style plan fill:#0b4f9e,color:#fff
```

Complete documentation: [C4 Architecture](docs/architecture/c4/README.md) and [arc42 Architecture Handbook](docs/architecture/arc42/README.md).

## 4. Database Diagrams and API Contract

### 4.1 Database diagrams

```mermaid
erDiagram
    onb_process ||--o{ onb_process_person : includes
    onb_process ||--o{ onb_step : has
    onb_process_person ||--o| onb_case : opens
    onb_step ||--o{ onb_outcome : requires
    onb_step |o--o| tkt_ticket : assigned_via
    onb_case ||--o{ onb_document : collects
    onb_process {
        bigint id PK
        date start_date
        varchar status
    }
    onb_step {
        bigint id PK
        bigint process_id FK
        int day_offset
        timestamptz due_at
        varchar owner_status
    }
    onb_outcome {
        bigint id PK
        bigint step_id FK
        timestamptz due_at
        timestamptz completed_at
    }
```

See the [detailed database diagram](docs/DATABASE.md) and [data model](docs/05-data-model.md). PostgreSQL 18, schema `hrm`, EF Core migrations (ADR-004, ADR-013); SQL sinh từ migration ở Sprint 1.

### 4.2 OpenAPI API documentation

```text
54 paths
61 operations
Bearer JWT (SSO; tài khoản tạm cho người mới)
RFC 7807 Problem Details; 422 kèm danh sách vi phạm quy tắc
```

- [OpenAPI specification](docs/api/openapi.yaml)
- [API documentation and sample calls](docs/api/README.md)

## 5. Frontend and Backend Folder Structures

Xem [Folder structure](docs/07-folder-structure.md): React SPA `hrm/src/hrm-web` (feature folder, `VITE_API_MODE` mock/http) và modular monolith `hrm/src/HRM.slnx` (`HRM.Api`, `HRM.Onboarding`, `HRM.Offboarding`, `HRM.TicketManagement`, …).

## 6. Detailed Class and Sequence Design

Xem [UML](docs/architecture/uml/README.md) (class, sequence, API traceability) và [C4 Code](docs/architecture/c4/04-code.md). Truy vết: [master-traceability](docs/traceability/master-traceability.md). Kế hoạch code: [09-step-7-readiness](docs/09-step-7-readiness.md); spec chi tiết: [specs](docs/specs/README.md) (Sprint 2–4: FEAT-ONB-001, FEAT-ONB-002, AGT-ONB-001).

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
- [x] Build the UI prototype for each role
- [x] Convert ver-2 prototype to React UI components and pages (`hrm/src/hrm-web`, mock data)
- [x] Design the C4 System Context, Container, Component
- [x] Write the arc42 documentation (stack chốt: ASP.NET Core + React + PostgreSQL)
- [x] Design the database schema and data relationships (thiết kế, chưa có SQL)
- [x] Write the API documentation in OpenAPI
- [x] Design the frontend and backend folder structures
- [x] Design class diagrams and sequence diagrams
- [x] Create traceability between requirements, screens, API, and database
- [x] Write detailed specs (Sprint 2–4: FEAT-ONB-001, FEAT-ONB-002, AGT-ONB-001)
- [ ] Build the backend and APIs
- [ ] Write unit tests and API integration tests
- [ ] Connect the frontend to the API
