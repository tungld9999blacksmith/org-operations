/** Dữ liệu mẫu cổng người nghỉ (P-OFB-06), khớp employee.html ver-2. Đồng hồ 18/11/2026. */
export type HoState = "draft" | "sent" | "accepted" | "returned" | "ask"
export type HoItem = { k: string; type: string; name: string; desc: string; links: string; recv: string; st: HoState; at?: string; reason?: string }
export type ClrRow = { dept: string; who: string; st: "debt" | "ok" | "wait"; txt: string; basis: string; at?: string }

export const LEAVER_CONTACTS: { k: string; ini: string; name: string; role: string; phone: string; mail: string; when: string }[] = [
 {k:'hr',ini:'MP',name:'Mai Phương',role:'HRBP',phone:'0912 345 678',mail:'phuong.mai@congty.vn',when:'Thủ tục nghỉ việc, lịch, exit interview, mọi việc chưa rõ hỏi ai'},
 {k:'ql',ini:'TB',name:'Trần Thị Bình',role:'Quản lý trực tiếp',phone:'0903 118 552',mail:'binh.tt@congty.vn',when:'Bàn giao, người nhận, giữ chuyển tiếp email'},
 {k:'nb',ini:'LC',name:'Lê Minh Châu',role:'Người nhận bàn giao chính',phone:'0936 220 417',mail:'chau.lm@congty.vn',when:'Câu hỏi về hạng mục đã bàn giao'},
 {k:'it',ini:'VH',name:'Vũ Thị Hằng',role:'IT · quản trị hệ thống',phone:'Máy lẻ 1900',mail:'it-helpdesk@congty.vn',when:'Trả máy, khoá tài khoản, chuyển quyền kho mã'},
 {k:'kt',ini:'ĐT',name:'Đỗ Thị Thanh',role:'Kế toán công nợ',phone:'0904 552 118',mail:'thanh.dt@congty.vn',when:'Tạm ứng, hoàn ứng, chứng từ'},
 {k:'cb',ini:'HL',name:'Hoàng Mỹ Linh',role:'C&B',phone:'0904 776 231',mail:'linh.hm@congty.vn',when:'Phép năm, quyết toán, BHXH, giấy tờ'},
 {k:'hc',ini:'NH',name:'Nguyễn Thị Hoa',role:'Hành chính',phone:'024 3888 0102',mail:'hanhchinh@congty.vn',when:'Thẻ, vé xe, đồng phục, tủ cá nhân'}]
export const HANDOVER_ITEMS = (): HoItem[] => [
 {k:'h1',type:'Dự án',name:'Cổng thanh toán v2 (payment-api)',desc:'Sprint 14, release 20/12. Còn 3 ticket mở: PAY-412, PAY-418, PAY-421.',links:'Jira PAY · Confluence "Payment v2 – kiến trúc"',recv:'Lê Minh Châu',st:'sent'},
 {k:'h2',type:'Dự án',name:'Đồng bộ dữ liệu khách hàng (CRM sync)',desc:'Bảo trì. Job chạy 02:00 hằng ngày; lỗi thường gặp và cách xử lý ở runbook.',links:'Runbook CRM-sync',recv:'Lê Minh Châu',st:'accepted',at:'17/11/2026 16:20'},
 {k:'h3',type:'Dự án',name:'Báo cáo nội bộ Q4',desc:'Xong 80%. Còn 2 dashboard doanh thu.',links:'Jira REP-77',recv:'Nguyễn Tuấn Anh',st:'returned',reason:'Tôi chưa có quyền vào kho dữ liệu doanh thu; cần IT cấp trước 10/12.'},
 {k:'h4',type:'Kho mã',name:'Kho mã payment-api (GitLab, maintainer)',desc:'Chuyển quyền maintainer cho người nhận. Bạn giữ quyền đến 17:30 ngày 15/12.',links:'gitlab/payment/payment-api',recv:'Lê Minh Châu',st:'draft'},
 {k:'h5',type:'Kho mã',name:'Kho mã crm-sync',desc:'',links:'gitlab/data/crm-sync',recv:'Lê Minh Châu',st:'draft'},
 {k:'h6',type:'Tài khoản dùng chung',name:'Tài khoản dịch vụ CI (ci-bot)',desc:'Giao qua kho mật khẩu, không ghi mật khẩu ở đây. Người nhận đổi mật khẩu sau ngày 15/12.',links:'Vault team-dev/ci-bot',recv:'Lê Minh Châu',st:'draft'},
 {k:'h7',type:'Đầu mối',name:'Đầu mối với đối tác VNPay',desc:'Anh Hoàng (VNPay). Họp hai tuần một lần, chiều thứ Năm.',links:'',recv:'',st:'draft'},
 {k:'h8',type:'Tài liệu',name:'Thư mục làm việc trên OneDrive',desc:'Chuyển sang thư mục chung của team trước 14/12.',links:'OneDrive/Duc/Work',recv:'Trần Thị Bình',st:'draft'}]
