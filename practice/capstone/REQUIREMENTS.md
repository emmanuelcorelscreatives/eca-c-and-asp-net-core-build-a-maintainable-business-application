# L44: worked requirements-to-evidence map

Use the [original requirements worksheet](../../modules/09/lessons/44-requirements-review/README.md)
for the final matrix. Here `Program.cs`, `Workflow`, `ReviewModel` and `LocalIdentity`
refer to `src/PurchaseRequests.Web`; domain symbols are in
`src/PurchaseRequests.Domain/PurchaseRequest.cs`, mapping in
`src/PurchaseRequests.Infrastructure/AppDbContext.cs`, and named checks in
`tests/PurchaseRequests.Tests/LearnerChecks.cs`. The actual repo and brief—not just
this example list—govern final acceptance.

Historic baseline: isolated local TestServer/SQLite suite at `803f9ac9e6513036b68b1a6cc8473d3d9328ae48`
passed 10/10 twice, and decision and readiness checks ran only in that context.
Prior guard-mutation evidence belongs to the earlier `e6625b4` learner build;
local app smoke records and the L41 standalone fixture have separate scope.
These summaries describe existing observations, not downloadable runtime receipts
or fresh verification of this candidate. A named test is an artifact until its
matching result is attached. For a new candidate start rows as **not reviewed**;
where a required observation is absent use **missing evidence**, or **missing
functionality** when the capability actually is absent. Mark **verified** only
at the level proven by a matching artifact and observation. Split composite rows.

