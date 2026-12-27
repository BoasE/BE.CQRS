---
summary: "Developers should keep domain behavior independent of infrastructure."
title: "Dependency boundaries"
type: adr
status: proposed
author: "OpenAI Codex"
owner: "BoasE"
createdDateTime: "2026-12-27T11:47:48Z"
timestamp: "2026-12-27T11:47:48Z"
---

# ADR-005 — Dependency boundaries

## Decision

Keep reusable behavior in [Domain](../../Domain/README.md). Place provider code behind domain-owned interfaces. Let
runtimes compose adapters. Keep transport handlers focused on input, output and delegation.

## Context and trade-offs

Direct driver calls from the core would simplify local wiring and tie every consumer to a storage choice. Isolated
adapters cost registration work and allow the same behavior to run against different providers.

## Verification and review

Review incoming dependencies and public signatures when adding an adapter.
Use [ADR-041](ADR-041-domain-and-gateway-projects.md) for project directions and [ADR-006](ADR-006-boundary-models.md)
for data contracts.

Adapted from the [portable candidate](../../.beai/blueprint/library/adr/ADR-005-dependency-boundaries.md).
