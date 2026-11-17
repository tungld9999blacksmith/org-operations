# HRM — Cụm nghiệp vụ quản lý của HR

> Design status: TARGET V1
>
> Implementation status: NOT STARTED
>
> Cập nhật: 17/11/2026 · Trạng thái tài liệu: Draft 0.1

Đây là file entry. Mọi tài liệu của cụm "Nghiệp vụ quản lý của HR" được liệt kê tại đây.

## Product mind-map

Sơ đồ dọc, đọc từ **HRM** ra hai bên: **module → use case → feature / user story**. Mỗi nhánh module mở tài liệu tương ứng khi bấm (khi mở file SVG trực tiếp).

![Product mind-map — HRM](product-mindmap.svg)

[Mở sơ đồ SVG](product-mindmap.svg) · Nguồn số liệu: [onboarding](onboarding/01-requirements.md), [offboarding](offboarding/01-requirements.md), [ticket](ticket/README.md), [infringement](infringement/README.md).

Số liệu trong sơ đồ: 4 module, 29 use case, 51 user story, 27 feature (`F-ONB-*` và `F-OFB-*`). Nhánh nét đứt là tính năng chưa có use case riêng; cần quyết định gắn vào use case nào hoặc bổ sung use case mới.

## 1. Cụm này gồm gì

| # | Module | Mô tả một dòng | Trạng thái tài liệu |
|---|---|---|---|
| M1 | **Onboarding** | Tiếp nhận nhân viên mới: hồ sơ, checklist đa bên, ticket back-office, định hướng, hội nhập phòng ban | Mới — Draft 0.1 |
| M2 | **Offboarding** | Nghỉ việc: bàn giao công việc và tài sản, thu hồi quyền, xác nhận công nợ, giấy tờ, quyết toán | Mới — Draft 0.1 |
| M3 | **Xử lý ticket** | Ticket phê duyệt (nghỉ, OT & chấm công, tuyển dụng) và nền tảng duyệt chung | Đã có spec v2.0, tài liệu ở đây chỉ nối vào |
| M4 | **Vi phạm, giải trình công (Thanh tra)** | Thanh tra nội bộ xử lý sai phạm quy trình | Đã có UC-08 v0.1, tài liệu ở đây chỉ nối vào |

## 2. Danh mục tài liệu

### Cấp cụm

| Tài liệu | Nội dung | Đọc khi |
|---|---|---|
| [00-overview.md](00-overview.md) | Tổng hợp: nguồn yêu cầu, 4 module liên kết thế nào, nền tảng dùng chung, vai trò AI | Cần nắm bức tranh chung |
| [01-prd.md](01-prd.md) | PRD của cụm: vấn đề, mục tiêu, chỉ số, người dùng, phạm vi, lộ trình, rủi ro | Trình bày, chốt phạm vi |
| [requirements/business-rules.md](requirements/business-rules.md) | Business rules `BR-ONB-*`, `BR-OFB-*`, `BR-DOC-*`, `BR-COM-*` và căn cứ | Viết AC, thiết kế, test |
| [requirements/non-functional-requirements.md](requirements/non-functional-requirements.md) | NFR: bảo mật, dữ liệu cá nhân, AI, hiệu năng, audit | Thiết kế kiến trúc |
| [open-questions.md](open-questions.md) | Câu hỏi mở và giả định cần chốt | Trước mỗi buổi họp |

### M1 — Onboarding

| Tài liệu | Nội dung |
|---|---|
| [onboarding/01-requirements.md](onboarding/01-requirements.md) | Phạm vi, actor, giai đoạn, features `F-ONB-*`, use case `UC-ONB-*`, user story `US-ONB-*` kèm acceptance criteria, trạng thái, phân quyền |
| [onboarding/02-checklist-catalog.md](onboarding/02-checklist-catalog.md) | Danh mục đầu việc onboarding theo từng bên (HR, back-office, quản lý, nhân viên mới), hạn, đầu ra, ticket sinh ra |
| [onboarding/03-ocr-ai-check.md](onboarding/03-ocr-ai-check.md) | Đặc tả OCR và AI kiểm tra hồ sơ: loại giấy tờ, trường trích xuất, ngưỡng tin cậy, đối chiếu bản cứng – bản mềm |

