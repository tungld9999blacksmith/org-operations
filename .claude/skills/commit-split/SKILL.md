---
name: commit-split
description: Split uncommitted work into small commits by function and layer, in dependency order (docs, shared/platform, backend module, frontend, infra/deploy, tests), with the HRM commit message format. Use when the user asks to commit, "commit giúp tôi", "tách commit", split changes into commits, or push a batch of work.
---

# commit-split

HRM's `CLAUDE.md` has no separate "Commit" section, so this skill holds the commit rules. Rules from `CLAUDE.md` that decide which files must be committed together are listed in §2. This skill does the splitting.

## 1. Look before committing

1. `git branch --show-current`. If it is `main`, create a branch first (`git switch -c <type>/<short-name>`) and say so.
2. `git status --short --untracked-files=all` and `git diff --stat`. Also run `git diff --cached --stat`: if something is already staged, keep it as its own group or ask.
3. Separate **your** changes from other work in the tree (other sessions, other people). Check each file's hunks, not only its name. If a file holds both your hunk and someone else's hunk, commit only your hunk by building the blob from `HEAD` plus your edits:

   ```bash
   git show HEAD:<path> > "$SCRATCH/base"        # $SCRATCH = the session scratchpad directory
   # apply only your edits to $SCRATCH/base
   sha=$(git hash-object -w "$SCRATCH/base")
   git update-index --cacheinfo 100644,"$sha",<path>
   ```

   For a new file, there is no `HEAD` version: hash your part of the file the same way. Interactive staging (`git add -p`) does not work here. Never use `git add -A`, `git add .` or `git commit -a`.
4. Never commit secrets or local output: `.env*` (except `.env.example`), key files (`*.pem`, `id_*`), `.claude/settings.local.json`, `appsettings.*.local.json`, database dumps, `deployments/logs/*`, `bin/`, `obj/`, `dist/`, `node_modules/`. Run `git check-ignore -v <path>` before adding anything unusual. If such a file is untracked and not ignored, leave it out and propose a `.gitignore` rule.

## 2. Group

**Order by dependency first.** Before ordering, write down what each change needs: a type, a DTO field, an EF Core migration, a settings key, an `IFileStorage` or other abstraction, an OpenAPI operation, a spec decision, a design token. The item that is needed goes first; the commit that uses it comes after. Only when no dependency links two groups, use the layer order below.

Group by **function first** (one feature, fix or decision), then by layer inside the function:

| Order | Layer | Typical files |
|---|---|---|
| 1 | docs and contracts | `*/docs/specs/**`, `requirements/**`, `*/docs/api/openapi.yaml`, `*/docs/architecture/**`, `architecture/**`, `design-system/**` |
| 2 | shared and platform | `src/Shared/**`, `src/Platform/**`, `src/Host/**` (pipeline, options, service defaults) |
| 3 | backend module | `src/Modules/<Module>/**`: Domain → Infrastructure (EF mapping, migration) → Features (slice: endpoint, handler, validator) |
| 4 | frontend | `src/hrm-web/src/**` (`shared/` before `modules/<module>/`), `package.json` with `package-lock.json` |
| 5 | infra and deploy | `deployments/**`, `.github/**`, `src/docker-compose*.yml`, `src/scripts/**`, `.gitignore`, `.gitattributes` |
| 6 | tests | `src/Tests/**`, frontend `*.test.*` |

Files that must be in the same commit (from `CLAUDE.md`):

| Together | Rule |
|---|---|
| DTO change + `src/hrm-web/src/shared/api/generated/api-models.ts` + `.api-sync/` | §12.1 |
| `design-system/tokens.css` + `tokens.json` + `hrm/CLAUDE.md` + `design/ui-ux/CLAUDE.md` | §10 |
| A moved or renamed file + every link fixed for it, across both modules | §11.4 |
| A new or renamed spec folder + the module's `specs/README.md` index row | §11.2 |
| An entity change + its EF Core migration | — |
| `openapi.yaml` change + regenerated `permissions.md` (`tools/docs/gen-permissions.mjs`) | — |

