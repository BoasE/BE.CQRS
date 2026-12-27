---
summary: "Authors: for bounded external reads and caching, review target fit before adoption."
title: bounded external reads and caching
type: adr
status: template
profile: core
author: "[FILL: target owner]"
createdDateTime: "[FILL: UTC creation time]"
timestamp: "[FILL: UTC update time]"
---

# ADR-024: bounded external reads and caching

Candidate. Review before adopting.

## Decision

- Route reads through an owning application boundary with explicit freshness, cancellation and bounded retries.
- Coordinate shared upstream quotas; key reusable results by every result-affecting argument.
- Distinguish missing data, successful empty results and failures. State stale-data behavior explicitly.
- Choose cache placement, bounds, expiry and invalidation from target requirements and measurements.
- Deduplicate concurrent work only within a stated scope; in-process coordination is not a distributed guarantee.
- Client revalidation and durable reuse are options, not universal requirements. No blanket server-cache ban is adopted.

## Context

Independent adapters can duplicate remote work, exceed quotas or silently return stale results.

## Alternatives and consequences

Direct reads simplify low-volume workflows; caching adds freshness and isolation risks. Adopt reuse only where justified.

## Verification and review

Check target requirements, relevant contracts and representative evidence. Document checks do not prove runtime behavior.
Review when client support, workload, hosting or data sensitivity changes.
