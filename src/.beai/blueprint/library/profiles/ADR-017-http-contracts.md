---
summary: "Devs: when exposing HTTP, keep boundary contracts and validation explicit."
title: http contracts
type: adr
status: template
profile: http-api
author: "[FILL: target owner]"
createdDateTime: "[FILL: UTC creation time]"
timestamp: "[FILL: UTC update time]"
---

# ADR-017: http contracts

Candidate. Review target fit before adoption.

## Decision

Apply only when the target selects the `http-api` profile.

- **Endpoints.** Keep endpoints thin: validate inputs, call application behavior, map outcomes. Document methods, routes,
  request/response types, status semantics, compatibility, auth boundaries and cancellation. Use 401 for absent/invalid
  authentication and 403 for an authenticated caller lacking permission where that contract applies. Use structured
  problem responses when supported by the established stack.
- **External calls.** Choose the HTTP framework and serialization from target facts. Document resilience, `Retry-After`, bounded retries and
  idempotency for applicable external operations. Do not copy provider URLs or install frameworks from another project.

## Consequences

The adapter is explicit; target-specific operational and compatibility details still require decisions.

## Verification

Follow the [shared adoption and verification checks](../adr/ADR-001-knowledge-authoring.md#state-analysis).
