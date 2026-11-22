/** Dữ liệu mẫu hộp ticket back-office (P-ONB-09), khớp prototype backoffice.html ver-2. */
export type BoState = "sent" | "pending" | "accepted" | "deptAssigned" | "declined" | "done"
export type BoOutcome = { txt: string; who: string; done: { by: string; t: string; res?: string } | null; asset?: boolean }
export type BoPerson = { name: string; title: string; dept: string; val: string }
export type BoTicket = {
  id: string
  dept: string
  proc: string
  step: string
  to: { mode: "dept" | "person" }
  assignee?: string
  st: BoState
  reason?: string
  when: string
  place: string
  from: string
  created: string
  acceptDue: Date
  due: Date
  varLabel: string
  people: BoPerson[]
  oc: BoOutcome[]
  desc: string
  log: [string, string, string][]
}
export type BoRole = { name: string; ini: string; title: string; dept: string; lead: boolean; members: string[] }

export const NEW_HIRE_WHO = "Người mới"
const NH = NEW_HIRE_WHO
const O = (txt: string, who: string, done?: { by: string; t: string } | null, extra?: { asset?: boolean }): BoOutcome => ({ txt, who, done: done || null, ...(extra || {}) })
const PP = (name: string, title: string, dept: string, val: string): BoPerson => ({ name, title, dept, val })
const DT = (d: number, m: number, h: number, mi: number) => new Date(2026, m - 1, d, h, mi)
const DOT = "Đợt 01/12/2026 · Khối Công nghệ"

export const BO_ROLES: Record<string, BoRole> = {it:{name:'Phạm Minh Khoa',ini:'PK',title:'Trưởng nhóm hỗ trợ IT',dept:'IT',lead:true,members:['Phạm Minh Khoa','Đinh Công Sơn','Vũ Thị Hằng']},
 hc:{name:'Nguyễn Thị Hoa',ini:'NH',title:'Hành chính · phụ trách nhóm',dept:'Hành chính',lead:true,members:['Nguyễn Thị Hoa','Lương Văn Tú']},
 cb:{name:'Lê Thanh Mai',ini:'LM',title:'C&B',dept:'C&B',lead:false,members:['Lê Thanh Mai']},
 ld:{name:'Trần Quốc Việt',ini:'TV',title:'Chuyên viên đào tạo · L&D',dept:'L&D',lead:false,members:['Trần Quốc Việt']}}

