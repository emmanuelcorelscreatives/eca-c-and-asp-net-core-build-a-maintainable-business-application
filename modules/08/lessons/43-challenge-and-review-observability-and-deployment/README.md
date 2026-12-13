# 43. Challenge and review: Observability and deployment

[Course index](../../../../README.md)

## Learning objective

Identify the running application version and migration state, then recover or forward-fix a seeded failed-change scenario using the documented procedure.

## Materials

- [Stage 7 failed-change evidence worksheet](resources/01-Stage-7-failed-change-evidence-worksheet.txt) — Preserve the trigger, observed deployment state, recovery decision, and repeatable verification in one ordered record.
- [Practice-target command sequence](resources/02-Practice-target-command-sequence.txt) — A command reference for the Docker Compose and PostgreSQL practice target. Docker’s Compose and inspect documentation, PostgreSQL’s psql documentation, and Entity Framework Core’s migration-history documentation support the commands and interpretation. ([docs.docker.com](https://docs.docker.com/compose/how-tos/environment-variables/variable-interpolation?utm_source=openai))

## Practice-target handoff — prerequisites required

The saved challenge assumes an existing isolated Compose project, tested image
pair and PostgreSQL release record. They are not supplied by the integrated
SQLite lab. Use the [offline deployment contract exercise](../../../../practice/deployment-contracts/README.md)
for fictional before/after comparison and the required stop conditions; do not
run the original commands without the separately provisioned target and evidence.

## Check your understanding

Explain why green health and an unchanged migration list can coexist with the
wrong image. The offline diagnosis is not an observed image recovery.

## Next lesson

Next, you will begin the capstone release by mapping each purchase journey and requirement to concrete implementation evidence.
