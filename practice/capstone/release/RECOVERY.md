# Recovery decision and stop record — not cutover authorization

Stop on mismatched `/version`, wrong target or database pair, pending migration,
readiness failure, unauthorized state change, failed smoke, or unreviewed backup.
Preserve the actual symptom, UTC time, exact revision/artifact, route/status and
redacted evidence. Read the two context inventories against the intended files;
check launch origin/content root and configuration key names before concluding
schema corruption. Keep the first failure, not just a later success. No automatic
retry of workflow writes, startup migration, schema downgrade, volume deletion,
or editing history. The operator can stop only the owned disposable app; the
data owner must approve any schema, restore or recovery-point decision.

**Local configuration rehearsal (future isolated session):** choose the wrong-file
scenario in the existing exercise guide, with a fresh empty disposable business
file and the intended Identity file. Record expected 503 while the app can still
report version; stop it, restore the original configured pair without migrating
the wrong file, restart and read the new printed origin. Compare `/version`,
both histories, readiness and the same prior request/audit. If it doesn't match,
stop and preserve evidence. This is configuration recovery, not backup restore.

**Paired restore:** before a real rehearsal plan custody, consistent recovery
point and maintenance/quiet window for both stores, record protected locations,
retention and checksum, and use reviewed SQLite backup tooling. Two independently
copied files while writes occur are not a known consistent pair. Prefer isolated
restore destinations; verify both integrity and migration histories, account IDs
and roles, corresponding requester/audit IDs and read/decision smoke before any
use. Track later writes and reconcile under owner approval. No tested paired-store
restore or schedule is provided. The standalone [L41 drill](../../recovery/README.md) verifies
only its own disposable teaching schema; do not use its SQL to recover this app.

**Native:** [L42 port / L43 image contracts](../../deployment-contracts/README.md)
require actual artifacts, target/provider procedures and compatibility evidence.
Neither release readiness nor recovery to service is authorized by this guide.
