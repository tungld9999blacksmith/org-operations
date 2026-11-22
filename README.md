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
| [onboarding/README.md](onboarding/README.md) · [docs/](onboarding/docs/) | **Bộ tài liệu theo template** (`docs-templates`), bước 1–4: scope, features, use cases, INVEST, acceptance criteria, business rules, NFR, information architecture, ảnh màn hình, C4 C1–C3, arc42, data model, ER, OpenAPI (61 operation). Dùng lại mã F/UC/US/BR-ONB; thêm US-ONB-40, 41, BR-ONB-20 (trạng thái thời gian) |
| [onboarding/scope.md](onboarding/scope.md) | Problem, phân rã top-down (tầm nhìn → mục tiêu → năng lực → tính năng), goals V1, non-goals, hiện trạng prototype và chỗ lệch requirements |
| [onboarding/onboarding-prd.md](onboarding/onboarding-prd.md) | PRD: 6 lớp feature (F-ONB-01…26), user stories theo lớp, use case (UC-ONB-13…18 mới), user flow diagram, business rules đề xuất BR-ONB-15…19 |
| [onboarding/user-stories.md](onboarding/user-stories.md) | 34 user story (US-ONB-01…34): câu chuyện, tiêu chí chấp nhận `AC-ONB-xx.y` Given–When–Then, liên kết F/UC/trang, kết luận INVEST |
| [onboarding/invest-requirements.md](onboarding/invest-requirements.md) | Backlog MoSCoW + story point, kiểm tra INVEST chi tiết, phương án tách story, ma trận truy vết US → F → UC → AC → BR → trang, DoR/DoD, icebox |
| [onboarding/information-architecture.md](onboarding/information-architecture.md) | Sitemap (P/D/M-ONB-*), phân cấp màn hình, đối tượng thông tin, ma trận phân quyền, luồng nhiệm vụ chính, UI/UX state contract |
| [onboarding/01-requirements.md](onboarding/01-requirements.md) | Phạm vi, actor, giai đoạn, features `F-ONB-*`, use case `UC-ONB-*`, user story `US-ONB-*` kèm acceptance criteria, trạng thái, phân quyền |
| [onboarding/02-checklist-catalog.md](onboarding/02-checklist-catalog.md) | Danh mục đầu việc onboarding theo từng bên (HR, back-office, quản lý, nhân viên mới), hạn, đầu ra, ticket sinh ra |
| [onboarding/03-ocr-ai-check.md](onboarding/03-ocr-ai-check.md) | Đặc tả OCR và AI kiểm tra hồ sơ: loại giấy tờ, trường trích xuất, ngưỡng tin cậy, đối chiếu bản cứng – bản mềm |
| [onboarding/prototype/onboarding-hr.html](onboarding/prototype/onboarding-hr.html) | **v1** · Prototype UI phía HR: tổng quan, chi tiết hồ sơ (checklist, giấy tờ, thư, lịch sử), tạo hồ sơ, kiểm tra giấy tờ OCR, định hướng, mẫu onboarding |
| [onboarding/prototype/onboarding-hr-v2.html](onboarding/prototype/onboarding-hr-v2.html) | **v2** · Thay màn tạo hồ sơ bằng Process onboarding: danh sách (một người, nhiều người) và màn soạn 3/6/3 gồm chat nhập liệu, checklist có drawer và lệnh /agent, timeline chặng có chỉ định phòng ban hoặc người kèm ticket chấp nhận/từ chối, khác nhau theo người, thư viện tài liệu, trợ lý kế hoạch |
| [onboarding/prototype/onboarding-tracker.html](onboarding/prototype/onboarding-tracker.html) | Màn theo dõi chung cho HR, nhân viên mới, back-office, quản lý: stepper 6 giai đoạn, việc theo từng bên, Thông tin chính được ghim, trao đổi kênh chung và nội bộ |
| [onboarding/prototype/onboarding-newhire.html](onboarding/prototype/onboarding-newhire.html) | Cổng nhân viên mới: việc cần làm, thẻ điều hướng tới nộp hồ sơ, thông tin cá nhân, policy, lịch, hành trình, người liên hệ, hợp đồng, bài thu hoạch; cửa sổ chat hỏi về onboarding |
| [onboarding/prototype/module/index.html](onboarding/prototype/module/index.html) · [zip](onboarding/prototype/hrm-onboarding-module.zip) | **Module onboarding theo vai trò** (bản mới nhất): dropdown 8 vai trò (HR Onboarding, HR Admin, Người mới, Quản lý, IT, Hành chính, C&B, L&D), mỗi vai trò có tab màn riêng; HR v2 + trạng thái thời gian (Đúng hạn / Sắp đến hạn / Quá hạn / Xong trễ), theo dõi chung, cổng người mới có "Việc tiếp theo", hộp ticket back-office (chấp nhận/từ chối, phân công trong phòng, đánh done kết quả, mã tài sản) |

### M2 — Offboarding

