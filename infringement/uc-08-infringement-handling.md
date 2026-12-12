# UC-08 — Thanh tra xử lý sai phạm: Ticket giải trình đi muộn bị bỏ quên

> Phiên bản: 0.1 · Ngày: 12/11/2026 · Trạng thái: Draft
> Thuộc: Phân hệ Thanh tra nội bộ · Liên quan: UC-03 (Giải trình công), UC-05 (Duyệt), UC-07 (Chốt kỳ công)
> Mức độ hỗ trợ: **AI-Agent và code tổng hợp, đối soát, soạn nháp. Thanh tra viên kết luận. Người có thẩm quyền ra quyết định xử lý.** Không có bước nào tự động kết luận hay tự động xử lý.

---

## 1. Câu chuyện

| Mốc | Sự kiện |
|---|---|
| 21/10/2026 08:55 | Anh **An** (nhân viên) chấm công vào lúc 08:55 (giờ vào 08:00), muộn 55 phút. Lý do: đi khám theo lịch hẹn của bệnh viện. |
| 21/10/2026 09:10 | An tạo **ticket giải trình đi muộn**, đính kèm giấy hẹn khám. Người duyệt: chị **Bình** (quản lý trực tiếp). |
| 21/10/2026 09:30 | Bình nhắn trên chat nội bộ: "Ok em, chị biết rồi". **Bình không bấm Duyệt trên hệ thống.** |
| 22/10 → 03/11 | Ticket vẫn ở trạng thái *Chờ duyệt*. |
| 03/11/2026 | **C&B** chốt kỳ công tháng 10. Ticket bị khoá, không sửa được nữa (BR-07). Hệ thống ghi nhận An đi muộn không có lý do. |
| 10/11/2026 | Lương tháng 10 bị trừ khoản "đi muộn". |
| 11/11/2026 | An phản ánh lên **Thanh tra**. |

**Vấn đề của Thanh tra:** xác định ai sai và sai đến đâu, khắc phục thiệt hại cho An, và kiến nghị để việc này không lặp lại.

---

## 2. Scope

| | In-scope | Out-of-scope |
|---|---|---|
| **Thanh tra** | Tiếp nhận phản ánh · đối soát dữ liệu · yêu cầu giải trình · kết luận · kiến nghị · theo dõi thực hiện | Ra quyết định kỷ luật (thuộc người có thẩm quyền) · tự sửa dữ liệu công hoặc lương |
| **AI-Agent** | Phân loại phản ánh · gom và đối soát chứng cứ · dựng dòng thời gian · tìm các trường hợp tương tự · soạn nháp văn bản | Kết luận ai sai · đề xuất hình thức kỷ luật · liên hệ trực tiếp các bên |
| **Khắc phục** | Kiến nghị điều chỉnh công, hoàn trả lương vào kỳ sau | Tính lại lương (thuộc Payroll) |

---

## 3. Actor và việc của từng người

| Actor | Vai trò trong tình huống | Được làm | Không được làm |
|---|---|---|---|
| **Nhân viên (An)** | Người bị thiệt hại, người phản ánh | Gửi phản ánh · cung cấp bằng chứng (tin nhắn của Bình) · xem kết luận phần liên quan đến mình · khiếu nại kết luận | Xem phần giải trình của quản lý hoặc C&B |
| **Quản lý (Bình)** | Đối tượng bị thanh tra (chính) | Giải trình bằng văn bản · cung cấp bằng chứng · xác nhận lại ý kiến về ticket gốc | Duyệt bổ sung ticket đã khoá · xem hồ sơ thanh tra |
| **Cấp trên của Bình** | Liên đới nếu đã được hệ thống chuyển ticket lên sau 48 giờ | Giải trình | — |
| **C&B** | Liên đới: đã chốt kỳ khi còn ticket chờ | Giải trình · cung cấp log chốt kỳ · **thực hiện kiến nghị** (điều chỉnh, hoàn trả) | Tự điều chỉnh khi chưa có kiến nghị hoặc quyết định |
| **AI-Agent (Thanh tra)** | Trợ lý tổng hợp | Đọc dữ liệu (chỉ đọc, đã che dữ liệu y tế) · đối soát · soạn nháp · gắn cờ | Kết luận · đề xuất mức xử lý · gửi văn bản ra ngoài |
| **Code (hệ thống)** | Tính toán và chặn | Khoá chứng cứ · tính số tiền trừ sai · kiểm tra SLA và thời hiệu · chặn xung đột lợi ích | — |
| **Thanh tra viên** | Người xác minh và kết luận | Thụ lý · yêu cầu giải trình · đánh giá chứng cứ · **kết luận và ký** | Ra quyết định kỷ luật · sửa dữ liệu |
| **Trưởng Thanh tra** | Phê duyệt | Ký kiến nghị · giao vụ | — |
| **Người có thẩm quyền** (Giám đốc / Trưởng BP của Bình) | Người xử lý | **Quyết định** với Bình (nhắc nhở hoặc kỷ luật theo nội quy) · chỉ đạo C&B khắc phục | — |
| **Ban kiểm soát** | Phân xử | Chỉ tham gia khi bên xử lý không đồng ý kiến nghị | — |

