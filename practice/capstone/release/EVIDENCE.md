# Evidence ledger — candidate observations open

Use one record per check: ID, full tested source revision, artifact ID/hash if
applicable, environment, UTC time, identity category (never a secret), action,
expected result, actual result/exit status, redacted evidence location, reviewer,
and unresolved discrepancy with owner. Don't bring forward an observation as
if it were from a different candidate. See [requirements map](../REQUIREMENTS.md)
for how to cite prior local test coverage without relabeling it.

| ID | Candidate exercise / expected check | Candidate actual | Owner before release |
| --- | --- | --- | --- |
| 01 | Clean revision, pinned SDK, locked restore and Release suite; record observed test totals/status | Not run | Build reviewer |
| 02 | Both migrations on intended pair, emitted loopback origin, `/version` matches tested build, readiness 200 after migrations; deployed artifact requires separate identity/hash evidence | Not run | Release operator |
| 03 | Use a disposable registered requester to create (201) and submit (200), total 251.00; different reviewer approves, redirected Razor detail shows `Approved` with actor, time and reason and a status naming the request ID and action | Not run | Workflow reviewer |
| 04 | On another Submitted request: anonymous approval 401; signed-in non-reviewer with valid antiforgery 403; no decision/history or version change; different reviewer uses own session and current version, allowed once, attributable audit | Not run | Workflow reviewer |
| 05 | Actual L45 keyboard focus on the populated summary, linked field feedback, and contextual approve/reject status retest, browser and revision recorded | Not run | Browser reviewer |
| 06 | Diagnose planned local dependency/configuration symptom and safe correction; recheck same version, both migration inventories, readiness and row/audit | Not run | Operator + DB owner |
| 07 | Independent L49 use, gaps/hints recorded, corrected guide and unaided retry | Not run | Independent maintainer |

For 03/04 a Submitted request starts with two entries; a successful decision
makes three. For an API decision use the current GUID version, JSON body and
fresh identity's antiforgery header. Missing-token 400 on an authorized session
is not proof of role denial. If state/version changes unexpectedly, stop and
record it; do not add a retry that conceals the first result. No evidence rows
above are actual current-build PASS claims.
