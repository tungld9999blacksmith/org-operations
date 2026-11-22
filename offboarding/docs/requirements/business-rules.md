# Business Rules — HRM · Offboarding V1

> Design status: TARGET V1  
> Implementation status: NOT STARTED (prototype mô phỏng một phần)

Only rules confirmed by project documentation are catalogued here. Nguồn: [hrm/requirements/business-rules.md](../../../requirements/business-rules.md) mục 3 (BR-OFB-01…16). BR-OFB-17…20 là quy tắc của engine dùng chung với Onboarding (BR-ONB-15…17, 20), áp cho offboarding. Căn cứ pháp lý cần Pháp chế xác nhận (Q-14).

## BR-OFB-01 — LWD sớm nhất theo thời hạn báo trước

- **Source:** BLLĐ 2019 Đ.35 · AC-UC-OFB-01
- **Related US:** US-OFB-01
- **Related API:** `calculateEarliestLastWorkingDay`, `createResignationRequest`
- **Rule:** LWD sớm nhất: 45 ngày (HĐ không xác định thời hạn), 30 ngày (HĐ 12–36 tháng), 3 ngày làm việc (HĐ dưới 12 tháng). Sớm hơn cần thoả thuận hai bên. Ngành đặc thù theo quy định riêng.

## BR-OFB-02 — Thử việc không cần báo trước

- **Source:** BLLĐ 2019 Đ.27
- **Related US:** US-OFB-01
- **Related API:** `calculateEarliestLastWorkingDay`
- **Rule:** Trong thời gian thử việc, mỗi bên được huỷ thoả thuận mà không cần báo trước.

## BR-OFB-03 — Không tự duyệt

- **Source:** BR-01 (spec ticket) · AC-UC-OFB-01
- **Related US:** US-OFB-02
- **Related API:** `decideResignationRequest`
- **Rule:** Không ai duyệt đơn nghỉ việc của chính mình.

## BR-OFB-04 — Rút đơn

- **Source:** BLLĐ 2019 Đ.38
- **Related US:** US-OFB-13
- **Related API:** `withdrawResignationRequest`
- **Rule:** Được rút đơn trước LWD nếu công ty đồng ý. Rút đơn thì huỷ hồ sơ, đóng ticket thu hồi, giữ nguyên quyền.

## BR-OFB-05 — Danh sách thu hồi từ Sổ cấp phát

- **Source:** Kiểm soát · AC-UC-OFB-02
- **Related US:** US-OFB-03
- **Related API:** `createOffboarding`, `listReturnItems`
- **Rule:** Danh sách thu hồi lấy từ Sổ cấp phát; hạng mục thêm tay ghi người thêm.

## BR-OFB-06 — Thu hồi quyền chậm nhất cuối ngày LWD

- **Source:** An toàn thông tin · AC-UC-OFB-05
- **Related US:** US-OFB-06, 07
- **Related API:** `listAccessRevocations`, `completeAccessRevocation`
- **Rule:** Quyền truy cập thu hồi chậm nhất cuối ngày LWD; nghỉ ngay thì thu hồi tức thì. Sau LWD còn quyền mở thì cảnh báo HR và IT.

## BR-OFB-07 — Chuyển tiếp email có thời hạn

- **Source:** An toàn thông tin
- **Related US:** US-OFB-06
- **Related API:** `requestMailForwarding`
- **Rule:** Giữ email / chuyển tiếp sau LWD cần quản lý đề nghị, có thời hạn, ghi log.

## BR-OFB-08 — Clearance không mặc định "không tồn"

- **Source:** Kiểm soát · AC-UC-OFB-06
- **Related US:** US-OFB-08
- **Related API:** `submitClearance`
- **Rule:** Clearance quá hạn không trả lời thì leo thang, không mặc định "không tồn".

## BR-OFB-09 — Khấu trừ phải có căn cứ

- **Source:** BLLĐ 2019 Đ.102, 129
- **Related US:** US-OFB-09
- **Related API:** `getSettlementInput`, `sendSettlementInput`
- **Rule:** Khoản khấu trừ phải có căn cứ (chứng từ, quy chế, cam kết đã ký) và người nghỉ được xem. Khoản tranh chấp tách riêng.

## BR-OFB-10 — Thanh toán trong 14 ngày làm việc

- **Source:** BLLĐ 2019 Đ.48 · AC-UC-OFB-14
- **Related US:** US-OFB-10
- **Related API:** `getOffboarding`, `listOffboardings`
- **Rule:** Thanh toán đầy đủ trong 14 ngày làm việc kể từ ngày chấm dứt (đặc biệt không quá 30 ngày). Hệ thống đếm hạn, cảnh báo khi còn 3 ngày.

## BR-OFB-11 — Xác nhận BHXH, trả giấy tờ gốc

- **Source:** BLLĐ 2019 Đ.48
- **Related US:** US-OFB-11
- **Related API:** `issueOffboardingDocument`
- **Rule:** Công ty hoàn thành xác nhận thời gian đóng BHXH, BHTN và trả lại cùng bản chính giấy tờ đang giữ.

## BR-OFB-12 — Thanh toán phép chưa nghỉ

