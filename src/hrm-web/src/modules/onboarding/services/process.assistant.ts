import type { AssistantReply } from "@/shared/components/assistant-chat"
import type { AgentDraft, AssistantContext, ProcessConfig } from "@/shared/process-engine/config"
import { anchorOf, lateSteps, minutesBetween, planIssues, shiftTime, sortedSteps, stepDate, stepTime, ticketStats } from "@/shared/process-engine/engine"
import { addStep, patchStep } from "@/shared/process-engine/mutations"
import type { PrepTask, Process } from "@/shared/process-engine/types"
import { HR_NAME, outcomesFor } from "@/modules/onboarding/mocks/process.data"
import { addWorkingDays, fmtDate, normalize } from "@/shared/lib/dates"
import { TIME_STATUS_LABEL } from "@/shared/lib/time-status"

/** Sample answers of the onboarding assistant (prototype `assist` and `agentOut`). No AI service is called. */

const dayOneLines = (p: Process) =>
  sortedSteps(p)
    .filter((s) => s.offset === 0 && s.kind !== "people")
    .map((s) => `${s.start}${s.end ? "–" + s.end : ""} ${s.title} · ${s.place || "has no location"}`)

const skipped = () => "Skipped."

function moveOrientation(p: Process, start: string, ctx: AssistantContext): AssistantReply {
  const day = sortedSteps(p).filter((s) => s.offset === 0 && s.kind !== "people" && s.start && !s.deadlineOnly)
  const step = p.steps.find((s) => /orientation/.test(normalize(s.title))) ?? day[0]
  if (!step) return { text: "The plan has no day-one step to move." }
  const end = shiftTime(start, step.end ? minutesBetween(step.start, step.end) : 60)
  const next = day.find((s) => s.id !== step.id && s.start >= step.start)
  const clash = next && next.start < end ? next : null
  return {
    text: `Move "${step.title}" from ${step.start}–${step.end} to ${start}–${end}.${
      clash ? `\nNote: step "${clash.title}" starts at ${clash.start} and would overlap. I will also move that step to ${end}.` : ""
    }\nThe person in charge and the new hires are notified of the time change when you publish.`,
    actions: [
      {
        label: "Apply",
        onClick: () => {
          ctx.update((x) => {
            const moved = patchStep(step.id, (s) => ({ ...s, start, end }))(x)
            return clash ? patchStep(clash.id, (s) => ({ ...s, start: end, end: s.end ? shiftTime(end, minutesBetween(s.start, s.end)) : "" }))(moved) : moved
          })
          return "Applied."
        },
      },
      { label: "Skip", subtle: true, onClick: skipped },
    ],
  }
}

export function onboardingAssistant(cfg: ProcessConfig, p: Process, q: string, ctx: AssistantContext): AssistantReply {
  const t = normalize(q)
  if (/conflict|check/.test(t)) {
    const issues = planIssues(p, cfg)
    const open = p.steps.filter((s) => s.owner && ["declined", "none"].includes(s.owner.state)).slice(0, 3)
    return {
      text: issues.length ? `Found ${issues.length} issues:\n${issues.map((x) => `• ${x}`).join("\n")}` : "No conflicts found. Every step has a person in charge.",
      source: "Step timeline, availability entered in HRM",
      actions: open.map((s) => ({ label: `Open "${s.title.length > 22 ? s.title.slice(0, 22) + "…" : s.title}"`, onClick: () => ctx.openStep(s.id) })),
    }
  }
  const time = /\b([01]?\d|2[0-3])[:h]([0-5]\d)\b/.exec(t)
  if (/move|change|reschedule/.test(t) && time) return moveOrientation(p, `${time[1].padStart(2, "0")}:${time[2]}`, ctx)
  if (/add .*step|parking pass/.test(t))
    return {
      text: 'Add step "Receive the monthly parking pass" at 12:00–12:15 on day one at the Building A reception desk, ticket to Administration, different per person (vehicle type).',
      actions: [
        {
          label: "Apply",
          onClick: () => {
            ctx.update(
              addStep({
                title: "Receive the monthly parking pass",
                offset: 0,
                start: "12:00",
                end: "12:15",
                deadlineOnly: false,
                place: "Reception desk, floor 1, Building A",
                personAction: "Bring the vehicle registration to verify the license plate",
                owner: { mode: "dept", dept: "Administration", state: "none" },
                docs: ["d-parking"],
                variant: "hc",
                outcomes: outcomesFor("Receive the monthly parking pass", "Administration"),
              }),
            )
            return "Applied."
          },
        },
        { label: "Skip", subtle: true, onClick: skipped },
      ],
    }
  if (/overdue|\blate\b|delay/.test(t)) {
    const late = lateSteps(p, cfg)
    return {
      text: late.length ? late.map((s) => `• ${s.title} · ${TIME_STATUS_LABEL[stepTime(p, s, cfg).status]} · ${fmtDate(stepDate(p, s))}`).join("\n") : "No steps are overdue.",
      source: "Deadlines and time status calculated by the system",
    }
  }
  if (/summar|plan/.test(t)) {
    const n = ticketStats(p)
    const plain = `Onboarding plan "${p.name}"\nStart date: ${fmtDate(anchorOf(p))} · ${p.people.length} people${
      p.people.length ? `: ${p.people.map((x) => `${x.name} (${x.dept || "no department yet"})`).join(", ")}` : ""
    }\nDay one:\n${dayOneLines(p).map((l) => `• ${l}`).join("\n")}\nTicket: ${n.ok}/${n.total} accepted.`
    return {
      text: plain,
      source: "Step timeline",
      actions: [
        { label: "Copy", onClick: () => ctx.copy(plain) },
        {
          label: "Save to exported",
          subtle: true,
          onClick: () => {
            ctx.saveExport("Summarize the plan for the manager", plain)
            return "Saved to Exported documents."
          },
        },
      ],
    }
  }
  return {
    text: 'I did not understand the request. You can paste a list of new hires (one per line: Full name - Job title - Department), upload a file, paste a document link, or type: "check conflicts", "move orientation to 09:30", "add a parking pass step", "summarize the plan".',
  }
}

