# 33. Integration tests

[Course index](../../../../README.md)

## Learning objective

Create an integration test that exercises an HTTP request across application, identity, and database boundaries and verifies the resulting response and data.

## Materials

- [Sample project commands](resources/01-Sample-project-commands.txt) — Create a standalone .NET 10 version of the demonstrated API and integration-test projects.
- [PurchaseRequests.Api/Program.cs](resources/02-PurchaseRequests.Api-Program.cs.txt) — Provide the small, complete purchase-request endpoint and database model used by the demonstration.
- [PurchaseRequests.IntegrationTests/PurchaseRequestTests.cs](resources/03-PurchaseRequests.IntegrationTests-PurchaseRequestTests.cs.txt) — Supply the test host, controlled identity and SQLite connection, HTTP test, and stored-data assertions.

## Check your understanding

You now have a test that proves the major application boundaries cooperate under a realistic HTTP request.

## Next lesson

Next, you will make test data independent and repeatable so results do not depend on execution order.
