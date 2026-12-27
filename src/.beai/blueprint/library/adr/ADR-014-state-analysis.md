---
summary: "Authors: when defining behavior, cover existing, empty, edge and failure states."
title: state analysis
type: adr
status: template
profile: core
author: "[FILL: target owner]"
createdDateTime: "[FILL: UTC creation time]"
timestamp: "[FILL: UTC update time]"
---

# ADR-014: state analysis

Candidate. Review target fit before adoption.

## Decision

- **Scenario scope.** ADRs and technical contracts separate relevant current and proposed behavior. FDRs describe intended observable
  outcomes only, without current-code descriptions. Use a proportionate scenario matrix with
  normal/pre-existing, empty/initial, invalid, failure, time/concurrency, multiplicity, retry and shutdown cases as
  applicable. Record selected default/configuration, expected outcome, evidence/acceptance and open gaps. Mark irrelevant
  cases only when useful; omit irrelevant rows rather than inventing product requirements. Technical enforcement and
  implementation evidence belong in linked contracts or verification reports, not FDRs.
- **State distinctions.** Distinguish absent/unset from zero, first-use from initialized, single from multiple items, and duplicates from retries
  where those differences affect behavior. Identify hard-coded versus configurable defaults, bypasses, atomicity and
  fallback/observability limits. Best-effort, bypassable or non-atomic paths must not be described as unconditional
  guarantees. Every planned state has a responsible owner or area and an observable acceptance condition.
- **Lifecycle.** For startup-sensitive behavior, define pre-start, initializing, active, dependency-failure and shutdown handling only
  where relevant. When multiple features share a lifecycle concern, use an explicit owning coordination contract rather
  than unrelated timers or readiness flags. Elapsed startup time and transition notifications do not establish external
  readiness. Keep reset/subscription/cancellation semantics explicit and tests deterministic; do not impose a global
  runtime singleton, fixed startup delay or a particular queue/suppression policy.
- **Ownership.** Select lifecycle states and event architecture from target requirements. Requirements must come from the target owner;
  open assumptions remain open.

## Context

Happy-path prose often omits startup, missing data, retries and incompatible existing states.

## Consequences

Reviewers can verify behavior and defaults, at the cost of proportionate state documentation. Desired handling is not
evidence of current implementation.

## Verification

Follow the [shared adoption and verification checks](ADR-001-knowledge-authoring.md#state-analysis).
