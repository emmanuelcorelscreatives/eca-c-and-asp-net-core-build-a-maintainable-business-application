# L48 release assembly starter — local source, no packaged app

This directory contains the five document roles from the original L48 kit. It
is **not** the assembled package. Use the [integrated setup](../../START-HERE.md),
[Identity fixture](../../IDENTITY-AND-ROLES.md) and [target crosswalk](../../deployment-contracts/README.md).
The corresponding native release/Compose prerequisites are not supplied. Don't
apply the saved `/health/ready` port 8080, Production/fixed URL, single migration
context, or one-file backup recipe to this integrated application.

## Acceptance sequence for an authorized later rehearsal

1. Settle source and all maintained docs, record full clean commit and SDK; keep
   revision in an external evidence entry/`commit.txt`, not a tracked self-hash.
   Record target, actual artifact ID/hash and packaging tool when built. Use a
   fresh staging directory; the saved `out/` path is example, not a promise that
   it is ignored. Keep outputs, both DBs and evidence private; don't copy build
   directories or prior logs blindly into a learner package.
2. Obtain matching Release test command, exit status and counts for that revision
   using the integrated setup's commands when authorized. Stop on failed/skipped
   required checks. If an actual publish is required, capture transcript, artifact
   contents and checksum in the build record and test the correct artifact with
   its content root/target configuration. A source checkout and `dotnet run` do not
   fulfill `app/` published-artifact acceptance. No publish command was run here.
3. Consult the handover for both migrations, fixture identity and emitted local
   origin. Compare `/version` and `/health/ready` to records for the same target,
   not the saved fixed values. Exercise the purchase journey in [the ledger](EVIDENCE.md).
   Keep readiness, mutation and denial evidence separate.
4. Match `START-HERE.md`, `EVIDENCE.md`, `DECISIONS.md`, `RECOVERY.md`, `HANDOVER.md`,
   `commit.txt`, numbered evidence and `app/` to the actual same release. Preserve
   link targets if copying source docs or rewrite to working package paths. Review
   for credentials, sensitive data, stale captures and unresolved scope. Archive
   and checksum the actual package only after the original L48 checks pass.
5. Hand that release to an independent reviewer under [L49](../INDEPENDENT-REVIEW.md).
   A source archive, these starter docs, or a static link check is not a released
   artifact, safe operation proof or successful handover.
