/** Dữ liệu mẫu màn theo dõi chung onboarding (P-ONB-11), khớp tracker.html ver-2. */
import type { Participant, TrackMsg, TrackState, TrackTask } from "@/shared/journey-tracker/types"

export const ONB_PEOPLE: Record<string, Participant> = {hr:{name:'Mai Phương',role:'HR Onboarding',ini:'MP'},ad:{name:'Đoàn Thu Hương',role:'HR Admin',ini:'ĐH'},cb:{name:'Lê Thanh Mai',role:'C&B',ini:'LM'},it:{name:'Phạm Minh Khoa',role:'IT',ini:'PK'},hc:{name:'Nguyễn Thị Hoa',role:'Hành chính',ini:'NH'},an:{name:'Lễ tân Toà A',role:'An ninh',ini:'LT'},ql:{name:'Lê Hồng Nhung',role:'Quản lý trực tiếp',ini:'LN'},bd:{name:'Đỗ Thanh Hà',role:'Buddy',ini:'TH'},nv:{name:'Phạm Thu Trang',role:'Nhân viên mới',ini:'PT'},ld:{name:'Trần Quốc Việt',role:'L&D',ini:'TV'},sys:{name:'Hệ thống',role:'',ini:''}}

type Row = [string, number, string, string, string, TrackState, string | null]
const ROWS: Row[] = [
 ['HR-01',0,'Tạo và chốt hồ sơ, phát 12 ticket','hr','06/11','xong','Phòng Nhân sự mở hồ sơ cho bạn'],['NV-00',0,'Nhận lời mời vào cổng nhân viên mới','nv','07/11','xong','Vào cổng nhân viên mới'],
 ['HR-02',1,'Gửi thư chào mừng và thông tin onboarding','hr','09/11','xong','Thư chào mừng'],['QL-01',1,'Chỉ định buddy','ql','11/11','xong','Chọn người kèm cặp (buddy)'],['QL-02',1,'Xác nhận thiết bị, phần mềm, quyền','ql','11/11','xong',null],
 ['NV-01',1,'Đồng ý xử lý dữ liệu cá nhân','nv','11/11','xong','Đồng ý xử lý dữ liệu cá nhân'],['NV-02',1,'Nộp bản mềm hồ sơ cá nhân','nv','13/11','xong','Nộp bản mềm hồ sơ'],['NV-03',1,'Khai liên hệ khẩn cấp, size đồng phục, biển số xe','nv','13/11','xong','Khai thông tin bổ sung'],
 ['HR-03',1,'Xác nhận lại ngày đi làm','hr','13/11','xong','Xác nhận ngày đi làm'],['AD-03',1,'Tạo hồ sơ nhân viên, cấp mã nhân viên','ad','13/11','xong',null],
 ['AD-01',1,'Rà kết quả OCR, xác nhận hồ sơ bản mềm','ad','16/11','cho','Phòng Nhân sự kiểm tra hồ sơ của bạn'],['CB-01',1,'Soạn hợp đồng thử việc','cb','16/11','xong','Hợp đồng thử việc'],
 ['IT-01',1,'Chuẩn bị laptop theo cấu hình vị trí','it','16/11','danglam','Máy tính làm việc'],['HC-01',1,'Bố trí chỗ ngồi','hc','16/11','xong','Chỗ ngồi'],
 ['IT-02',1,'Tạo tài khoản, email, nhóm quyền','it','17/11','danglam','Tài khoản và email công ty'],['HC-02',1,'Làm thẻ nhân viên, thẻ ra vào','hc','17/11','xong','Thẻ nhân viên'],['HC-04',1,'Đăng ký vé xe','hc','17/11','na','Vé gửi xe'],
 ['AN-01',1,'Đăng ký ra vào toà nhà, báo lễ tân','an','17/11','xong',null],['QL-03',1,'Lập kế hoạch hội nhập, lộ trình 30-60-90','ql','17/11','xong','Lộ trình những ngày đầu'],['HR-04',1,'Gửi thư nhắc ngày đầu','hr','17/11','chua','Thư nhắc ngày đầu'],['HR-05',1,'Thông báo nhân sự mới cho phòng ban','hr','17/11','xong',null],
 ['HR-06',2,'Đón, phát thẻ, hướng dẫn vị trí và chỗ gửi xe','hr','18/11','chua','Gặp HR ở sảnh, nhận thẻ'],['NV-04',2,'Mang bản cứng hồ sơ để đối chiếu','nv','18/11','chua','Mang bản gốc CCCD, bằng đại học'],['AD-02',2,'Đối chiếu bản cứng, trả bản gốc','ad','18/11','chua',null],
 ['NV-05',2,'Ký hợp đồng, cam kết bảo mật, nội quy','nv','18/11','chua','Ký hợp đồng và cam kết'],['IT-04',2,'Bàn giao thiết bị, hướng dẫn bảo mật','it','18/11','chua','Nhận máy, đổi mật khẩu lần đầu'],['HC-03',2,'Cấp đồng phục','hc','18/11','chua','Nhận đồng phục'],
 ['HR-09',2,'Dẫn về phòng ban, bàn giao cho quản lý','hr','18/11','chua','Về phòng, gặp quản lý'],['QL-04',2,'Giới thiệu nhân viên mới với team','ql','18/11','chua','Làm quen với team'],['CB-04',2,'Đưa vào kỳ công, kỳ lương','cb','18/11','chua',null],
 ['HR-07',3,'Buổi định hướng hội nhập','hr','20/11','chua','Buổi định hướng 09:00 18/11'],['QL-05',3,'Hướng dẫn policy và cách làm việc của phòng','ql','23/11','chua','Buổi hướng dẫn của phòng'],['NV-06',3,'Đọc và xác nhận policy, nội quy','nv','23/11','chua','Đọc và xác nhận 6 văn bản'],
 ['NV-09',3,'Hoàn thành bài thu hoạch định hướng','nv','25/11','chua','Làm bài thu hoạch'],['CB-02',3,'Thu mã số thuế, tài khoản lương','cb','25/11','chua','Bổ sung mã số thuế'],['QL-07',3,'Check-in 1-1 tuần đầu','ql','25/11','chua','Gặp riêng quản lý cuối tuần đầu'],
 ['BD-02',4,'Hỗ trợ hằng ngày, phản hồi cho quản lý','bd','18/12','chua','Buddy hỗ trợ hằng ngày'],['NV-11',4,'Bổ sung giấy khai sinh (bổ sung sau)','nv','18/12','chua','Bổ sung giấy khai sinh'],['QL-30',4,'Check-in D+30','ql','17/12','chua','Gặp quản lý mốc 30 ngày'],['QL-60',4,'Check-in D+60','ql','06/01/2027','chua','Gặp quản lý mốc 60 ngày'],
 ['HR-13',5,'Đóng hồ sơ, tạo nhắc đánh giá thử việc','hr','06/01/2027','chua','Hoàn tất onboarding']]