---

## 4. Luồng xử lý

### 4.1 Tổng quan các bước

| Bước | Việc | Ai làm | AI-Agent / code hỗ trợ | Đầu ra |
|---|---|---|---|---|
| 1 | Gửi phản ánh | Nhân viên | AI giúp An viết phản ánh từ một câu nói, tự gắn ticket và phiếu lương liên quan | Phản ánh |
| 2 | Phân loại, kiểm tra trùng | AI → Thanh tra viên xác nhận | AI phân loại "Giải trình công – ticket không được xử lý". Code kiểm tra trùng vụ | Hồ sơ nháp |
| 3 | Thụ lý, giao vụ | Trưởng Thanh tra | Code chặn giao cho thanh tra viên cùng bộ phận với Bình hoặc An | Hồ sơ mở |
| 4 | Khoá chứng cứ | Code | Khoá ticket, log thông báo, log chốt kỳ, dòng lương liên quan | Bộ chứng cứ |
| 5 | **Đối soát** | AI + code → Thanh tra viên rà | Xem mục 5 | Bảng đối soát + dòng thời gian |
| 6 | Yêu cầu giải trình | Thanh tra viên | AI soạn nháp câu hỏi cho Bình, C&B (và cấp trên nếu có) | Văn bản giải trình |
| 7 | Đánh giá, kết luận | **Thanh tra viên** | AI đưa bảng hỗ trợ ra quyết định (mục 6), **không đưa kết luận** | Kết luận thanh tra (đã ký) |
| 8 | Kiến nghị | Thanh tra viên soạn, **Trưởng Thanh tra ký** | AI soạn nháp kiến nghị theo kết luận | Kiến nghị |
| 9 | Quyết định xử lý | **Người có thẩm quyền** | — | Quyết định với Bình · chỉ đạo khắc phục |
| 10 | Khắc phục | C&B | Code tính số tiền hoàn trả, ghi vào kỳ lương sau | Phiếu điều chỉnh |
| 11 | Theo dõi, đóng hồ sơ | Code → Thanh tra viên | Code đếm hạn thực hiện kiến nghị, quá hạn thì báo Ban kiểm soát | Hồ sơ đóng |

### 4.2 Sequence diagram

```mermaid
sequenceDiagram
    actor NV as Nhân viên (An)
    participant AI as AI-Agent
    participant SYS as Hệ thống
    actor TT as Thanh tra viên
    actor QL as Quản lý (Bình)
    actor CB as C&B
    actor GD as Người có thẩm quyền

    NV->>AI: "Tôi bị trừ lương đi muộn ngày 21/10 dù đã giải trình"
    AI-->>NV: Nháp phản ánh, gắn ticket + phiếu lương
    NV->>SYS: Gửi phản ánh
    SYS->>TT: Giao vụ (đã kiểm tra xung đột lợi ích)
    SYS->>SYS: Khoá chứng cứ
    TT->>AI: Đối soát hồ sơ
    AI->>SYS: Đọc ticket, log thông báo, log chốt kỳ, dòng lương (chỉ đọc)
    AI-->>TT: Bảng đối soát + dòng thời gian + các vụ tương tự
    TT->>QL: Yêu cầu giải trình
    TT->>CB: Yêu cầu giải trình về việc chốt kỳ
    QL-->>TT: Giải trình
    CB-->>TT: Giải trình + log chốt kỳ
    TT->>TT: Kết luận và ký (AI không kết luận)
    TT->>GD: Kiến nghị (Trưởng Thanh tra ký)
    GD->>QL: Quyết định xử lý
    GD->>CB: Chỉ đạo điều chỉnh công, hoàn trả
    CB->>SYS: Tạo phiếu điều chỉnh vào kỳ 11/2026
    SYS-->>NV: Thông báo kết quả, số tiền hoàn trả
    SYS-->>TT: Kiến nghị đã thực hiện → đóng hồ sơ
```

