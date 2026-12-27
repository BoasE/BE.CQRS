---
summary: "Devs: when using MongoDB, isolate adapters and protect persisted contracts."
title: mongodb boundary
type: adr
status: template
profile: mongodb
author: "[FILL: target owner]"
createdDateTime: "[FILL: UTC creation time]"
timestamp: "[FILL: UTC update time]"
---

# ADR-015: mongodb boundary

Candidate. Review target fit before adoption.

## Decision

Apply only when the target selects the `mongodb` profile.

- **Ownership.** Keep MongoDB driver types, BSON mapping, documents, indexes, collection names and migrations in the persistence adapter.
  Keep capability interfaces/domain-facing types in the core and compose adapters at the owning host. Clients and protocol
  tools do not gain direct database access merely because a driver exists.
- **Persistence contracts.** Choose indexes, TTL retention, identity, paging, atomicity and retry/cancellation from actual requirements. A
  shared repository abstraction is justified only when the target needs it. Do not assume transactions or exactly-once
  writes. Document old/missing shapes and migration compatibility. Record configured database/host and secret-source names
  without values.

## Consequences

The adapter is explicit; target-specific operational and compatibility details still require decisions.

## Verification

Follow the [shared adoption and verification checks](../adr/ADR-001-knowledge-authoring.md#state-analysis).