- **Source:** BLLĐ 2019 Đ.113
- **Related US:** US-OFB-09
- **Related API:** `getSettlementInput`
- **Rule:** Ngày phép năm chưa nghỉ được thanh toán khi thôi việc. Số ngày do code tính.

## BR-OFB-13 — Số quyết toán do code / Payroll tính

- **Source:** AI-2
- **Related US:** US-OFB-09
- **Related API:** `getSettlementInput`
- **Rule:** Con số quyết toán do code / Payroll tính. AI chỉ giải thích.

## BR-OFB-14 — Tài sản thiếu, hỏng

- **Source:** BLLĐ 2019 Đ.129 · AC-UC-OFB-04
- **Related US:** US-OFB-25
- **Related API:** `recordAssetReturn`
- **Rule:** Ghi nhận tình trạng; mức bồi thường theo quy chế do Kế toán và người có thẩm quyền xác định. Hệ thống không tự tính.

## BR-OFB-15 — Điều kiện đóng hồ sơ

- **Source:** Vận hành · AC-UC-OFB-09
- **Related US:** US-OFB-23
- **Related API:** `closeOffboarding`
- **Rule:** "Đã đóng" khi: bàn giao được quản lý xác nhận, mọi ticket thu hồi xong hoặc ghi tồn, clearance đủ, đầu vào quyết toán đã chuyển, giấy tờ đã phát hành. Thiếu thì chỉ "Đóng có tồn đọng" kèm người theo dõi.

## BR-OFB-16 — Exit interview ẩn danh

- **Source:** Bảo mật, trung thực phản hồi · AC-UC-OFB-08
- **Related US:** US-OFB-12
- **Related API:** `getExitInterviewReport`
- **Rule:** Báo cáo chỉ ở mức tổng hợp; nhóm < 5 người không hiện riêng (cấu hình). Quản lý trực tiếp không xem bản của nhân viên mình.

## BR-OFB-17 — Trạng thái thời gian do hệ thống tính

- **Source:** Quyết định D-OFB-08 (18/11/2026) · BR-ONB-20
- **Related US:** US-OFB-21
- **Related API:** mọi phản hồi có `timeStatus`; `listOffboardings`
- **Status:** OPEN (ngưỡng; quá hạn có chặn đóng hồ sơ không)
- **Rule:** Chặng, kết quả, việc chuẩn bị, ticket có `dueAt` tính từ LWD và trạng thái Đúng hạn, Sắp đến hạn, Quá hạn, Xong đúng hạn, Xong trễ; cuộn lên hồ sơ. Với người nghỉ, việc quá hạn của bên khác hiện "Đang chậm".
- **Execution:** Ngưỡng Sắp đến hạn đề xuất ≤ 1 ngày làm việc / ≤ 2 giờ (việc có giờ); cấu hình.

## BR-OFB-18 — Ai được đánh done kết quả cần đạt

- **Source:** BR-ONB-15 · AC-UC-OFB-12
- **Related US:** US-OFB-16
- **Related API:** `completeOffboardingOutcome`, `reopenOffboardingOutcome`
- **Status:** ACCEPTED
- **Rule:** Bên được giao, HR, hoặc người nghỉ (việc của mình) đánh done; ghi người, vai trò, thời điểm; HR đánh thay ghi rõ; chỉ HR mở lại.

## BR-OFB-19 — Điều kiện phát hành hồ sơ

- **Source:** UC-OFB-10 · AC-UC-OFB-10
- **Related US:** US-OFB-14
- **Related API:** `publishOffboarding`
- **Status:** ACCEPTED
- **Rule:** Phát hành khi mọi người nghỉ có lý do, loại hợp đồng, quản lý; LWD không sớm hơn LWD sớm nhất trừ khi có thoả thuận; mọi chặng có địa điểm; không chặng nào đang bị từ chối.

## BR-OFB-20 — Hạn chấp nhận ticket

- **Source:** BR-ONB-17 · AC-UC-OFB-11
- **Related US:** US-OFB-15
- **Related API:** `acceptTicket`, `declineTicket` (dùng chung)
- **Status:** ACCEPTED
- **Rule:** Ticket tới người cụ thể phải được chấp nhận trước 17:00 ngày làm việc kế tiếp (cấu hình); quá hạn thì nhắc, sau đó báo HR.

## Quyết định đang chờ (chưa là quy tắc)

| ID | Nội dung đề xuất | Status |
|---|---|---|
| D-OFB-01 | Quản lý được tạo đề xuất nghỉ; duyệt xong sinh hồ sơ | OPEN |
| D-OFB-03 | Giấy tờ ký bản cứng phải tải lại bản đã ký làm bằng chứng | OPEN |
| D-OFB-04 | HRM không lưu nội dung bàn giao dự án; chỉ kết quả xác nhận | OPEN |
| D-OFB-05 | Thanh toán phép theo form chính sách, gửi Payroll qua API | OPEN — trái NFR-INT-01 |
| D-OFB-06 | Hoàn trả tài sản cần bằng chứng của cả hai bên | OPEN |
| D-OFB-07 | Trợ lý AI hướng dẫn việc tiếp theo | OPEN — trái BR-COM-04 (Q-27) |

BR-COM-01…04 (AI, nhãn AI, audit, không chat) áp dụng như ở [Onboarding](../../../onboarding/docs/requirements/business-rules.md).
