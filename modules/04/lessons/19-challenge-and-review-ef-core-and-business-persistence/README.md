# 19. Challenge and review: EF Core and business persistence

[Course index](../../../../README.md)

## Learning objective

Reproduce two competing updates, confirm that the stale update is rejected or surfaced, and document the correction or resolution path.

## Materials

- [Disposable concurrency probe](resources/01-Disposable-concurrency-probe.txt) — Reproduce a silent overwrite, enable an EF Core concurrency token, and repeat the same competing-write check without altering the Stage 3 database.
- [Stage 3 competing-update evidence](resources/02-Stage-3-competing-update-evidence.txt) — Record the application-level reproduction, observed result, correction, and explicit conflict resolution path.

## Check your understanding

You preserved evidence that competing updates cannot silently overwrite an approval and that conflicts have an explicit resolution path.

## Next lesson

Next, you will validate incoming data at the application boundary without trusting the user interface.
