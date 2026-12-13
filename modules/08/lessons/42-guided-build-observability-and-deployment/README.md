# 42. Guided build: Observability and deployment

[Course index](../../../../README.md)

## Learning objective

Deploy the application to the tested target, verify it with a smoke test, and execute a documented failed-change recovery or forward-fix exercise.

## Materials

- [Local deployment command sheet](resources/01-Local-deployment-command-sheet.txt) — Provide the ordered Bash commands for the demonstrated local Linux deployment and controlled port-configuration recovery.
- [Local release and recovery record](resources/02-Local-release-and-recovery-record.txt) — Capture observed deployment and failed-change evidence without confusing a rehearsal with a hosted release.

## Choose the target before following commands

Use the [offline deployment contract exercise](../../../../practice/deployment-contracts/README.md).
The saved Linux artifact rehearsal expects a Production-compatible app and its
own URL/configuration. The integrated learner app uses Development, `Lab__Port`
and two SQLite stores. Do not copy the saved settings into it. This companion
checks the handoff without running either target.

## Check your understanding

Explain how artifact identity, readiness, migration state and the business smoke
result would be checked independently. Native publish/port recovery is not verified
by completing the offline exercise.

## Next lesson

Next, you will challenge the release record and prove that the running version and migration state can be traced and recovered.
