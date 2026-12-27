---
summary: "Maintainers should define replay and concurrency guarantees for event streams."
title: "Event sourcing review"
type: adr
status: proposed
author: "OpenAI Codex"
owner: "BoasE"
createdDateTime: "2026-12-27T11:47:48Z"
timestamp: "2026-12-27T11:47:48Z"
---

# ADR-019 — Event sourcing review

## Decision

Treat persisted stream history as the input for domain reconstruction. Before changing that contract, define stream
identity, ordering, expected version, schema evolution, recovery and retention. Specify projection idempotency
independently.

## Context and trade-offs

The [repository](../../Domain/Domain/DomainObjectRepositoryBase.cs#L203-L206) applies stored
events. [Projection rebuilding](../../Domain/Domain/Denormalization/ProjectionRebuilder.cs#L30-L35) also consumes
committed history. A latest-state model would simplify reads and change the ability to reconstruct earlier states.
Replay requires compatible historical events.

## Verification and review

Compare replay with known state, including empty streams and older schemas. Exercise competing appends and repeated
projection delivery. Confirm the authoritative store, ordering and supported recovery guarantees with the owner before
acceptance.

Adapted from the [portable candidate](../../.beai/blueprint/library/profiles/ADR-019-event-sourcing-review.md).
