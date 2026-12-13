C# and ASP.NET Core: Build a Maintainable Business Application — Lesson 41: Migration recovery
Resource: recovery-runbook.md
Purpose: Record the decision, rehearsal commands, observations, and conditions for returning a database to service.

# Migration recovery rehearsal — disposable SQLite database

Environment and database: migration-recovery-lab / recovery-lab.db
Affected application release and database migration in a real incident: [record identifiers]
Incident owner and person authorized to pause writes: [record names or roles]
Failure signal and captured error output: [attach actual output]

## Contain and assess
- [ ] Stop further attempts to apply the change; retain the failed database and error output.
- [ ] Identify the database, application release, last recorded migration, and observed schema. For an EF Core database, inspect __EFMigrationsHistory and compare it with the schema.
- [ ] Establish whether application writes occurred during the change or after the candidate backup. Record how those writes will be retained or reconciled.
- [ ] Check whether the previous application release can use the observed database state. Do not infer database recovery from application rollback.

## Safeguard before the change
- [ ] Record the backup location, creation time, access owner, retention, and intended recovery point.
- [ ] Check representative records and independently verify that the backup can be opened.

## Disposable rehearsal commands
Run from the migration-recovery-lab folder, with seed.sql and partial-change.sql saved there. Use a fresh folder so existing database files are not overwritten.

sqlite3 --version
sqlite3 recovery-lab.db ".read seed.sql"
sqlite3 recovery-lab.db "SELECT RequestId, Status, RequestedBy FROM PurchaseRequests;"
sqlite3 recovery-lab.db ".backup before-change.db"
sqlite3 before-change.db "SELECT RequestId, Status, RequestedBy FROM PurchaseRequests;"
sqlite3 before-change.db "PRAGMA integrity_check;"
sqlite3 -bail recovery-lab.db ".read partial-change.sql"
sqlite3 recovery-lab.db "SELECT name FROM pragma_table_info('PurchaseRequests') WHERE name='RecoveryNote';"
sqlite3 recovery-lab.db "SELECT RequestId, Status, RequestedBy FROM PurchaseRequests;"
sqlite3 before-change.db ".backup restored.db"
sqlite3 restored.db "PRAGMA integrity_check;"
sqlite3 restored.db "SELECT COUNT(*) FROM pragma_table_info('PurchaseRequests') WHERE name='RecoveryNote';"
sqlite3 restored.db "SELECT RequestId, Status, RequestedBy FROM PurchaseRequests;"

## Decision and evidence
Observed failure: [record actual error and command]
Observed failed-database schema and records: [record actual results]
Backup identity, time, integrity result, and representative records: [record actual results]
Writes later than the backup: [none in this rehearsal; document the real answer separately]
Chosen branch and reason: [restore to a separate file in this rehearsal]
Alternative forward-fix tested against a copy of failed state, if needed: [record plan and results]
Migration downgrade reviewed for provider support and data loss, if considered: [record plan and results]
Restored database checks and differences from pre-change state: [record actual results]
Application/schema compatibility check before reopening access: [record actual test]
Decision owner and authorization to resume writes: [record]

A restored snapshot does not contain writes made after its recovery point. Do not replace a live database with this practice command. Use the target environment’s separately tested restore, access-control, and cutover procedure.

Technical references for adapting the procedure: SQLite command-line shell ([sqlite.org](https://sqlite.org/cli.html?utm_source=openai)); SQLite backup behavior ([sqlite.org](https://sqlite.org/backup.html?utm_source=openai)); SQLite schema-change behavior ([sqlite.org](https://www.sqlite.org/lang_altertable.html?utm_source=openai)); EF Core migration transactions ([learn.microsoft.com](https://learn.microsoft.com/ef/core/managing-schemas/migrations/managing?utm_source=openai)); EF Core migration deployment and downgrade considerations ([learn.microsoft.com](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/applying?utm_source=openai)).

Verified course plan date: 2026-11-04