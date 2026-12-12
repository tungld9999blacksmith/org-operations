"""Load an OpenAPI document and index its component schemas as API models.

A "model" is an entry of ``components.schemas``. Each model gets a role:
``input`` if it is reachable from a request body, ``output`` if it is
reachable from a 2xx response body (both is possible), ``unused`` otherwise.

Works with OpenAPI 3.0 and 3.1, as produced by Microsoft.AspNetCore.OpenApi
(``/openapi/v1.json``) and by the HRM contract files.
"""

from __future__ import annotations

import fnmatch
import json
import re
import urllib.request
from collections import Counter
from dataclasses import dataclass, field
from pathlib import Path
from typing import Any

REPO_ROOT = Path(__file__).resolve().parents[2]
HTTP_METHODS = ("get", "put", "post", "delete", "patch", "options", "head", "trace")


# ---------------------------------------------------------------------------
# Loading
# ---------------------------------------------------------------------------
def load_spec(source: str) -> dict[str, Any]:
    """``source`` is an http(s) URL or a path to a JSON file."""
    if source.startswith(("http://", "https://")):
        with urllib.request.urlopen(source, timeout=15) as resp:
            return json.load(resp)
    return json.loads(Path(source).read_text(encoding="utf-8-sig"))


# ---------------------------------------------------------------------------
# Index
# ---------------------------------------------------------------------------
@dataclass
class Endpoint:
    method: str
    path: str
    summary: str
    tags: list[str]
    inputs: set[str] = field(default_factory=set)  # models used directly by the request body
    outputs: set[str] = field(default_factory=set)  # models used directly by 2xx response bodies
    parameters: list[dict[str, Any]] = field(default_factory=list)

    @property
    def key(self) -> str:
        return f"{self.method.upper()} {self.path}"


@dataclass
class Model:
    name: str  # component name in the spec, e.g. "Microsoft.Foo.TemplateDto"
    ts_name: str  # identifier used in generated TypeScript, e.g. "TemplateDto"
    schema: dict[str, Any]
    roles: set[str] = field(default_factory=set)  # {"input", "output"}
    used_by: list[tuple[str, str]] = field(default_factory=list)  # (endpoint key, role)

    @property
    def kind(self) -> str:
        if not self.roles:
            return "unused"
        return "both" if len(self.roles) == 2 else next(iter(self.roles))

    @property
    def description(self) -> str:
        # Only `description` is useful; a schema `title` is just the class name.
        return (self.schema.get("description") or "").strip()


def ref_name(ref: str) -> str:
    return ref.rsplit("/", 1)[-1]


def direct_refs(node: Any) -> set[str]:
    """Names of every component referenced anywhere inside ``node``."""
    found: set[str] = set()
    stack = [node]
    while stack:
        cur = stack.pop()
        if isinstance(cur, dict):
            ref = cur.get("$ref")
            if isinstance(ref, str):
                found.add(ref_name(ref))
            stack.extend(cur.values())
        elif isinstance(cur, list):
            stack.extend(cur)
    return found


def closure(names: set[str], schemas: dict[str, Any]) -> set[str]:
    """``names`` plus every component they reference, transitively."""
    result: set[str] = set()
    todo = list(names)
    while todo:
        name = todo.pop()
        if name in result or name not in schemas:
            continue
        result.add(name)
        todo.extend(direct_refs(schemas[name]) - result)
    return result


def ts_identifier(name: str) -> str:
    """``Template-Dto`` / ``PagedResult`1`` -> ``TemplateDto`` / ``PagedResult1``."""
    parts = [p for p in re.split(r"[^0-9A-Za-z]+", name) if p]
    ident = "".join(p[:1].upper() + p[1:] for p in parts) or "Model"
    return f"_{ident}" if ident[0].isdigit() else ident


