/** Sample data for the back-office ticket inbox (P-ONB-09), matching the backoffice.html ver-2 prototype. */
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

export const NEW_HIRE_WHO = "New hire"
const NH = NEW_HIRE_WHO
const O = (txt: string, who: string, done?: { by: string; t: string } | null, extra?: { asset?: boolean }): BoOutcome => ({ txt, who, done: done || null, ...(extra || {}) })
const PP = (name: string, title: string, dept: string, val: string): BoPerson => ({ name, title, dept, val })
const DT = (d: number, m: number, h: number, mi: number) => new Date(2026, m - 1, d, h, mi)
const DOT = "Batch 01/12/2026 · Technology Division"

export const BO_ROLES: Record<string, BoRole> = {it:{name:'Phạm Minh Khoa',ini:'PK',title:'IT Support Lead',dept:'IT',lead:true,members:['Phạm Minh Khoa','Đinh Công Sơn','Vũ Thị Hằng']},
 hc:{name:'Nguyễn Thị Hoa',ini:'NH',title:'Administration · team lead',dept:'Administration',lead:true,members:['Nguyễn Thị Hoa','Lương Văn Tú']},
 cb:{name:'Lê Thanh Mai',ini:'LM',title:'C&B',dept:'C&B',lead:false,members:['Lê Thanh Mai']},
 ld:{name:'Trần Quốc Việt',ini:'TV',title:'Training Specialist · L&D',dept:'L&D',lead:false,members:['Trần Quốc Việt']}}

