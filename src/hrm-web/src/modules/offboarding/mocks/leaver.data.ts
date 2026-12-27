/** Sample data for the leaver portal (P-OFB-06), matching employee.html ver-2. Clock 18/11/2026. */
export type HoState = "draft" | "sent" | "accepted" | "returned" | "ask"
export type HoItem = { k: string; type: string; name: string; desc: string; links: string; recv: string; st: HoState; at?: string; reason?: string }
export type ClrRow = { dept: string; who: string; st: "debt" | "ok" | "wait"; txt: string; basis: string; at?: string }

export const LEAVER_CONTACTS: { k: string; ini: string; name: string; role: string; phone: string; mail: string; when: string }[] = [
 {k:'hr',ini:'MP',name:'Mai Phương',role:'HRBP',phone:'0912 345 678',mail:'phuong.mai@congty.vn',when:'Leaving procedure, schedule, exit interview, anything you are unsure who to ask'},
 {k:'ql',ini:'TB',name:'Trần Thị Bình',role:'Direct manager',phone:'0903 118 552',mail:'binh.tt@congty.vn',when:'Handover, recipients, email forwarding'},
 {k:'nb',ini:'LC',name:'Lê Minh Châu',role:'Main handover recipient',phone:'0936 220 417',mail:'chau.lm@congty.vn',when:'Questions about items already handed over'},
 {k:'it',ini:'VH',name:'Vũ Thị Hằng',role:'IT · system administration',phone:'Extension 1900',mail:'it-helpdesk@congty.vn',when:'Laptop return, account lock, repository access transfer'},
 {k:'kt',ini:'Tel.',name:'Đỗ Thị Thanh',role:'Accounts receivable accountant',phone:'0904 552 118',mail:'thanh.dt@congty.vn',when:'Advances, repayments, documents'},
 {k:'cb',ini:'HL',name:'Hoàng Mỹ Linh',role:'C&B',phone:'0904 776 231',mail:'linh.hm@congty.vn',when:'Annual leave, final settlement, social insurance, documents'},
 {k:'hc',ini:'NH',name:'Nguyễn Thị Hoa',role:'Administration',phone:'024 3888 0102',mail:'hanhchinh@congty.vn',when:'Badge, parking pass, uniform, personal locker'}]
export const HANDOVER_ITEMS = (): HoItem[] => [
 {k:'h1',type:'Project',name:'Payment gateway v2 (payment-api)',desc:'Sprint 14, release 20/12. 3 open tickets: PAY-412, PAY-418, PAY-421.',links:'Jira PAY · Confluence "Payment v2 – architecture"',recv:'Lê Minh Châu',st:'sent'},
 {k:'h2',type:'Project',name:'Customer data synchronization (CRM sync)',desc:'In maintenance. The job runs at 02:00 daily; common errors and fixes are in the runbook.',links:'Runbook CRM-sync',recv:'Lê Minh Châu',st:'accepted',at:'17/11/2026 16:20'},
 {k:'h3',type:'Project',name:'Internal Q4 report',desc:'80% done. 2 revenue dashboards remain.',links:'Jira REP-77',recv:'Nguyễn Tuấn Anh',st:'returned',reason:'I do not have access to the revenue data warehouse yet; IT needs to grant it before 10/12.'},
 {k:'h4',type:'Repository',name:'Repository payment-api (GitLab, maintainer)',desc:'Transfer maintainer access to the recipient. You keep access until 17:30 on 15/12.',links:'gitlab/payment/payment-api',recv:'Lê Minh Châu',st:'draft'},
 {k:'h5',type:'Repository',name:'Repository crm-sync',desc:'',links:'gitlab/data/crm-sync',recv:'Lê Minh Châu',st:'draft'},
 {k:'h6',type:'Shared account',name:'CI service account (ci-bot)',desc:'Hand over through the password vault; do not write the password here. The recipient changes the password after 15/12.',links:'Vault team-dev/ci-bot',recv:'Lê Minh Châu',st:'draft'},
 {k:'h7',type:'Contact point',name:'Contact point with the partner VNPay',desc:'Mr. Hoàng (VNPay). Meets every two weeks, Thursday afternoon.',links:'',recv:'',st:'draft'},
 {k:'h8',type:'Documents',name:'OneDrive working folder',desc:'Move to the team’s shared folder before 14/12.',links:'OneDrive/Duc/Work',recv:'Trần Thị Bình',st:'draft'}]
