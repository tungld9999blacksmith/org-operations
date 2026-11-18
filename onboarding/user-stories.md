# M1 — Onboarding: User stories

> Design status: TARGET V1 · Implementation status: NOT STARTED · Draft 0.2 · 18/11/2026

[← Về README](../README.md) · [Scope](scope.md) · [PRD](onboarding-prd.md) · [INVEST](invest-requirements.md) · [Information architecture](information-architecture.md)

Mỗi story có: câu chuyện (**Là … tôi muốn … để …**), bối cảnh, tiêu chí chấp nhận mã `AC-ONB-xx.y` dạng *Given – When – Then*, liên kết feature (F), use case (UC), trang (P, xem [IA](information-architecture.md#2-sitemap)) và kết luận INVEST. Ưu tiên, story point, phụ thuộc và kiểm tra INVEST chi tiết ở [invest-requirements.md](invest-requirements.md).

US-ONB-01…17 kế thừa từ [01-requirements.md](01-requirements.md#6-user-stories-invest), được viết lại đầy đủ ở đây. US-ONB-18…34 bổ sung từ prototype v2, màn theo dõi chung và cổng người mới.

Ký hiệu INVEST: ✅ đạt · ⚠ đạt có điều kiện (xem ghi chú).

## Nhóm story

```text
US-ONB-01, 18–20, 27, 34   Lập kế hoạch: process, chặng, khác nhau theo người, checklist chuẩn bị, đổi ngày
US-ONB-02–03, 15–16, 21–26, 29   Điều phối: ticket, chỉ định, chấp nhận/từ chối, kết quả cần đạt, phát hành
US-ONB-07–10               Hồ sơ, giấy tờ, thư
US-ONB-04–06, 11–14, 17, 31–32   Trải nghiệm các bên: bảng theo dõi, cổng người mới, hội nhập, màn theo dõi chung
US-ONB-19, 24, 30, 33      AI hỗ trợ
US-ONB-28                  Truy vết tài liệu
```

---

## 1. Lập kế hoạch

### US-ONB-01 · Tạo hồ sơ từ mẫu
> Là **HR Onboarding**, tôi muốn hồ sơ của người mới được tạo từ mẫu theo vị trí, để không phải lập lại danh sách việc cho từng người.

Bối cảnh: mẫu theo vị trí, phòng ban, địa điểm, loại hợp đồng (F-ONB-01). Từ v2, hồ sơ được tạo khi phát hành process (US-ONB-29).

- **AC-ONB-01.1** *Given* người mới vị trí "Kỹ sư phần mềm" tại Hà Nội, D0 01/12/2026, *when* HR tạo process, *then* hệ thống chọn mẫu đang hiệu lực và sinh chặng, checklist; mỗi việc có người phụ trách và hạn tính từ 01/12/2026.
- **AC-ONB-01.2** *Given* không có mẫu khớp, *then* dùng mẫu chung và hiện thông báo "Chưa có mẫu cho vị trí này".
- **AC-ONB-01.3** *Given* mẫu được sửa sau khi tạo, *then* process đang chạy giữ nguyên chặng cũ (BR-ONB-02).

F-ONB-01, 02, 16 · UC-ONB-01, 13 · P-ONB-02, 03 · INVEST ✅

### US-ONB-18 · Tạo đợt onboarding nhiều người
> Là **HR Onboarding**, tôi muốn tạo một process cho nhiều người mới cùng ngày đi làm, để dùng chung buổi định hướng và lịch ngày đầu thay vì lập từng hồ sơ.

Bối cảnh: đợt đầu tháng thường 3–10 người, khác phòng ban.

- **AC-ONB-18.1** *Given* tôi chọn "Onboarding nhiều người", *when* nhập tên đợt, D0 và 3 người (họ tên, chức danh, phòng ban), *then* hệ thống tạo process trạng thái Nháp, mở màn soạn với chặng chung từ mẫu.
- **AC-ONB-18.2** *Given* một dòng có họ tên nhưng thiếu chức danh hoặc phòng ban, *when* tạo, *then* không tạo được; ô lỗi được chỉ rõ và nhận focus.
- **AC-ONB-18.3** *Given* D0 không sau hôm nay, *then* báo "Chọn ngày đi làm sau hôm nay" và không tạo.
- **AC-ONB-18.4** *Given* process "Một người", *when* thêm người thứ hai, *then* hệ thống chặn và gợi ý tạo process nhiều người.

F-ONB-16 · UC-ONB-13 · P-ONB-02, M-ONB-01 · INVEST ✅

### US-ONB-20 · Chặng khác nhau theo người
> Là **HR Onboarding**, tôi muốn một chặng có giá trị riêng cho từng người (cấu hình máy, size đồng phục, phòng ban hội nhập), để vẫn dùng chung kế hoạch mà back-office chuẩn bị đúng cho từng người.

- **AC-ONB-20.1** *Given* chặng "Chuẩn bị thiết bị và tài khoản", *when* bật "Khác nhau theo người", *then* có bảng mỗi người một dòng, giá trị mặc định lấy theo chức danh, phòng ban.
- **AC-ONB-20.2** *When* sửa giá trị của một người, *then* chỉ người đó thay đổi; drawer người mới hiện cùng giá trị.
- **AC-ONB-20.3** *Given* chặng có bảng theo người, *when* tạo ticket, *then* ticket kèm bảng này (BR-ONB-18).

F-ONB-19 · UC-ONB-13 · P-ONB-03, D-ONB-02 · INVEST ✅

### US-ONB-27 · Giao việc trong checklist chuẩn bị
> Là **HR Onboarding**, tôi muốn giao từng việc chuẩn bị cho một người, một phòng ban hoặc người mới, để ai cũng biết việc của mình trước ngày đầu.

- **AC-ONB-27.1** *When* thêm việc, *then* bắt buộc chọn người thực hiện; mặc định là HR đang thao tác.
- **AC-ONB-27.2** *Given* một việc, *when* đổi người thực hiện trong drawer việc, *then* nhãn người thực hiện cập nhật và có thông báo "Đã giao … cho …".
- **AC-ONB-27.3** *When* checklist đang thu gọn, *then* vẫn thấy việc tiếp theo chưa xong, thanh tiến độ và số việc đã xong / tổng.

F-ONB-03 · UC-ONB-13 · P-ONB-03, D-ONB-01 · INVEST ✅

### US-ONB-34 · Đổi ngày đi làm của process
> Là **HR Onboarding**, tôi muốn đổi D0 của cả process, để mọi chặng và hạn tự dời mà không phải sửa từng chặng.

- **AC-ONB-34.1** *When* đổi D0 từ 01/12 sang 03/12, *then* mọi chặng chưa xong dời theo ngày làm việc; người phụ trách được báo (BR-ONB-03).
- **AC-ONB-34.2** *Given* người phụ trách bận ở lịch mới, *then* chặng hiện cảnh báo và gợi ý chỉ định lại.
- **AC-ONB-34.3** *Given* D0 mới không sau hôm nay, *then* từ chối thay đổi và giữ D0 cũ.

F-ONB-14, 17 · UC-ONB-11 · P-ONB-03 · INVEST ✅

## 2. Điều phối

### US-ONB-02 · Ticket back-office tự sinh
> Là **HR Onboarding**, tôi muốn hệ thống tự phát ticket cho back-office khi phát hành, để không phải nhắn từng bộ phận.

- **AC-ONB-02.1** *Given* chặng "Chuẩn bị thiết bị", "Hậu cần" chưa gửi ticket, *when* phát hành, *then* mỗi chặng thành một ticket tới đúng bộ phận, có họ tên, vị trí, D0, yêu cầu theo người, hạn.
- **AC-ONB-02.2** *Given* chặng đã có người nhận, *when* phát hành, *then* không tạo ticket trùng.

F-ONB-04 · UC-ONB-13 · P-ONB-03, P-ONB-09 · INVEST ⚠ phụ thuộc US-ONB-18

### US-ONB-03 · Ghi mã tài sản khi hoàn thành
> Là **nhân viên IT**, tôi muốn ghi mã tài sản khi bàn giao, để Sổ cấp phát đủ dữ liệu cho thu hồi khi nghỉ việc.

- **AC-ONB-03.1** *Given* ticket "Cấp laptop", *when* hoàn thành, *then* bắt buộc nhập mã tài sản; thiếu thì không hoàn thành được (BR-ONB-05).
- **AC-ONB-03.2** *Then* Sổ cấp phát của người mới có thêm dòng tài sản kèm người cấp, ngày cấp.

F-ONB-04 · UC-ONB-03 · P-ONB-10 · INVEST ✅

### US-ONB-15 · Nhắc và leo thang việc trễ
> Là **HR Onboarding**, tôi muốn việc trễ tự được nhắc và leo thang, để không phải theo dõi bằng tay.

- **AC-ONB-15.1** *Given* ticket quá hạn, *then* nhắc người giữ sau 24 giờ, báo trưởng bộ phận sau 48 giờ.
- **AC-ONB-15.2** *Given* còn dưới 2 ngày làm việc trước D0, *then* báo HR ngay (cấu hình, BR-ONB-07).

F-ONB-13 · UC-ONB-10 · P-ONB-01 · INVEST ✅

### US-ONB-16 · Huỷ khi người mới không nhận việc
> Là **HR Onboarding**, tôi muốn gỡ người không nhận việc khỏi process gọn gàng, để không còn ticket và quyền thừa.

- **AC-ONB-16.1** *When* xoá người khỏi process, *then* bắt buộc nhập lý do.
- **AC-ONB-16.2** *Given* đã cấp tài khoản và thẻ, *then* ticket đang mở của người đó đóng, mỗi thứ đã cấp có ticket thu hồi; hồ sơ chỉ "Đã huỷ" khi thu hồi xong (BR-ONB-12).

F-ONB-14 · UC-ONB-11 · D-ONB-02 · INVEST ✅

### US-ONB-21 · Chỉ định người cụ thể theo lịch rảnh
> Là **HR Onboarding**, tôi muốn tìm người hỗ trợ và thấy lịch rảnh trong khung giờ của chặng, để chọn đúng người ngay lần đầu.

- **AC-ONB-21.1** *Given* chặng "Ký hợp đồng" 13:30–14:30 D0, *when* chọn "Chọn người cụ thể" và tìm, *then* danh sách người hiện phòng ban, vai trò và Rảnh / Bận kèm lý do.
- **AC-ONB-21.2** *When* chọn người đang bận, *then* có hộp xác nhận nêu lịch bận; chỉ gửi khi HR xác nhận.
- **AC-ONB-21.3** *When* chọn người, *then* mở drawer tạo ticket (US-ONB-24) với người nhận điền sẵn.
- **AC-ONB-21.4** *Given* người nhận đã từ chối, *then* chặng hiện "Cần xử lý", lý do từ chối và nút "Chọn người khác".

F-ONB-18 · UC-ONB-14 · P-ONB-03, M-ONB-04, D-ONB-03 · INVEST ⚠ 8 SP, tách được (xem INVEST)

### US-ONB-22 · Người hỗ trợ chấp nhận hoặc từ chối
> Là **người hỗ trợ** (người dẫn buổi, C&B, IT), tôi muốn nhận ticket đủ thông tin và chấp nhận hoặc từ chối kèm lý do, để HR biết sớm khi tôi không làm được.

- **AC-ONB-22.1** *Given* ticket gửi tới tôi, *then* thấy chặng, thời gian, địa điểm, danh sách người mới, kết quả cần đạt, hạn chấp nhận.
- **AC-ONB-22.2** *When* từ chối, *then* bắt buộc nhập lý do; HR nhận thông báo ngay.
- **AC-ONB-22.3** *Given* quá hạn chấp nhận, *then* nhắc tôi, sau đó báo HR (BR-ONB-17).

F-ONB-18 · UC-ONB-14 · P-ONB-09, P-ONB-10 · INVEST ⚠ phụ thuộc màn ticket M3

### US-ONB-23 · Trưởng bộ phận nhận ticket phòng ban
> Là **trưởng bộ phận back-office**, tôi muốn nhận ticket gửi tới phòng và phân công người, để HR không cần biết ai trong phòng rảnh.

- **AC-ONB-23.1** *Given* ticket gửi phòng IT, *then* xuất hiện ở hàng đợi phòng IT trạng thái "Đã gửi, chờ phân công".
- **AC-ONB-23.2** *When* phân công người, *then* chặng phía HR chuyển "Đã phân công · tên người".

F-ONB-18 · UC-ONB-14 · P-ONB-09 · INVEST ✅

### US-ONB-24 · Tạo ticket tuỳ chỉnh
> Là **HR Onboarding**, tôi muốn tự soạn ticket theo mẫu hoặc nhờ AI tổng hợp, và chọn gửi kèm email, để nội dung đủ cho bên nhận mà vẫn do tôi quyết định.

- **AC-ONB-24.1** *When* bấm "Tạo ticket tới phòng ban" hoặc chọn người, *then* mở drawer: người nhận, hạn chấp nhận, cách gửi, tiêu đề, mô tả điền sẵn theo mẫu đoán từ chặng.
- **AC-ONB-24.2** *When* bấm "Nhờ AI tổng hợp", *then* mô tả gồm thông tin chặng, danh sách người mới, yêu cầu theo người, kết quả cần đạt, tài liệu; có nhãn "AI tổng hợp, kiểm tra trước khi gửi".
- **AC-ONB-24.3** *Given* chọn "Ticket và gửi email", *then* hiện người nhận (điền sẵn hộp thư phòng), CC, tiêu đề, nội dung (lấy từ mô tả hoặc AI viết).
- **AC-ONB-24.4** *Given* thiếu tiêu đề, mô tả, hoặc email không hợp lệ, *when* bấm tạo, *then* không tạo; ô lỗi nhận focus.
- **AC-ONB-24.5** *When* tạo xong, *then* chặng hiện mã ticket, cách gửi, người soạn và nút "Xem nội dung"; ticket và email vào "Đã export".
- **AC-ONB-24.6** Không có ticket, email nào tự gửi khi HR chưa bấm nút gửi (AI-1).

F-ONB-21 · UC-ONB-15 · D-ONB-03 · INVEST ⚠ 8 SP, tách: mẫu / AI / email

### US-ONB-25 · Đánh done kết quả cần đạt
> Là **bên được giao** (IT, Hành chính, quản lý…), tôi muốn đánh done từng kết quả của chặng, để HR biết việc đã xong mà không cần hỏi.

- **AC-ONB-25.1** *Given* kết quả "Tạo email, tài khoản HRM, VPN" giao cho IT, *when* IT đánh done, *then* ghi "Xong · người · IT · thời điểm".
- **AC-ONB-25.2** *When* HR đánh done thay, *then* ghi vai trò "HR".
- **AC-ONB-25.3** *When* HR bỏ done, *then* kết quả mở lại và có log.
- **AC-ONB-25.4** *When* đổi bên được giao, *then* nhãn cập nhật; nếu đổi giữa "Người mới" và bên khác thì trạng thái done bị xoá.
- **AC-ONB-25.5** Đầu chặng hiện "Kết quả x/y".

F-ONB-20 · UC-ONB-16 · P-ONB-03, P-ONB-10 · INVEST ✅

### US-ONB-26 · Người mới xác nhận phần của mình
> Là **người mới**, tôi muốn tự xác nhận các việc của mình (nhận máy, đăng nhập được, đọc sổ tay), để HR không phải hỏi lại.

- **AC-ONB-26.1** *Given* kết quả giao cho "Người mới" trong process 3 người, *then* theo dõi riêng từng người; kết quả xong khi đủ 3.
- **AC-ONB-26.2** *When* tôi xác nhận trên cổng, *then* phía HR hiện tên tôi đã xác nhận kèm thời điểm.
- **AC-ONB-26.3** *Given* kết quả giao cho bên khác, *when* tôi bấm "Đã nhận", *then* ghi nhận phía người mới; bên phụ trách vẫn phải done phần của họ (chờ Q-29).

F-ONB-20 · UC-ONB-16 · P-ONB-12 · INVEST ⚠ phụ thuộc cổng (US-ONB-05)

### US-ONB-29 · Phát hành process có kiểm tra
> Là **HR Onboarding**, tôi muốn hệ thống kiểm tra kế hoạch trước khi phát hành, để không gửi đi một kế hoạch thiếu.

- **AC-ONB-29.1** *Given* có người thiếu chức danh, chặng chưa có địa điểm, hoặc chặng bị từ chối, *when* bấm Phát hành, *then* hiện danh sách lỗi, không phát hành (BR-ONB-16).
- **AC-ONB-29.2** *Given* hợp lệ, *when* xác nhận, *then* gửi các ticket chưa gửi, mở cổng người mới, tạo hồ sơ từng người, process chuyển "Đang chạy".
- **AC-ONB-29.3** *Given* process đang chạy, *then* nút đổi thành "Cập nhật kế hoạch" và chỉ gửi phần thay đổi.

F-ONB-16 · UC-ONB-13 · P-ONB-03, M-ONB-03 · INVEST ✅

## 3. Hồ sơ, giấy tờ, thư

### US-ONB-07 · Điền sẵn từ OCR
> Là **HR Admin**, tôi muốn thông tin được điền sẵn từ giấy tờ và chỉ phải rà chỗ không chắc, để giảm nhập tay.

- **AC-ONB-07.1** *Given* hồ sơ đã nộp, *then* trường tin cậy cao đã điền; trường dưới ngưỡng để trống kèm gợi ý và ảnh vùng tương ứng (BR-DOC-02).
- **AC-ONB-07.2** Trường định danh luôn cần xác nhận, kể cả khi tin cậy cao (BR-DOC-03).

F-ONB-06 · UC-ONB-05 · P-ONB-06 · INVEST ⚠ phụ thuộc US-ONB-06, Q-06, Q-15

### US-ONB-08 · Cảnh báo bất nhất
> Là **HR Admin**, tôi muốn được cảnh báo khi giấy tờ không khớp nhau, để không chấp nhận hồ sơ sai.

- **AC-ONB-08.1** *Given* ngày sinh trên CCCD khác sơ yếu lý lịch, *then* có cờ "Bất nhất" chỉ rõ hai nguồn.
- **AC-ONB-08.2** Không chấp nhận hồ sơ khi cờ chưa xử lý; xử lý phải ghi cách giải quyết (BR-DOC-04).

F-ONB-06 · UC-ONB-05 · P-ONB-06 · INVEST ✅

### US-ONB-09 · Đối chiếu bản gốc
> Là **HR Admin**, tôi muốn ghi nhận đã đối chiếu bản gốc, để có bằng chứng và trả lại giấy tờ đúng quy định.

- **AC-ONB-09.1** *When* đánh dấu "Đã đối chiếu bản gốc", *then* lưu người, thời điểm.
- **AC-ONB-09.2** Giấy tờ thuộc loại không được giữ thì bắt buộc ghi "Đã trả bản gốc" (BR-DOC-06).

F-ONB-07 · UC-ONB-06 · P-ONB-06 · INVEST ✅

### US-ONB-10 · Thư soạn sẵn
> Là **HR Onboarding**, tôi muốn thư onboarding soạn sẵn, để chỉ cần kiểm tra rồi gửi.

- **AC-ONB-10.1** *Then* tên, vị trí, ngày giờ, địa điểm, người đón do hệ thống điền từ process.
- **AC-ONB-10.2** Phần AI chỉnh có nhãn "Gợi ý của AI"; thư chỉ đi khi HR bấm Gửi (BR-ONB-10).
- **AC-ONB-10.3** Thiếu địa điểm hoặc người đón thì không gửi được.

F-ONB-08 · UC-ONB-07 · P-ONB-04 · INVEST ✅

## 4. Trải nghiệm các bên

### US-ONB-04 · Biết mức sẵn sàng D-1
> Là **HR Onboarding**, tôi muốn biết trước D0 một ngày mỗi người đã sẵn sàng chưa, để kịp xử lý.

- **AC-ONB-04.1** *Given* D-1, *then* mỗi người hiện Sẵn sàng / Chưa sẵn sàng kèm việc bắt buộc chưa xong và người đang giữ (BR-ONB-06).
- **AC-ONB-04.2** Kết quả cần đạt của chặng trước D0 được tính vào điều kiện sẵn sàng.

F-ONB-13, 20 · UC-ONB-10 · P-ONB-01 · INVEST ⚠ phụ thuộc US-ONB-02, 25

### US-ONB-05 · Người mới biết thông tin ngày đầu
> Là **người mới**, tôi muốn biết trước ngày đầu cần đến đâu, lúc nào, gặp ai, mang gì, để không bỡ ngỡ.

- **AC-ONB-05.1** *Given* process đã phát hành, *then* cổng hiện giờ, địa điểm, người đón, chỗ gửi xe, bản cứng cần mang, lịch tuần đầu.
- **AC-ONB-05.2** Phần "Riêng cho bạn" chỉ hiện giá trị theo người của chính tôi.

F-ONB-05 · UC-ONB-07 · P-ONB-12, P-ONB-16 · INVEST ✅

### US-ONB-06 · Nộp bản mềm hồ sơ
> Là **người mới**, tôi muốn nộp bản mềm trước, để ngày đầu không mất thời gian.

- **AC-ONB-06.1** Phải đồng ý xử lý dữ liệu trước khi tải giấy tờ (BR-DOC-01).
- **AC-ONB-06.2** *When* tải ảnh CCCD, *then* nhận đúng loại, hiện thông tin trích xuất để xem và sửa; thấy giấy tờ còn thiếu.
- **AC-ONB-06.3** Ảnh mờ hoặc sai loại thì yêu cầu tải lại.

F-ONB-05, 06 · UC-ONB-04 · P-ONB-13 · INVEST ⚠ 8 SP; phụ thuộc Q-04, Q-15

### US-ONB-11 · Mẫu kế hoạch hội nhập
> Là **quản lý trực tiếp**, tôi muốn có mẫu kế hoạch hội nhập, để chuẩn bị nhanh cho người mới.

- **AC-ONB-11.1** *Then* mẫu gồm buổi giới thiệu, policy phòng ban, tài liệu, buddy, lộ trình 30-60-90; lưu trước D-1.
- **AC-ONB-11.2** Chưa lưu tới D-1 thì nhắc, sau đó báo trưởng phòng.

F-ONB-11 · UC-ONB-09 · P-ONB-19 · INVEST ✅

### US-ONB-12 · Người mới thấy lộ trình
> Là **người mới**, tôi muốn thấy lộ trình những ngày tới, để biết mình cần làm gì.

- **AC-ONB-12.1** *Given* quản lý đã lưu kế hoạch, *then* cổng hiện lịch tuần đầu, mục tiêu 30-60-90, buddy, tài liệu cần đọc.

F-ONB-11 · UC-ONB-09 · P-ONB-16 · INVEST ⚠ phụ thuộc US-ONB-11

### US-ONB-13 · Điểm danh định hướng, gán bài thu hoạch
> Là **HR / L&D**, tôi muốn điểm danh và gán bài thu hoạch, để biết ai đã tham gia.

- **AC-ONB-13.1** *Given* 8 người, *when* điểm danh 7, *then* 7 người nhận bài có hạn; người vắng được xếp buổi sau.

F-ONB-09, 10 · UC-ONB-08 · P-ONB-07 · INVEST ✅

### US-ONB-14 · Làm bài thu hoạch
> Là **người mới**, tôi muốn làm bài thu hoạch và biết kết quả, để hoàn thành hội nhập.

- **AC-ONB-14.1** *Given* ngưỡng 80%, *when* đạt 7/10, *then* báo chưa đạt, cho làm lại; đạt thì việc tự hoàn thành (BR-ONB-13).

F-ONB-10 · UC-ONB-08 · P-ONB-18 · INVEST ⚠ phụ thuộc LMS (Q-16)

### US-ONB-17 · Đọc và xác nhận policy
> Là **người mới**, tôi muốn đọc và xác nhận policy trên hệ thống, để có ghi nhận đã đọc.

- **AC-ONB-17.1** Chưa mở văn bản thì không bấm được "Đã đọc và hiểu"; bấm thì lưu thời điểm.

F-ONB-05 · UC-ONB-04 · P-ONB-15 · INVEST ✅

### US-ONB-31 · Trao đổi trên màn theo dõi chung
> Là **HR, người mới, back-office, quản lý**, tôi muốn cùng xem tiến độ và trao đổi ở một chỗ, để không phải hỏi qua nhiều kênh.

- **AC-ONB-31.1** *Then* màn hiện giai đoạn hiện tại, việc theo từng bên, thông tin chính được ghim.
- **AC-ONB-31.2** Người mới không thấy kênh nội bộ.
- **AC-ONB-31.3** HR ghim / bỏ ghim tin; tin ghim hiện ở đầu cho mọi bên có quyền.

F-ONB-24 · UC-ONB-18 · P-ONB-11 · INVEST ⚠ quyền ghi của back-office chưa chốt

### US-ONB-32 · Người mới hỏi đáp trên cổng
> Là **người mới**, tôi muốn hỏi nhanh về lịch, địa điểm, người liên hệ, để không phải nhắn HR.

- **AC-ONB-32.1** Câu trả lời lấy từ dữ liệu process của chính người hỏi, có nguồn; không trả lời được thì gợi ý người liên hệ.
- **AC-ONB-32.2** Không trả lời về lương, đánh giá, dữ liệu người khác.

F-ONB-25 · UC-ONB-18 · P-ONB-12 · INVEST ⚠ chờ Q-27 (trái BR-COM-04 nếu giữ quyết định cũ)

## 5. AI hỗ trợ

### US-ONB-19 · Nhập người mới từ nguồn
> Là **HR Onboarding**, tôi muốn thêm người mới từ eHiring, Excel hoặc quét CV, để không gõ tay.

- **AC-ONB-19.1** *When* chọn nguồn, *then* hiện bảng trích xuất; HR tích chọn rồi bấm "Thêm".
- **AC-ONB-19.2** Trường tin cậy thấp để trống, đánh dấu; CV lưu vào hồ sơ cá nhân, không vào thư viện chung.
- **AC-ONB-19.3** Người đã có trong process thì bỏ qua và báo.

F-ONB-23 · UC-ONB-17 · P-ONB-03, D-ONB-02 · INVEST ⚠ 8 SP, phụ thuộc Q-02

### US-ONB-30 · Trợ lý kiểm tra xung đột và đề xuất
> Là **HR Onboarding**, tôi muốn trợ lý chỉ ra xung đột lịch, chặng chưa có người và đề xuất sửa, để rà kế hoạch nhanh.

- **AC-ONB-30.1** *When* yêu cầu "kiểm tra xung đột", *then* liệt kê trùng giờ, chặng bị từ chối, chặng chưa gửi ticket; mỗi dòng mở được chặng.
- **AC-ONB-30.2** Đề xuất thay đổi (dời giờ, thêm chặng) chỉ áp dụng khi HR bấm "Áp dụng".

F-ONB-23 · UC-ONB-13 · P-ONB-03 · INVEST ⚠ chờ Q-27

### US-ONB-33 · Agent trong việc checklist
> Là **HR Onboarding**, tôi muốn gọi agent ngay trong một việc chuẩn bị, để soạn nháp, tóm tắt tài liệu hoặc tách việc nhỏ.

- **AC-ONB-33.1** *When* gõ `/` trong drawer việc, *then* hiện `/soan`, `/tomtat`, `/viecnho`, `/email`.
- **AC-ONB-33.2** `/tomtat` khi việc chưa có tài liệu thì báo cần đính kèm.
- **AC-ONB-33.3** Kết quả có nhãn AI và nút Áp dụng; `/viecnho` thêm việc con vào checklist, kế thừa người thực hiện.

F-ONB-26 · UC-ONB-13 · D-ONB-01 · INVEST ✅

## 6. Truy vết

### US-ONB-28 · Tài liệu đã export và người tạo
> Là **HR Onboarding**, tôi muốn xem mọi ticket, email, nội dung AI đã tạo trong process và ai tạo, để giải trình khi có phản ánh.

- **AC-ONB-28.1** Tab "Đã export" liệt kê loại, tên, người tạo (ghi rõ "AI soạn · HR gửi" khi có AI), thời điểm, chặng.
- **AC-ONB-28.2** Nội dung AI chỉ vào "Đã export" khi HR gửi hoặc bấm Áp dụng (BR-ONB-19).
- **AC-ONB-28.3** Bấm "Xem" mở nội dung chỉ đọc.

F-ONB-22 · UC-ONB-15 · P-ONB-03, M-ONB-05 · INVEST ✅
