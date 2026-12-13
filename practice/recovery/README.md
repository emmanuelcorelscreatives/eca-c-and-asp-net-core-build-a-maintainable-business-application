# Lesson 41 — offline failed-change and recovery cluster

This is a complete local fixture rehearsal of the saved lesson 41 SQL and runbook,
not an EF migration, integrated app restoration, container release, or live database
recovery. No .NET restore, account, network, shell sqlite3, or infrastructure is used.
Python 3.10+ with its standard-library `sqlite3` module is sufficient. Run from the
repository root; the script resolves its saved inputs relative to its own path.

## Setup and commands

```bash
python3 --version
python3 -c 'import sqlite3; print(sqlite3.sqlite_version)'
python3 practice/recovery/rehearse.py
python3 practice/recovery/rehearse.py --late-write
python3 -m unittest discover -s tests/offline -p 'test_recovery.py' -v
```

Use `python` instead of `python3` when that is your configured interpreter. No pip
installation or external package is needed. The script has no database-path option:
it allocates a fresh temporary folder, seeds its own files and removes them after
all connections close. It cannot be aimed at your learner or production database.
Both successful rehearsals return exit 0 and JSON to stdout. The new focused suite
has **9 checks**; no reason to replay the accepted Identity/.NET suite for this
independent cluster. Optional redirection into your own evidence folder preserves
JSON, not a reusable database. Do not replace successful prior course receipts.

## What runs, in order

1. Read the two immutable saved lesson downloads and hash their complete bytes.
   Their first three lines are metadata and the final line is a verification stamp,
   **not SQL**. Validate the exact wrapper before extracting its SQL body. Do not
   run `.read` on the saved wrapped file without this extraction step.
2. Create standalone `PurchaseRequests`, with one row `101, Draft, sample-requester`.
   Inspect columns, rows and integrity; use SQLite's backup API to take a snapshot.
   Close and independently reopen the snapshot and check the same baseline.
3. Run the saved `ALTER TABLE ... RecoveryNote` followed by its intentionally bad
   `INSERT ... NotAColumn`. Explicit autocommit means the first schema change
   remains when the second statement stops. This models the documented manual
   partial-change case, **not EF Core's usual transactional migration guarantee**.
4. Retain the failed state while restoring the backup to a **different** fixture
   file. Compare restored schema/data/integrity to the pre-change snapshot. Check
   retained failed state and backup hash were not changed. No writes are resumed.
5. Close every handle, remove temporary files, emit the bounded evidence summary.
   On unexpected exceptions the same temporary context still cleans up.

## Expected JSON and decision

| Field | Baseline run | `--late-write` run |
| --- | --- | --- |
| `before` and `backup` | three columns, one row 101, integrity `ok` | same |
| `expected_teaching_error` | `table PurchaseRequests has no column named NotAColumn` | same |
| `failed_state.columns` | original columns plus `RecoveryNote` | same |
| `failed_state.rows` | row 101 unchanged | rows 101 and 102 (`Submitted`, `post-backup-fixture`) |
| `restored` | equals baseline; no RecoveryNote | equals baseline; **row 102 absent** |
| `writes_not_in_backup` | empty | row 102 identified for reconciliation |
| `retained_failed_state_unchanged` | true | true |
| `temporary_files_removed` | true | true |
| `resume_application_authorized` | **false** | **false** |

Do not compare the entire receipt byte-for-byte: timestamps are observations and
SQLite-version/backup bytes may vary by runtime. Compare the schema and row
invariants, expected error, source hashes and cleanup checks. A backup checksum
identifies the snapshot; it does not on its own prove business compatibility.

For the original lesson 41 runbook, record the error, schema, baseline row,
snapshot identity/integrity, restored differences and post-snapshot writes from
these **actual** outputs. Decision: restore into an isolated file for inspection;
when later writes exist, retain the failed database and reconcile them before any
real recovery/cutover decision. There is no automatic merge or permission to reopen
an application here. Forward-fix and migration downgrade are not performed.

## Real defects versus intentional teaching failures

| Observation | Meaning / action |
| --- | --- |
| Raw saved `.sql` gives syntax error near `C` | Real packaging/setup obstacle: metadata is not SQL. Use checked extraction; retain original bytes |
| `NotAColumn` error **after** RecoveryNote exists | Exact planned teaching failure; expected only with matching partial schema |
| Error occurs before ALTER, typo, missing table, corrupt DB | Real failure, nonzero exit; do not record rehearsal success merely because an error occurred |
| Error removed from SQL | Teaching scenario no longer reproduced; fail rather than call it recovery |
| Restored data misses later write | Snapshot limitation, not a defect to hide; reconcile, do not blindly overwrite failed state |
| Original lesson 42 Production/ASPNETCORE_URLS commands fail against integrated app | Contract mismatch: integrated lab intentionally requires Development, Lab flag, paired DBs, `Lab__Port`, explicit EF contexts. Follow its START-HERE; never weaken guards to match standalone commands |
| Lesson 43 Docker/PostgreSQL commands unavailable | External practice-target prerequisite, not evidence that local SQLite recovery failed. Do not run infrastructure commands for this offline cluster |

## Scope and handover

Implementation: `rehearse.py`; named checks: `tests/offline/test_recovery.py`. Inputs:
`modules/08/lessons/41-migration-recovery/resources/01-seed.sql` and
`02-partial-change.sql`; decision guidance: original `03-recovery-runbook.md`.
The original files remain unchanged; the extracted SQL retains every body line,
including the deliberately bad statement. No new source schema is silently
substituted. Use lesson 44's matrix to label this **local standalone SQL recovery**,
not verified integrated application restore, browser smoke, hosted readiness,
lesson 43 image rollback, or a Stage 8 independent handover. Those remain open.
