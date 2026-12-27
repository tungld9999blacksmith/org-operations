---
name: hrm-spec-writing
description: Use when writing, reviewing, or moving HRM feature specifications (functional, entity, API, frontend, AI agent) under onboarding/docs/specs or offboarding/docs/specs. Covers English-only prose, one folder per feature, us-NNN file names, template sections, IDs, and link checks.
---

# Writing HRM feature specifications

The rules are in `../../CLAUDE.md`, section 11. Read that section first. This skill gives the working procedure.

## 1. Before you write

1. Identify the feature: its `FEAT-ONB-NNN` or `FEAT-OFB-NNN` ID, its sprint, and the user stories in `08-invest-requirements.md`.
2. Read the sources of truth, in this order: `requirements/business-rules.md`, `06-acceptance-criteria.md`, `api/openapi.yaml` (operation IDs, roles `x-roles`, scope `x-scope`, response codes), `DATABASE.md` (table and enum names), `04-information-architecture.md` (screen IDs), `09-step-7-readiness.md` (sprint scope).
3. Check the folder and file names. If the feature has no folder yet, create one: an English kebab-case name, such as `handover/`. The files are `us-NNN.ff.md`, `us-NNN.entity.md`, `us-NNN.api.md`, `us-NNN.fe.md`.

## 2. Write in this order

1. **ff** (functional): fill sections 1–28 of the template. Business rules and acceptance criteria are written here. Entity, API, and FE files refer back to them.
2. **entity**: attributes, keys, lifecycle, integrity constraints, indexes, sensitivity. Use the table names from `DATABASE.md`. Mark new tables as "to be added".
3. **api**: one row per operation in the overview table, then per-operation processing, errors, and examples. Every `operationId` in the feature must appear. Error codes come from `api/README.md`.
4. **fe**: screens, components, state, API mapping, validation, loading / empty / error states, permissions, accessibility, acceptance criteria.
5. **agent** (only for AI features): intents, context, masking, human-in-the-loop, logging, fallback, evaluation.

## 3. Quality checks before you mark a file `Review`

- [ ] Language is English, including UI strings; they match the text in the product.
- [ ] The design-status line is present.
- [ ] Every template section number is present, or marked "Not applicable — <reason>".
- [ ] No placeholders remain in a `Draft` file (`[...]`, `TODO`, `XXX`, `YYYY-MM-DD`).
- [ ] Every business rule cited exists in `business-rules.md`; every AC cited exists in `06-acceptance-criteria.md`.
- [ ] Every API operation has its role list, error table, and status codes.
- [ ] Unconfirmed values are labelled "proposed" or "configurable", with an open-question ID.
- [ ] Examples use fictional people and IDs.

## 4. Moving or renaming files

1. Move the files into the feature folder, or rename them, in one step.
2. Rewrite every relative link that points to a moved file, in both modules and in the index README. Keep the `#anchor` part.
3. Check that every link resolves. A quick check: for each `](path)` in each `.md`, confirm the target exists relative to the file.
4. Search for old file names in backticks or plain text, which link checks do not catch.
5. Do not delete old copies. List them in the final report and ask the user.

## 5. Index README

Add one row per feature to the table in `onboarding/docs/specs/README.md` or `offboarding/docs/specs/README.md`: sprint, feature, folder, FF, entity, API, FE. Update the "not yet written" note.

## 6. What not to do

- Do not write Vietnamese in spec files, except people names and the original names of laws.
- Do not restate a business rule in several files.
- Do not invent an error code, role, or status that is not in `openapi.yaml`, `api/README.md`, or `DATABASE.md`. If one is needed, add it as an open question.
- Do not change status to `Approved`. Approval is recorded by the people named in the approval table.
