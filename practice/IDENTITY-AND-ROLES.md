# Stage 5: Identity and administrative review on a local fixture

Use the two disposable databases and OS-assigned loopback origin in
[START-HERE](START-HERE.md). Registration and sign-in use ASP.NET Core Identity's
`UserManager` and `SignInManager`; roles use `RoleManager`. Unlike the standalone
lesson 26 example (`MapIdentityApi` with an in-memory store), this integrated lab
uses focused **cookie-only** endpoints with CSRF protection and a separate SQLite
Identity migration. No bearer login, email confirmation, reset route, or provider
integration is exposed here. `/demo-identity/login?useCookies=true` signs in with a
cookie; the compatibility query parameter isn't a mode switch in this lab.

## 26: Register and inspect the same identity twice

With the local app running, substitute the printed origin:

```bash
BASE=http://127.0.0.1:REPLACE_PORT
python3 practice/seed-draft.py "$BASE" --email alice@example.test --register
python3 practice/seed-draft.py "$BASE" --email bob@example.test --register
python3 practice/seed-draft.py "$BASE" --email alice@example.test --identity-check
```

Prompt for a different throwaway password per account, at least 12 characters with
upper/lowercase, digit and punctuation. Never reuse a real password; don't save
passwords, cookies or antiforgery values in screenshots or evidence. The script
keeps cookies in memory and signs out after its authenticated checks. A rejected
weak/duplicate registration is 400. A wrong password on a registered account is
401; retry just once with your correct fixture password rather than repeatedly
triggering lockout. Expected identity check: first 401 without auth, 200 with a
correct login, identical stable ID on two cookie requests, `Reviewer=False` and
401 in a separate session and after logout. You can compare another sign-in: the
account ID persists in the Identity database. The test verifies this against the
real password/cookie pipeline. There are no pre-provisioned accounts.

The script uses GET `/auth/token`, then inserts its token into the
`RequestVerificationToken` header for JSON POSTs. GET `/auth/whoami` requires the
application cookie. After sign-in the script obtains a fresh antiforgery token for
that identity. Cookie-only HTTP is deliberately limited to loopback; never forward
this lab through a network proxy. Development startup and lab flag are required.

## 27 and 30: Provision a role outside the application routes

Stop your own foreground lab, keeping the same connection settings for both files.
Run from the repo root, then restart as in START-HERE:

```bash
dotnet run --project src/PurchaseRequests.Web -c Release --no-build -- --grant-reviewer bob@example.test
```

Expected: role assigned (or already present), command exits without starting a
listener. Use the same `LabIdentity` DB, not a new account store. After restart use
the newly printed port and perform Bob's `--identity-check` again: `Reviewer=True`.
Alice remains `Reviewer=False`. For the two-reviewer exercise, register and grant
`carol@example.test` the same way. A posted role field **does not grant a role**.
The offline command represents a trusted lab operator, not a web signup privilege.

`CanReview` (lesson 27's ReviewerOnly) protects `/Admin` and both decision routes.
`CanViewRequest` allows the requester or a reviewer to read detail; unrelated
non-reviewers get 403. `CanApprove` requires trusted Reviewer and a different
stable user ID from the stored requester. Both the Razor decision handler and API
use the same workflow with that loaded-resource policy. The `Version` field is only
an optimistic concurrency precondition, not user identity or authorization.

## 28–31: Separate review denial from workflow success

1. Seed a request with Alice. In a separate browser profile sign in as Alice at
   `/Login`; expect admin list/review to return 403. Her direct approval API POST
   with a valid same-session antiforgery token also returns 403. Use the request's
   current GUID `version` and `reason`; the absence of a cookie is 401, not a role
   denial. The suite performs the HTTP checks without asking learners to capture
   or share cookies.
2. As Bob, open `/Admin/Requests` and search `Monitor`. Expect a linked ID,
   requester ID, `Submitted`, and 251.00; an unmatched title gives an empty message.
   Open detail for lines and history. After approving, expect a confirmation and
   one new decision entry on reloaded detail. A missing form token is rejected;
   a valid token alone cannot authorize an ineligible account. Normal angle
   brackets and ampersands in reasons render as literal text.
3. Seed a different request with Bob. His own review shows no decision controls;
   both API and page still deny a decision at the server. As Carol, a different
   reviewer, decide after independently reading the request. Only the successful
   control writes a decision entry. Compare state, version and history count
   before/after each denial. Before a successful decision they stay `Submitted`,
   same GUID version, and two history entries.
4. Record **actual** status and stored state in the original lesson 31 worksheet.
   Automated checks here use TestServer with real local Identity cookies and two
   fresh SQLite files per test. They do not prove keyboard, focus, screen-reader,
   or hosted account behaviour. Complete the manual lesson 45 checklist separately.

## Cleanup and handoff

Sign out from `/Login`, stop your foreground app, and keep only redacted evidence.
Use dedicated new files for a fresh run; after stopping, remove only the disposable
DB pair you created if no longer needed. With ephemeral keys, a restart invalidates
old session cookies but keeps accounts/roles when the same files are used. Keep the
paired business DB and Identity DB together for this exercise. Existing simulator
rows are not migrated to guessed account IDs; preserve those databases separately.

## Requirement-to-evidence map

Run `dotnet test PurchaseRequests.sln -c Release --no-restore --blame-hang-timeout 60s -m:2`.
Expected **10 tests**, all pass; do not substitute an old transcript.

| Lesson requirement | Source | Named automated evidence / limit |
| --- | --- | --- |
| 26 registration and cookie identity | `LocalIdentity`, `LabIdentityDbContext` | `RegisteredIdentityRequiresPasswordAndSessionAndCanSignOut`: weak/duplicate input, wrong password, hashed store, stable ID, session isolation, logout |
| 27 trusted role, requester/reviewer view, self-denial | `CanViewRequest`, `CanReview`, `CanApprove` in Program/Workflow | `ValidationRoleAndSameRequesterPolicy`: owner read, unrelated user 403, reviewer read, direct denial without state/version/history change; role input ignored |
| 28 list, search, detail, shared decisions | `Pages/Admin/Requests/*` | `ValidationRoleAndSameRequesterPolicy`, `RazorReviewPostAndValidationRoundTrip`: search/empty list and Razor round trip; not browser accessibility evidence |
| 29 antiforgery and encoded rendering | Program POST guard, Razor Form Tag Helper | `RazorReviewPostAndValidationRoundTrip`: missing page token 400, unchanged row, encoded `<draft>` and `&`; valid token control succeeds |
| 30 role store, policy, same workflow | `LocalIdentity.GrantReviewerAsync`, Workflow, ReviewModel | `RegisteredIdentityRequiresPasswordAndSessionAndCanSignOut`: idempotent grant and refreshed cookie role; `ApproveAndRejectWithPersistedAudit` |
| 31 page/API denial and separate authorized control | ReviewModel + Workflow | `ReviewerWhoOwnsRequestCannotDecideThroughPageButDifferentReviewerCan`: same-session valid page token still cannot authorize self-decision; different reviewer succeeds with stable-ID audit |

The six pre-existing workflow/persistence integration tests and two domain tests
are retained (the integrated authentication path now provisions real Identity
fixtures). Two focused Identity/page authorization tests extend that suite. This
mapping is **local observed evidence only**. Stage 5 still needs an actual learner
browser review and the stage 8 independent handover; no hosted provider was tested.
