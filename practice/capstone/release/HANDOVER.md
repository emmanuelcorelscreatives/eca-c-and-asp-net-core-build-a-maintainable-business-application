# Operator handoff for the guarded learner app

Read [release start and gate](START-HERE.md) first. Match current commit and artifact
to the evidence pack. Compare SDK pin, cached dependencies/tool manifest and
actual setup with [integrated START-HERE](../../START-HERE.md); prerequisites are
not verified merely by reading the guide. No fixed port; configure Development,
`Lab__Enabled`, `Lab__Port` and **distinct absolute disposable paths** for
`ConnectionStrings__DefaultConnection` / `ConnectionStrings__LabIdentity`. Use the
project content root and the emitted loopback origin. Migrating and role grant
are explicit offline commands in the integrated docs, not side effects of startup.

| Owner in future rehearsal | Responsibilities and routine checks |
| --- | --- |
| Learner/operator | Checkout, config names/paths, launch and stop owned foreground process; read `/version` and `/health/ready`, keep protected redacted evidence |
| Fixture identity operator | Register synthetic users and assign role through documented offline command; sign in again after restart (ephemeral keys) |
| Data owner | Approve paired paths, `AppDbContext` in Infrastructure and `LabIdentityDbContext` in Web, migration inventory and any schema change; ensure compatible paired snapshots and reconcile writes |
| Build reviewer | Locked restore and exact-revision Release tests; disclose failures, skips, warnings, artifact provenance and runtime gaps |
| Independent reviewer | Run the documented path unaided in an approved fresh environment; preserve discrepancy and retry record |

Console output is the local diagnostic starting point. Record timestamp, route,
status and the `X-Correlation-ID` when returned; distinguish workflow events with
request ID/action from an actually matched request/exception scope. Don't infer
a correlation match across unrelated log lines. Identity failure, readiness 503,
connection error and wrong build are distinct symptoms. Choose no change until the
intended process/data and configuration are identified. See [RECOVERY](RECOVERY.md)
for stop/backup/restore/escalation; no real backup schedule, external operator,
log collector, credentials or hosted infrastructure is supplied. Record those
owners and their tested procedures separately if the target changes.