def assign_ts_names(names: list[str]) -> dict[str, str]:
    """Pick a unique TypeScript identifier for every component name.

    .NET may qualify a schema with its namespace (``HRM.Onboarding.TemplateDto``).
    The short class name (``TemplateDto``) is used when it is unambiguous;
    otherwise the whole qualified name is used (``HRMOnboardingTemplateDto``).
    """
    short = {n: ts_identifier(n.rsplit(".", 1)[-1]) for n in names}
    counts = Counter(short.values())
    result: dict[str, str] = {}
    used: set[str] = set()
    for name in sorted(names):
        ts = short[name] if counts[short[name]] == 1 else ts_identifier(name)
        base, n = ts, 2
        while ts in used:  # last-resort guard against collisions
            ts, n = f"{base}{n}", n + 1
        used.add(ts)
        result[name] = ts
    return result


def _content_refs(content: dict[str, Any] | None) -> set[str]:
    refs: set[str] = set()
    for media in (content or {}).values():
        refs |= direct_refs(media.get("schema", {}))
    return refs


def index_spec(spec: dict[str, Any]) -> tuple[dict[str, Model], list[Endpoint]]:
    schemas: dict[str, Any] = spec.get("components", {}).get("schemas", {})
    ts_names = assign_ts_names(list(schemas))

    models: dict[str, Model] = {
        name: Model(name=name, ts_name=ts_names[name], schema=schemas[name]) for name in sorted(schemas)
    }

    endpoints: list[Endpoint] = []
    for path, item in spec.get("paths", {}).items():
        shared_params = item.get("parameters", [])
        for method in HTTP_METHODS:
            op = item.get(method)
            if op is None:
                continue
            ep = Endpoint(
                method=method,
                path=path,
                summary=(op.get("summary") or "").strip(),
                tags=op.get("tags", []),
                parameters=shared_params + op.get("parameters", []),
            )
            ep.inputs = _content_refs(op.get("requestBody", {}).get("content"))
            # Only success responses are the output contract. Error responses are
            # ProblemDetails for every endpoint, so counting them would mark it as
            # output everywhere.
            for code, resp in op.get("responses", {}).items():
                if str(code).startswith("2"):
                    ep.outputs |= _content_refs(resp.get("content"))
            endpoints.append(ep)

            for role, roots in (("input", ep.inputs), ("output", ep.outputs)):
                for name in closure(roots, schemas):
                    models[name].roles.add(role)
                    models[name].used_by.append((ep.key, role))
    return models, endpoints


def select_models(
    models: dict[str, Model],
    endpoints: list[Endpoint],
    *,
    patterns: list[str] | None = None,
    tags: list[str] | None = None,
    kind: str = "all",
) -> tuple[set[str], list[str]]:
    """Pick models, then add their dependencies so the output always compiles.

    Returns ``(selected names, patterns that matched nothing)``.
    """
    candidates = set(models)
    if kind in ("input", "output"):
        candidates = {n for n in candidates if kind in models[n].roles}
    schemas = {n: m.schema for n, m in models.items()}
    if tags:
        wanted = {t.lower() for t in tags}
        tagged: set[str] = set()
        for ep in endpoints:
            if wanted & {t.lower() for t in ep.tags}:
                tagged |= ep.inputs | ep.outputs
        candidates &= closure(tagged, schemas)

    unmatched: list[str] = []
    if patterns:
        picked: set[str] = set()
        for pat in patterns:
            hits = {
                n
                for n in candidates
                if fnmatch.fnmatch(n.lower(), pat.lower())
                or fnmatch.fnmatch(models[n].ts_name.lower(), pat.lower())
            }
            if not hits:
                unmatched.append(pat)
            picked |= hits
        candidates = picked
    return closure(candidates, schemas), unmatched


def find_model(models: dict[str, Model], name: str) -> Model | None:
    lowered = name.lower()
    for m in models.values():
        if lowered in (m.name.lower(), m.ts_name.lower()):
            return m
    return None
