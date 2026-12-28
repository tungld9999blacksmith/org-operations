/** Sample data for the shared onboarding tracking screen (P-ONB-11), matching tracker.html ver-2. */
import type { Participant, TrackMsg, TrackState, TrackTask } from "@/features/tracker/types"

export const ONB_PEOPLE: Record<string, Participant> = {hr:{name:'Mai Phương',role:'HR Onboarding',ini:'MP'},ad:{name:'Đoàn Thu Hương',role:'HR Admin',ini:'University'},cb:{name:'Lê Thanh Mai',role:'C&B',ini:'LM'},it:{name:'Phạm Minh Khoa',role:'IT',ini:'PK'},hc:{name:'Nguyễn Thị Hoa',role:'Administration',ini:'NH'},an:{name:'Building A reception',role:'An ninh',ini:'LT'},ql:{name:'Lê Hồng Nhung',role:'Direct manager',ini:'LN'},bd:{name:'Đỗ Thanh Hà',role:'Buddy',ini:'TH'},nv:{name:'Phạm Thu Trang',role:'New employee',ini:'PT'},ld:{name:'Trần Quốc Việt',role:'L&D',ini:'TV'},sys:{name:'System',role:'',ini:''}}

type Row = [string, number, string, string, string, TrackState, string | null]
const ROWS: Row[] = [
 ['HR-01',0,'Create and finalize the case, issue 12 tickets','hr','06/11','xong','Human Resources opens your case'],['NV-00',0,'Receive the invitation to the new hire portal','nv','07/11','xong','Open the new hire portal'],
 ['HR-02',1,'Send the welcome letter and onboarding information','hr','09/11','xong','Welcome letter'],['QL-01',1,'Assign a buddy','ql','11/11','xong','Choose a mentor (buddy)'],['QL-02',1,'Confirm devices, software, permissions','ql','11/11','xong',null],
 ['NV-01',1,'Consent to personal data processing','nv','11/11','xong','Consent to personal data processing'],['NV-02',1,'Submit digital copies of personal documents','nv','13/11','xong','Submit digital copies of documents'],['NV-03',1,'Provide emergency contact, uniform size, license plate','nv','13/11','xong','Provide additional information'],
 ['HR-03',1,'Reconfirm the start date','hr','13/11','xong','Confirm the start date'],['AD-03',1,'Create the employee record, assign the employee code','ad','13/11','xong',null],
 ['AD-01',1,'Review OCR results, confirm digital documents','ad','16/11','cho','Human Resources reviews your documents'],['CB-01',1,'Draft the probation contract','cb','16/11','xong','Probation contract'],
 ['IT-01',1,'Prepare a laptop with the position’s configuration','it','16/11','danglam','Work laptop'],['HC-01',1,'Arrange a seat','hc','16/11','xong','Seat'],
 ['IT-02',1,'Create accounts, email, permission groups','it','17/11','danglam','Company account and email'],['HC-02',1,'Make the employee badge and access card','hc','17/11','xong','Employee badge'],['HC-04',1,'Register parking pass','hc','17/11','na','Parking pass'],
 ['AN-01',1,'Register building access, notify reception','an','17/11','xong',null],['QL-03',1,'Create the integration plan, 30-60-90 roadmap','ql','17/11','xong','Roadmap for the first days'],['HR-04',1,'Send the day-one reminder letter','hr','17/11','chua','Day-one reminder letter'],['HR-05',1,'Announce the new employee to the department','hr','17/11','xong',null],
 ['HR-06',2,'Welcome, hand out the badge, show the seat and parking','hr','18/11','chua','Meet HR in the lobby, receive the badge'],['NV-04',2,'Bring paper documents for verification','nv','18/11','chua','Bring the original citizen ID card and university degree'],['AD-02',2,'Verify paper documents, return originals','ad','18/11','chua',null],
 ['NV-05',2,'Sign the contract, confidentiality agreement and regulations','nv','18/11','chua','Sign the contract and agreement'],['IT-04',2,'Hand over devices, explain security rules','it','18/11','chua','Receive the laptop, change the first-time password'],['HC-03',2,'Issue the uniform','hc','18/11','chua','Receive the uniform'],
 ['HR-09',2,'Take the new hire to the department, hand over to the manager','hr','18/11','chua','Go to the department, meet the manager'],['QL-04',2,'Introduce the new employee to the team','ql','18/11','chua','Meet the team'],['CB-04',2,'Add to the attendance and payroll periods','cb','18/11','chua',null],
 ['HR-07',3,'Orientation session','hr','20/11','chua','Orientation session 09:00 18/11'],['QL-05',3,'Explain department policies and ways of working','ql','23/11','chua','Department guidance session'],['NV-06',3,'Read and confirm policies and regulations','nv','23/11','chua','Read and confirm 6 documents'],
 ['NV-09',3,'Complete the orientation quiz','nv','25/11','chua','Take the quiz'],['CB-02',3,'Collect tax code and salary account','cb','25/11','chua','Add the tax code'],['QL-07',3,'First-week 1-1 check-in','ql','25/11','chua','1-1 meeting with the manager at the end of week one'],
 ['BD-02',4,'Daily support, feedback to the manager','bd','18/12','chua','Your buddy supports you daily'],['NV-11',4,'Add the birth certificate (submit later)','nv','18/12','chua','Add the birth certificate'],['QL-30',4,'Check-in D+30','ql','17/12','chua','30-day meeting with the manager'],['QL-60',4,'Check-in D+60','ql','06/01/2027','chua','60-day meeting with the manager'],
 ['HR-13',5,'Close the case, create the probation review reminder','hr','06/01/2027','chua','Onboarding completed']]
