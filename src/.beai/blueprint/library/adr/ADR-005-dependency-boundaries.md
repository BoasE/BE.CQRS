---
summary: "Devs: when adding dependencies, keep core behavior independent of outer adapters."
title: dependency boundaries
type: adr
status: template
profile: core
author: "[FILL: target owner]"
createdDateTime: "[FILL: UTC creation time]"
timestamp: "[FILL: UTC update time]"
---

# ADR-005: dependency boundaries

Candidate. Review target fit before adoption.

## Decision

- **Direction.** Direct dependencies inward toward the capability-owning core abstractions. Infrastructure implements those contracts;
  hosts compose concrete adapters. Keep controllers, tools, UI handlers and workers focused on boundary duties and
  delegate substantive reusable behavior to domain/application components.
- **Project structure.** Choose actual project groups from the target architecture rather than creating empty layers. Shared primitives must not
  depend on feature hosts. Document any existing exception and its scope. Preserve public contracts and unrelated code
  during adoption.

## Context

Reusable domain/application behavior becomes hard to test when coupled to hosts or persistence.

## Consequences

Core behavior is easier to test and reuse. Meaningful boundaries add wiring; unnecessary layers do not add value.

## Verification

Follow the [shared adoption and verification checks](ADR-001-knowledge-authoring.md#state-analysis).
