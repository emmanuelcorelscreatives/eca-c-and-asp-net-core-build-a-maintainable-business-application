# Guided builds, challenges and solution checks

Work in a disposable learner branch. Keep failing and corrected outputs with
`git rev-parse HEAD`, date, SDK version and the tested database environment.
Do not manufacture observations by copying the expectations below.

| Lessons | Exercise | Expected result and solution checkpoint |
| --- | --- | --- |
| 2–7 | Model two monitors at 125.50; then zero quantity and empty lines | Total 251; invalid states rejected. `DomainChecks.FoundationalValuesAndTotal` and Domain/PurchaseRequest.cs |
| 8–13 | Run normally, then set `Purchase__ApprovalLimit=0` in your terminal and restart | Normal requests work; bad config stops startup with a named error, no running app. Restore 10000. `InvalidApprovalLimitFailsAtStartup` |
| 14–19 | Begin two DbContexts on the same submitted row, approve in one and reject in the other | Second save throws DbUpdateConcurrencyException, final Approved with 3 audit entries and no losing actor. `DatabaseRejectsCompetingTrackedUpdateAndDoesNotAddLosingAudit` |
| 20–25 | Submit, approve, approve again; approve with total above configured limit; try whitespace reason | Valid state/history; repeat and invalid reason 400, stale version 409. State, version and audit unchanged on rejection. Domain and API tests |
| 26–31 | Alice accesses review page/direct API, Bob approves own request, Bob approves Alice's request | 403, 403, 403, then 200 respectively (valid CSRF on direct requests). `ValidationRoleAndSameRequesterPolicy`; [real local Identity exercise](IDENTITY-AND-ROLES.md), with fixture accounts only |
| 32–37 | Run suite twice on fresh temporary databases; introduce and undo a workflow defect | Both corrected runs 10/10. Mutation checks below prove tests can fail |
| 38–43 | Start on a fresh unmigrated DB; GET health; stop, run --migrate, restart | 503 then 200. `/version` reports environment/version; response includes correlation header. `ReadinessReflectsMigrationAndVersionIsReported`. Hosted deployment not exercised |
| 44–49 | Map these checks to lesson 44 matrix; perform browser and second-developer handover | Mark only actual observations verified. Keyboard/browser, hosted Identity and hosted recovery remain unverified until performed |

## Two bounded regression challenges

Run one mutation at a time in your private learner branch, then undo the edit
manually. Do not use a blanket reset on a checkout containing other work.

1. In `PurchaseRequest.Transition`, remove only the `Total > approvalLimit` guard.
   Run `dotnet test --filter FullyQualifiedName~LimitAndInvalidTransition`.
   Expected: the `Assert.Throws` fails. Restore guard; same test passes.
2. In `DifferentRequesterHandler`, remove only `&& id != resource.RequesterId`.
   Run `dotnet test --filter FullyQualifiedName~ValidationRoleAndSameRequesterPolicy`.
   Expected: self-approval test fails because policy no longer denies before the
   domain guard (domain still rejects with 400; expected 403). Restore; test passes.
3. Optional: remove `.IsConcurrencyToken()` in the mapping **and generate a
   corresponding disposable model/migration change**. Rerun the direct two-context
   test. Expected: assertion of DbUpdateConcurrencyException fails. Never mutate
   committed migrations or any shared database to run this optional exercise.

## Keyboard and protection review (manual; no automatic PASS)

Use lesson 45's original checklist. Tab/Shift+Tab through reason, approval,
rejection, return link; check visible focus and keyboard activation. Submit blank
reason: linked validation must appear, summary takes focus, no state change.
Enter text containing `<` and `&` as a reason: Razor must display the literal
characters. Open two review tabs; decide in one then submit the stale form in the
other: expect 409 and an explicit reload instruction, no second history entry. CSRF-free JSON POSTs
must be 400. Record browser/version, actual response and saved state after every
check. Integration markup assertions are NOT screen-reader/keyboard evidence.

## Migration recovery rehearsal (disposable file only)

Back up your own stopped SQLite database to a new filename and verify its checksum.
Do not copy an active WAL database using a bare file copy. Record current migration
list. Simulate wrong database configuration by pointing to a **new empty file**;
health returns 503. Keep the existing identity file paired with the original workflow file when restoring the setting. Stop that app, restore the original absolute connection setting,
restart and repeat health/version and a GET of the existing request. Verify audit
has not changed. This proves configuration recovery only, not schema downgrade,
backup restoration or recovery on a hosted database. Lesson 41's SQL exercise is
separate: do not apply its partial-change SQL to this schema.


For the separate lesson 41 saved SQL scenario, use the
[offline failed-change/backup walkthrough](recovery/README.md). It also demonstrates
post-snapshot writes absent from restoration and tests unexpected-error rejection.
It never opens either integrated learner database or changes accepted Identity tests.

For lessons 42–43, use the [offline deployment contract exercise](deployment-contracts/README.md)
to distinguish the integrated lab, native Linux artifact rehearsal and
Compose/PostgreSQL practice target before selecting setup or recording evidence.

For lessons 44–49 use the [capstone companion](capstone/README.md) with the saved
worksheets. A source review does not satisfy manual, published-artifact, or
independent-maintainer criteria.
