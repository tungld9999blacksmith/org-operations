# Dynamic ticket flow · UI prototype v2 (đồ thị)

Bản 2 theo tài liệu `dynamic-ticket-graph-config.md`: luồng duyệt dạng đồ thị có hướng, node AI-Agent, Gate, tag pub/sub, sensor, version.

Mở `00-ticket-types.html`, bấm "Nghỉ phép năm".

| File | Màn hình |
|---|---|
| `00-ticket-types.html` | List of ticket types with the version in use and the draft |
| `01-general-time.html` | Information, Trigger, ticket time, calendar, time zone, resources |
| `02-form.html` | Form builder (kept from version 1) |
| `03-graph.html` | Graph canvas: click the Manager, Agent, Gate, Department head nodes to see their properties. Return edges are dashed |
| `04-tags-sensors.html` | Topic, subscription ACT/INFORM, sensor |
| `05-simulate.html` | Runs the token step by step, chooses decisions, shows tags and recipients, revision increases when returned |
| `06-versions-publish.html` | Config versions (semver), policy for running tickets, 10 validation rules, revisions of real tickets |

Token và quy ước: `assets/hrm-ticket-config.css` theo `CLAUDE.md` của HRM.
