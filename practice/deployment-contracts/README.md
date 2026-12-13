# Stage 7: choose the deployment contract before the command sheet

This companion resolves the handoff from **lesson 42 (local Linux artifact/port
recovery)** to **lesson 43 (Compose/PostgreSQL image recovery)**. The downloaded
command sheets and worksheets are preserved. They describe different targets;
matching project/route names do not make the targets interchangeable. **This
exercise is static and offline.** It does not start an app, connect to a database,
probe a URL, build an image, or authorize deployment.

## Select exactly one lane

| Question | Integrated local learner app | Saved L42 native Linux rehearsal | Saved L43 practice target |
| --- | --- | --- | --- |
| What would run? | Existing `src/PurchaseRequests.Web` lab; `dotnet run --project` as in START-HERE | Versioned, published DLL of a **Production-compatible** application from its correct artifact/content root | Approved and previous tested images of a **PostgreSQL-compatible** application, from an existing isolated Compose project |
| Environment / address | Both environment variables `Development`; `Lab__Enabled=true`; `127.0.0.1` with `Lab__Port=0` by default. Read `Now listening on:` | Saved recipe uses `Production` and `ASPNETCORE_URLS` on loopback `5187`, then `5188`, then `5187`; only for an app that honors that setting and an owned, checked target | Use the actual deployment record's `BASE_URL` and app-service configuration, not the L42 port by assumption |
| Data / migration | Two disposable SQLite files, `ConnectionStrings__DefaultConnection` and `ConnectionStrings__LabIdentity`; `AppDbContext` and `LabIdentityDbContext` each have their own history | Use that release's provider, actual connection keys and EF context(s); worksheet's single key/project is an example, not proof of compatibility | `app` image selected via `APP_IMAGE`; `db` is PostgreSQL; query that project's recorded migration-history schema/table; retain database and volume |
| Identity of what ran | `/version`: assembly informational version and environment; a Release build still runs in **Development** here | Full source revision, published DLL hash and returned build identifier; file hash alone proves no running process | Creation-time image reference **and actual image ID**, matched to tested build record; tag or requested env var alone isn't proof |
| Smoke and seeded fault | `/health/ready` checks both stores; account setup in Identity walkthrough; API fixture creates/submits, Razor reviewer decides | Readiness + version + authenticated purchase journey; only the listening-port contract changes, then restore it | Readiness + same documented business smoke; approved → compatible previous → approved app image, with migration state compared after each phase |

**Do not paste either native sheet into this checkout.** `Program.cs` rejects
Production before serving; substituting `ASPNETCORE_URLS` or `--urls` does not
change the integrated binding configured by `Lab__Port`. Launching a built DLL
from repository root is not equivalent to launching with the web project's
content root; an earlier local harness hit the missing approval-limit setting
that way. `--migrate` here explicitly migrates **both** SQLite contexts and exits;
ordinary startup does not migrate. The inventory commands in
[START-HERE](../START-HERE.md) name both contexts and projects. The integrated
repo supplies no Compose/PostgreSQL target, image pair or native release record.
L40's standalone `/release` manifest demo and L39's `/healthz/*` examples are also
not integrated routes. L41's offline raw-SQL recovery is another standalone lane,
not a migration, restore, or downgrade of these two application stores.

## Offline learner setup and input

From the repository root with Python 3.10+ (stdlib only; no installs):

```bash
python3 practice/deployment-contracts/check_plan.py practice/deployment-contracts/input-mixed-contract.json
python3 practice/deployment-contracts/check_plan.py practice/deployment-contracts/worked-local.json
python3 practice/deployment-contracts/check_plan.py practice/deployment-contracts/input-compose-unprovisioned.json
python3 -m unittest discover -s tests/offline -p 'test_deployment_contracts.py' -v
```

