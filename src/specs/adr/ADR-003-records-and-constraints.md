---
summary: "Authors should separate decisions, feature intent, terminology and findings."
title: "Records and constraints"
type: adr
status: proposed
author: "OpenAI Codex"
owner: "BoasE"
createdDateTime: "2026-12-27T11:47:48Z"
timestamp: "2026-12-27T11:47:48Z"
---

# ADR-003 — Records and constraints

## Decision

Use [ADRs](../soul.adr.md) for choices, [FDRs](../soul.fdr.md) for intended outcomes, [DDRs](../soul.ddr.md) for domain
meaning and [IDRs](../soul.idr.md) for issues. Keep family IDs, authors and creation times stable. Preserve history and
link replacements.

## Context and trade-offs

A single project narrative can blur current behavior and desired outcomes. Separate records improve review and require
cross-links. Only the owner can accept a proposal.

## Verification and review

Check status, evidence, unique IDs and UTC times against each family index. Log material changes
in [Daily Logs](../../DAILYLOG.md). Surface contradictions before changing dependent policy.

Adapted from the [portable candidate](../../.beai/blueprint/library/adr/ADR-003-records-and-constraints.md).
