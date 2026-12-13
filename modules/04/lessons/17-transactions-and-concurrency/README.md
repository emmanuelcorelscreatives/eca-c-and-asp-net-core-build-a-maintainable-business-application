# 17. Transactions and concurrency

[Course index](../../../../README.md)

## Learning objective

Implement an approval-related persistence operation that detects a stale competing update instead of silently overwriting it.

## Materials

- [Project setup](resources/01-Project-setup.txt) — Create the scratch console project and run the concurrency demonstration.
- [Program.cs](resources/02-Program.cs.txt) — Runnable two-context approval-related stale-write demonstration.

## Check your understanding

You made conflicting edits visible and prevented a stale approval-related update from silently replacing newer data.

## Next lesson

Next, you will assemble the full persistence layer with mappings, migrations, focused queries, and a concurrency check.
