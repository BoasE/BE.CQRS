---
summary: "Authors: when recording policy or facts, choose ADR, FDR or DDR by ownership."
title: records and constraints
type: adr
status: template
profile: core
author: "[FILL: target owner]"
createdDateTime: "[FILL: UTC creation time]"
timestamp: "[FILL: UTC update time]"
---

# ADR-003: records and constraints

Candidate. Review target fit before adoption.

## Decision

- **ADR.** ADR = Architecture Decision Record: project-owned technical/architectural choice with context, alternatives,
  consequences, status, and review triggers.
- **FDR.** FDR = Feature Definition Record: actor, need, intended value, scope, observable outcomes, acceptance and open product
  questions. Describe intent, never current code. Technical details usually belong in linked ADRs or focused contracts.
- **DDR.** DDR = Domain Definition Record: terminology, aliases, identifiers, relationships, authoritative domain sources, project
  mapping and unresolved facts. A local Design Decision Record must not be silently imported as a domain definition.
- **Paths and identity.** Use `specs/adr`, `specs/fdr`, `specs/ddr`. IDs are stable, unique per family and never silently reused or renumbered.
  Records track `author`, immutable `createdDateTime`, and refreshed `timestamp` in ISO 8601 UTC. Templates remain
  templates, imported candidates proposed, adopted decisions require project-owner evidence. Accepted does not mean
  implemented.
- **Maintenance.** Update records with the change that alters their assumptions. Correct factual evidence in its owner. When a decision is
  replaced, retain its rationale/history, mark it superseded and link the old and replacement records in both directions.
  Empty scaffold indexes may describe their purpose but must not link to absent records.
- **Constraints.** Each constraint has one owner, subject, condition, scope, result, exception and verification. Architecture policies go
  in ADRs, behavior in FDRs, external validity rules in source-backed DDRs. Detailed subsystem contracts link from these
  owners; do not add a fourth constraint-record family by default.

## Context

Architecture decisions, product behavior and domain facts require different evidence and owners.

## Consequences

Separated ownership makes reviews clearer, with more cross-links to maintain. Preserve an existing target's taxonomy and
explicitly reconcile acronym conflicts.

## Verification

Follow the [shared adoption and verification checks](ADR-001-knowledge-authoring.md#state-analysis).