Rules for the groups:

- One commit = one function. Do not mix two features, or a feature and an unrelated fix, in one commit.
- A commit must not depend on a later commit. Every type, field, argument and route it uses must already exist in an earlier commit or in `HEAD`.
- Each commit must stand alone: at that commit the solution builds and the imports resolve. For a risky commit, export it and build it outside the working tree: `git checkout-index -a --prefix="$SCRATCH/c1/"` after staging, then `dotnet build "$SCRATCH/c1/src/HRM.slnx"`.
- Configuration a feature needs (`appsettings*.json`, `.env.example`, compose variables) goes with that feature. A configuration change on its own gets `[infra]` or `[chore]`.
- Tests come last, after the code they test: in the same commit as that code or right after it, never before.
- A small fix found on the way (broken link, typo, line endings) is its own commit.

## 3. Message

Format used in this repository (`git log --format=%s`):

```text
[area][module] short summary, imperative, lower case, under 72 characters

Body: what changed and why, wrapped at about 72, one bullet per point.
Name the decision, rule or spec it follows by ID instead of restating it
(for example FEAT-ONB-001, BR-OFB-08, ADR-026, arc42 §7.4, DEP-Q1).

<Co-Authored-By line from the current system reminder>
```

- `area`: `backend`, `frontend`, `platform`, `shared`, `infra`, `deploy`, `docs`, `spec`, `arch`, `archive`, `design`, `test`, `chore`.
- `module`: `onboarding`, `offboarding`, `ticket`, `infringement`; leave it out when the change is cross-module.
- One to three tags, most general first: `[backend][onboarding]`, `[docs][onboarding][offboarding]`, `[infra][deploy]`.
- English only; Vietnamese UI labels inside backticks are fine. No personal data, no secrets.
- Never use vague subjects (`update`, `fix bug`, `wip`).
- Use the Co-Authored-By line from the current system reminder, not one copied from an older commit.

## 4. Commit and check

For each group, in order:

1. Stage explicit paths: `git add -- <path> …` (or the `update-index` method from §1.3).
2. `git diff --cached --stat`: only this group's files may appear.
3. Run the check that fits the group:

   | Group touches | Check |
   |---|---|
   | `src/**/*.cs`, `*.csproj` | `dotnet build src/HRM.slnx -c Release`; `dotnet test src/HRM.slnx` when tests or domain logic changed |
   | `src/hrm-web/**` | `npm run lint && npm run build` in `src/hrm-web` |
   | Backend DTOs | `python tools/api_sync/api_sync.py check`; exit 1 → `sync` and add the output to the same commit |
   | Markdown | `node tools/docs/check-links.mjs <changed folders>` |
   | `onboarding/docs/api/openapi.yaml` | `node tools/docs/gen-permissions.mjs onboarding/docs/api/openapi.yaml onboarding/docs/permissions.md --check` |
   | `deployments/scripts/*.sh` | `bash -n` on each; new scripts `git update-index --chmod=+x` |
   | `deployments/compose/*` | `docker compose --env-file <filled copy of .env.example> -f deployments/compose/docker-compose.server.yml --profile tools config --quiet` |

   A failure caused by this group: fix it and stage the fix in the same group. A failure that existed before: commit anyway and report it.
4. `git commit -q -F -` with a heredoc, so line breaks survive.
5. After each commit, `git diff --cached --stat` must be empty.
6. If a pre-commit hook fails, the commit did not happen: fix, stage again, commit again. Never `--amend`, never `--no-verify`.

At the end, `git status --short` should show only the files you intentionally left out. Do not push unless the user asks.

## 5. Report

List the commits in order with hash, tags and summary; the checks that ran and their result; anything left uncommitted and why; and any older failure you found. Offer the next step: push and open a pull request, or record the work with the `worklog-from-commits` skill.
