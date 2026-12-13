C# and ASP.NET Core: Build a Maintainable Business Application — Lesson 44: Requirements review
Resource: requirements-review.md
Purpose: A fillable map linking purchase-request journeys and every guided-build and challenge condition to implementation and observed evidence.

# Purchase-request requirements review

Review version or commit: [record]
Review date: [record]
Target environment for operational evidence: [record]
Project brief location: [record]

For each row, replace the blanks with an exact repository path and symbol or a specific configuration, migration, or document location. For evidence, record the named assertion and actual run result, or the saved manual observation and its environment. Use only: not reviewed; verified; missing evidence; missing functionality. A verified row needs both a matching artifact and matching observed evidence. Add an owner and next action to any open row. Split a row further if its checks need different evidence.

| ID | Required check | Implementation artifact: exact location | Verification evidence: specific observed result and location | Status | Owner / next action |
| --- | --- | --- | --- | --- | --- |
| J1a | Create a purchase request with lines | [inspect] | [inspect] | not reviewed | [assign] |
| J1b | Submit the request and persist its new state | [inspect] | [inspect] | not reviewed | [assign] |
| J1c | Retrieve the resulting request and state | [inspect] | [inspect] | not reviewed | [assign] |
| J2a | Approve an eligible submitted request | [inspect] | [inspect] | not reviewed | [assign] |
| J2b | Record approval actor, timestamp, action, and reason | [inspect] | [inspect] | not reviewed | [assign] |
| J2c | Reject a request when required by the project brief | [inspect] | [inspect] | not reviewed | [assign] |
| J3a | Reject malformed or incomplete input with usable validation information | [inspect] | [inspect] | not reviewed | [assign] |
| J3b | Enforce purchase and approval business rules independently of the browser | [inspect] | [inspect] | not reviewed | [assign] |
| J4a | Deny unauthorized approval through the administrative interface | [inspect] | [inspect] | not reviewed | [assign] |
| J4b | Deny unauthorized approval through a direct server request | [inspect] | [inspect] | not reviewed | [assign] |
| J5 | Detect or surface a stale competing update rather than overwriting it | [inspect] | [inspect] | not reviewed | [assign] |
| J6 | Run a repeatable suite covering validation failure, authorization denial, and concurrency conflict | [inspect] | [inspect] | not reviewed | [assign] |
| J7a | Identify the deployed artifact, running version, and target environment | [inspect] | [inspect] | not reviewed | [assign] |
| J7b | Identify applied migration state and smoke-test outcome on the target | [inspect] | [inspect] | not reviewed | [assign] |
| J7c | Follow the documented failed-change recovery or forward-fix response | [inspect] | [inspect] | not reviewed | [assign] |
| S1a | Guided build: runnable skeleton, core rules, explicit invalid foundational states | [inspect] | [inspect] | not reviewed | [assign] |
| S1b | Challenge: introduced invalid state rejected or explicitly represented; result documented | [inspect] | [inspect] | not reviewed | [assign] |
| S2a | Guided build: runnable endpoints, registered dependencies, consistent unhandled-failure response | [inspect] | [inspect] | not reviewed | [assign] |
| S2b | Challenge: configuration or lifetime defect detected, corrected, and both outcomes recorded | [inspect] | [inspect] | not reviewed | [assign] |
| S3a | Guided build: persisted requests, applied migration, detected concurrency conflict | [inspect] | [inspect] | not reviewed | [assign] |
| S3b | Challenge: competing updates, stale update surfaced, resolution path documented | [inspect] | [inspect] | not reviewed | [assign] |
| S4a | Guided build: boundary validation, rules, transitions, attributable history | [inspect] | [inspect] | not reviewed | [assign] |
| S4b | Challenge: invalid transition fails; valid approval records actor, time, and reason | [inspect] | [inspect] | not reviewed | [assign] |
| S5a | Guided build: authenticated and authorized administrative approval enforced by server | [inspect] | [inspect] | not reviewed | [assign] |
| S5b | Challenge: unauthorized approval denied through interface and direct request | [inspect] | [inspect] | not reviewed | [assign] |
| S6a | Guided build: repeatable automated validation, authorization, and concurrency checks | [inspect] | [inspect] | not reviewed | [assign] |
| S6b | Challenge: controlled approval and access defects fail the suite; corrections restore it | [inspect] | [inspect] | not reviewed | [assign] |
| S7a | Guided build: deployed target, smoke test, documented recovery or forward-fix exercise | [inspect] | [inspect] | not reviewed | [assign] |
| S7b | Challenge: running version and migration state identified; seeded failure recovered or forward-fixed | [inspect] | [inspect] | not reviewed | [assign] |
| S8a | Guided build: consistent release with application, interface, tests, deployment evidence, decisions, and handover | [inspect] | [inspect] | not reviewed | [assign] |
| S8b | Challenge: another developer follows documentation to run, validate, diagnose, and maintain the release | [inspect] | [inspect] | not reviewed | [assign] |

Final pass: [ ] Every requirement in the actual final project brief has a row. [ ] Every verified row names a precise implementation location. [ ] Every verified row names a matching observed result. [ ] Test results identify the tested revision. [ ] Operational results identify the target and running version. [ ] Open rows have an owner and next action.

Verified course plan date: 2026-11-04