# Business rules — Onboarding, Offboarding, Hồ sơ giấy tờ

> Design status: TARGET V1 · Implementation status: NOT STARTED · Draft 0.1 · 17/11/2026

[← Về README](../README.md)

Mã `BR-01…BR-13` thuộc spec ticket và UC-08, không định nghĩa lại ở đây. Căn cứ pháp lý là bản BA tổng hợp, **cần Pháp chế xác nhận** (Q-14). Các con số có ghi "cấu hình" là tham số, giá trị do HR chốt.

## 1. Onboarding

| ID | Quy tắc | Căn cứ / lý do |
|---|---|---|
| BR-ONB-01 | Mỗi nhân viên mới có đúng một hồ sơ onboarding đang mở. Không chốt hồ sơ khi thiếu ngày đi làm, vị trí, phòng ban, quản lý trực tiếp | Vận hành |
| BR-ONB-02 | Checklist sinh từ mẫu có hiệu lực tại ngày tạo. Đổi mẫu không ảnh hưởng hồ sơ đang chạy | Vận hành |
| BR-ONB-03 | Hạn đầu việc tính theo ngày làm việc so với D0. Đổi D0 thì mọi hạn chưa hoàn thành dời theo và các bên được báo | Vận hành |
| BR-ONB-04 | Đầu việc bắt buộc chỉ chuyển "Không áp dụng" khi HR ghi lý do | Kiểm soát |
| BR-ONB-05 | Ticket cấp phát chỉ "Hoàn thành" khi nhập đủ trường kết quả; kết quả ghi vào Sổ cấp phát | Phục vụ thu hồi khi offboarding |
| BR-ONB-06 | Hồ sơ "Sẵn sàng ngày đầu" khi mọi đầu việc trong danh sách điều kiện D-1 hoàn thành ([checklist mục 7](../onboarding/02-checklist-catalog.md)) | Mục tiêu G1 |
| BR-ONB-07 | Đầu việc quá hạn: nhắc người giữ sau 24 giờ, báo trưởng bộ phận sau 48 giờ. Còn dưới 2 ngày làm việc trước D0 thì báo HR ngay (cấu hình) | Đồng bộ nền tảng ticket |
| BR-ONB-08 | Hợp đồng thử việc / hợp đồng lao động phải được ký trước khi nhân viên bắt đầu làm việc. Hệ thống cảnh báo khi tới D0 mà chưa ghi nhận đã ký | BLLĐ 2019 Đ.13, 14 |
| BR-ONB-09 | Thời gian thử việc không vượt mức tối đa theo loại công việc: 180 ngày (người quản lý doanh nghiệp), 60 ngày (cần trình độ cao đẳng trở lên), 30 ngày (trung cấp, công nhân kỹ thuật, nhân viên nghiệp vụ), 6 ngày làm việc (công việc khác). Nhắc đánh giá trước hạn | BLLĐ 2019 Đ.25 |
| BR-ONB-10 | Thư, thông báo chỉ được gửi khi HR bấm gửi. Dữ liệu trong thư do hệ thống điền từ hồ sơ | AI-1 |
| BR-ONB-11 | Quyền truy cập cấp theo nhóm quyền của vị trí. Quyền ngoài nhóm cần quản lý đề nghị và bên sở hữu hệ thống đồng ý | Least privilege |
| BR-ONB-12 | Huỷ onboarding: đóng mọi ticket đang mở; mỗi thứ đã cấp sinh một ticket thu hồi. Hồ sơ chỉ "Đã huỷ" khi các ticket thu hồi xong | Kiểm soát tài sản, quyền |
| BR-ONB-13 | Bài thu hoạch có ngưỡng đạt (cấu hình). Không đạt thì được làm lại; quá số lần cho phép thì báo HR và quản lý | Đào tạo hội nhập |
| BR-ONB-14 | Hồ sơ chỉ đóng khi: mọi đầu việc bắt buộc xong, không còn giấy tờ bắt buộc ở trạng thái thiếu, đã tạo nhắc đánh giá thử việc | Vận hành |

## 2. Hồ sơ giấy tờ, OCR, AI check

| ID | Quy tắc | Căn cứ / lý do |
|---|---|---|
| BR-DOC-01 | Nhân viên phải đồng ý xử lý dữ liệu cá nhân, trong đó nêu rõ việc dùng OCR/AI, trước khi tải giấy tờ. Lưu bản ghi đồng ý | Luật Bảo vệ dữ liệu cá nhân 91/2025/QH15; NĐ 356/2025/NĐ-CP |
| BR-DOC-02 | Trường có độ tin cậy dưới ngưỡng **không tự điền**; để người xử lý | Họp 15/11 mục 5 |
| BR-DOC-03 | Trường định danh (số CCCD, họ tên, ngày sinh, số tài khoản, mã số thuế, mã BHXH) luôn cần HR Admin xác nhận, kể cả khi độ tin cậy cao | Rủi ro R2 |
| BR-DOC-04 | Hồ sơ chỉ "Đã chấp nhận" khi không còn cờ "Bất nhất" chưa xử lý. Xử lý cờ phải ghi cách giải quyết | Kiểm soát |
| BR-DOC-05 | Chỉ HR Admin đánh dấu giấy tờ hợp lệ và "Đã đối chiếu bản gốc". AI không có quyền này | AI-1 |
| BR-DOC-06 | Công ty không giữ bản chính giấy tờ tuỳ thân, văn bằng, chứng chỉ của nhân viên. Sau khi đối chiếu phải ghi "Đã trả bản gốc" | BLLĐ 2019 Đ.17 |
| BR-DOC-07 | Giấy tờ được phép nợ phải có hạn bổ sung (cấu hình, đề xuất 30 ngày). Quá hạn thì nhắc nhân viên và báo HR | Vận hành |
| BR-DOC-08 | AI không dùng từ "giả mạo". Dấu hiệu bất thường hiển thị là "Cần kiểm tra bản gốc"; kết luận thuộc HR / Pháp chế | Công bằng, pháp lý |
| BR-DOC-09 | Dữ liệu sức khoẻ: chỉ lưu kết luận đủ/không đủ sức khoẻ làm việc. Không gửi phần bệnh lý cho AI | AI-5; dữ liệu nhạy cảm |
| BR-DOC-10 | Mọi thay đổi thông tin hồ sơ sau khi đã chấp nhận phải có giấy tờ chứng minh và HR Admin duyệt; lưu giá trị cũ | Mindmap: "Kiểm tra sửa đổi thông tin" |
| BR-DOC-11 | Lưu cả giá trị OCR ban đầu và giá trị cuối cùng sau khi người sửa | Đo G3, audit |
| BR-DOC-12 | Hồ sơ của ứng viên không nhận việc được xoá hoặc lưu theo thời hạn quy định, không dùng cho mục đích khác | Luật 91/2025/QH15 (Q-07) |

