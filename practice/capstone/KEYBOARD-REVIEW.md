# L45: keyboard review of the actual integrated form

Use the original [checklist and standalone patch](../../modules/09/lessons/45-usability-and-accessibility/README.md).
The patch assumes `Input.Reason`, `Details` and separate static CSS/JS. This app uses
`Reason`, `Review/{id}`, inline focus styling/script, and a return to `/Admin/Requests`.
Do not paste the patch over the page, remove the hidden `Version` or duplicate
antiforgery fields. Preserve the two POST handlers and their server-side policies.

Inspect `src/PurchaseRequests.Web/Pages/Admin/Requests/Review.cshtml` and its model.
The rendered reason should have a persistent label, hint and associated field
error (`hint reason-error`); inspect the markup in the eventual browser rather
than assuming generated IDs. The form has a 500-character limit; the server also
validates `Reason`. On an invalid response the summary includes field and model
errors and an instruction; the focus script targets that summary. The field also
keeps its own linked message. This repairs the earlier `ModelOnly` empty-summary
case. After success, the redirect returns to the same request and the status
region names its ID and the action (approved or rejected). Source and TestServer
response checks are not evidence of actual keyboard focus or announcement.

| Future reviewer task | Expected evidence to capture, not observed |
| --- | --- |
| Navigate from browser chrome through list/search and review | Forward/reverse sequence, visible focus, no trap, meaningful link/button names; Enter/Space actually behave as expected |
| Submit empty reason, then correct without mouse | Useful focus destination, error text and field association; photo/notes only if redacted; unchanged state/version/history before correction |
| Inspect overlength boundary | Normal typing may be capped by `maxlength`; note that limit separately. If exercising server-side validation in an approved disposable test, record rejection and unchanged state; don't claim an ordinary keyboard path sent 501 characters |
| Approve request A and reject B | Each ID persists its distinct final state, actor/time/reason and confirmation; the confirmation names the action and ID; pending listing no longer includes completed IDs |
| Retest after a correction | Same browser/version and inputs, before and after evidence, correction revision and remaining gaps |

Record browser/OS and zoom, actual key sequence, focus/feedback/status, evidence
ref, result, and proposed correction. Manual keyboard, screen-reader, zoom and
visual review stay **not run** in this source handoff. The focused Razor TestServer checks exercise HTTP form responses, not a browser,
focus rings or assistive-technology announcements.