| Tài liệu | Nội dung |
|---|---|
| [offboarding/README.md](offboarding/README.md) · [docs/](offboarding/docs/) | **Bộ tài liệu theo template**, bước 1–4 (như Onboarding; OpenAPI 53 operation). Ghi 7 quyết định thiết kế đang chờ là `D-OFB-01…07` (OPEN, ngoài backlog) |
| [offboarding/01-requirements.md](offboarding/01-requirements.md) | Phạm vi, actor, luồng, features `F-OFB-*`, use case `UC-OFB-*`, user story `US-OFB-*`, checklist bàn giao và clearance |
| [offboarding/prototype/offboarding-hr.html](offboarding/prototype/offboarding-hr.html) | Prototype phía HR, cùng engine với onboarding v2: danh sách hồ sơ theo LWD (một người, nhiều người, theo lý do nghỉ) và màn soạn gồm checklist chuẩn bị, stepper chặng theo LWD, kết quả cần đạt giao cho từng bên, drawer tạo ticket (mẫu thu hồi, khoá tài khoản, clearance hoặc AI tổng hợp, kèm email), drawer người nghỉ (thời hạn báo trước BR-OFB-01), tài liệu import/export, đóng hồ sơ theo BR-OFB-15 |
| [offboarding/prototype/offboarding-employee.html](offboarding/prototype/offboarding-employee.html) | Cổng nghỉ việc cho người nghỉ: việc cần làm trước LWD, bàn giao công việc (thêm, sửa, gửi người nhận, AI gợi ý việc đang giữ từ Jira/Teams/Outlook), tài sản và tài khoản, clearance, exit interview, lịch ngày cuối, giấy tờ, quyết toán; trợ lý nghỉ việc (hỏi đáp, soạn nháp, chuyển C&B/HR) |
| [offboarding/prototype/offboarding-handover.html](offboarding/prototype/offboarding-handover.html) | Màn nhận bàn giao cho người nhận: từng hạng mục xác nhận / hỏi lại / trả lại, AI tóm tắt và gợi ý câu hỏi nên hỏi, buổi chuyển giao có kiểm tra lịch, quyền sẽ chuyển, báo nhận đủ cho quản lý; trợ lý bàn giao (rủi ro, kế hoạch tiếp nhận 30 ngày) |
| [offboarding/prototype/offboarding-tracker.html](offboarding/prototype/offboarding-tracker.html) | Tiến độ chung theo vai trò (HR, người nghỉ, người nhận, quản lý, IT, Hành chính, Kế toán, C&B): 6 giai đoạn, cập nhật tiến độ %, hoàn thành có kết quả, clearance ghi khoản tồn, thông tin chính ngày cuối, kênh chung/nội bộ, ẩn việc công nợ, quyết toán, exit interview với người không có quyền |
| [offboarding/prototype/module/index.html](offboarding/prototype/module/index.html) · [zip](offboarding/prototype/hrm-offboarding-module.zip) | **Module offboarding theo vai trò** (bản mới nhất): dropdown 8 vai trò (HR, Người nghỉ, Người nhận bàn giao, Quản lý, IT, Hành chính, Kế toán, C&B), mỗi vai trò có tab màn riêng; trạng thái thời gian (Đúng hạn / Sắp đến hạn / Quá hạn / Xong trễ) do code tính. Chưa áp dụng 7 quyết định thiết kế đang chờ chốt |

### M3 — Xử lý ticket

| Tài liệu | Nội dung |
|---|---|
| [ticket/README.md](ticket/README.md) · [prototype](ticket/prototype/ticket-management.html) | Tóm tắt spec ticket, phần nền tảng mà Onboarding/Offboarding dùng lại, các loại ticket mới cần bổ sung, điểm lệch với biên bản họp 15/11 |
| [ticket/teams-channel.md](ticket/teams-channel.md) | Kênh Microsoft Teams: tạo, duyệt, thực hiện ticket trên Teams (`UC-TEAMS-*`, `US-TEAMS-*`, `BR-TEAMS-*`) |
| [../Ai-Ticket-Agent/02-spec-v2.md](../Ai-Ticket-Agent/02-spec-v2.md) | **Nguồn gốc** — Đặc tả HRM Ticket Phê duyệt v2.0 (UC-01…07, US-01…14, BR-01…08, AI-1…5) |
| [../Ai-Ticket-Agent/01-brainstorm-v1.md](../Ai-Ticket-Agent/01-brainstorm-v1.md) | Brainstorm v1: danh mục ticket theo vòng đời nhân viên (mục 10), bên phê duyệt (mục 9) |

### M4 — Vi phạm, giải trình công

| Tài liệu | Nội dung |
|---|---|
| [infringement/README.md](infringement/README.md) | Tóm tắt UC-08, liên kết với ticket và với Onboarding/Offboarding |
| [infringement/uc-08-infringement-handling.md](infringement/uc-08-infringement-handling.md) | **Nguồn gốc** — UC-08 Thanh tra xử lý sai phạm (US-T01…07, BR-09…13) |

### Design system

| Tài liệu | Nội dung |
|---|---|
| [design-system/README.md](design-system/README.md) | Hướng dẫn: token, danh sách component và class, cách nhúng |
| [design-system/index.html](design-system/index.html) | Trang trưng bày toàn bộ màu, chữ, component, có chế độ sáng/tối |
| `design-system/tokens.css` · `components.css` · `icons.svg` · `tokens.json` | File dùng khi code |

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
| `F-TEAMS-`, `UC-TEAMS-`, `US-TEAMS-`, `BR-TEAMS-`, `NFR-TEAMS-` | Kênh Microsoft Teams của ticket | `UC-TEAMS-04` |

## 4. Tiến độ theo 7 bước tài liệu

- [x] Bước 1 — Requirements (bản nháp cho Onboarding, Offboarding)
- [ ] Bước 2 — Information architecture, UI/UX
- [ ] Bước 3 — Kiến trúc C4 + arc42
- [ ] Bước 4 — Database + API contract
- [ ] Bước 5 — Cấu trúc thư mục mã nguồn
- [ ] Bước 6 — Thiết kế chi tiết
- [ ] Bước 7 — Sẵn sàng triển khai + truy vết