Inputs are synthetic; don't put credentials, actual connection strings, real
addresses, cookies, or executable commands in them. The checker only compares
fields; it does not resolve or verify references. Exit 0 means classification
completed, even when the plan is wrong; malformed JSON/schema/lane exits 2.
`execution_permitted` and `verified_deployment` are always false.

1. **L42 wrong-contract input.** Identify six discrepancies: Production,
   wrong URL setting, missing Identity store key, missing Identity context, DLL
   started from repo root rather than the web-project entry, and planned port
   differing from the expected probe port. Expect `contract-mismatch`. Correct
   the paper plan using `worked-local.json`: two contexts, Development and
   `Lab__Port`, project launch, both ports set to 0 meaning *discover at runtime*,
   not “probe TCP port 0.” Expect `declared-plan-consistent`, not a successful
   launch. For a pure paper wrong-port variant set expected `5187` and planned
   `5188` in a copied local plan; expect a port mismatch. Do not bind either port.
2. **L43 missing handoff.** Expect `prerequisites-missing`, 11 missing references.
   A tag string is not a build record. List the missing records, including real
   Compose definition/service and image interpolation, PostgreSQL provider and
   migration inventory, approved/previous actual image identities and database
   compatibility, retention plan and authenticated smoke procedure. Do not fill
   them from SQLite files, a local version string, or imagined infrastructure.
3. **L43 worked diagnosis (fictional; not command output).** Assume a correctly
   provisioned target and a documented compatibility decision. Complete the
   three-phase record below; countercheck what to do if the history has advanced
   or the prior image is not approved for that state. Write the stop decision;
   never invent a successful image swap or edit migration history to match.

## Worked expected evidence, not observations

| L43 phase | Image ID vs approved build | Migration history vs baseline | Readiness / same business smoke | Decision |
| --- | --- | --- | --- | --- |
| Baseline | approved ID A | ordered rows M1, M2 | both pass in this fictional case | proceed only if prerequisite compatibility is documented |
| Seeded mismatch | previous ID B, not A | M1, M2 still, same database | both may still pass | wrong artifact despite healthy behavior; if ID is still A, defect wasn't seeded |
| Corrected | back to approved ID A | M1, M2 still | repeat both; both must pass | recovery evidence requires all four comparisons; app correction is not a DB rollback |
| Negative control | any | M1, M2, M3 or wrong target | even if green | stop; assess provider/schema/data compatibility and approved recovery path before changing app |

For L42, the expected native sequence is a traceable baseline on the expected
port, no valid intended-service response there after the wrong-port change,
identity/ready response on the newly bound port, then the same DLL/hash/version
and migration inventory with restored intended address and safe workflow read.
A transport error (no HTTP response) is not HTTP 503 (application did respond);
a 200 from another listener proves nothing. Reading a PID or a status without
checking origin/version/migrations/business evidence is not acceptance. Snapshot
history is not a provider-compatibility guarantee; EF `ProductVersion` is the EF
version, not the application build. Changing app image should not restart or
replace the DB. Do not delete volumes or change migration-history rows.

## Prior local evidence and open verification

Existing local fixture evidence covers apply/list of the two SQLite migrations,
Development version/readiness, create/submit (total 251.00, two history entries),
and persistence across local restart. Prior TestServer checks cover authorization,
decision and readiness paths in disposable files. These are different evidence
from a browser-run approval, artifact checksum/restart of a published DLL,
actual port-fault recovery, full L38 log-correlation chain or a native image swap.
No such exercise was replayed here. L41 backup work is standalone and proves no
integrated recovery. Record J7a–c/S7a–b from L44 as **missing evidence** for native
acceptance where applicable; don't mark them verified from the table above.

Actual L42 native launch and L43 Compose/PostgreSQL remain **unverified**. Only
with separate approved isolation and the missing target-specific release inputs
would a learner move to the original sheets. First verify content root, identity,
database compatibility/ownership, expected observations and recovery plan. For
this offline handoff, stop after assessment and record which evidence is missing.
