# Defense notes for the integrated source candidate

Start with revision, artifact (none in this source handoff), target, and supported
scope. Use [evidence IDs](EVIDENCE.md) for candidate observations, not as claims
that those records are complete. Compare to the original L47 worksheet.

| Choice and pressure | Alternative / tradeoff | Exact source and check | Limit or revisit trigger |
| --- | --- | --- | --- |
| Domain rules independent of transport; Web coordinates EF and policy | Direct page updates are shorter but duplicate approval rules | `PurchaseRequest.Transition`, `Workflow.Execute`; 03/04 | Revisit service split if multiple clients need orchestration |
| Two local EF SQLite stores, explicit migrations | One file simpler to inventory; separate files isolate identity concerns but need coordinated recovery | `Program.cs --migrate`; 02/06 | Hosted provider and paired restore are not verified; revisit if portability needed |
| GUID optimistic concurrency | Last-write-wins loses decisions; holding locks during human review is undesirable | `AppDbContext.OnModelCreating`, `Workflow.Execute`; 01, audited conflict | High conflict rate needs new UX; no blind retry |
| Local Identity cookie and trusted reviewer role + stored-resource policy | UI-only protection is not authorization; external provider adds target/lifecycle dependencies | `LocalIdentity`, `DifferentRequesterHandler`; 04 | Real local framework, synthetic identities; revisit with managed lifecycle, TLS and key policies |
| Unit + TestServer checks, then distinct manual smoke | Browser-only broad suites make domain faults harder to isolate | `LearnerChecks.cs`; 01/03/05 | Neither tests nor markup prove keyboard usability |
| Dependency-aware readiness, version, response correlation header and structured workflow events | Process-only probe hides missing migrations; raw body logs risk disclosure | `Program.cs`, `Workflow.cs`; 02/06 | No proof of full L38 matching log scope or collected dashboards |
| Guarded Development source reference, no shipped native target | Release artifact or container could support repeatable delivery if built and verified independently | `Program.cs` startup checks; 02 | Native L42 and L43 remain open; never weaken local guard to simulate release |
| Stop and preserve both stores; choose recovery only from reviewed compatibility evidence | Blind image rollback can break a newer schema; raw DB overwrite can lose later writes | [Recovery](RECOVERY.md); 06 | L41 is standalone only; test consistent pair restore before claiming recovery |

No external notification is implemented in this reference; do not say it was
verified or simulated by an adapter. Explain alternatives in terms of the actual
business behavior and support burden, not universal guarantees.