export const HANDOVER_SUGGEST: { type: string; name: string; desc: string; links: string; src: string }[] = [
 {type:'Project',name:'Ticket PAY-421 · Partial refund',desc:'Assigned to you, status In progress, due 18/12 (after your last day).',links:'Jira PAY-421',src:'Jira'},
 {type:'Contact point',name:'Teams channel "payment-oncall"',desc:'You are the only owner of the channel; ownership must be transferred.',links:'Teams · payment-oncall',src:'Microsoft Teams'},
 {type:'Contact point',name:'Recurring meeting "VNPay sync"',desc:'You are the organizer; the meeting loses its organizer when the account is locked.',links:'Outlook · VNPay sync',src:'Outlook'}]
export const RECEIVERS = ['Lê Minh Châu','Nguyễn Tuấn Anh','Trần Thị Bình','Phạm Quang Huy']
export const ASSETS: { n: string; code: string; where: string; to: string }[] = [{n:'Engineering laptop 32GB',code:'TS-0412',where:'IT Department, floor 5 · 10:00 on 15/12',to:'IT · Đinh Công Sơn'},{n:'Monitor 27"',code:'TS-0977',where:'IT Department, floor 5 · 10:00 on 15/12',to:'IT · Đinh Công Sơn'},{n:'Employee badge, access card',code:'NV-2019-0331',where:'Administration, floor 1 · 11:00 on 15/12',to:'Administration'},{n:'Monthly motorbike parking pass',code:'29B1-123.45',where:'Administration, floor 1 · 11:00 on 15/12',to:'Administration'},{n:'2 uniform shirts, locker no. 14',code:'—',where:'Administration, floor 1 · 11:00 on 15/12',to:'Administration'}]
export const ACCOUNTS: { n: string; what: string }[] = [{n:'Company email',what:'Locked at 17:30 on 15/12. Forwarded to the manager’s mailbox for 30 days (requested by the manager, logged).'},{n:'GitLab (maintainer payment-api, crm-sync)',what:'Access transferred to the recipient, locked at 17:30 on 15/12.'},{n:'Jira, Confluence',what:'Locked at 17:30 on 15/12. Tickets assigned to you must be transferred first.'},{n:'VPN',what:'Locked at 17:30 on 15/12.'},{n:'Service account ci-bot',what:'Found by IT through an old ticket; not in the asset ledger yet. Change the password after the handover.'}]
export const PREP_ITEMS = (): { t: string; d: boolean }[] => [{t:'Back up personal photos and files to your own device',d:false},{t:'Move work documents to the shared folder',d:false},{t:'Sign out of personal accounts on the company laptop',d:false},{t:'Bring the charger, mouse and laptop sleeve',d:false}]
export const CLEARANCE = (): ClrRow[] => [
 {dept:'Accounting',who:'Đỗ Thị Thanh',st:'debt',txt:'Outstanding business trip advance of 3,000,000 VND',basis:'Advance slip TU-1123 dated 02/10/2026',at:'16/11/2026 11:05'},
 {dept:'L&D',who:'Trần Quốc Việt',st:'ok',txt:'No training commitment in effect',basis:'',at:'16/11/2026 14:30'},
 {dept:'Administration',who:'Nguyễn Thị Hoa',st:'wait',txt:'Confirmed when the badge, parking pass and uniform are collected on 15/12',basis:''},
 {dept:'IT',who:'Vũ Thị Hằng',st:'wait',txt:'Confirmed when devices are returned and accounts are locked on 15/12',basis:''}]
/** [name, note, tone, icon, label] */
export const PAPERS: [string, string, string, string, string][] = [['Employment contract termination decision','Drafted by C&B, issued 15/12/2026','pending','clock','Being drafted'],['Work handover minutes','Created from the handover list, signed 15/12/2026','pending','clock','To be signed 15/12'],['Asset return minutes','Created by IT and Administration on receipt','draft','dot','Not available yet'],['Social insurance period confirmation, social insurance book','Returned before 04/01/2027','draft','dot','After the last day'],['Original documents held by the company','The company does not hold any of your original documents','done','check','None']]
export const LAST_DAY: [string, string, string][] = [
  ["10:00", "Return laptop, monitor", "IT Department, floor 5 · IT records the condition and updates the asset ledger"],
  ["11:00", "Return badge, parking pass, uniform; clear locker no. 14", "Administration, floor 1"],
  ["15:00", "Sign the handover minutes, receive the termination decision", "Human Resources, floor 4 · C&B Hoàng Mỹ Linh"],
  ["17:00", "Deadline to move personal files", "After this time you can no longer access the company laptop"],
  ["17:30", "Email, GitLab, Jira and VPN locked", "Email forwarded to the manager’s mailbox for 30 days"],
]
