/** Dữ liệu mẫu màn tiến độ chung offboarding (P-OFB-08), khớp tracker.html ver-2. */
import type { Participant, TrackMsg, TrackState, TrackTask } from "@/shared/journey-tracker/types"

export const OFB_PEOPLE: Record<string, Participant> = {hr:{name:'Mai Phương',role:'HRBP',ini:'MP'},nv:{name:'Lê Văn Đức',role:'Người nghỉ',ini:'LĐ'},nb:{name:'Lê Minh Châu',role:'Người nhận bàn giao',ini:'LC'},ql:{name:'Trần Thị Bình',role:'Quản lý trực tiếp',ini:'TB'},
 it:{name:'Vũ Thị Hằng',role:'IT',ini:'VH'},hc:{name:'Nguyễn Thị Hoa',role:'Hành chính',ini:'NH'},kt:{name:'Đỗ Thị Thanh',role:'Kế toán',ini:'ĐT'},cb:{name:'Hoàng Mỹ Linh',role:'C&B',ini:'HL'},ld:{name:'Trần Quốc Việt',role:'L&D',ini:'TV'},sys:{name:'Hệ thống',role:'',ini:''}}

type Row = [string, number, string, string, string, TrackState, number, string | null, 1?]
const ROWS: Row[] = [
 ['NV-01',0,'Gửi đơn nghỉ việc','nv','30/10','xong',0,'Gửi đơn nghỉ việc'],['QL-01',0,'Duyệt đơn, trao đổi giữ người','ql','04/11','xong',0,'Quản lý duyệt đơn'],['HR-01',0,'Chốt LWD 15/12, tạo hồ sơ offboarding','hr','05/11','xong',0,'Phòng Nhân sự chốt ngày làm việc cuối'],['HR-02',0,'Phát hành kế hoạch, gửi ticket','hr','05/11','xong',0,null],
 ['IT-00',1,'Rà quyền ngoài Sổ cấp phát (payment-api, ci-bot)','it','17/11','danglam',60,null],['QL-02',1,'Chỉ định người nhận bàn giao','ql','03/12','xong',0,'Quản lý chỉ định người nhận'],['NV-02',1,'Lập và gửi danh mục bàn giao','nv','03/12','danglam',40,'Lập và gửi danh mục bàn giao'],
 ['HR-03',1,'Thông báo nghỉ việc tới team và các bên','hr','01/12','chua',0,'Thông báo tới team'],['NB-02',1,'Buổi walkthrough Payment v2 (24/11 14:00)','nb','24/11','chua',0,'Buổi chuyển giao Payment v2'],['NB-01',1,'Nhận và xác nhận từng hạng mục','nb','11/12','danglam',17,'Người nhận xác nhận hạng mục'],
 ['IT-01',1,'Chuyển quyền GitLab, Vault cho người nhận','it','15/12','chua',0,null],['QL-03',1,'Xác nhận bàn giao hoàn tất','ql','14/12','chua',0,'Quản lý xác nhận bàn giao'],
 ['KT-01',2,'Xác nhận tạm ứng, công nợ','kt','10/12','cho',0,'Kế toán xác nhận công nợ',1],['NV-03',2,'Hoàn ứng hoặc nộp chứng từ tạm ứng','nv','10/12','chua',0,'Hoàn ứng, nộp chứng từ',1],['LD-01',2,'Xác nhận cam kết đào tạo','ld','10/12','xong',0,'L&D xác nhận cam kết đào tạo'],['HR-04',2,'Exit interview (11/12 14:00, không bắt buộc)','hr','11/12','chua',0,'Exit interview (không bắt buộc)',1],
 ['NV-04',3,'Chuyển tài liệu cá nhân, đăng xuất trước 17:00','nv','15/12','chua',0,'Chuyển tài liệu cá nhân trước 17:00'],['IT-02',3,'Nhận lại laptop, màn hình, ghi tình trạng (10:00)','it','15/12','chua',0,'Trả laptop, màn hình 10:00'],['HC-01',3,'Thu thẻ, vé xe, đồng phục, tủ (11:00)','hc','15/12','chua',0,'Trả thẻ, vé xe, đồng phục 11:00'],
 ['CB-01',3,'Ký biên bản, phát hành quyết định chấm dứt (15:00)','cb','15/12','chua',0,'Ký biên bản, nhận quyết định 15:00'],['IT-03',3,'Khoá email, tài khoản 17:30; bật chuyển tiếp 30 ngày','it','15/12','chua',0,'Tài khoản bị khoá lúc 17:30'],
 ['CB-02',4,'Gom đầu vào quyết toán, chốt BHXH','cb','22/12','chua',0,'C&B gom đầu vào quyết toán',1],['NV-05',4,'Xem bảng quyết toán, phản hồi nếu sai','nv','22/12','chua',0,'Xem bảng quyết toán',1],['CB-03',4,'Thanh toán, trả sổ BHXH và giấy tờ','cb','04/01/2027','chua',0,'Nhận thanh toán, sổ BHXH',1],
 ['HR-05',5,'Đóng hồ sơ (BR-OFB-15)','hr','04/01/2027','chua',0,'Hoàn tất offboarding']]
export const ofbTrackTasks = (): TrackTask[] => ROWS.map(([code, ph, name, own, due, st, pct, nv, priv]) => ({ code, ph, name, own, due, st, pct, nv, priv: !!priv, res: null }))

export const ofbTrackMessages = (): TrackMsg[] => [
 {ch:'chung',who:'nv',t:'16/11/2026 10:20',ph:3,task:'IT-03',q:true,txt:'Em xin giữ email chuyển tiếp một thời gian để nhận thư từ đối tác VNPay được không ạ?'},
 {ch:'chung',who:'ql',t:'16/11/2026 11:05',ph:3,task:'IT-03',txt:'Chị đã đề nghị chuyển tiếp 30 ngày về hộp thư của chị. IT bật lúc khoá tài khoản 17:30 ngày 15/12.'},
 {ch:'noibo',who:'kt',t:'16/11/2026 11:10',ph:2,task:'KT-01',priv:true,txt:'Đức còn tạm ứng công tác 3.000.000 đ (TU-1123). Đã ghi khoản tồn, chờ chứng từ.'},
 {ch:'chung',who:'sys',t:'17/11/2026 16:20',ph:1,task:'NB-01',txt:'Lê Minh Châu đã nhận hạng mục "Đồng bộ dữ liệu khách hàng (CRM sync)".'},
 {ch:'chung',who:'sys',t:'17/11/2026 16:45',ph:1,task:'NV-02',txt:'Nguyễn Tuấn Anh trả lại hạng mục "Báo cáo nội bộ Q4": chưa có quyền kho dữ liệu doanh thu.'},
 {ch:'noibo',who:'it',t:'17/11/2026 17:30',ph:1,task:'IT-00',txt:'Phát hiện quyền maintainer kho payment-api và tài khoản ci-bot chưa có trong Sổ cấp phát. Đã thêm vào danh sách thu hồi, đang rà tiếp.'},
 {ch:'chung',who:'nb',t:'17/11/2026 17:40',ph:1,task:'NB-02',txt:'Anh Đức ơi, buổi walkthrough chiều 24/11 anh cho em xin thêm sơ đồ luồng hoàn tiền nhé.'},
 {ch:'noibo',who:'sys',t:'18/11/2026 08:00',ph:1,task:'IT-00',txt:'IT-00 trễ hạn 1 ngày. Đã nhắc IT · Vũ Thị Hằng.'}]
