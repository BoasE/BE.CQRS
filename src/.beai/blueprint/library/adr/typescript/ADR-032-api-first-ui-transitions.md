---
summary: "UI devs: for API-backed transitions, validate results before committing UI state."
title: API-first UI transitions
type: adr
status: template
profile: typescript-ui
author: "[FILL: target owner]"
createdDateTime: "[FILL: UTC creation time]"
timestamp: "[FILL: UTC update time]"
---

# ADR-032: API-first UI transitions

Candidate for confirmed TypeScript UIs with API-backed transitions; not an accepted target decision.

## Decision

- When a transition requires server data or confirmation, then await the operation, validate the result, commit
  the required shared state and only then navigate or show success. Purely local transitions need no request.
- Model pending, success and failure explicitly. Prevent duplicate submission, show progress and an actionable
  error, and restore controls after failure without a false success transition. Allow retry only with an understood
  side-effect/idempotency policy; a later failure does not undo earlier server changes.
- Before committing, reject stale results after navigation, disposal or a newer operation. Use cancellation where
  supported, but do not assume aborting a request rolls back server-side work.
- Use one typed API boundary for base-URL selection, status/errors and response parsing, following the endpoint's
  actual contract. Handle allowed empty bodies and raw versus wrapped responses explicitly; do not impose one
  envelope or success code on every endpoint. Pages consume application results rather than raw transport details.

## Context

Navigating before required server work completes can display uninitialized state or report success after failure.
Transport parsing scattered across pages also makes error and empty-response handling inconsistent.

## Alternatives

| Option | Trade-off |
| --- | --- |
| Confirm before transition | Selected default: next view receives validated state; adds visible waiting. |
| Optimistic transition | Can reduce perceived latency; needs explicit reconciliation, rollback and error UX. |
| Fire-and-forget | Simple handler; can lose failures and create inconsistent state. |

## Consequences

- Failures remain recoverable in the initiating view; progress/error UI and stale-result handling add work.
- Optimistic/offline flows need a deliberate target-owned exception, not accidental early navigation.
  State ownership remains with [ADR-031](ADR-031-ui-state-ownership.md).

## Verification and review

- Test success ordering, rejection, invalid/empty results, double submission and a late response after leaving or
  starting a newer operation. Assert no premature success/navigation and correct recovery of controls.
- Revisit for offline operation, multi-step side effects or a deliberate optimistic interaction contract.