export const BO_TICKETS = (): BoTicket[] => [
 {id:'TK-4102',dept:'IT',proc:DOT,step:'Nhận thiết bị, đổi mật khẩu lần đầu',to:{mode:'dept'},st:'sent',when:'11:00–11:30 · Thứ Ba 01/12/2026',place:'Phòng IT, tầng 5 Toà A',from:'Mai Phương (HR)',created:'17/11/2026 10:05',acceptDue:DT(18,11,17,0),due:DT(1,12,11,30),
  varLabel:'Thiết bị theo người',people:[PP('Nguyễn Hoàng Nam','Kỹ sư phần mềm','Phát triển phần mềm','Laptop kỹ sư 32GB, màn hình 27"'),PP('Hồ Ngọc Ánh','Kỹ sư kiểm thử','Kiểm thử','Laptop 16GB, điện thoại Android thử nghiệm'),PP('Bùi Đức Mạnh','Kỹ sư DevOps','Hạ tầng','Laptop kỹ sư 32GB, YubiKey')],
  oc:[O('Bàn giao máy tính, ký biên bản bàn giao','IT',null,{asset:true}),O('Nhận máy, đăng nhập được',NH),O('Bật xác thực hai lớp',NH)],
  desc:'Onboarding đợt 01/12/2026 · 3 người mới\nChặng: Nhận thiết bị, đổi mật khẩu lần đầu\nThời gian: 11:00–11:30 ngày 01/12/2026\nĐịa điểm: Phòng IT, tầng 5 Toà A\n\nĐề nghị bàn giao thiết bị theo cấu hình từng người (bảng bên dưới), hướng dẫn đổi mật khẩu lần đầu và bật xác thực hai lớp.\n\nVui lòng chấp nhận hoặc phân công trước 17:00 18/11/2026.',log:[['Mai Phương','tạo ticket gửi phòng IT','17/11/2026 10:05']]},
 {id:'TK-3988',dept:'IT',proc:'Onboarding Phạm Thu Trang',step:'Chuẩn bị laptop theo cấu hình vị trí',to:{mode:'person'},assignee:'Phạm Minh Khoa',st:'accepted',when:'Hạn 17:00 · Thứ Hai 16/11/2026',place:'Phòng IT, tầng 5 Toà A',from:'Mai Phương (HR)',created:'06/11/2026 09:12',acceptDue:DT(7,11,17,0),due:DT(16,11,17,0),
  varLabel:'Thiết bị theo người',people:[PP('Phạm Thu Trang','Chuyên viên tuyển dụng','Nhân sự','Laptop văn phòng 16GB')],
  oc:[O('Chuẩn bị máy theo cấu hình vị trí','IT',null,{asset:true}),O('Cài phần mềm khối văn phòng','IT',{by:'Phạm Minh Khoa',t:'15/11/2026 14:20'})],
  desc:'Chuẩn bị laptop văn phòng 16GB cho Phạm Thu Trang, ngày đi làm 18/11/2026. Bàn giao 11:00 ngày 18/11 tại Phòng IT.',log:[['Mai Phương','tạo ticket gửi Phạm Minh Khoa','06/11/2026 09:12'],['Phạm Minh Khoa','chấp nhận','06/11/2026 10:30'],['Phạm Minh Khoa','cập nhật: laptop đang chờ nhập kho, dự kiến 14:00 17/11','16/11/2026 16:40']]},
 {id:'TK-3989',dept:'IT',proc:'Onboarding Phạm Thu Trang',step:'Tạo tài khoản, email, nhóm quyền',to:{mode:'person'},assignee:'Phạm Minh Khoa',st:'accepted',when:'Hạn 17:00 · Thứ Ba 17/11/2026',place:'Hệ thống IT',from:'Mai Phương (HR)',created:'06/11/2026 09:12',acceptDue:DT(7,11,17,0),due:DT(17,11,17,0),
  varLabel:'Nhóm quyền theo vị trí',people:[PP('Phạm Thu Trang','Chuyên viên tuyển dụng','Nhân sự','Email, HRM (tuyển dụng), Office 365')],
  oc:[O('Tạo email công ty','IT',{by:'Phạm Minh Khoa',t:'16/11/2026 10:05'}),O('Tạo tài khoản HRM, VPN','IT'),O('Gán nhóm quyền theo vị trí','IT')],
  desc:'Tạo email, tài khoản HRM, VPN và nhóm quyền theo vị trí "Chuyên viên tuyển dụng". Quyền ngoài nhóm cần quản lý đề nghị.',log:[['Phạm Minh Khoa','chấp nhận','06/11/2026 10:31']]},
 {id:'TK-3990',dept:'IT',proc:'Onboarding Phạm Thu Trang',step:'Bàn giao thiết bị, hướng dẫn bảo mật',to:{mode:'dept'},assignee:'Đinh Công Sơn',st:'deptAssigned',when:'11:00–11:30 · Thứ Tư 18/11/2026',place:'Phòng IT, tầng 5 Toà A',from:'Mai Phương (HR)',created:'06/11/2026 09:12',acceptDue:DT(7,11,17,0),due:DT(18,11,11,30),
  varLabel:'Thiết bị theo người',people:[PP('Phạm Thu Trang','Chuyên viên tuyển dụng','Nhân sự','Laptop văn phòng 16GB')],
  oc:[O('Bàn giao máy, ký biên bản','IT',null,{asset:true}),O('Nhận máy, đổi mật khẩu lần đầu',NH)],desc:'Bàn giao laptop ngày đầu, hướng dẫn chính sách bảo mật.',log:[['Phạm Minh Khoa','phân công Đinh Công Sơn','06/11/2026 11:00']]},
 {id:'TK-3995',dept:'Hành chính',proc:'Onboarding Phạm Thu Trang',step:'Cấp đồng phục',to:{mode:'person'},assignee:'Nguyễn Thị Hoa',st:'accepted',when:'Hạn 11:00 · Thứ Tư 18/11/2026',place:'Hành chính, tầng 1 Toà A',from:'Mai Phương (HR)',created:'06/11/2026 09:12',acceptDue:DT(7,11,17,0),due:DT(18,11,11,0),
  varLabel:'Size đồng phục',people:[PP('Phạm Thu Trang','Chuyên viên tuyển dụng','Nhân sự','Áo size M · 2 chiếc')],oc:[O('Chuẩn bị đồng phục đúng size','Hành chính'),O('Nhận đồng phục',NH)],desc:'Cấp 2 áo đồng phục size M ngày đầu.',log:[['Nguyễn Thị Hoa','chấp nhận','06/11/2026 14:00']]},
 {id:'TK-3996',dept:'Hành chính',proc:'Onboarding Phạm Thu Trang',step:'Làm thẻ nhân viên, thẻ ra vào',to:{mode:'person'},assignee:'Nguyễn Thị Hoa',st:'done',when:'Hạn 17:00 · Thứ Ba 17/11/2026',place:'Hành chính, tầng 1 Toà A',from:'Mai Phương (HR)',created:'06/11/2026 09:12',acceptDue:DT(7,11,17,0),due:DT(17,11,17,0),
  varLabel:'',people:[PP('Phạm Thu Trang','Chuyên viên tuyển dụng','Nhân sự','')],oc:[O('In thẻ nhân viên, kích hoạt thẻ ra vào','Hành chính',{by:'Nguyễn Thị Hoa',t:'16/11/2026 10:12'})],desc:'Làm thẻ nhân viên, thẻ ra vào toà A.',log:[['Nguyễn Thị Hoa','hoàn thành · mã thẻ NV-2026-1118','16/11/2026 10:12']]},
 {id:'TK-3971',dept:'Hành chính',proc:'Onboarding Đặng Quốc Huy',step:'Chuẩn bị hậu cần: thẻ, vé xe, đồng phục, chỗ ngồi',to:{mode:'dept'},assignee:'Lương Văn Tú',st:'deptAssigned',when:'Hạn 17:00 · Thứ Hai 16/11/2026',place:'Hành chính, tầng 1 Toà A',from:'Mai Phương (HR)',created:'05/11/2026 15:00',acceptDue:DT(6,11,17,0),due:DT(16,11,17,0),
  varLabel:'Hậu cần theo người',people:[PP('Đặng Quốc Huy','Kế toán thuế','Kế toán','Ô tô 30H-555.12 · áo size L · bàn số 12 tầng 4')],oc:[O('In thẻ nhân viên','Hành chính'),O('Đăng ký vé xe tháng','Hành chính',{by:'Lương Văn Tú',t:'13/11/2026 09:00'}),O('Chuẩn bị đồng phục đúng size','Hành chính',{by:'Lương Văn Tú',t:'13/11/2026 09:10'}),O('Xếp chỗ ngồi','Hành chính',{by:'Lương Văn Tú',t:'12/11/2026 16:00'})],desc:'Chuẩn bị hậu cần cho Đặng Quốc Huy, ngày đi làm 18/11/2026.',log:[['Nguyễn Thị Hoa','phân công Lương Văn Tú','05/11/2026 16:00']]},
 {id:'TK-4097',dept:'C&B',proc:DOT,step:'Ký hợp đồng thử việc, cam kết bảo mật',to:{mode:'person'},assignee:'Lê Thanh Mai',st:'declined',reason:'Nghỉ phép ngày 01/12/2026',when:'13:30–14:00 · Thứ Ba 01/12/2026',place:'Phòng Nhân sự, tầng 4 Toà A',from:'Mai Phương (HR)',created:'16/11/2026 09:30',acceptDue:DT(17,11,17,0),due:DT(1,12,14,0),
  varLabel:'',people:[PP('Nguyễn Hoàng Nam','Kỹ sư phần mềm','Phát triển phần mềm',''),PP('Hồ Ngọc Ánh','Kỹ sư kiểm thử','Kiểm thử',''),PP('Bùi Đức Mạnh','Kỹ sư DevOps','Hạ tầng','')],oc:[O('Ký hợp đồng thử việc','C&B'),O('Ký cam kết bảo mật',NH)],desc:'Ký hợp đồng thử việc, cam kết bảo mật cho 3 người mới đợt 01/12.',log:[['Lê Thanh Mai','từ chối: nghỉ phép ngày 01/12/2026','16/11/2026 11:00']]},
 {id:'TK-4111',dept:'C&B',proc:'Onboarding Đặng Quốc Huy',step:'Ký hợp đồng thử việc',to:{mode:'person'},st:'pending',when:'13:30–14:00 · Thứ Tư 18/11/2026',place:'Phòng Nhân sự, tầng 4 Toà A',from:'Mai Phương (HR)',created:'17/11/2026 09:40',acceptDue:DT(17,11,17,0),due:DT(18,11,14,0),
  varLabel:'',people:[PP('Đặng Quốc Huy','Kế toán thuế','Kế toán','')],oc:[O('Ký hợp đồng thử việc','C&B'),O('Đưa vào kỳ công, kỳ lương','C&B')],desc:'Hoàng Mỹ Linh bận đột xuất. Nhờ chị ký hợp đồng thử việc với Đặng Quốc Huy lúc 13:30 ngày 18/11.',log:[['Mai Phương','tạo ticket gửi Lê Thanh Mai','17/11/2026 09:40']]},
 {id:'TK-3992',dept:'C&B',proc:'Onboarding Phạm Thu Trang',step:'Ký hợp đồng thử việc, cam kết bảo mật',to:{mode:'person'},assignee:'Lê Thanh Mai',st:'accepted',when:'13:30–14:00 · Thứ Tư 18/11/2026',place:'Phòng Nhân sự, tầng 4 Toà A',from:'Mai Phương (HR)',created:'06/11/2026 09:12',acceptDue:DT(7,11,17,0),due:DT(18,11,14,0),
  varLabel:'',people:[PP('Phạm Thu Trang','Chuyên viên tuyển dụng','Nhân sự','')],oc:[O('Soạn hợp đồng thử việc','C&B',{by:'Lê Thanh Mai',t:'14/11/2026 15:00'}),O('Ký hợp đồng với người mới','C&B'),O('Ký cam kết bảo mật',NH)],desc:'Ký hợp đồng thử việc và cam kết bảo mật ngày đầu.',log:[['Lê Thanh Mai','chấp nhận','06/11/2026 13:00']]},
 {id:'TK-4093',dept:'L&D',proc:DOT,step:'Định hướng hội nhập',to:{mode:'person'},st:'pending',when:'09:00–11:00 · Thứ Ba 01/12/2026',place:'Phòng Sen, tầng 3 Toà A',from:'Mai Phương (HR)',created:'16/11/2026 10:05',acceptDue:DT(18,11,17,0),due:DT(1,12,11,0),
  varLabel:'',people:[PP('Nguyễn Hoàng Nam','Kỹ sư phần mềm','Phát triển phần mềm',''),PP('Hồ Ngọc Ánh','Kỹ sư kiểm thử','Kiểm thử',''),PP('Bùi Đức Mạnh','Kỹ sư DevOps','Hạ tầng','')],oc:[O('Tổ chức buổi định hướng','L&D'),O('Tham gia đủ buổi định hướng',NH)],
  desc:'Onboarding đợt 01/12/2026 · 3 người mới\nChặng: Định hướng hội nhập\nThời gian: 09:00–11:00 ngày 01/12/2026\nĐịa điểm: Phòng Sen, tầng 3 Toà A\n\nĐề nghị phụ trách "Định hướng hội nhập"; chuẩn bị nội dung và phòng trước giờ bắt đầu. Slide 2025 còn sơ đồ tổ chức cũ, cần cập nhật.\n\nVui lòng chấp nhận hoặc từ chối trước 17:00 18/11/2026.',log:[['Mai Phương','tạo ticket gửi Trần Quốc Việt','16/11/2026 10:05']]},
 {id:'TK-3984',dept:'L&D',proc:'Onboarding Phạm Thu Trang',step:'Buổi định hướng hội nhập',to:{mode:'person'},assignee:'Trần Quốc Việt',st:'accepted',when:'09:00–11:00 · Thứ Tư 18/11/2026',place:'Phòng Sen, tầng 3 Toà A',from:'Mai Phương (HR)',created:'06/11/2026 09:12',acceptDue:DT(7,11,17,0),due:DT(18,11,11,0),
  varLabel:'',people:[PP('Phạm Thu Trang','Chuyên viên tuyển dụng','Nhân sự',''),PP('Đặng Quốc Huy','Kế toán thuế','Kế toán','')],oc:[O('Tổ chức buổi định hướng','L&D'),O('Điểm danh, gán bài thu hoạch','L&D'),O('Tham gia đủ buổi',NH)],desc:'Buổi định hướng ngày 18/11 cho 2 người mới.',log:[['Trần Quốc Việt','chấp nhận','06/11/2026 15:20']]}]
