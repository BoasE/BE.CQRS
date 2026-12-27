---
summary: "Devs: when exposing collections, express ownership and explicit paging contracts."
title: collections and paging
type: adr
status: template
profile: dotnet
author: "[FILL: target owner]"
createdDateTime: "[FILL: UTC creation time]"
timestamp: "[FILL: UTC update time]"
---

# ADR-008: collections and paging

Candidate. Review target fit before adoption.

## Decision

- **Collections.** Prefer `IReadOnlyList<T>` for ordered results callers should not mutate. Use mutable types when mutation is
  intentionally part of the contract. Use `[]` or `Array.Empty<T>()` only where target language/type support them.
- **Paging.** Preserve unrelated existing return types. Specify cursor/offset, limits, ordering, filters, time boundaries and
  empty-result semantics in the owning API/feature. Do not invent a universal paging envelope when an established contract
  suffices.

## Context

Accidental mutation and undocumented paging can produce incompatible behavior.

## Consequences

Ownership is clear, but read-only interfaces alone do not prove immutable backing data. Public changes require
compatibility review.

## Verification

Follow the [shared adoption and verification checks](../ADR-001-knowledge-authoring.md#state-analysis).
