# Archived code reference; requires other project modules and data. Do not execute as a standalone tutorial.
#!/usr/bin/env python3
"""Deterministic two-stage, source-aware read interface for Nexus agents.

search: compact location/identity map; get: bounded evidence chunks.
No LLM, inferred adoption state, file copies, or source writes.
"""
from __future__ import annotations

import argparse
import hashlib
import json
import re
import sqlite3
import sys
from contextlib import closing
from datetime import datetime, timezone
from pathlib import Path
from typing import Any

try:
    from nexus_lib.search import unified_search
except ModuleNotFoundError:
    from .nexus_lib.search import unified_search

MAX_LIMIT = 10
MAX_CHARS = 3200


def _version(path: Path, *, indexed: bool = False) -> str:
    if indexed:
        # Include WAL changes: the main DB mtime alone may lag committed writes.
        parts = []
        for item in (path, Path(str(path) + "-wal")):
            if item.exists():
                stat = item.stat()
                parts.append(f"{item.name}:{stat.st_size}:{stat.st_mtime_ns}")
        return hashlib.sha256("|".join(parts).encode()).hexdigest()[:16]
    return hashlib.sha256(path.read_bytes()).hexdigest()[:16]


def _source(path: Path | None, *, indexed: bool = False) -> dict[str, Any]:
    if path is None:
        return {"state": "not_configured"}
    if not path.is_file():
        return {"state": "unavailable", "location": str(path)}
    return {
        "state": "ok", "location": str(path),
        "freshness": "indexed_snapshot" if indexed else "live_read",
        "version": _version(path, indexed=indexed),
        "modified_at": datetime.fromtimestamp(path.stat().st_mtime, timezone.utc).isoformat(),
    }


def _json_object(path: Path) -> dict[str, Any]:
    value = json.loads(path.read_text(encoding="utf-8"))
    if not isinstance(value, dict):
        raise ValueError("source_invalid: expected a JSON object")
    return value


def _ctools(path: Path) -> list[dict[str, Any]]:
    records = _json_object(path).get("repos")
    if not isinstance(records, list) or any(not isinstance(item, dict) for item in records):
        raise ValueError("source_invalid: Ctools repos must be a list of objects")
    return records


def _collections(summaries: Path | None, transcripts: Path | None) -> dict[str, dict[str, str]]:
    merged: dict[str, dict[str, str]] = {}
    for key, path in (("summary", summaries), ("transcript", transcripts)):
        if path is not None and path.is_file():
            for ident, value in _json_object(path).items():
                if isinstance(value, str):
                    merged.setdefault(str(ident), {})[key] = value
    return merged


def _matches(value: str, query: str) -> bool:
    terms = re.findall(r"[^\s]+", query.casefold())
    return bool(terms) and all(term in value.casefold() for term in terms)


