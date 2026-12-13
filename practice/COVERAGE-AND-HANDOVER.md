# Implementation boundaries and handover

## Exact source responsibilities

- `src/PurchaseRequests.Domain/PurchaseRequest.cs`: immutable-by-public-API lines,
  validated creation, workflow/limit rules, GUID version rotation, attributable audit.
- `src/PurchaseRequests.Infrastructure/AppDbContext.cs` and `Migrations/`: SQLite
  mapping, field-backed collections, transactional persistence, concurrency token.
- `src/PurchaseRequests.Web/Workflow.cs`: loaded-resource authorization, stale
  precondition, shared page/API operation, conflict translation, structured log and
  `PurchaseRequests.Workflow` Meter / `purchase.workflow.transitions` counter.
- `src/PurchaseRequests.Web/Program.cs`: configuration guards, DI, cookie policy,
  CSRF, exception response, health/version and API routes. POST instrumentation
  records request ID and action, not reasons or confidential financial payloads.
- `src/PurchaseRequests.Web/LocalIdentity.cs`, `Migrations/` and `Pages/Login*`:
  framework Identity registration/sign-in/out, a separate local SQLite identity
  store, offline role provisioning, and authenticated stable-ID inspection.
- `Pages/Admin/Requests/*`: role-protected searchable Razor listing and review,
  resource policy on decisions, encoded text, labelled input and confirmation.
- `tests/PurchaseRequests.Tests/LearnerChecks.cs`: domain and TestServer/SQLite
  regression evidence; unique DB per lab/test, no TCP listener, no paid operations.

## Architecture decisions

Use SQLite so the learner needs no external database. Its provider-specific
behaviour is not evidence for SQL Server/PostgreSQL. Use GUID optimistic concurrency
because SQLite has no SQL Server rowversion. A competing EF update aborts the
transaction including the losing audit insert. UI and API share Workflow and the
same policy; UI hiding alone never supplies authorization. Identity is backed by
real local password hashes and roles, not an external identity provider. The
Development fixture is not deployable production auth. Audit references stable
Identity IDs. No remapping of prior simulator rows is attempted.

Migrations are committed, not generated on every start. `--migrate` is an explicit
local operation and exits. Readiness does not auto-create/repair a database.
There is no general process/service restarter, cloud deployment, public listener,
external notification, production upload, queue job or media operation.

## Remaining acceptance gaps — do not claim full course readiness

- Hosted identity/OIDC, verified email and account recovery, account lifecycle,
  production cookie/key management and TLS. Local registration and role claims
  are covered by the [Identity exercise](IDENTITY-AND-ROLES.md).
- Creation/submission browser UI (the integrated reference uses a Python/API
  fixture for those journeys); browser UI presently focuses on administrative review.
- Real browser keyboard/accessibility/screen-reader testing and independent handover.
- Hosted release, production configuration/secrets and migrations on other providers.
  [Standalone lesson 41 recovery](recovery/README.md) has an offline partial-DDL,
  snapshot restoration and later-write exercise, but integrated application backup
  restoration, schema compatibility and hosted cutover remain unverified.
- Quotes/budget/signing-limit variants from lesson 21: the integrated reference
  enforces a configured approval ceiling, not all standalone advanced rule examples.
- Exhaustive compile/run of all 90 original downloads (some are worksheets, some
  standalone programs, some have independently pinned patch versions).
- A collected metrics backend, dashboards, load/performance and security review.

For lesson 44 J1–J6 the suite provides **local** API/domain/persistence evidence;
J4 UI is HTTP policy evidence plus a Razor post test, not manual browser evidence.
For J7 only local migration/readiness/version are tested; deployed evidence remains
missing. Stages 5 (manual browser and hosted boundaries), 7 and 8 are partial for the reasons above. Retain original
worksheet rows as not-reviewed until the learner fills actual matching evidence.

## Maintainer checks

1. Read START-HERE, inspect Git revision and clean status, use synthetic data only.
2. Restore locked dependencies and tool, run the exact suite, retain output.
3. Apply both migrations explicitly to a disposable database pair, start on OS-assigned
   loopback port, verify readiness/version, seed, and decide as a different identity.
4. Diagnose named startup errors before retrying. Health 503 with empty DB means
   check migration inventory and absolute connection path; it is not permission to
   mutate an unknown DB. Conflicts require fresh review, never automatic replay.
5. Stop only your foreground process, preserve the learner DB and evidence. No
   process daemon is installed. No operational SLO or production recovery is claimed.