---

## 5. Bảng đối soát (AI-Agent và code tổng hợp, Thanh tra viên rà)

| # | Câu hỏi đối soát | Nguồn dữ liệu | Ai lấy | Ví dụ kết quả |
|---|---|---|---|---|
| D1 | Ticket có được tạo đúng hạn giải trình không? | Ticket, chính sách hạn giải trình | Code | Tạo lúc 09:10 cùng ngày → **đúng hạn** |
| D2 | Lý do và bằng chứng có hợp lệ không? | Ticket, đính kèm (đã che thông tin y tế) | AI tóm tắt, **Thanh tra viên đánh giá** | Có giấy hẹn khám, trùng ngày giờ |
| D3 | Quản lý có nhận được thông báo không? | Log thông báo (email, in-app, trạng thái đã đọc) | Code | Đã gửi 21/10; đã đọc 21/10 09:28 |
| D4 | Hệ thống có nhắc sau 24 giờ và chuyển cấp trên sau 48 giờ không? | Log SLA | Code | **Có nhắc 22/10, không chuyển cấp trên** → cần xác minh cấu hình (lỗi hệ thống?) |
| D5 | Quản lý có thao tác trên hệ thống trong thời gian ticket chờ không? | Log hoạt động duyệt của quản lý | Code | Bình duyệt 14 ticket khác từ 21/10 đến 03/11 |
| D6 | Có bằng chứng quản lý đã đồng ý không? | Tin nhắn do An cung cấp, giải trình của Bình | **Thanh tra viên** (AI chỉ sắp xếp chứng cứ) | Tin nhắn 09:30 "Ok em, chị biết rồi" |
| D7 | Khi chốt kỳ, hệ thống có cảnh báo ticket chờ không? Ai đã bỏ qua? | Log chốt kỳ (UC-07) | Code | Cảnh báo 3 ticket chờ, trong đó có ticket của An; C&B vẫn bấm chốt |
| D8 | Khoản trừ được tính thế nào? | Dòng lương, chính sách | Code | Trừ theo giờ không làm việc (hợp lệ) **hay** phạt cố định (vi phạm Đ.127)? |
| D9 | Số tiền bị trừ sai là bao nhiêu? | Payroll | **Code tính**, AI giải thích | Ví dụ: 55 phút × đơn giá giờ |
| D10 | Có nhân viên khác bị ảnh hưởng tương tự không? | Toàn bộ ticket chờ lúc chốt kỳ | AI tìm, Thanh tra viên xác nhận | 2 ticket khác của team Bình |
| D11 | Quản lý có để ticket quá hạn lặp lại không? | Lịch sử SLA của quản lý trong 6 tháng | Code thống kê, AI tóm tắt | 5 ticket quá 48 giờ trong 6 tháng |
| D12 | Còn trong thời hiệu xử lý không? | Ngày xảy ra | Code | Còn (vi phạm ngày 21/10) |

**Dòng thời gian** do AI dựng từ D1–D11, mỗi mốc có link đến chứng cứ gốc. Thanh tra viên rà và xác nhận trước khi đưa vào hồ sơ.

---

## 6. Bảng hỗ trợ ra quyết định (Thanh tra viên điền, AI không điền)

Hệ thống đưa ra bảng câu hỏi và chứng cứ tương ứng. **Thanh tra viên tự trả lời và tự kết luận.**

| Câu hỏi | Chứng cứ liên quan | Thanh tra viên đánh giá |
|---|---|---|
| Nhân viên có làm đúng quy trình không? | D1, D2 | ☐ Đúng ☐ Sai ☐ Chưa rõ |
| Quản lý có trách nhiệm duyệt và có biết ticket không? | D3, D5, D6 | ☐ Có ☐ Không ☐ Chưa rõ |
| Lỗi của quản lý là cố ý hay vô ý? | D6, giải trình | ☐ Cố ý ☐ Vô ý |
| Lần đầu hay lặp lại? | D11 | ☐ Lần đầu ☐ Lặp lại |
| Hệ thống có đóng góp vào lỗi không (không chuyển cấp trên)? | D4 | ☐ Có ☐ Không |
| C&B có liên đới khi chốt kỳ không? | D7 | ☐ Có ☐ Không |
| Khoản trừ có hợp pháp không? | D8 | ☐ Hợp pháp ☐ Phạt tiền trái Đ.127 |
| Thiệt hại và phạm vi | D9, D10 | Số tiền: ___ · Số người: ___ |