const OWNER_TEXT = (person = "") => ({
  none: "not sent",
  sent: "sent, waiting for assignment",
  deptAssigned: `assigned to ${person}`,
  pending: `waiting for ${person} to accept`,
  accepted: `${person} accepted`,
  declined: `${person} declined`,
})

export function onboardingAgentDraft(p: Process, task: PrepTask, cmd: string, prompt: string): AgentDraft | null {
  const t = normalize(`${task.text} ${prompt}`)
  const d0 = fmtDate(anchorOf(p))
  const names = p.people.map((x) => x.name).join(", ")
  const schedule = dayOneLines(p).join("\n")
  const managers = [...new Set(p.people.map((x) => x.manager).filter(Boolean))].join(", ")

  if (cmd === "/subtasks") {
    const subtasks = /slide/.test(t)
      ? ["Update the Technology Division organization chart", "Add a page introducing the Infrastructure department", "Send the slides to L&D for approval before D-2"]
      : /book .*room/.test(t)
        ? [`Check the Sen Room calendar for ${d0}`, "Book the projector and microphone", "Send the room booking to L&D"]
        : /manager|buddy/.test(t) && p.people.length
          ? p.people.map((x) => `Confirm the buddy for ${x.name} with ${x.manager || "the manager"}`)
          : ["Prepare the content", "Send a preview to the people involved", "Finalize before D-2"]
    return { text: `Split "${task.text}" into ${subtasks.length} tasks:\n${subtasks.map((s) => `• ${s}`).join("\n")}`, subtasks }
  }
  if (cmd === "/summarize") {
    const docs = task.docs.map((d) => p.library.find((l) => l.id === d)?.name).filter(Boolean)
    if (!docs.length) return { text: "This task has no attached documents. Attach one from Imported documents, then run /summarize again." }
    return { text: `Summary of ${docs.join(", ")}:\n• 24 pages: company history, organization chart, core values, support departments\n• The organization chart on page 6 is still the 2025 version and lacks the Infrastructure department\n• Page 18 on working hours matches the 2026 regulations` }
  }
  if (cmd === "/email" || (prompt && /email/.test(t))) {
    const buddy = /manager|buddy/.test(t)
    const to = buddy || /schedule/.test(t) ? managers || "department managers" : /ticket|logistics/.test(t) ? "IT, Administration" : names || "new hire"
    return {
      text: `To: ${to}\nSubject: ${buddy ? `Confirm buddies for the new hires on ${d0}` : /schedule/.test(t) ? `Day-one schedule for new hires ${d0}` : `Onboarding on ${d0}`}\n\nHello,\nOn ${d0} there are ${p.people.length} new hires${names ? `: ${names}` : ""}. ${
        buddy ? "Please confirm the buddies for the new hires in your department before 17:00 on Friday." : `Day-one schedule:\n${schedule}`
      }\n\nThank you.\nHuman Resources`,
    }
  }
  if (/welcome letter/.test(t))
    return { text: `Hello {Full name},\nCongratulations on joining {Department} as {Job title}. Start date: ${d0}.\nBefore your start date, please open the new hire portal to consent to data processing and submit digital copies of your documents before ${fmtDate(addWorkingDays(anchorOf(p), -3))}.\nHuman Resources` }
  if (/slide/.test(t))
    return { text: "Orientation slide outline 2026 (12 pages):\n1. Welcome, day-one schedule\n2. The company and its core values\n3. Organization chart (Technology Division updated)\n4. Support departments and how to contact them\n5. Key policies: working hours, attendance, leave, security\n6. Tools: HRM, email, tickets\n7. Quiz and first-week schedule" }
  if (/schedule/.test(t)) return { text: `Day-one schedule ${d0}:\n${schedule}` }
  if (/ticket|logistics/.test(t))
    return {
      text: `Ticket status up to day one:\n${p.steps
        .filter((s) => s.owner && s.offset <= 0)
        .map((s) => `• ${s.title}: ${OWNER_TEXT(s.owner!.person)[s.owner!.state]}`)
        .join("\n")}`,
    }
  return {
    text: `${prompt ? `As requested "${prompt}":\n` : ""}Proposal for "${task.text}":\n• Person in charge: ${task.who || HR_NAME}\n• Complete before ${fmtDate(addWorkingDays(anchorOf(p), -2))}\n• Report the result in the checklist and attach related documents`,
  }
}