## 3. Offboarding

| ID | Quy tắc | Căn cứ / lý do |
|---|---|---|
| BR-OFB-01 | LWD sớm nhất tính theo thời hạn báo trước: 45 ngày (HĐ không xác định thời hạn), 30 ngày (HĐ xác định thời hạn 12–36 tháng), 3 ngày làm việc (HĐ dưới 12 tháng). Sớm hơn cần thoả thuận hai bên. Ngành nghề đặc thù theo quy định riêng | BLLĐ 2019 Đ.35 |
| BR-OFB-02 | Trong thời gian thử việc, mỗi bên được huỷ thoả thuận mà không cần báo trước | BLLĐ 2019 Đ.27 |
| BR-OFB-03 | Không ai duyệt đơn nghỉ việc của chính mình | BR-01 |
| BR-OFB-04 | Nhân viên được rút đơn trước LWD nếu công ty đồng ý. Rút đơn thì huỷ hồ sơ, đóng ticket thu hồi | BLLĐ 2019 Đ.38 |
| BR-OFB-05 | Danh sách thu hồi lấy từ Sổ cấp phát. Hạng mục bổ sung thủ công phải ghi người thêm | Kiểm soát |
| BR-OFB-06 | Quyền truy cập bị thu hồi chậm nhất cuối ngày LWD. Trường hợp nghỉ ngay thì thu hồi tức thì. Sau LWD còn quyền mở thì cảnh báo HR và IT | An toàn thông tin |
| BR-OFB-07 | Giữ lại email / chuyển tiếp sau LWD cần quản lý đề nghị, có thời hạn, và ghi log | An toàn thông tin |
| BR-OFB-08 | Clearance quá hạn không trả lời thì leo thang, **không** mặc định "không tồn" | Kiểm soát |
| BR-OFB-09 | Khoản khấu trừ khi quyết toán phải có căn cứ (chứng từ, quy chế, cam kết đã ký) và nhân viên được xem. Khoản đang tranh chấp tách riêng | BLLĐ 2019 Đ.102, 129 |
| BR-OFB-10 | Thanh toán đầy đủ các khoản trong 14 ngày làm việc kể từ ngày chấm dứt hợp đồng (trường hợp đặc biệt không quá 30 ngày). Hệ thống đếm hạn và cảnh báo | BLLĐ 2019 Đ.48 |
| BR-OFB-11 | Công ty hoàn thành xác nhận thời gian đóng BHXH, BHTN và trả lại cùng bản chính giấy tờ khác đang giữ | BLLĐ 2019 Đ.48 |
| BR-OFB-12 | Ngày phép năm chưa nghỉ được thanh toán khi thôi việc. Số ngày do code tính | BLLĐ 2019 Đ.113 |
| BR-OFB-13 | Con số quyết toán do code / Payroll tính. AI chỉ giải thích | AI-2 |
| BR-OFB-14 | Tài sản thiếu, hỏng: ghi nhận tình trạng; mức bồi thường theo quy chế, do Kế toán và người có thẩm quyền xác định. Hệ thống không tự tính | BLLĐ 2019 Đ.129 |
| BR-OFB-15 | Hồ sơ chỉ "Đã đóng" khi: bàn giao được quản lý xác nhận, mọi ticket thu hồi xong hoặc ghi tồn, clearance đủ, đầu vào quyết toán đã chuyển, giấy tờ đã phát hành. Thiếu thì chỉ "Đóng có tồn đọng" kèm người theo dõi | Vận hành |
| BR-OFB-16 | Báo cáo exit interview chỉ hiện ở mức tổng hợp; nhóm dưới 5 người không hiện riêng (cấu hình). Quản lý trực tiếp không xem được bản của nhân viên mình | Bảo mật, trung thực phản hồi |

## 4. Dùng chung

| ID | Quy tắc | Căn cứ / lý do |
|---|---|---|
| BR-COM-01 | Áp dụng AI-1…AI-5 của spec ticket cho toàn cụm | Spec ticket v2.0 |
| BR-COM-02 | Mọi nội dung AI tạo có nhãn "AI gợi ý", có nút Áp dụng / Bỏ qua, và được ghi log | AI-4; CLAUDE.md |
| BR-COM-03 | Mọi thao tác trên hồ sơ, giấy tờ, Sổ cấp phát đều ghi audit log: ai, làm gì, lúc nào | Phục vụ Thanh tra (M4) |
| BR-COM-04 | Không có assistant chat. Mọi thao tác qua form và màn hình nghiệp vụ | Họp 15/11 mục 2 |
