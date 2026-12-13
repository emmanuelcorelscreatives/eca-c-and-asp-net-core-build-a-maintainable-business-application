# 36. Guided build: Testing and maintainable design

[Course index](../../../../README.md)

## Learning objective

Build a repeatable automated suite that covers validation failure, authorization denial, and concurrency conflict behavior.

## Materials

- [Build commands](resources/01-Build-commands.txt) — Create the independent demonstration solution and run its suite.
- [PurchaseRequests.Api/Program.cs](resources/02-PurchaseRequests.Api-Program.cs.txt) — Small executable application boundary for the testing demonstration.
- [PurchaseRequests.Api/PurchaseRequest.cs](resources/03-PurchaseRequests.Api-PurchaseRequest.cs.txt) — Entity, database mapping, and directly testable approval rule.
- [PurchaseRequests.Tests/TestAppFactory.cs](resources/04-PurchaseRequests.Tests-TestAppFactory.cs.txt) — Give every integration test its own database and a controlled authenticated identity.
- [PurchaseRequests.Tests/WorkflowTests.cs](resources/05-PurchaseRequests.Tests-WorkflowTests.cs.txt) — Exercise negative and positive validation, access, and stale-update behavior with independent data.
- [PurchaseRequests.Tests/ApprovalRulesTests.cs](resources/06-PurchaseRequests.Tests-ApprovalRulesTests.cs.txt) — Check the domain decision without starting a host or database.
- [Responsibility and verification notes](resources/07-Responsibility-and-verification-notes.txt) — Carry the suite’s dependency direction and behavioral checks into the course application.
- [Technical source notes](resources/08-Technical-source-notes.txt) — Ground the demonstration’s framework and tooling choices.

## Runnable learner reference

For this stage in the integrated purchase-request application, follow the
[local setup](../../../../practice/START-HERE.md) and the matching row of the
[exercise and expected-results table](../../../../practice/EXERCISES.md).
The original resources above remain standalone references.

## Check your understanding

You created a maintainable suite that checks three of the application's highest-risk boundaries with repeatable data.

## Next lesson

Next, you will seed approval and access defects and confirm that the suite catches both regressions.