export const HANDOVER_SUGGEST: { type: string; name: string; desc: string; links: string; src: string }[] = [
 {type:'Dự án',name:'Ticket PAY-421 · Hoàn tiền một phần',desc:'Đang giao cho bạn, trạng thái In progress, hạn 18/12 (sau ngày cuối).',links:'Jira PAY-421',src:'Jira'},
 {type:'Đầu mối',name:'Kênh Teams "payment-oncall"',desc:'Bạn là chủ sở hữu duy nhất của kênh; cần chuyển chủ sở hữu.',links:'Teams · payment-oncall',src:'Microsoft Teams'},
 {type:'Đầu mối',name:'Lịch họp định kỳ "VNPay sync"',desc:'Bạn là người tổ chức; cuộc họp sẽ mất người tổ chức khi tài khoản bị khoá.',links:'Outlook · VNPay sync',src:'Outlook'}]
export const RECEIVERS = ['Lê Minh Châu','Nguyễn Tuấn Anh','Trần Thị Bình','Phạm Quang Huy']
export const ASSETS: { n: string; code: string; where: string; to: string }[] = [{n:'Laptop kỹ sư 32GB',code:'TS-0412',where:'Phòng IT, tầng 5 · 10:00 ngày 15/12',to:'IT · Đinh Công Sơn'},{n:'Màn hình 27"',code:'TS-0977',where:'Phòng IT, tầng 5 · 10:00 ngày 15/12',to:'IT · Đinh Công Sơn'},{n:'Thẻ nhân viên, thẻ ra vào',code:'NV-2019-0331',where:'Hành chính, tầng 1 · 11:00 ngày 15/12',to:'Hành chính'},{n:'Vé xe máy tháng',code:'29B1-123.45',where:'Hành chính, tầng 1 · 11:00 ngày 15/12',to:'Hành chính'},{n:'2 áo đồng phục, tủ số 14',code:'—',where:'Hành chính, tầng 1 · 11:00 ngày 15/12',to:'Hành chính'}]
export const ACCOUNTS: { n: string; what: string }[] = [{n:'Email công ty',what:'Khoá 17:30 ngày 15/12. Chuyển tiếp 30 ngày về hộp thư quản lý (quản lý đề nghị, có log).'},{n:'GitLab (maintainer payment-api, crm-sync)',what:'Chuyển quyền cho người nhận, khoá 17:30 ngày 15/12.'},{n:'Jira, Confluence',what:'Khoá 17:30 ngày 15/12. Ticket đang giao cho bạn cần chuyển trước.'},{n:'VPN',what:'Khoá 17:30 ngày 15/12.'},{n:'Tài khoản dịch vụ ci-bot',what:'IT phát hiện qua ticket cũ, chưa có trong Sổ cấp phát. Đổi mật khẩu sau bàn giao.'}]
export const PREP_ITEMS = (): { t: string; d: boolean }[] => [{t:'Sao lưu ảnh, tài liệu cá nhân ra thiết bị riêng',d:false},{t:'Chuyển tài liệu công việc lên thư mục chung',d:false},{t:'Đăng xuất tài khoản cá nhân trên máy công ty',d:false},{t:'Mang theo sạc, chuột, túi chống sốc',d:false}]
export const CLEARANCE = (): ClrRow[] => [
 {dept:'Kế toán',who:'Đỗ Thị Thanh',st:'debt',txt:'Còn tạm ứng công tác 3.000.000 đ',basis:'Phiếu tạm ứng TU-1123 ngày 02/10/2026',at:'16/11/2026 11:05'},
 {dept:'L&D',who:'Trần Quốc Việt',st:'ok',txt:'Không có cam kết đào tạo còn hiệu lực',basis:'',at:'16/11/2026 14:30'},
 {dept:'Hành chính',who:'Nguyễn Thị Hoa',st:'wait',txt:'Xác nhận khi thu hồi thẻ, vé xe, đồng phục ngày 15/12',basis:''},
 {dept:'IT',who:'Vũ Thị Hằng',st:'wait',txt:'Xác nhận khi nhận lại thiết bị và khoá tài khoản ngày 15/12',basis:''}]
/** [tên, ghi chú, tone, icon, nhãn] */
export const PAPERS: [string, string, string, string, string][] = [['Quyết định chấm dứt hợp đồng lao động','C&B soạn, phát hành 15/12/2026','pending','clock','Đang soạn'],['Biên bản bàn giao công việc','Lập từ danh mục bàn giao, ký 15/12/2026','pending','clock','Chờ ký 15/12'],['Biên bản hoàn trả tài sản','IT, Hành chính lập khi nhận lại','draft','dot','Chưa có'],['Xác nhận thời gian đóng BHXH, sổ BHXH','Trả trước 04/01/2027','draft','dot','Sau ngày cuối'],['Giấy tờ gốc công ty đang giữ','Công ty không giữ bản gốc giấy tờ của bạn','done','check','Không có']]
export const LAST_DAY: [string, string, string][] = [
  ["10:00", "Trả laptop, màn hình", "Phòng IT, tầng 5 · IT ghi tình trạng, cập nhật Sổ cấp phát"],
  ["11:00", "Trả thẻ, vé xe, đồng phục; dọn tủ số 14", "Hành chính, tầng 1"],
  ["15:00", "Ký biên bản bàn giao, nhận quyết định chấm dứt", "Phòng Nhân sự, tầng 4 · C&B Hoàng Mỹ Linh"],
  ["17:00", "Hạn chuyển tài liệu cá nhân", "Sau giờ này không còn truy cập máy công ty"],
  ["17:30", "Khoá email, GitLab, Jira, VPN", "Email chuyển tiếp 30 ngày về hộp thư quản lý"],
]