export const onbTrackTasks = (): TrackTask[] => ROWS.map(([code, ph, name, own, due, st, nv]) => ({ code, ph, name, own, due, st, nv }))

export const onbTrackMessages = (): TrackMsg[] => [
 {ch:'chung',who:'nv',t:'13/11/2026 21:20',ph:1,task:'NV-02',txt:'I have submitted my documents in the portal. The original birth certificate is in my hometown; can I submit it later?'},
 {ch:'chung',who:'hr',t:'14/11/2026 08:45',ph:1,task:'NV-02',txt:'Yes. The deadline is 18/12/2026, and the system has recorded "Submit later" for the birth certificate.'},
 {ch:'noibo',who:'ql',t:'16/11/2026 09:30',ph:1,task:'QL-03',txt:'The integration plan is saved. Trang’s buddy is Đỗ Thanh Hà.'},
 {ch:'noibo',who:'hc',t:'16/11/2026 10:12',ph:1,task:'HC-02',txt:'Trang’s employee badge is printed. HR, please pick it up at reception on the morning of 18/11.'},
 {ch:'noibo',who:'it',t:'16/11/2026 16:40',ph:1,task:'IT-01',txt:'The office laptop is waiting for warehouse receipt, expected at 14:00 on 17/11. The email account will be ready today.'},
 {ch:'chung',who:'sys',t:'16/11/2026 15:10',ph:2,txt:'Human Resources updated Key information (version 2): arrival time changed to 08:30.'},
 {ch:'noibo',who:'sys',t:'17/11/2026 08:00',ph:1,task:'IT-01',txt:'IT-01 is 1 day overdue. Reminder sent to IT · Phạm Minh Khoa.'},
 {ch:'noibo',who:'hr',t:'17/11/2026 08:20',ph:1,task:'IT-01',txt:'@Phạm Minh Khoa if the laptop has not arrived by 14:00, please provide a spare so Trang has one on day one.'},
 {ch:'chung',who:'nv',t:'17/11/2026 09:05',ph:2,task:'HR-06',q:true,txt:'If I come by motorbike tomorrow, where do I park? Do I need to bring my own laptop?'}]
