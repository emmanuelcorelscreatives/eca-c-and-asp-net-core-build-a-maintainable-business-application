C# and ASP.NET Core: Build a Maintainable Business Application — Lesson 41: Migration recovery
Resource: partial-change.sql
Purpose: Model a manually applied schema change that stops after a prior statement has taken effect.

ALTER TABLE PurchaseRequests ADD COLUMN RecoveryNote TEXT;

-- Deliberate error for this disposable rehearsal only.
INSERT INTO PurchaseRequests (NotAColumn) VALUES ('stop here');


Verified course plan date: 2026-11-04