---

## 7. Các nhánh ngoại lệ

| # | Tình huống | Xử lý |
|---|---|---|
| E1 | Bình phủ nhận đã đồng ý, An không có bằng chứng | Phần lỗi cá nhân của Bình: có thể kết luận không đủ căn cứ. **Nhưng ticket vẫn bị treo 13 ngày không ai xử lý**, nên vẫn kết luận lỗi quy trình. Kiến nghị cấp trên của Bình xét lại nội dung ticket |
| E2 | Hệ thống đã chuyển ticket lên cấp trên nhưng cấp trên cũng không duyệt | Cấp trên liên đới (T17) |
| E3 | Hệ thống không nhắc hoặc không chuyển cấp trên do lỗi cấu hình | Kết luận có lỗi hệ thống (T15), giảm trách nhiệm của Bình, kiến nghị sửa cấu hình |
| E4 | An tạo ticket sau hạn giải trình | An cũng có phần lỗi; vẫn xem xét khắc phục nếu lý do hợp lệ |
| E5 | Khoản trừ là phạt tiền cố định | Vi phạm Đ.127. Kiến nghị hoàn trả **cho tất cả nhân viên bị phạt** và bỏ chính sách này |
| E6 | Bình để ticket quá hạn lặp lại (D11) | Nêu trong kết luận để người có thẩm quyền cân nhắc mức xử lý |
| E7 | An đã nghỉ việc | Vẫn hoàn trả, thông qua quyết toán |
| E8 | Thanh tra viên cùng bộ phận với Bình | Code chặn giao vụ |
| E9 | Bình hoặc C&B không giải trình đúng hạn | Ghi nhận việc không hợp tác, đưa vào kiến nghị (T11) |
| E10 | Người có thẩm quyền không đồng ý với kiến nghị | Chuyển Ban kiểm soát phân xử (T22) |

---

## 8. Kết luận và kiến nghị mẫu (cho câu chuyện chính)

**Kết luận** (Thanh tra viên ký):
1. An làm đúng quy trình; lý do đi muộn hợp lệ.
2. Bình đã biết và đồng ý với ticket nhưng không duyệt trên hệ thống, trong khi vẫn duyệt các ticket khác cùng thời gian. Lỗi vô ý, thiếu sót trong trách nhiệm phê duyệt.
3. C&B chốt kỳ khi hệ thống đã cảnh báo còn ticket chờ, nhưng không xử lý danh sách này.
4. Hệ thống không chuyển ticket lên cấp trên sau 48 giờ (cần xác minh cấu hình).
5. An bị trừ sai số tiền X đồng.

**Kiến nghị** (Trưởng Thanh tra ký):

| # | Gửi | Nội dung | Hạn |
|---|---|---|---|
| K1 | C&B | Điều chỉnh công ngày 21/10 của An, hoàn trả X đồng vào kỳ lương 11/2026 | Kỳ lương kế tiếp |
| K2 | C&B | Rà soát và khắc phục cho 2 nhân viên khác ở D10 | Kỳ lương kế tiếp |
| K3 | Người có thẩm quyền | Xem xét trách nhiệm của Bình theo nội quy | 15 ngày |
| K4 | C&B / HR | Không chốt kỳ khi còn ticket chờ mà chưa xử lý | Áp dụng từ kỳ sau |
| K5 | Đội sản phẩm | Sửa cấu hình chuyển cấp trên cho ticket giải trình; bổ sung luồng điều chỉnh công kỳ trước (BR-10) | Sprint kế tiếp |

---

## 9. User Stories (I.N.V.E.S.T)