| ID | Saved requirement | Integrated artifact or reference | Prior evidence / boundary | Owner and next candidate observation |
| --- | --- | --- | --- | --- |
| J1a | Create a purchase request with lines | Program.cs POST /api/requests; PurchaseRequest.Create | ApproveAndRejectWithPersistedAudit calls Submitted helper; 201, one line with quantity two totals 251.00 | Workflow reviewer: candidate create |
| J1b | Submit the request and persist its new state | Workflow.Execute submit; PurchaseRequest.Transition | Submitted helper verifies 200 and returned Submitted | Workflow reviewer: candidate submit |
| J1c | Retrieve the resulting request and state | Program.cs GET /api/requests/{id}; AppDbContext.Load | Submitted helper and approval test fetch persisted state | Workflow reviewer: candidate same-ID read |
| J2a | Approve an eligible submitted request | Workflow.Execute approve; CanApprove | ApproveAndRejectWithPersistedAudit covers allowed reviewer and persisted Approved | Workflow reviewer: browser/candidate approval |
| J2b | Record approval actor, timestamp, action, and reason | PurchaseRequest.Transition; HistoryEntry | ApproveAndRejectWithPersistedAudit checks stable actor, reason and UTC timestamp | Workflow reviewer: candidate audit |
| J2c | Reject a request when required by the project brief | Workflow.Execute reject and ReviewModel.OnPostRejectAsync | ApproveAndRejectWithPersistedAudit covers API rejection; manual Razor rejection not observed | Browser reviewer: complete separate rejection |
| J3a | Reject malformed or incomplete input with usable validation information | Program.cs CreateInput; PurchaseRequest.Create | ValidationRoleAndSameRequesterPolicy verifies invalid title/lines 400; not exhaustive malformed JSON coverage | Workflow reviewer: malformed case on candidate |
| J3b | Enforce purchase and approval business rules independently of the browser | PurchaseRequest.Transition and Workflow.Execute | LimitAndInvalidTransitionLeaveAuditAndVersionUnchanged; role and ownership controls tested separately | Workflow reviewer: rejected state and audit |
| J4a | Deny unauthorized approval through the administrative interface | ReviewModel and CanReview/CanApprove | ReviewerWhoOwnsRequestCannotDecideThroughPageButDifferentReviewerCan proves server response, not browser use | Browser reviewer: actual UI check |
| J4b | Deny unauthorized approval through a direct server request | Program.cs approval route and Workflow.Execute | ValidationRoleAndSameRequesterPolicy includes nonreviewer and same-requester 403 | Workflow reviewer: candidate denial and authorized retry |
| J5 | Detect or surface a stale competing update rather than overwriting it | AppDbContext.OnModelCreating; Workflow.Execute | DatabaseRejectsCompetingTrackedUpdateAndDoesNotAddLosingAudit; stale HTTP conflict also checked | Data reviewer: candidate evidence |
| J6 | Run a repeatable suite covering validation failure, authorization denial, and concurrency conflict | tests/PurchaseRequests.Tests/LearnerChecks.cs | Historical exact-commit TestServer suite, 10/10; not this release | Build reviewer: matching transcript |
| J7a | Identify the deployed artifact, running version, and target environment | Program.cs /version; L42–43 crosswalk | Historical local project-start version only; published artifact/target not observed | Release operator: identify actual artifact |
| J7b | Identify applied migration state and smoke-test outcome on the target | Program.cs --migrate and /health/ready | ReadinessReflectsMigrationAndVersionIsReported verifies missing/partial schema then both applied in fixture; not release target | Release operator: both target lists and smoke |
| J7c | Follow the documented failed-change recovery or forward-fix response | Capstone RECOVERY.md; L41 drill | L41 standalone partial-DDL restore; not integrated pair or native run | Data owner: approve and observe target rehearsal |
| S1a | Guided build: runnable skeleton, core rules, explicit invalid foundational states | PurchaseRequest.Create and PurchaseLine | FoundationalValuesAndTotal verifies zero quantity, empty lines and total | Build reviewer: skeleton and rules on candidate |
| S1b | Challenge: introduced invalid state rejected or explicitly represented; result documented | PurchaseRequest.Create and PurchaseLine | Same unit negative checks; not a new controlled change | Build reviewer: retain exact negative record |
| S2a | Guided build: runnable endpoints, registered dependencies, consistent unhandled-failure response | Program.cs routing/DI/exception handler | Local endpoints exercised in TestServer; complete exception-response demonstration open | Build reviewer: matching error path |
| S2b | Challenge: configuration or lifetime defect detected, corrected, and both outcomes recorded | Program.cs approval limit startup guard | InvalidApprovalLimitFailsAtStartup exercises 0; normal tests demonstrate valid setup separately | Operator: document fail/correction sequence |
| S3a | Guided build: persisted requests, applied migration, detected concurrency conflict | Infrastructure migration, AppDbContext; LabIdentityDbContext | Historical fresh fixtures and optimistic concurrency; populated upgrade not shown | Data owner: migration path evidence |
| S3b | Challenge: competing updates, stale update surfaced, resolution path documented | AppDbContext concurrency token; Workflow.Execute | Two tracked contexts show losing update rejected and no losing audit | Data reviewer: record resolution path |
| S4a | Guided build: boundary validation, rules, transitions, attributable history | PurchaseRequest.Transition; Workflow.Execute | Historical valid state transitions, attributable audit and boundary controls | Workflow reviewer: same-target trace |
| S4b | Challenge: invalid transition fails; valid approval records actor, time, and reason | PurchaseRequest.Transition; HistoryEntry | Invalid transition and persisted actor/time/reason tested | Workflow reviewer: challenge observation |
| S5a | Guided build: authenticated and authorized administrative approval enforced by server | LocalIdentity; ReviewModel; Workflow.Execute | Historical AUTH/role and Review POST integration evidence; local fixture only | Browser reviewer: manual approval |
| S5b | Challenge: unauthorized approval denied through interface and direct request | Program.cs CanReview plus resource policy | Historical page and API direct denial with unchanged row; not manual browser | Browser reviewer: signed-in same-session receipt |
| S6a | Guided build: repeatable automated validation, authorization, and concurrency checks | tests/PurchaseRequests.Tests/LearnerChecks.cs | Historical exact-commit suite 10/10 twice; not current candidate | Build reviewer: matching run |
| S6b | Challenge: controlled approval and access defects fail the suite; corrections restore it | PurchaseRequest.Transition; DifferentRequesterHandler | Historical initial build removed limit/resource condition and restored; not replayed on Identity successor | Build reviewer: approved controlled candidate exercise |
| S7a | Guided build: deployed target, smoke test, documented recovery or forward-fix exercise | L42–43 crosswalk; capstone release records | Local startup/SQLite evidence only; no published DLL port recovery | Release operator: isolated native target evidence |
| S7b | Challenge: running version and migration state identified; seeded failure recovered or forward-fixed | L43 review input; capstone RECOVERY.md | Fictional image case plus unrelated standalone backup; no target actuation | Release operator and data owner: approved compatibility and run |
| S8a | Guided build: consistent release with application, interface, tests, deployment evidence, decisions, and handover | Capstone release starter documents | Source/links only; no app artifact or matching deployment ledger | Release operator: assemble real candidate |
| S8b | Challenge: another developer follows documentation to run, validate, diagnose, and maintain the release | INDEPENDENT-REVIEW.md and original L49 worksheet | Not run; no independent reviewer result | Independent maintainer: uncoached run and retry |
