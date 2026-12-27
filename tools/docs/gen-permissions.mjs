#!/usr/bin/env node
// Generates the role x operation x data-scope matrix of a module from its OpenAPI contract.
//
// Source of truth: the `x-roles` and `x-scope` extensions on each operation in openapi.yaml.
// The script rewrites only the block between the GENERATED markers in the target Markdown file,
// so the hand-written parts of permissions.md (roles, scopes, notes) are kept.
//
// Usage (from hrm/):
//   node tools/docs/gen-permissions.mjs onboarding/docs/api/openapi.yaml onboarding/docs/permissions.md
//   node tools/docs/gen-permissions.mjs <openapi.yaml> <permissions.md> --check   # exit 1 if out of date
//
// No dependencies: the parser reads only the subset of YAML that the HRM contracts use
// (two-space indent, `x-roles` as a block or flow list, `x-scope` as a scalar).

import { readFileSync, writeFileSync } from "node:fs";

const BEGIN = "<!-- BEGIN GENERATED: permissions -->";
const END = "<!-- END GENERATED: permissions -->";

const [, , specPath, mdPath, flag] = process.argv;
if (!specPath || !mdPath) {
  console.error("Usage: node tools/docs/gen-permissions.mjs <openapi.yaml> <permissions.md> [--check]");
  process.exit(2);
}

function parseOperations(yaml) {
  const ops = [];
  let path = "";
  let current = null;
  let inRoles = false;
  for (const line of yaml.split(/\r?\n/)) {
    let m;
    if ((m = line.match(/^  (\/\S+):\s*$/))) { path = m[1]; current = null; continue; }
    if ((m = line.match(/^    (get|post|put|patch|delete):\s*$/))) {
      current = { method: m[1].toUpperCase(), path, roles: [], scope: "", summary: "", op: "" };
      ops.push(current);
      inRoles = false;
      continue;
    }
    if (!current) continue;
    if (inRoles) {
      if ((m = line.match(/^      - (\S+)/))) { current.roles.push(m[1]); continue; }
      inRoles = false;
    }
    if ((m = line.match(/^      operationId:\s*(\S+)/))) current.op = m[1];
    else if ((m = line.match(/^      summary:\s*(.*)$/))) current.summary = m[1].replace(/^['"]|['"]$/g, "");
    else if ((m = line.match(/^      x-scope:\s*(.*)$/))) current.scope = m[1].trim();
    else if ((m = line.match(/^      x-roles:\s*(\[.*\])?\s*$/))) {
      if (m[1]) current.roles = m[1].replace(/[[\]\s]/g, "").split(",").filter(Boolean);
      else inRoles = true;
    }
  }
  return ops.filter((o) => o.op);
}

function tagOf(path) {
  const parts = path.split("/").filter(Boolean);
  return parts.length > 1 && !parts[1].startsWith("{") ? `${parts[0]}/${parts[1]}` : parts[0];
}

function render(ops) {
  const roles = [...new Set(ops.flatMap((o) => o.roles))];
  const header = `| Operation | ${roles.map((r) => `\`${r}\``).join(" | ")} | Scope (\`x-scope\`) |`;
  const sep = `|---|${roles.map(() => ":---:").join("|")}|---|`;
  const groups = new Map();
  for (const o of ops) {
    const g = tagOf(o.path);
    if (!groups.has(g)) groups.set(g, []);
    groups.get(g).push(o);
  }
  const out = [
    BEGIN,
    "",
    `Generated from \`${specPath.replace(/\\/g, "/")}\` by \`tools/docs/gen-permissions.mjs\`. ${ops.length} operations, ${roles.length} roles. Do not edit this block by hand.`,
    "",
    "✓ = the role may call the operation. The data the call may touch is limited by the scope column; `all` = single-role operation with no row filter. **not declared** = several roles may call it but the contract has no `x-scope`: the scope rule must be added to openapi.yaml (see PERM-*-Q in the open questions).",
    "",
  ];
  for (const [g, list] of groups) {
    out.push(`### \`/${g}\``, "", header, sep);
    for (const o of list) {
      const cells = roles.map((r) => (o.roles.includes(r) ? "✓" : ""));
      const scope = o.scope ? o.scope.replace(/\|/g, "\\|") : (o.roles.length > 1 ? "**not declared**" : "all");
      out.push(`| \`${o.op}\` — ${o.summary.replace(/\|/g, "\\|")} | ${cells.join(" | ")} | ${scope} |`);
    }
    out.push("");
  }
  out.push(END);
  return out.join("\n");
}

const ops = parseOperations(readFileSync(specPath, "utf8"));
const md = readFileSync(mdPath, "utf8");
const nl = md.includes("\r\n") ? "\r\n" : "\n";
const start = md.indexOf(BEGIN);
const end = md.indexOf(END);
if (start < 0 || end < start) {
  console.error(`Markers not found in ${mdPath}. Add:\n${BEGIN}\n${END}`);
  process.exit(2);
}
const block = render(ops).replace(/\n/g, nl);
const next = md.slice(0, start) + block + md.slice(end + END.length);

if (flag === "--check") {
  if (next !== md) {
    console.error(`${mdPath} is out of date. Run without --check to regenerate.`);
    process.exit(1);
  }
  console.log(`${mdPath} is up to date (${ops.length} operations).`);
} else {
  writeFileSync(mdPath, next);
  console.log(`Wrote ${ops.length} operations to ${mdPath}.`);
}
