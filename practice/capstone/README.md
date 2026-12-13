# Capstone: prepare a release another developer can operate

This companion follows the [saved capstone module](../../modules/09/lessons/44-requirements-review/README.md)
using the integrated purchase-request source. It is a **source handoff and
release-document starter**, not the completed L48 release, an artifact build, or
an L49 independent execution. Keep the original worksheet downloads for their
full acceptance criteria. Do not treat a boxed expected result as evidence.

## Set up the handoff

For this offline pass, use a clean copy of this source, the original L44–49
materials, the [worked requirements map](REQUIREMENTS.md), the five
[release documents](release/START-HERE.md), and [the review form](INDEPENDENT-REVIEW.md).
Review paths relative to the source tree. Copy the documents to your own working
evidence area if making a draft; retain or resolve source-tree-relative links
when assembling a standalone handoff. No SDK, browser, database or network is
needed for the source review. Runtime setup is separate and described in
[START-HERE](../START-HERE.md) for a future authorized isolated learner session.

Use synthetic fixture accounts only. The same sample purchase journey is
**two monitors at 125.50 each**, total 251.00, with a requester and a different
reviewer. The current app creates and submits via the API fixture, then reviews
via Razor; there is no browser create/submit form. For a later independent run,
use two fresh submitted requests for approve and reject, a separate fresh one
for denial followed by authorized retry on that same record, and a fresh browser
session for anonymous denial. Retain request IDs, role categories and state/history
counts, not passwords, cookies, antiforgery tokens, personal data or DB contents.

## Six deliverables

| Lesson | Use / produce | Check before advancing |
| --- | --- | --- |
| 44 | Copy the original requirements worksheet; start with the worked map | Each row ties a precise artifact to a matching observation, or names an owner and open action |
| 45 | Original keyboard checklist plus [current form walkthrough](KEYBOARD-REVIEW.md) | Capture actual forward/reverse focus, empty/overlength feedback, approve/reject and correction/retest, not assertions about markup alone |
| 46 | [Operational handover](release/HANDOVER.md) and [recovery boundary](release/RECOVERY.md) | Dependency owner, paired SQLite identities, explicit contexts, logs, stop signals, backup/restore permissions; distinguish standalone restore |
| 47 | [Defense notes](release/DECISIONS.md) and [evidence ledger](release/EVIDENCE.md) | Explain choice, alternative, consequence, evidence, scope and revisit trigger; qualify unsupported claims |
| 48 | [Assembly and acceptance gate](release/START-HERE.md) plus original document kit/checklist | Same revision, artifact, target and observations; no `app/` or published DLL included here; no package-ready claim |
| 49 | [Independent review](INDEPENDENT-REVIEW.md) and original final worksheet | New maintainer follows docs without coaching; preserve failed/blocked attempts, amend docs, then retry; no inferred pass |

## Worked review of a contradictory handoff (fictional)

**Input:** A candidate record says “Release built from revision A, `/version` shows
revision B, `localhost:8080` is healthy, purchase screenshot says Approved, only
`InitialPurchaseWorkflow` is listed. Tests 10/10 from B. Restore passed on the
standalone L41 file. Ship the L48 archive.” No reviewer identity category or
request ID ties the screenshot to the candidate. This is not live output.

**Worked decision: hold the candidate.** Identify the actual launch, origin, source
and artifact first; a healthy response alone might be a different process. Preserve
both A and B records. For the integrated path use the emitted loopback origin,
Development, and the two explicit contexts, then require matching evidence from
that checkout and intended pair of files. A single inventory cannot establish both
stores were migrated. Match workflow and denial/retry to a single synthetic
request ID, state, version and history; a screenshot alone cannot establish this.
L41 restored a separate teaching schema, not either application store. The tests,
publish/artifact, readiness and recovery cannot be combined across targets or
revisions as if one release had passed. Record the reason for the hold and assign
new matching observations to the appropriate owner. No credentials or native
procedure are substituted. A code-free packaging checklist cannot resolve this
exercise without reading the actual records.