| ID | User story | Acceptance criteria | INVEST |
|---|---|---|---|
| US-T01 | As an **employee**, I want to report wrong salary deductions to Inspection for independent review | Given a payslip has a late-arrival deduction, When I click "Report" on the line, Then the form attaches the payslip and related ticket automatically; the report goes directly to Inspection and my manager does not see it | Pass |
| US-T02 | As an **inspector**, I want an **AI agent to compile the reconciliation table** so I do not have to gather data from many places | Given the case is accepted, When I click "Reconcile", Then table D1–D12 appears; each row links to the original evidence; figures are computed by code; labelled "AI suggestion" | I: needs US-T01 |
| US-T03 | As an **inspector**, I want to see the **timeline** of the case to quickly see who did what and when | Given the evidence set is locked, Then the timeline is shown in order; I can mark each milestone as confirmed; unconfirmed milestones cannot be used in the conclusion | Pass |
| US-T04 | As an **inspector**, I want a **decision-support table** but to draw the conclusion myself | Given the reconciliation table, Then the system shows the questions with evidence; the assessment cells are empty; AI does not fill them or suggest a sanction level; the conclusion cannot be signed while questions are unanswered | Pass |
| US-T05 | As a **manager**, I want a clear request for explanation with a reply deadline | Given Inspection sends a request, Then I see the question, the reply deadline and an attachment field; I do not see the inspection file or the employee's complaint | Pass |
| US-T06 | As **C&B**, I want to receive a recommendation with the amount already calculated, so I can adjust correctly | Given recommendation K1 is signed, Then the system creates a draft adjustment for the next period with an amount computed by code; I check and confirm; the employee receives a notification | Pass |
| US-T07 | As **head of Inspection**, I want to be reminded when a recommendation is overdue and not yet implemented | Given K1 is overdue, Then the system reminds C&B and notifies the Control Board | Pass |

---

## 10. Business rules đề xuất

| ID | Rule | Reason |
|---|---|---|
| BR-09 | Không cho chốt kỳ công khi còn ticket giải trình hoặc OT đang chờ. C&B phải xử lý từng ticket (chuyển cấp trên hoặc ghi chú lý do) trước khi chốt | Ngăn tình huống trong UC này |
| BR-10 | Điều chỉnh công kỳ đã chốt chỉ thực hiện qua **phiếu điều chỉnh** có căn cứ (kiến nghị Thanh tra hoặc quyết định của người có thẩm quyền). Phiếu ghi vào kỳ sau, không sửa kỳ cũ | Giữ BR-07, nhưng vẫn khắc phục được |
| BR-11 | Ticket giải trình cũng áp dụng nhắc sau 24 giờ và chuyển cấp trên sau 48 giờ; thêm một lần nhắc 2 ngày trước khi chốt kỳ | Bịt lỗ hổng D4 |
| BR-12 | Kết luận thanh tra phải do thanh tra viên ký; kiến nghị phải do Trưởng Thanh tra ký. Nội dung AI soạn phải được sửa hoặc xác nhận từng đoạn | Nguyên tắc AI-1, Đ.122 |
| BR-13 | Khoản trừ cho đi muộn chỉ được tính theo thời gian thực tế không làm việc; không có khoản phạt cố định | Đ.127 BLLĐ 2019 |

---

## 11. Phân quyền cho UC này

| Chức năng | Nhân viên | Quản lý | C&B | Thanh tra viên | Trưởng TT | Người có thẩm quyền | AI-Agent |
|---|---|---|---|---|---|---|---|
| Gửi phản ánh | Own | Own | Own | — | — | — | Soạn nháp |
| View inspection records | Own part | — | — | Assigned cases | All | Conclusions + recommendations | According to inspector permissions, medical data masked |
| Data reconciliation | — | — | — | Read only | Read only | — | Read only |
| Trả lời giải trình | Own | Own | Own | — | — | — | — |
| Ký kết luận | — | — | — | ✓ | ✓ | — | **Không** |
| Ký kiến nghị | — | — | — | — | ✓ | — | **Không** |
| Quyết định xử lý | — | — | — | — | — | ✓ | **Không** |
| Create adjustment voucher | — | — | ✓ (with basis) | — | — | — | Code creates a draft |

---

### Câu hỏi mở

- [ ] Hạn giải trình đi muộn theo nội quy là bao lâu?
- [ ] Công ty đang trừ lương đi muộn theo thời gian thực tế hay phạt cố định?
- [ ] Ticket giải trình hiện có được áp dụng cơ chế chuyển cấp trên sau 48 giờ không?
- [ ] Nhân viên phản ánh trực tiếp lên Thanh tra, hay phải qua HR trước?
- [ ] Ai là người có thẩm quyền xử lý quản lý cấp trung: Trưởng BP hay Giám đốc?