export const onbTrackTasks = (): TrackTask[] => ROWS.map(([code, ph, name, own, due, st, nv]) => ({ code, ph, name, own, due, st, nv }))

export const onbTrackMessages = (): TrackMsg[] => [
 {ch:'chung',who:'nv',t:'13/11/2026 21:20',ph:1,task:'NV-02',txt:'Em đã nộp hồ sơ trên cổng. Giấy khai sinh bản gốc em để ở quê, em bổ sung sau được không ạ?'},
 {ch:'chung',who:'hr',t:'14/11/2026 08:45',ph:1,task:'NV-02',txt:'Được em. Hạn bổ sung là 18/12/2026, hệ thống đã ghi "Bổ sung sau" cho giấy khai sinh.'},
 {ch:'noibo',who:'ql',t:'16/11/2026 09:30',ph:1,task:'QL-03',txt:'Kế hoạch hội nhập đã lưu. Buddy của Trang là Đỗ Thanh Hà.'},
 {ch:'noibo',who:'hc',t:'16/11/2026 10:12',ph:1,task:'HC-02',txt:'Thẻ nhân viên của Trang đã in. HR nhận ở quầy lễ tân sáng 18/11 giúp em.'},
 {ch:'noibo',who:'it',t:'16/11/2026 16:40',ph:1,task:'IT-01',txt:'Laptop cấu hình khối văn phòng đang chờ nhập kho, dự kiến 14:00 ngày 17/11. Tài khoản email sẽ xong trong hôm nay.'},
 {ch:'chung',who:'sys',t:'16/11/2026 15:10',ph:2,txt:'Phòng Nhân sự cập nhật Thông tin chính (phiên bản 2): đổi giờ có mặt sang 08:30.'},
 {ch:'noibo',who:'sys',t:'17/11/2026 08:00',ph:1,task:'IT-01',txt:'IT-01 trễ hạn 1 ngày. Đã nhắc IT · Phạm Minh Khoa.'},
 {ch:'noibo',who:'hr',t:'17/11/2026 08:20',ph:1,task:'IT-01',txt:'@Phạm Minh Khoa nếu 14:00 chưa có máy, em cấp máy dự phòng giúp chị để Trang có máy ngày đầu nhé.'},
 {ch:'chung',who:'nv',t:'17/11/2026 09:05',ph:2,task:'HR-06',q:true,txt:'Ngày mai em đi xe máy thì gửi xe ở đâu ạ? Em có cần mang laptop cá nhân không ạ?'}]
