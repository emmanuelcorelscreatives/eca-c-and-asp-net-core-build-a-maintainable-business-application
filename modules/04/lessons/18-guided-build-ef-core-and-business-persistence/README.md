# 18. Guided build: EF Core and business persistence

[Course index](../../../../README.md)

## Learning objective

Persist purchase requests through Entity Framework Core, apply the required migration, and demonstrate a detected concurrency conflict.

## Materials

- [PurchaseApi example files](resources/01-PurchaseApi-example-files.txt) — Complete, compact example for the guided database build.
- [Build and observation commands](resources/02-Build-and-observation-commands.txt) — Run the migration and observe persistence and the competing-update result.
- [Technical grounding](resources/03-Technical-grounding.txt) — References supporting the example’s tooling, migration, tracking, and concurrency behavior.

## Runnable learner reference

For this stage in the integrated purchase-request application, follow the
[local setup](../../../../practice/START-HERE.md) and the matching row of the
[exercise and expected-results table](../../../../practice/EXERCISES.md).
The original resources above remain standalone references.

## Check your understanding

Your API now persists its business data through reviewed migrations and refuses to hide a competing update.

## Next lesson

Next, you will reproduce a conflicting edit and verify that one approval cannot silently overwrite another.