### M2 — Offboarding

| Tài liệu | Nội dung |
|---|---|
| [offboarding/01-requirements.md](offboarding/01-requirements.md) | Phạm vi, actor, luồng, features `F-OFB-*`, use case `UC-OFB-*`, user story `US-OFB-*`, checklist bàn giao và clearance |

### M3 — Xử lý ticket

| Tài liệu | Nội dung |
|---|---|
| [ticket/README.md](ticket/README.md) · [prototype](ticket/prototype/ticket-management.html) | Tóm tắt spec ticket, phần nền tảng mà Onboarding/Offboarding dùng lại, các loại ticket mới cần bổ sung, điểm lệch với biên bản họp 15/11 |
| [../Ai-Ticket-Agent/02-spec-v2.md](../Ai-Ticket-Agent/02-spec-v2.md) | **Nguồn gốc** — Đặc tả HRM Ticket Phê duyệt v2.0 (UC-01…07, US-01…14, BR-01…08, AI-1…5) |
| [../Ai-Ticket-Agent/01-brainstorm-v1.md](../Ai-Ticket-Agent/01-brainstorm-v1.md) | Brainstorm v1: danh mục ticket theo vòng đời nhân viên (mục 10), bên phê duyệt (mục 9) |

### M4 — Vi phạm, giải trình công

| Tài liệu | Nội dung |
|---|---|
| [infringement/README.md](infringement/README.md) | Tóm tắt UC-08, liên kết với ticket và với Onboarding/Offboarding |
| [infringement/uc-08-infringement-handling.md](infringement/uc-08-infringement-handling.md) | **Nguồn gốc** — UC-08 Thanh tra xử lý sai phạm (US-T01…07, BR-09…13) |

### Tài liệu nguồn và quy ước

| Tài liệu | Vai trò |
|---|---|
| [../ai-in-hr-mindmap-doc.svg](../ai-in-hr-mindmap-doc.svg) | Mindmap "AI in HR" |
| [Tóm tắt buổi họp – Định hướng AI cho ứng dụng HR](<../Tóm tắt buổi họp – Định hướng AI cho ứng dụng HR.md>) | Biên bản họp 15/11/2026 |
| [../CLAUDE.md](../CLAUDE.md) | Rule thiết kế UI VSF HRM (áp dụng khi dựng prototype) |
| [../TEMPLATE-GUIDE.md](../TEMPLATE-GUIDE.md) | Hệ mã định danh và 7 bước tài liệu |

## 3. Quy ước mã định danh

Mã có tiền tố module để không trùng với spec ticket (`UC-01…`, `US-01…`, `BR-01…`) và UC-08 (`US-T…`).

| Tiền tố | Đối tượng | Ví dụ |
|---|---|---|
| `F-ONB-`, `F-OFB-` | Feature | `F-ONB-06` |
| `UC-ONB-`, `UC-OFB-` | Use case | `UC-OFB-03` |
| `US-ONB-`, `US-OFB-` | User story | `US-ONB-09` |
| `BR-ONB-`, `BR-OFB-`, `BR-DOC-`, `BR-COM-` | Business rule | `BR-DOC-02` |
| `NFR-<NHÓM>-` | Non-functional requirement | `NFR-SEC-01` |
| `Q-` | Câu hỏi mở | `Q-07` |

## 4. Tiến độ theo 7 bước tài liệu

- [x] Bước 1 — Requirements (bản nháp cho Onboarding, Offboarding)
- [ ] Bước 2 — Information architecture, UI/UX
- [ ] Bước 3 — Kiến trúc C4 + arc42
- [ ] Bước 4 — Database + API contract
- [ ] Bước 5 — Cấu trúc thư mục mã nguồn
- [ ] Bước 6 — Thiết kế chi tiết
- [ ] Bước 7 — Sẵn sàng triển khai + truy vết
