---
summary: "Devs: when mapping data, keep transport and persistence types at their boundary."
title: boundary models
type: adr
status: template
profile: core
author: "[FILL: target owner]"
createdDateTime: "[FILL: UTC creation time]"
timestamp: "[FILL: UTC update time]"
---

# ADR-006: boundary models

Devs: when mapping data, keep transport and persistence types at their owning boundary.

Candidate. Review target fit before adoption.

## Decision

- **Ownership.** Keep database documents, storage mapping attributes, external API DTOs and HTTP models with their owning boundary.
  Domain-facing
  models express domain intent. Map non-trivial transformations explicitly; add a separate transfer type only when it
  clarifies ownership or compatibility.
- **Persistence.** Colocate persistence documents and mappings with their owning repository/adapter. Preserve the target's established
  type names and identity strategy; a shared document base is appropriate only when its contract fits. Do not impose a
  foreign prefix, base class or serialization package on every project.
- **Compatibility.** Persisted collection/field names and serialized public fields are compatibility contracts. Assess migration and old
  readers before changing them; additive compatibility is preferred. Do not rename existing fields or namespaces solely
  for a generic naming convention.

## Context

Foreign serialization/storage details can leak into domain contracts or destabilize stored shapes.

## Consequences

Explicit models avoid accidental coupling, at the cost of purposeful mappings. Trivial cases should remain
proportionate.

## Verification

Follow the [shared adoption and verification checks](ADR-001-knowledge-authoring.md#state-analysis).
