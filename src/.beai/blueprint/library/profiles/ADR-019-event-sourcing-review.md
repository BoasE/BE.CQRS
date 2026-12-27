---
summary: "Devs: when choosing event sourcing, define authority, replay and concurrency."
title: event sourcing review
type: adr
status: template
profile: event-sourcing
author: "[FILL: target owner]"
createdDateTime: "[FILL: UTC creation time]"
timestamp: "[FILL: UTC update time]"
---

# ADR-019: event sourcing review

Devs: when selecting event sourcing, define authority, replay and concurrency explicitly.

Candidate. Review target fit before adoption.

## Decision

Apply only when the target selects the `event-sourcing` profile.

- **Applicability.** This profile applies only after the project owner confirms event sourcing. Clarify the authoritative event history,
  stream identity, ordering/version rules, optimistic concurrency, replay/rehydration, event-schema evolution,
  projections, idempotency, recovery and retention as target questions. Keep unanswered guarantees open.
- **Evidence.** Event publication, an event log, .NET diagnostics EventSource and an EventStore package alone do not prove event
  sourcing. Do not generate an event engine or inherit a foreign stream schema. Define target ADR/FDR/DDR evidence before
  implementation.

## Consequences

The adapter is explicit; target-specific operational and compatibility details still require decisions.

## Verification

Follow the [shared adoption and verification checks](../adr/ADR-001-knowledge-authoring.md#state-analysis).