def discover_records(
    query: str, *, db: Path | None = None, registry: Path | None = None,
    summaries: Path | None = None, transcripts: Path | None = None, limit: int = 4,
) -> dict[str, Any]:
    if not query or not query.strip() or not 1 <= limit <= MAX_LIMIT:
        raise ValueError("invalid_query: non-empty query and limit 1..10 required")
    db, registry = Path(db) if db is not None else None, Path(registry) if registry is not None else None
    summaries = Path(summaries) if summaries is not None else None
    transcripts = Path(transcripts) if transcripts is not None else None
    sources = {
        "nexus": _source(db, indexed=True),
        "ctools": _source(registry),
        "collections": _source(summaries) if transcripts is None else _source(transcripts),
    }
    if summaries is not None and transcripts is not None:
        states = (_source(summaries), _source(transcripts))
        if all(s["state"] == "ok" for s in states):
            sources["collections"] = {
                "state": "ok", "freshness": "live_read",
                "location": [str(summaries), str(transcripts)],
                "version": ":".join(s["version"] for s in states),
                "modified_at": max(s["modified_at"] for s in states),
            }
        else:
            sources["collections"] = {"state": "partial" if any(s["state"] == "ok" for s in states) else "unavailable",
                                      "components": {"summaries": states[0], "transcripts": states[1]}}
    groups: dict[str, list[dict[str, Any]]] = {
        "research": [], "wiki": [], "video": [], "ai_session": [], "ctools": [], "collections": [],
    }
    if sources["nexus"]["state"] == "ok":
        for row in unified_search(db, query, max_results=limit * 12):
            group = row["layer"] if row["kind"] == "note" else row["kind"]
            if group not in groups or len(groups[group]) >= limit:
                continue
            ref = f"nexus:{row['kind']}:{row['external_id']}"
            if row["kind"] == "note":
                ref += f"#{row['segment_ordinal']}"
            if any(item["ref"] == ref for item in groups[group]):
                continue
            groups[group].append({
                "ref": ref, "title": (row["title"] or "")[:110],
                "location": row["source_path"] or row["external_id"],
                "kind": row["kind"], **({"layer": row["layer"], "heading": (row["heading_path"] or "")[:90]}
                                            if row["kind"] == "note" else {}),
            })
    if sources["ctools"]["state"] == "ok":
        for entry in _ctools(registry):
            name = entry.get("name")
            if not isinstance(name, str) or not name or len(groups["ctools"]) >= limit:
                continue
            searchable = " ".join(str(entry.get(k) or "") for k in ("name", "remote", "description"))
            if _matches(searchable, query):
                groups["ctools"].append({
                    "ref": f"ctools:{name}", "title": name,
                    "location": f"{registry}#repos/{name}",
                    "kind": "tool_record", "canonical_url": entry.get("remote") or None,
                })
    if sources["collections"]["state"] in {"ok", "partial"}:
        for ident, fields in sorted(_collections(summaries, transcripts).items()):
            if len(groups["collections"]) >= limit:
                break
            if any(_matches(value, query) for value in fields.values()):
                groups["collections"].append({
                    "ref": f"collections:{ident}", "title": f"Saved media {ident}",
                    "location": f"{summaries or transcripts}#{ident}",
                    "kind": "saved_media",
                })
    return {
        "schema_version": 1, "mode": "search", "query": query,
        "observed_at": datetime.now(timezone.utc).isoformat(),
        "sources": sources, "matches": [item for items in groups.values() for item in items],
        "bounded": {"per_group": limit, "groups": list(groups)},
        "next": "get <selected-ref> [--field summary|transcript|text|record] [--offset N]",
    }


