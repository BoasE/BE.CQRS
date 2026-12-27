---
summary: "Authors: for telemetry and investigation, review target fit before adoption."
title: telemetry and investigation
type: adr
status: template
profile: core
author: "[FILL: target owner]"
createdDateTime: "[FILL: UTC creation time]"
timestamp: "[FILL: UTC update time]"
---

# ADR-026: telemetry and investigation

Candidate. Review before adopting.

## Decision

- Initialize monitoring at the owning executable boundary; libraries use host-provided diagnostics.
- Tag telemetry with component, environment and release; choose sampling explicitly.
- Exclude credentials and sensitive content, including custom tags and exception messages.
- Capture actionable unexpected failures without automatically treating validation or cancellation as errors.
- Verify ingestion and readable stack frames separately from SDK configuration and symbol upload.
- Discover current investigation tools and confirm scope/time range. Read access does not authorize issue or configuration changes.
- Compare equivalent workload windows and distinguish observed correlation from causal explanation.
- Keep vendor selection, destinations and retention policy target-owned.

## Context

Operational evidence needs reliable attribution and clear privacy and verification boundaries.

## Alternatives and consequences

Logs alone may suffice for simpler deployments; tracing and monitoring add operational cost and privacy review.

## Verification and review

Check target requirements, relevant contracts and representative evidence. Document checks do not prove runtime behavior.
Review when client support, workload, hosting or data sensitivity changes.
