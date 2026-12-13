# C# and ASP.NET Core: Build a Maintainable Business Application

Emmanuel Corels Academy

Move beyond isolated C# examples and build a complete, maintainable business application from the ground up. You will begin by modeling a purchase-request domain, then expose it through an ASP.NET Core API, persist it with Entity Framework Core, and add a controlled approval workflow. From there, you will secure the application, create a Razor-based administrative experience, automate critical tests, introduce operational visibility, and prepare a documented release. Guided builds and challenge reviews help you verify important behavior such as invalid-state prevention, authorization enforcement, concurrency handling, configuration failure, migration recovery, and repeatable handover. The result is a portfolio-ready project supported by tests, deployment evidence, decision records, and clear operating instructions.

## Integrated runnable learner reference

Start with [practice/START-HERE.md](practice/START-HERE.md) for the .NET 10 solution,
local setup, synthetic purchase-request journey, and bounded regression tests.
[Exercises and expected checks](practice/EXERCISES.md) connect it to the stages.
[Local Identity and role exercise](practice/IDENTITY-AND-ROLES.md) covers stage 5.
[Coverage and handover](practice/COVERAGE-AND-HANDOVER.md) explicitly identifies
remaining Identity, browser and deployment gaps. This local reference is not a
production release. The original lesson downloads below remain independent,
unchanged references; their differing examples are not one pre-integrated project.

The [offline lesson 41 recovery cluster](practice/recovery/README.md) runs the saved
SQL fixture with expected failure, backup restoration and later-write checks, without
starting the app or repeating Identity tests.

[Capstone handoff for lessons 44–49](practice/capstone/README.md) connects the
release documents, actual learner contracts, and independent acceptance checklist.

## Using these materials

Work through the modules in order. Each lesson page identifies its objective and supplied resources. Read setup instructions in each resource before running commands; examples can be lesson-specific rather than parts of one runnable application. Use an isolated practice environment and synthetic data, not production credentials or systems. Cloud and hosted-service exercises may incur charges; review prerequisites and cleanup instructions first.

Expected results in exercises are expectations, not a claim that a test was executed on your machine. Retain your observations and compare them with the stated checks.

## Curriculum

### 1. Opening Orientation

- [1. Course Introduction and Landing-Page Video](modules/01/lessons/01-course-introduction-and-landing-page-video/README.md)

### 2. Stage 1: C# and application foundations

- [2. Types and nullability](modules/02/lessons/02-types-and-nullability/README.md)
- [3. Control flow and collections](modules/02/lessons/03-control-flow-and-collections/README.md)
- [4. Classes and interfaces](modules/02/lessons/04-classes-and-interfaces/README.md)
- [5. Async and exceptions](modules/02/lessons/05-async-and-exceptions/README.md)
- [6. Guided build: C# and application foundations](modules/02/lessons/06-guided-build-c-and-application-foundations/README.md)
- [7. Challenge and review: C# and application foundations](modules/02/lessons/07-challenge-and-review-c-and-application-foundations/README.md)

### 3. Stage 2: ASP.NET request pipeline

- [8. Routing and endpoints](modules/03/lessons/08-routing-and-endpoints/README.md)
- [9. Dependency injection](modules/03/lessons/09-dependency-injection/README.md)
- [10. Middleware](modules/03/lessons/10-middleware/README.md)
- [11. Configuration](modules/03/lessons/11-configuration/README.md)
- [12. Guided build: ASP.NET request pipeline](modules/03/lessons/12-guided-build-asp-net-request-pipeline/README.md)
- [13. Challenge and review: ASP.NET request pipeline](modules/03/lessons/13-challenge-and-review-asp-net-request-pipeline/README.md)

### 4. Stage 3: EF Core and business persistence

- [14. Entities and relationships](modules/04/lessons/14-entities-and-relationships/README.md)
- [15. Migrations](modules/04/lessons/15-migrations/README.md)
- [16. Queries and tracking](modules/04/lessons/16-queries-and-tracking/README.md)
- [17. Transactions and concurrency](modules/04/lessons/17-transactions-and-concurrency/README.md)
- [18. Guided build: EF Core and business persistence](modules/04/lessons/18-guided-build-ef-core-and-business-persistence/README.md)
- [19. Challenge and review: EF Core and business persistence](modules/04/lessons/19-challenge-and-review-ef-core-and-business-persistence/README.md)

### 5. Stage 4: Validation and workflow

- [20. Boundary validation](modules/05/lessons/20-boundary-validation/README.md)
- [21. Business rules](modules/05/lessons/21-business-rules/README.md)
- [22. State transitions](modules/05/lessons/22-state-transitions/README.md)
- [23. Audit history](modules/05/lessons/23-audit-history/README.md)
- [24. Guided build: Validation and workflow](modules/05/lessons/24-guided-build-validation-and-workflow/README.md)
- [25. Challenge and review: Validation and workflow](modules/05/lessons/25-challenge-and-review-validation-and-workflow/README.md)

### 6. Stage 5: Identity and administrative interface

- [26. Authentication](modules/06/lessons/26-authentication/README.md)
- [27. Policy authorization](modules/06/lessons/27-policy-authorization/README.md)
- [28. Admin UI](modules/06/lessons/28-admin-ui/README.md)
- [29. Web protections](modules/06/lessons/29-web-protections/README.md)
- [30. Guided build: Identity and administrative interface](modules/06/lessons/30-guided-build-identity-and-administrative-interface/README.md)
- [31. Challenge and review: Identity and administrative interface](modules/06/lessons/31-challenge-and-review-identity-and-administrative-interface/README.md)

### 7. Stage 6: Testing and maintainable design

- [32. Unit tests](modules/07/lessons/32-unit-tests/README.md)
- [33. Integration tests](modules/07/lessons/33-integration-tests/README.md)
- [34. Test data](modules/07/lessons/34-test-data/README.md)
- [35. Architecture review](modules/07/lessons/35-architecture-review/README.md)
- [36. Guided build: Testing and maintainable design](modules/07/lessons/36-guided-build-testing-and-maintainable-design/README.md)
- [37. Challenge and review: Testing and maintainable design](modules/07/lessons/37-challenge-and-review-testing-and-maintainable-design/README.md)

### 8. Stage 7: Observability and deployment

- [38. Structured logging](modules/08/lessons/38-structured-logging/README.md)
- [39. Health and metrics](modules/08/lessons/39-health-and-metrics/README.md)
- [40. Release configuration](modules/08/lessons/40-release-configuration/README.md)
- [41. Migration recovery](modules/08/lessons/41-migration-recovery/README.md)
- [42. Guided build: Observability and deployment](modules/08/lessons/42-guided-build-observability-and-deployment/README.md)
- [43. Challenge and review: Observability and deployment](modules/08/lessons/43-challenge-and-review-observability-and-deployment/README.md)

### 9. Stage 8: Capstone business release

- [44. Requirements review](modules/09/lessons/44-requirements-review/README.md)
- [45. Usability and accessibility](modules/09/lessons/45-usability-and-accessibility/README.md)
- [46. Operational handover](modules/09/lessons/46-operational-handover/README.md)
- [47. Release defense](modules/09/lessons/47-release-defense/README.md)
- [48. Guided build: Capstone business release](modules/09/lessons/48-guided-build-capstone-business-release/README.md)
- [49. Challenge and review: Capstone business release](modules/09/lessons/49-challenge-and-review-capstone-business-release/README.md)
