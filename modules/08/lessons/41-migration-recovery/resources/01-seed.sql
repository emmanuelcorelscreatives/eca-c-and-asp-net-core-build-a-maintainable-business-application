C# and ASP.NET Core: Build a Maintainable Business Application — Lesson 41: Migration recovery
Resource: seed.sql
Purpose: Create a disposable, known pre-change purchase-request database for the rehearsal.

CREATE TABLE PurchaseRequests (
    RequestId INTEGER PRIMARY KEY,
    Status TEXT NOT NULL,
    RequestedBy TEXT NOT NULL
);

INSERT INTO PurchaseRequests (RequestId, Status, RequestedBy)
VALUES (101, 'Draft', 'sample-requester');


Verified course plan date: 2026-11-04