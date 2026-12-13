# 31. Challenge and review: Identity and administrative interface

[Course index](../../../../README.md)

## Learning objective

Verify that an unauthorized user cannot approve a request through either the administrative interface or a direct API request.

## Materials

- [Stage 5 unauthorized-approval review record](resources/01-Stage-5-unauthorized-approval-review-record.txt) — Capture repeatable evidence for the administrative and direct API denial checks without recording credentials.
- [Same-session direct API check](resources/02-Same-session-direct-API-check.txt) — Provide an editable browser Console example for sending an approval POST as the signed-in requester rather than through the administrative form.

## Integrated local exercise

Use the [Identity and role walkthrough](../../../../practice/IDENTITY-AND-ROLES.md)
for the runnable reference's actual routes, checks and expected outcomes. The
original resource above remains a standalone lesson reference.

## Check your understanding

You demonstrated that hiding an action is not the security boundary: unauthorized approvals are blocked by both UI and API paths.

## Next lesson

Next, you will protect the domain rules with fast unit tests that run without a web server.