export const BO_TICKETS = (): BoTicket[] => [
 {id:'TK-4102',dept:'IT',proc:DOT,step:'Receive devices, change the first-time password',to:{mode:'dept'},st:'sent',when:'11:00–11:30 · Tuesday 01/12/2026',place:'IT Department, floor 5, Building A',from:'Mai Phương (HR)',created:'17/11/2026 10:05',acceptDue:DT(18,11,17,0),due:DT(1,12,11,30),
  varLabel:'Devices per person',people:[PP('Nguyễn Hoàng Nam','Software Engineer','Software Development','Engineering laptop 32GB, monitor 27"'),PP('Hồ Ngọc Ánh','Test Engineer','Quality Assurance','Laptop 16GB, Android test phone'),PP('Bùi Đức Mạnh','DevOps Engineer','Infrastructure','Engineering laptop 32GB, YubiKey')],
  oc:[O('Hand over laptops, sign the handover minutes','IT',null,{asset:true}),O('Receive the laptop and sign in successfully',NH),O('Turn on two-factor authentication',NH)],
  desc:'Onboarding batch 01/12/2026 · 3 new hires\nStep: Receive devices, change the first-time password\nTime: 11:00–11:30 on 01/12/2026\nLocation: IT Department, floor 5, Building A\n\nPlease hand over devices with each person’s configuration (table below), and help them change the first-time password and turn on two-factor authentication.\n\nPlease accept or assign before 17:00 18/11/2026.',log:[['Mai Phương','created a ticket for the IT department','17/11/2026 10:05']]},
 {id:'TK-3988',dept:'IT',proc:'Onboarding Phạm Thu Trang',step:'Prepare a laptop with the position’s configuration',to:{mode:'person'},assignee:'Phạm Minh Khoa',st:'accepted',when:'Due 17:00 · Monday 16/11/2026',place:'IT Department, floor 5, Building A',from:'Mai Phương (HR)',created:'06/11/2026 09:12',acceptDue:DT(7,11,17,0),due:DT(16,11,17,0),
  varLabel:'Devices per person',people:[PP('Phạm Thu Trang','Recruitment Specialist','Human Resources','Office laptop 16GB')],
  oc:[O('Prepare the laptop with the position’s configuration','IT',null,{asset:true}),O('Install office software','IT',{by:'Phạm Minh Khoa',t:'15/11/2026 14:20'})],
  desc:'Prepare an office laptop 16GB for Phạm Thu Trang, start date 18/11/2026. Hand over at 11:00 on 18/11 in the IT Department.',log:[['Mai Phương','created a ticket for Phạm Minh Khoa','06/11/2026 09:12'],['Phạm Minh Khoa','to accept','06/11/2026 10:30'],['Phạm Minh Khoa','updated: laptop waiting for warehouse receipt, expected 14:00 17/11','16/11/2026 16:40']]},
 {id:'TK-3989',dept:'IT',proc:'Onboarding Phạm Thu Trang',step:'Create accounts, email, permission groups',to:{mode:'person'},assignee:'Phạm Minh Khoa',st:'accepted',when:'Due 17:00 · Tuesday 17/11/2026',place:'IT systems',from:'Mai Phương (HR)',created:'06/11/2026 09:12',acceptDue:DT(7,11,17,0),due:DT(17,11,17,0),
  varLabel:'Permission group by position',people:[PP('Phạm Thu Trang','Recruitment Specialist','Human Resources','Email, HRM (recruitment), Office 365')],
  oc:[O('Create company email','IT',{by:'Phạm Minh Khoa',t:'16/11/2026 10:05'}),O('Create HRM account, VPN','IT'),O('Assign the permission group by position','IT')],
  desc:'Create email, HRM account, VPN and the permission group by position "Recruitment Specialist". Permissions outside the group must be requested by the manager.',log:[['Phạm Minh Khoa','to accept','06/11/2026 10:31']]},
 {id:'TK-3990',dept:'IT',proc:'Onboarding Phạm Thu Trang',step:'Hand over devices, explain security rules',to:{mode:'dept'},assignee:'Đinh Công Sơn',st:'deptAssigned',when:'11:00–11:30 · Wednesday 18/11/2026',place:'IT Department, floor 5, Building A',from:'Mai Phương (HR)',created:'06/11/2026 09:12',acceptDue:DT(7,11,17,0),due:DT(18,11,11,30),
  varLabel:'Devices per person',people:[PP('Phạm Thu Trang','Recruitment Specialist','Human Resources','Office laptop 16GB')],
  oc:[O('Hand over the laptop, sign the minutes','IT',null,{asset:true}),O('Receive the laptop, change the first-time password',NH)],desc:'Hand over the laptop on day one and explain the security policy.',log:[['Phạm Minh Khoa','assigned Đinh Công Sơn','06/11/2026 11:00']]},
 {id:'TK-3995',dept:'Administration',proc:'Onboarding Phạm Thu Trang',step:'Issue the uniform',to:{mode:'person'},assignee:'Nguyễn Thị Hoa',st:'accepted',when:'Due 11:00 · Wednesday 18/11/2026',place:'Administration, floor 1, Building A',from:'Mai Phương (HR)',created:'06/11/2026 09:12',acceptDue:DT(7,11,17,0),due:DT(18,11,11,0),
  varLabel:'Uniform size',people:[PP('Phạm Thu Trang','Recruitment Specialist','Human Resources','Shirt size M · 2 pieces')],oc:[O('Prepare uniforms in the right sizes','Administration'),O('Receive the uniform',NH)],desc:'Issue 2 uniform shirts in size M on day one.',log:[['Nguyễn Thị Hoa','to accept','06/11/2026 14:00']]},
 {id:'TK-3996',dept:'Administration',proc:'Onboarding Phạm Thu Trang',step:'Make the employee badge and access card',to:{mode:'person'},assignee:'Nguyễn Thị Hoa',st:'done',when:'Due 17:00 · Tuesday 17/11/2026',place:'Administration, floor 1, Building A',from:'Mai Phương (HR)',created:'06/11/2026 09:12',acceptDue:DT(7,11,17,0),due:DT(17,11,17,0),
  varLabel:'',people:[PP('Phạm Thu Trang','Recruitment Specialist','Human Resources','')],oc:[O('Print the employee badge, activate the access card','Administration',{by:'Nguyễn Thị Hoa',t:'16/11/2026 10:12'})],desc:'Make the employee badge and Building A access card.',log:[['Nguyễn Thị Hoa','completed · badge code NV-2026-1118','16/11/2026 10:12']]},
 {id:'TK-3971',dept:'Administration',proc:'Onboarding Đặng Quốc Huy',step:'Prepare logistics: badge, parking pass, uniform, seat',to:{mode:'dept'},assignee:'Lương Văn Tú',st:'deptAssigned',when:'Due 17:00 · Monday 16/11/2026',place:'Administration, floor 1, Building A',from:'Mai Phương (HR)',created:'05/11/2026 15:00',acceptDue:DT(6,11,17,0),due:DT(16,11,17,0),
  varLabel:'Logistics per person',people:[PP('Đặng Quốc Huy','Tax Accountant','Accounting','Car 30H-555.12 · shirt size L · desk no. 12, floor 4')],oc:[O('Print employee badges','Administration'),O('Register monthly parking passes','Administration',{by:'Lương Văn Tú',t:'13/11/2026 09:00'}),O('Prepare uniforms in the right sizes','Administration',{by:'Lương Văn Tú',t:'13/11/2026 09:10'}),O('Arrange seats','Administration',{by:'Lương Văn Tú',t:'12/11/2026 16:00'})],desc:'Prepare logistics for Đặng Quốc Huy, start date 18/11/2026.',log:[['Nguyễn Thị Hoa','assigned Lương Văn Tú','05/11/2026 16:00']]},
 {id:'TK-4097',dept:'C&B',proc:DOT,step:'Sign the probation contract and confidentiality agreement',to:{mode:'person'},assignee:'Lê Thanh Mai',st:'declined',reason:'On leave on 01/12/2026',when:'13:30–14:00 · Tuesday 01/12/2026',place:'Human Resources, floor 4, Building A',from:'Mai Phương (HR)',created:'16/11/2026 09:30',acceptDue:DT(17,11,17,0),due:DT(1,12,14,0),
  varLabel:'',people:[PP('Nguyễn Hoàng Nam','Software Engineer','Software Development',''),PP('Hồ Ngọc Ánh','Test Engineer','Quality Assurance',''),PP('Bùi Đức Mạnh','DevOps Engineer','Infrastructure','')],oc:[O('Sign probation contract','C&B'),O('Sign the confidentiality agreement',NH)],desc:'Sign probation contracts and confidentiality agreements for the 3 new hires in batch 01/12.',log:[['Lê Thanh Mai','declined: on leave on 01/12/2026','16/11/2026 11:00']]},
 {id:'TK-4111',dept:'C&B',proc:'Onboarding Đặng Quốc Huy',step:'Sign probation contract',to:{mode:'person'},st:'pending',when:'13:30–14:00 · Wednesday 18/11/2026',place:'Human Resources, floor 4, Building A',from:'Mai Phương (HR)',created:'17/11/2026 09:40',acceptDue:DT(17,11,17,0),due:DT(18,11,14,0),
  varLabel:'',people:[PP('Đặng Quốc Huy','Tax Accountant','Accounting','')],oc:[O('Sign probation contract','C&B'),O('Add to the attendance and payroll periods','C&B')],desc:'Hoàng Mỹ Linh is unexpectedly busy. Please sign the probation contract with Đặng Quốc Huy at 13:30 on 18/11.',log:[['Mai Phương','created a ticket for Lê Thanh Mai','17/11/2026 09:40']]},
 {id:'TK-3992',dept:'C&B',proc:'Onboarding Phạm Thu Trang',step:'Sign the probation contract and confidentiality agreement',to:{mode:'person'},assignee:'Lê Thanh Mai',st:'accepted',when:'13:30–14:00 · Wednesday 18/11/2026',place:'Human Resources, floor 4, Building A',from:'Mai Phương (HR)',created:'06/11/2026 09:12',acceptDue:DT(7,11,17,0),due:DT(18,11,14,0),
  varLabel:'',people:[PP('Phạm Thu Trang','Recruitment Specialist','Human Resources','')],oc:[O('Draft the probation contract','C&B',{by:'Lê Thanh Mai',t:'14/11/2026 15:00'}),O('Sign the contract with the new hire','C&B'),O('Sign the confidentiality agreement',NH)],desc:'Sign the probation contract and confidentiality agreement on day one.',log:[['Lê Thanh Mai','to accept','06/11/2026 13:00']]},
 {id:'TK-4093',dept:'L&D',proc:DOT,step:'Orientation',to:{mode:'person'},st:'pending',when:'09:00–11:00 · Tuesday 01/12/2026',place:'Sen Room, floor 3, Building A',from:'Mai Phương (HR)',created:'16/11/2026 10:05',acceptDue:DT(18,11,17,0),due:DT(1,12,11,0),
  varLabel:'',people:[PP('Nguyễn Hoàng Nam','Software Engineer','Software Development',''),PP('Hồ Ngọc Ánh','Test Engineer','Quality Assurance',''),PP('Bùi Đức Mạnh','DevOps Engineer','Infrastructure','')],oc:[O('Run the orientation session','L&D'),O('Attend the full orientation session',NH)],
  desc:'Onboarding batch 01/12/2026 · 3 new hires\nStep: Orientation\nTime: 09:00–11:00 on 01/12/2026\nLocation: Sen Room, floor 3, Building A\n\nPlease take charge of "Orientation"; prepare the content and the room before the start time. The 2025 slides still have the old organization chart and need updating.\n\nPlease accept or decline before 17:00 18/11/2026.',log:[['Mai Phương','created a ticket for Trần Quốc Việt','16/11/2026 10:05']]},
 {id:'TK-3984',dept:'L&D',proc:'Onboarding Phạm Thu Trang',step:'Orientation session',to:{mode:'person'},assignee:'Trần Quốc Việt',st:'accepted',when:'09:00–11:00 · Wednesday 18/11/2026',place:'Sen Room, floor 3, Building A',from:'Mai Phương (HR)',created:'06/11/2026 09:12',acceptDue:DT(7,11,17,0),due:DT(18,11,11,0),
  varLabel:'',people:[PP('Phạm Thu Trang','Recruitment Specialist','Human Resources',''),PP('Đặng Quốc Huy','Tax Accountant','Accounting','')],oc:[O('Run the orientation session','L&D'),O('Take attendance, assign the quiz','L&D'),O('Attend the full session',NH)],desc:'Orientation session on 18/11 for 2 new hires.',log:[['Trần Quốc Việt','to accept','06/11/2026 15:20']]}]