def get_record(
    ref: str, *, db: Path | None = None, registry: Path | None = None,
    summaries: Path | None = None, transcripts: Path | None = None,
    field: str | None = None, offset: int = 0, max_chars: int = 1200,
    expect_version: str | None = None,
) -> dict[str, Any]:
    if offset < 0 or not 1 <= max_chars <= MAX_CHARS:
        raise ValueError("invalid_bounds: offset >= 0, max_chars 1..3200 required")
    if not isinstance(ref, str) or not ref:
        raise ValueError("invalid_ref")
    kind, sep, name = ref.partition(":")
    if not sep or not name or kind not in {"nexus", "ctools", "collections"}:
        raise ValueError("invalid_ref: only indexed source identities supported")
    location = ""
    record_field = field
    if kind == "nexus":
        if db is None or not Path(db).is_file():
            raise ValueError("source_unavailable: Nexus database")
        path = Path(db)
        version = _version(path, indexed=True)
        doc_kind, sep, identity = name.partition(":")
        if not sep or doc_kind not in {"note", "video", "ai_session"}:
            raise ValueError("invalid_ref")
        ordinal = None
        if doc_kind == "note":
            identity, sep, raw_ordinal = identity.rpartition("#")
            if not sep or not raw_ordinal.isdecimal():
                raise ValueError("invalid_ref: note segment ordinal required")
            ordinal = int(raw_ordinal)
        with closing(sqlite3.connect(path.resolve().as_uri() + "?mode=ro", uri=True)) as conn:
            conn.execute("PRAGMA query_only=ON")
            row = conn.execute(
                "SELECT id, source_path, title, summary, transcript, visual_text, raw_text "
                "FROM documents WHERE kind=? AND external_id=?", (doc_kind, identity),
            ).fetchone()
            if row is None:
                raise ValueError("ref_not_found")
            location = row[1] or identity
            if ordinal is not None:
                segment = conn.execute(
                    "SELECT text, heading_path, start_line, end_line FROM segments WHERE document_id=? AND ordinal=?",
                    (row[0], ordinal),
                ).fetchone()
                if segment is None:
                    raise ValueError("ref_not_found")
                content = segment[0]
                record_field = "text"
                detail = {"heading": segment[1], "start_line": segment[2], "end_line": segment[3]}
            else:
                available = {"summary": row[3] or "", "transcript": row[4] or "",
                             "visual_text": row[5] or "", "text": row[6] or ""}
                record_field = field or next((key for key, value in available.items() if value), "summary")
                if record_field not in available:
                    raise ValueError("invalid_field")
                content = available[record_field]
                detail = {"title": row[2]}
    elif kind == "ctools":
        if registry is None or not Path(registry).is_file():
            raise ValueError("source_unavailable: Ctools registry")
        path = Path(registry)
        version = _version(path)
        item = next((item for item in _ctools(path) if item.get("name") == name), None)
        if item is None:
            raise ValueError("ref_not_found")
        if field not in (None, "record"):
            raise ValueError("invalid_field")
        location, record_field = f"{path}#repos/{name}", "record"
        content = json.dumps({
            **item, "registry_status": item.get("registry_status") or "unverified",
            # Registry label is a claim, not an observed installation check.
            "installation_verified": None,
        }, ensure_ascii=False, sort_keys=True)
        detail = {"canonical_url": item.get("remote")}
    else:
        if field not in (None, "summary", "transcript"):
            raise ValueError("invalid_field")
        summary = Path(summaries) if summaries is not None else None
        transcript = Path(transcripts) if transcripts is not None else None
        if not ((summary is not None and summary.is_file()) or (transcript is not None and transcript.is_file())):
            raise ValueError("source_unavailable: Collections indexes")
        versions = [(_version(path) if path is not None and path.is_file() else "")
                    for path in (summary, transcript)]
        version = ":".join(versions) if summary is not None and transcript is not None else next(v for v in versions if v)
        fields = _collections(summary, transcript).get(name)
        if fields is None:
            raise ValueError("ref_not_found")
        record_field = field or ("summary" if fields.get("summary") else "transcript")
        if record_field not in fields:
            raise ValueError("field_unavailable")
        content = fields[record_field]
        location = f"{summary if record_field == 'summary' else transcript}#{name}"
        detail = {"available_fields": sorted(fields)}
    if expect_version is not None and version != expect_version:
        raise ValueError("source_changed: rediscover before interpreting evidence")
    return {
        "schema_version": 1, "mode": "get", "ref": ref,
        "location": location, "source_version": version, "field": record_field,
        "offset": offset, "content": content[offset:offset + max_chars],
        "next_offset": offset + max_chars if offset + max_chars < len(content) else None,
        "total_chars": len(content), **detail,
    }


def main(argv: list[str] | None = None) -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    commands = parser.add_subparsers(dest="mode", required=True)
    for command in ("search", "get"):
        sub = commands.add_parser(command)
        sub.add_argument("--db", type=Path)
        sub.add_argument("--registry", type=Path)
        sub.add_argument("--summaries", type=Path)
        sub.add_argument("--transcripts", type=Path)
        if command == "search":
            sub.add_argument("query")
            sub.add_argument("--limit", type=int, default=4)
        else:
            sub.add_argument("ref")
            sub.add_argument("--field")
            sub.add_argument("--offset", type=int, default=0)
            sub.add_argument("--max-chars", type=int, default=1200)
            sub.add_argument("--expect-version")
    args = vars(parser.parse_args(argv))
    mode = args.pop("mode")
    try:
        result = discover_records(**args) if mode == "search" else get_record(**args)
        print(json.dumps(result, ensure_ascii=False, separators=(",", ":")))
        return 0
    except (ValueError, OSError, sqlite3.Error, json.JSONDecodeError) as exc:
        print(json.dumps({"schema_version": 1, "mode": mode,
                          "error": {"code": type(exc).__name__, "message": str(exc)}},
                         ensure_ascii=False, separators=(",", ":")))
        return 2


if __name__ == "__main__":
    raise SystemExit(main())
