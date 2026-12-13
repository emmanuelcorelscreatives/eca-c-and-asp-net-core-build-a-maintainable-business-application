# 24. Guided build: Validation and workflow

[Course index](../../../../README.md)

## Learning objective

Implement a server-enforced approval workflow that validates input, applies business rules, controls state transitions, and records attributable history.

## Materials

- [Program.cs](resources/01-Program.cs.txt) — Complete small reference API for following the guided build in a separate ASP.NET Core web project.
- [Run and inspect the workflow](resources/02-Run-and-inspect-the-workflow.txt) — Set up the separate reference project and make the successful and prohibited requests shown in the lesson.

## Runnable learner reference

For this stage in the integrated purchase-request application, follow the
[local setup](../../../../practice/START-HERE.md) and the matching row of the
[exercise and expected-results table](../../../../practice/EXERCISES.md).
The original resources above remain standalone references.

## Check your understanding

The application now enforces a coherent approval workflow and records enough context to review every important decision.

## Next lesson

Next, you will challenge the workflow with an invalid transition and verify that every successful approval remains attributable.
