# 41. Migration recovery

[Course index](../../../../README.md)

## Learning objective

Document and rehearse a restore, rollback-compatible, or forward-fix response for a failed database migration scenario.

## Materials

- [seed.sql](resources/01-seed.sql) — Create a disposable, known pre-change purchase-request database for the rehearsal.
- [partial-change.sql](resources/02-partial-change.sql) — Model a manually applied schema change that stops after a prior statement has taken effect.
- [recovery-runbook.md](resources/03-recovery-runbook.md) — Record the decision, rehearsal commands, observations, and conditions for returning a database to service.

## Offline runnable fixture and expected evidence

The saved SQL downloads contain metadata headers; they are not directly executable
SQL files. Follow the [offline recovery walkthrough](../../../../practice/recovery/README.md)
for checked extraction, disposable setup, backup/partial-change/restore observations,
a later-write control and nine bounded tests. The originals above remain unchanged.
This standalone SQLite rehearsal does not validate integrated app or hosted recovery.

## Check your understanding

You now have a defensible response to a failed schema change instead of relying on an untested rollback assumption.

## Next lesson

Next, you will deploy the application, run a smoke test, and rehearse a failed-change recovery exercise.
