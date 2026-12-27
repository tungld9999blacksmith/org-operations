#!/usr/bin/env node
// Checks that relative links in Markdown files resolve to an existing file (and heading, for #anchors).
// CLAUDE.md §11.4: after moving or renaming a file, every link that points to it must resolve.
//
// Usage (from hrm/):
//   node tools/docs/check-links.mjs onboarding/docs offboarding/docs architecture   # folders or files
//   node tools/docs/check-links.mjs --no-anchors onboarding                          # skip #anchor checks
// Exit code 1 when at least one link is broken.

import { readFileSync, statSync, readdirSync, existsSync } from "node:fs";
import { join, dirname, resolve, extname } from "node:path";

const args = process.argv.slice(2);
const checkAnchors = !args.includes("--no-anchors");
const roots = args.filter((a) => !a.startsWith("--"));
if (roots.length === 0) {
  console.error("Usage: node tools/docs/check-links.mjs [--no-anchors] <dir|file>...");
  process.exit(2);
}

const SKIP_DIRS = new Set(["node_modules", ".git", "bin", "obj", "dist", "prototype-assets"]);

function walk(p, out) {
  const st = statSync(p);
  if (st.isFile()) {
    if (extname(p) === ".md") out.push(p);
    return;
  }
  for (const name of readdirSync(p)) {
    if (SKIP_DIRS.has(name)) continue;
    walk(join(p, name), out);
  }
}

// GitHub-style slug: lower case, drop punctuation except - and _, spaces to -.
function slug(text) {
  return text
    .trim()
    .toLowerCase()
    .replace(/<[^>]+>/g, "")
    .replace(/[`*_~[\]()]/g, (c) => (c === "_" ? "_" : ""))
    .replace(/[^\p{L}\p{N}\s_-]/gu, "")
    .replace(/\s/g, "-");
}

const anchorCache = new Map();
function anchorsOf(file) {
  if (anchorCache.has(file)) return anchorCache.get(file);
  const set = new Set();
  const counts = new Map();
  let inFence = false;
  for (const line of readFileSync(file, "utf8").split(/\r?\n/)) {
    if (/^```/.test(line)) inFence = !inFence;
    if (inFence) continue;
    const m = line.match(/^#{1,6}\s+(.*?)\s*#*\s*$/);
    if (!m) continue;
    const base = slug(m[1]);
    const n = counts.get(base) ?? 0;
    counts.set(base, n + 1);
    set.add(n === 0 ? base : `${base}-${n}`);
  }
  for (const m of readFileSync(file, "utf8").matchAll(/<a\s+(?:name|id)="([^"]+)"/g)) set.add(m[1]);
  anchorCache.set(file, set);
  return set;
}

const files = [];
for (const r of roots) walk(r, files);

let broken = 0;
let checked = 0;
for (const file of files) {
  const text = readFileSync(file, "utf8");
  let inFence = false;
  const lines = text.split(/\r?\n/);
  lines.forEach((line, i) => {
    if (/^```/.test(line)) inFence = !inFence;
    if (inFence) return;
    for (const m of line.matchAll(/\[[^\]]*\]\(([^)\s]+)(?:\s+"[^"]*")?\)/g)) {
      const target = m[1];
      if (/^(https?:|mailto:|tel:|data:)/i.test(target)) continue;
      checked++;
      const [rawPath, anchor] = target.split("#");
      const path = decodeURIComponent(rawPath);
      const abs = path ? resolve(dirname(file), path) : resolve(file);
      if (path && !existsSync(abs)) {
        console.log(`${file}:${i + 1}: missing file -> ${target}`);
        broken++;
        continue;
      }
      if (checkAnchors && anchor && extname(abs) === ".md" && statSync(abs).isFile()) {
        if (!anchorsOf(abs).has(anchor.toLowerCase())) {
          console.log(`${file}:${i + 1}: missing anchor -> ${target}`);
          broken++;
        }
      }
    }
  });
}

console.log(`${files.length} files, ${checked} relative links checked, ${broken} broken.`);
process.exit(broken > 0 ? 1 : 0);
