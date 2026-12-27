---
summary: "Devs: when composing services, choose boundaries and lifetimes from actual state."
title: components and lifetimes
type: adr
status: template
profile: core
author: "[FILL: target owner]"
createdDateTime: "[FILL: UTC creation time]"
timestamp: "[FILL: UTC update time]"
---

# ADR-007: components and lifetimes

Candidate. Review target fit before adoption.

## Decision

- **Abstractions.** Use abstractions for replaceable gateways/services when they create a meaningful seam; passive records, private helpers
  and single-use data types do not require interfaces. Place contracts with the capability owner and adapters outward.
  Register them at an explicit composition root.
- **Lifetime.** Keep operation state local by default. Choose singleton, scoped or transient lifetimes from state, concurrency, disposal
  and dependency lifetimes. A singleton must not capture a scoped dependency. Use deterministic collaborators at unit
  boundaries and real adapters only in explicitly scoped integration checks.
- **Startup.** Host service-registration, middleware and startup order can be behaviorally significant. Inspect the target's actual
  composition and environment-selected adapters before changing it. Preserve existing ordering and selection contracts
  unless the task explicitly changes them; successful composition is not evidence of dependency readiness.

## Context

Shared mutable state and captured shorter lifetimes cause concurrency and disposal failures.

## Consequences

Dependencies are reviewable and testable. There is no unconditional singleton/transient default across unlike
components.

## Verification

Follow the [shared adoption and verification checks](ADR-001-knowledge-authoring.md#state-analysis).
