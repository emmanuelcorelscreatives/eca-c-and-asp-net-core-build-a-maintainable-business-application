# Runnable purchase-request learner build

This is a new integrated **local teaching reference**, not a production release or
an assertion that every independent lesson snippet compiles as one application.
Original lesson downloads remain unchanged. The examples in the lessons use
several deliberately different entities, routes, filenames, and SDK/package patch
versions; do not paste them over this solution without adapting and testing them.
This build targets .NET 10, EF Core SQLite 10.0.15, and uses its own routes below.

## Prerequisites and bounded verification

- .NET SDK 10.0.404 (a later 10.0.4xx patch is allowed by `global.json`).
- Internet access to NuGet for the first restore; no cloud account or paid service.
- Python 3.10+ for the optional command-line journey.
- Bash for the commands below. On PowerShell, set equivalent environment variables
  with `$env:NAME='value'`; use `python` rather than `python3` if needed.
- A disposable checkout and SQLite file. Never supply a production connection.

From the repository root:

```bash
dotnet --version
dotnet restore PurchaseRequests.sln --locked-mode
dotnet tool restore
dotnet test PurchaseRequests.sln -c Release --no-restore --blame-hang-timeout 60s -m:2
```

Expected: **10 tests pass**, no failures. Unit and TestServer integration tests use
unique temporary SQLite files, apply both committed migrations, clean them on
completion, and never bind a TCP port. Logs from deliberate readiness failure are
expected before the migration is applied. These tests do NOT measure browser
keyboard usability or hosted deployment readiness. `dotnet test` is the actual
suite; `dotnet build` alone is insufficient.

## Start a disposable local application

The lab refuses to run outside Development or without the explicit lab flag.
It binds **only 127.0.0.1**, default port 0 (OS-assigned), not a shared fixed port.
`Lab__Port` can select a known-free learner-owned local port if needed. `--urls`
and `ASPNETCORE_URLS` are not the configuration controls for this lab.

```bash
mkdir -p artifacts
export ASPNETCORE_ENVIRONMENT=Development DOTNET_ENVIRONMENT=Development
export Lab__Enabled=true
export ConnectionStrings__DefaultConnection="Data Source=$PWD/artifacts/learner.db;Pooling=False"
export ConnectionStrings__LabIdentity="Data Source=$PWD/artifacts/learner-identity.db;Pooling=False"
dotnet run --project src/PurchaseRequests.Web -c Release --no-build -- --migrate
dotnet ef migrations list --context AppDbContext --project src/PurchaseRequests.Infrastructure --startup-project src/PurchaseRequests.Web --no-build --configuration Release
dotnet ef migrations list --context LabIdentityDbContext --project src/PurchaseRequests.Web --startup-project src/PurchaseRequests.Web --no-build --configuration Release
dotnet run --project src/PurchaseRequests.Web -c Release --no-build
```

Expected: `InitialPurchaseWorkflow` and `InitialLabIdentity` applied to their
respective databases. Configure a separate, disposable Identity database file.
See [Identity and role exercise](IDENTITY-AND-ROLES.md) to register `alice@example.test`
and `bob@example.test`, verify the session, and grant Bob the Reviewer role using
an offline command. The fixture accepts only `@example.test` accounts and passwords
are entered interactively. No default password or built-in account exists.

Copy the `http://127.0.0.1:<assigned-port>` from `Now listening on:`. With Alice
registered, in another terminal:

```bash
python3 practice/seed-draft.py http://127.0.0.1:REPLACE_PORT --email alice@example.test
```

Expected: 201 on creation, 200 on submission; script prints `Submitted; total
251.00; two audit entries (Created and submit)` and the review URL. Every run
creates another synthetic request; the fixture is not idempotent.

Open `/Login` in a browser and sign in as the provisioned Bob. Open
`/Admin/Requests`, then follow the request. Approve with a reason; expect redirect,
`Approved`, and three audit entries, including Bob's **stable Identity user ID**,
UTC timestamp and the reason. Seed again to try rejection. Alice cannot enter the
admin folder. Bob can create requests through the API but cannot decide his own.
No external notification is sent. See the Identity exercise for denial controls.

**Local-only:** real ASP.NET Core Identity password verification, EF stores and
cookie/role claims run against synthetic local accounts. This is not a trusted
hosted provider, HTTPS deployment or hardened account lifecycle. Keys are ephemeral,
so restart requires signing in again. Never expose the lab or enter real credentials.

## API contract

| Route | Input/result |
| --- | --- |
| GET `/api/token` | Signed-in caller obtains CSRF token; anonymous 401 |
| POST `/api/requests` | `{title,lines:[{description,quantity,unitPrice}]}`; 201 with ID, version, state, total and audit |
| GET `/api/requests/{id}` | Requester or reviewer only; 404 missing; 403 unrelated requester |
| POST `/api/requests/{id}/submit` | `{version,reason}`; requester only, Draft → Submitted |
| POST `/api/requests/{id}/approve` | `{version,reason}`; different reviewer, Submitted → Approved, total ≤ configured limit |
| POST `/api/requests/{id}/reject` | Same contract, Submitted → Rejected |
| GET `/health/ready` | 503 when schema absent/migrations pending; 200 after migration |
| GET `/version` | Build informational version and Development environment |

All mutation bodies use JSON; decisions never accept owner, status, role or total
from the client. Invalid body/domain rule returns 400, unauthenticated 401,
unauthorized 403, stale version/competing update 409. A stale version is not an
instruction to blindly retry: GET and review again. All POSTs also require CSRF.
Default approval limit is 10000; configure `Purchase__ApprovalLimit`, which must be
positive. Lines have bounded quantity/price/count and two-decimal prices. Failed
workflow commands must leave audit, version and state unchanged. GUID version is an
EF concurrency token, not an authorization credential. Audit lives in the same
transaction as the state change. This is not a tamper-proof compliance ledger.

## Stop and repeat

Ctrl+C stops only your foreground app. Restart against the same absolute SQLite
paths and retrieve the saved request: it must remain approved/rejected. Do not run
multiple app instances against this lab file. For a clean exercise use **new**
learner database filenames, migrate, then run again; do not delete somebody else's
database. Original Studio/source resources are never part of this procedure. Keep the two DB
files paired: prior simulator IDs are not convertible into real Identity IDs. For
this exercise start fresh; preserve (do not overwrite) any previous lab files.

See [EXERCISES.md](EXERCISES.md) for expected challenges and
[COVERAGE-AND-HANDOVER.md](COVERAGE-AND-HANDOVER.md) for scope and remaining work.

For Stage 7, see the [deployment contract crosswalk](deployment-contracts/README.md)
before using any saved native deployment command sheet.
