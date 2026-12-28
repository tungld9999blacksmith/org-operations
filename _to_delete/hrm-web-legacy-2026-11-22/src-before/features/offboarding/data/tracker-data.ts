/** Sample data for the shared offboarding progress screen (P-OFB-08), matching tracker.html ver-2. */
import type { Participant, TrackMsg, TrackState, TrackTask } from "@/features/tracker/types"

export const OFB_PEOPLE: Record<string, Participant> = {hr:{name:'Mai Phương',role:'HRBP',ini:'MP'},nv:{name:'Lê Văn Đức',role:'Person on leave',ini:'LĐ'},nb:{name:'Lê Minh Châu',role:'Handover recipient',ini:'LC'},ql:{name:'Trần Thị Bình',role:'Direct manager',ini:'TB'},
 it:{name:'Vũ Thị Hằng',role:'IT',ini:'VH'},hc:{name:'Nguyễn Thị Hoa',role:'Administration',ini:'NH'},kt:{name:'Đỗ Thị Thanh',role:'Accounting',ini:'Tel.'},cb:{name:'Hoàng Mỹ Linh',role:'C&B',ini:'HL'},ld:{name:'Trần Quốc Việt',role:'L&D',ini:'TV'},sys:{name:'System',role:'',ini:''}}

type Row = [string, number, string, string, string, TrackState, number, string | null, 1?]
const ROWS: Row[] = [
 ['NV-01',0,'Submit resignation request','nv','30/10','xong',0,'Submit resignation request'],['QL-01',0,'Approve the request, hold a retention talk','ql','04/11','xong',0,'Manager approves the request'],['HR-01',0,'Confirm LWD 15/12, create the offboarding case','hr','05/11','xong',0,'Human Resources confirms the last working day'],['HR-02',0,'Publish the plan, send tickets','hr','05/11','xong',0,null],
 ['IT-00',1,'Review access outside the asset ledger (payment-api, ci-bot)','it','17/11','danglam',60,null],['QL-02',1,'Assign the handover recipient','ql','03/12','xong',0,'Manager assigns recipients'],['NV-02',1,'Create and send the handover list','nv','03/12','danglam',40,'Create and send the handover list'],
 ['HR-03',1,'Announce the departure to the team and other parties','hr','01/12','chua',0,'Announce to the team'],['NB-02',1,'Payment v2 walkthrough (24/11 14:00)','nb','24/11','chua',0,'Payment v2 transfer session'],['NB-01',1,'Receive and confirm each item','nb','11/12','danglam',17,'Recipients confirm the items'],
 ['IT-01',1,'Transfer GitLab and Vault access to the recipient','it','15/12','chua',0,null],['QL-03',1,'Confirm the handover is complete','ql','14/12','chua',0,'Manager confirms the handover'],
 ['KT-01',2,'Confirm advances and debts','kt','10/12','cho',0,'Accounting confirms debts',1],['NV-03',2,'Repay the advance or submit its documents','nv','10/12','chua',0,'Repay the advance, submit documents',1],['LD-01',2,'Confirm training commitments','ld','10/12','xong',0,'L&D confirms training commitments'],['HR-04',2,'Exit interview (11/12 14:00, optional)','hr','11/12','chua',0,'Exit interview (optional)',1],
 ['NV-04',3,'Move personal files, sign out before 17:00','nv','15/12','chua',0,'Move personal files before 17:00'],['IT-02',3,'Take back laptop and monitor, record condition (10:00)','it','15/12','chua',0,'Return laptop and monitor at 10:00'],['HC-01',3,'Collect badge, parking pass, uniform, locker (11:00)','hc','15/12','chua',0,'Return badge, parking pass and uniform at 11:00'],
 ['CB-01',3,'Sign the minutes, issue the termination decision (15:00)','cb','15/12','chua',0,'Sign the minutes, receive the decision at 15:00'],['IT-03',3,'Lock email and accounts at 17:30; turn on forwarding for 30 days','it','15/12','chua',0,'Accounts are locked at 17:30'],
 ['CB-02',4,'Collect settlement input, finalize social insurance','cb','22/12','chua',0,'C&B collects settlement input',1],['NV-05',4,'Review the settlement statement and report any errors','nv','22/12','chua',0,'Review the settlement statement',1],['CB-03',4,'Pay, return the social insurance book and documents','cb','04/01/2027','chua',0,'Receive payment and the social insurance book',1],
 ['HR-05',5,'Close the case (BR-OFB-15)','hr','04/01/2027','chua',0,'Offboarding completed']]
export const ofbTrackTasks = (): TrackTask[] => ROWS.map(([code, ph, name, own, due, st, pct, nv, priv]) => ({ code, ph, name, own, due, st, pct, nv, priv: !!priv, res: null }))

export const ofbTrackMessages = (): TrackMsg[] => [
 {ch:'chung',who:'nv',t:'16/11/2026 10:20',ph:3,task:'IT-03',q:true,txt:'Could my email be forwarded for a while so I can receive messages from the partner VNPay?'},
 {ch:'chung',who:'ql',t:'16/11/2026 11:05',ph:3,task:'IT-03',txt:'I have requested forwarding to my mailbox for 30 days. IT turns it on when accounts are locked at 17:30 on 15/12.'},
 {ch:'noibo',who:'kt',t:'16/11/2026 11:10',ph:2,task:'KT-01',priv:true,txt:'Đức still has a business trip advance of 3,000,000 VND (TU-1123). Outstanding item recorded, waiting for documents.'},
 {ch:'chung',who:'sys',t:'17/11/2026 16:20',ph:1,task:'NB-01',txt:'Lê Minh Châu accepted the item "Customer data synchronization (CRM sync)".'},
 {ch:'chung',who:'sys',t:'17/11/2026 16:45',ph:1,task:'NV-02',txt:'Nguyễn Tuấn Anh returned the item "Internal Q4 report": no access to the revenue data warehouse.'},
 {ch:'noibo',who:'it',t:'17/11/2026 17:30',ph:1,task:'IT-00',txt:'Found maintainer access to the payment-api repository and the ci-bot account, which are not in the asset ledger. Added them to the recovery list; the review continues.'},
 {ch:'chung',who:'nb',t:'17/11/2026 17:40',ph:1,task:'NB-02',txt:'Hi Đức, could you also bring the refund flow diagram to the walkthrough on the afternoon of 24/11?'},
 {ch:'noibo',who:'sys',t:'18/11/2026 08:00',ph:1,task:'IT-00',txt:'IT-00 is 1 day overdue. Reminder sent to IT · Vũ Thị Hằng.'}]
