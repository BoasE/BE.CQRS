---
summary: "Authors: for prepared results and latency, review target fit before adoption."
title: prepared results and latency
type: adr
status: template
profile: core
author: "[FILL: target owner]"
createdDateTime: "[FILL: UTC creation time]"
timestamp: "[FILL: UTC update time]"
---

# ADR-025: prepared results and latency

Candidate. Review before adopting.

## Decision

- Set target-owned latency objectives for usable results and measure percentiles under representative load.
- Consider versioned prepared results when calculation exceeds the interactive budget.
- Publish a complete generation atomically; prevent older work from overwriting newer revisions.
- Make invalidation and reconciliation durable when missed notifications would leave results stale.
- Bound workers, retries and request deadlines. Return explicit pending, stale or unavailable states.
- Keep failure distinct from empty success. Measure unavailable outcomes separately from useful-result latency.
- Do not import fixed schedules, thresholds, database choices or domain calculations.

## Context

Expensive computation can prevent interactive workflows from returning useful results promptly.

## Alternatives and consequences

On-demand calculation may be simpler for small workloads. Prepared results add storage, refresh and consistency costs.

## Verification and review

Check target requirements, relevant contracts and representative evidence. Document checks do not prove runtime behavior.
Review when client support, workload, hosting or data sensitivity changes.
