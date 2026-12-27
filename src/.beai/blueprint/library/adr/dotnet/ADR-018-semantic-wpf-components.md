---
summary: "Devs: when changing WPF, compose views around coherent semantic responsibilities."
title: semantic wpf components
type: adr
status: template
profile: wpf
author: "[FILL: target owner]"
createdDateTime: "[FILL: UTC creation time]"
timestamp: "[FILL: UTC update time]"
---

# ADR-018: semantic wpf components

Candidate. Review target fit before adoption.

## Decision

Apply only when the target selects the `wpf` profile.

- **Composition.** Keep a Window as a lifecycle/navigation/composition shell. Extract a UserControl where a region has a coherent
  responsibility, evolving layout, reusable behavior or visibility, rather than solely for line count. Name views,
  bindings, commands and automation identities by responsibility. Keep application behavior in domain/use cases and
  preserve binding contracts during extraction.
- **Shared rules.** Shared interaction/accessibility/style conventions belong in a focused UI specification; user-visible outcomes belong in
  FDRs. Record WPF-specific verified corrections with evidence and scope. Do not import foreign domain names, assets or
  component code.

## Consequences

The adapter is explicit; target-specific operational and compatibility details still require decisions.

## Verification

Follow the [shared adoption and verification checks](../ADR-001-knowledge-authoring.md#state-analysis).
