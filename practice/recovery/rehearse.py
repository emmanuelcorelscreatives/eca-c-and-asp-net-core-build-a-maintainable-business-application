#!/usr/bin/env python3
"""Offline lesson 41: prove partial DDL, backup restoration and recovery-point limits.

Only freshly allocated temporary SQLite files are opened; no caller DB is accepted.
"""
from __future__ import annotations

import argparse
from datetime import datetime, timezone
import hashlib
import json
from pathlib import Path
import sqlite3
import tempfile

REPO = Path(__file__).resolve().parents[2]
SOURCES = REPO / "modules/08/lessons/41-migration-recovery/resources"
SEED = "01-seed.sql"
CHANGE = "02-partial-change.sql"
STAMP = "Verified course plan date: 2026-11-04"
BASE_ROWS = [[101, "Draft", "sample-requester"]]
BASE_COLUMNS = ["RequestId", "Status", "RequestedBy"]


class RehearsalError(RuntimeError):
    """An unexpected failure, not the deliberately injected teaching failure."""


def require(condition: bool, message: str) -> None:
    if not condition:
        raise RehearsalError(message)


def load_saved_sql(path: Path, expected_resource: str) -> str:
    """Remove only the known saved-download prose wrapper; keep all SQL unchanged."""
    text = path.read_text(encoding="utf-8")
    lines = text.splitlines(keepends=True)
    require(len(lines) > 6 and lines[0].startswith("C# and ASP.NET Core:") and
            lines[1].strip() == f"Resource: {expected_resource}" and
            lines[2].startswith("Purpose: ") and not lines[3].strip(),
            f"Unexpected saved-resource header: {path.name}; inspect source, do not guess.")
    require(lines[-1].strip() == STAMP, f"Unexpected saved-resource footer: {path.name}")
    body = "".join(lines[4:-1]).rstrip() + "\n"
    require(body.startswith("CREATE TABLE" if expected_resource == "seed.sql" else "ALTER TABLE"),
            f"Unexpected SQL start: {path.name}")
    return body


def state(db: sqlite3.Connection) -> dict:
    return {
        "columns": [r[1] for r in db.execute("PRAGMA table_info(PurchaseRequests)")],
        "rows": [list(r) for r in db.execute(
            "SELECT RequestId, Status, RequestedBy FROM PurchaseRequests ORDER BY RequestId")],
        "integrity": db.execute("PRAGMA integrity_check").fetchone()[0],
    }


def baseline(value: dict) -> bool:
    return value == {"columns": BASE_COLUMNS, "rows": BASE_ROWS, "integrity": "ok"}


def fail_partway(db: sqlite3.Connection, sql: str) -> str:
    # Autocommit is intentional: the first ALTER survives the second statement's failure.
    try:
        db.executescript(sql)
    except sqlite3.OperationalError as error:
        message = str(error)
        require("NotAColumn" in message and "no column named" in message,
                f"Unexpected SQL error (not the teaching case): {message}")
        require(state(db)["columns"] == BASE_COLUMNS + ["RecoveryNote"],
                "Failure was not the expected partial DDL state.")
        return message
    raise RehearsalError("The deliberately invalid statement unexpectedly succeeded.")


def run(late_write: bool = False) -> dict:
    seed = load_saved_sql(SOURCES / SEED, "seed.sql")
    change = load_saved_sql(SOURCES / CHANGE, "partial-change.sql")
    receipt = {
        "exercise": "lesson41-offline-sqlite-recovery",
        "started_utc": datetime.now(timezone.utc).isoformat(),
        "sqlite_version": sqlite3.sqlite_version,
        "scope": "disposable standalone teaching schema; not EF/application/hosted recovery",
        "source_sha256": {name: hashlib.sha256((SOURCES / name).read_bytes()).hexdigest()
                          for name in (SEED, CHANGE)},
        "late_write_scenario": late_write,
    }
    with tempfile.TemporaryDirectory(prefix="lesson41-recovery-") as directory:
        work = Path(directory)
        # All connections use nested context managers that explicitly close SQLite handles.
        from contextlib import closing
        with closing(sqlite3.connect(work / "failed.db", isolation_level=None)) as failed:
            failed.executescript(seed)
            receipt["before"] = state(failed)
            require(baseline(receipt["before"]), "Seed did not create the documented baseline.")
            with closing(sqlite3.connect(work / "before-change.db", isolation_level=None)) as backup:
                failed.backup(backup)
            # Reopen backup independently, not just the source connection's cached state.
            with closing(sqlite3.connect(work / "before-change.db", isolation_level=None)) as backup:
                receipt["backup"] = state(backup)
                require(baseline(receipt["backup"]), "Backup baseline/integrity verification failed.")
                receipt["backup_sha256"] = hashlib.sha256((work / "before-change.db").read_bytes()).hexdigest()
                receipt["expected_teaching_error"] = fail_partway(failed, change)
                if late_write:
                    failed.execute("INSERT INTO PurchaseRequests VALUES (102, 'Submitted', 'post-backup-fixture', 'after snapshot')")
                receipt["failed_state"] = state(failed)
                with closing(sqlite3.connect(work / "restored.db", isolation_level=None)) as restored:
                    backup.backup(restored)
                    receipt["restored"] = state(restored)
                    require(baseline(receipt["restored"]), "Restored schema/data do not match backup.")
                    ids = {r[0] for r in receipt["restored"]["rows"]}
                    receipt["writes_not_in_backup"] = [r for r in receipt["failed_state"]["rows"] if r[0] not in ids]
                    require(len(receipt["writes_not_in_backup"]) == int(late_write),
                            "Unexpected post-backup write reconciliation result.")
                require(state(failed) == receipt["failed_state"], "Restoration changed retained failed state.")
                require(hashlib.sha256((work / "before-change.db").read_bytes()).hexdigest() == receipt["backup_sha256"],
                        "Backup bytes changed during rehearsal.")
        receipt["retained_failed_state_unchanged"] = True
        receipt["restored_to_separate_file"] = True
    receipt["temporary_files_removed"] = not work.exists()
    require(receipt["temporary_files_removed"], "Temporary cleanup failed.")
    receipt["outcome"] = "expected-failure-and-recovery-observed"
    receipt["resume_application_authorized"] = False
    return receipt


def main() -> None:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--late-write", action="store_true", help="Demonstrate one later write absent from the restored snapshot")
    args = parser.parse_args()
    # A source/backup/integrity failure propagates as nonzero; only the precise injected error is accepted.
    print(json.dumps(run(args.late_write), indent=2))


if __name__ == "__main__":
    main()
