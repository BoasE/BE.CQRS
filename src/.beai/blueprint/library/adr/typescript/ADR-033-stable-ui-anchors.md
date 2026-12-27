---
summary: "UI devs: for UI integration and tests, preserve stable semantic element anchors."
title: stable UI anchors
type: adr
status: template
profile: typescript-ui
author: "[FILL: target owner]"
createdDateTime: "[FILL: UTC creation time]"
timestamp: "[FILL: UTC update time]"
---

# ADR-033: stable UI anchors

Candidate for confirmed TypeScript UI components; review target fit before adoption. Not an accepted target decision.

## Decision

- Give page roots, major regions, primary actions and status/overlay containers stable, responsibility-based anchors.
  Use the target's existing HTML `id` or dedicated data-attribute convention; choose a documented page/component
  namespace and semantic part name, not a styling class, random value or positional index.
- Keep HTML IDs unique in the rendered document. For repeated components, use scoped data anchors or an explicit
  instance strategy; do not leak personal data into selectors. Decorative children need no blanket identifier rule.
- Treat published anchors as integration contracts: preserve them during layout changes, record intentional
  removals/renames and update affected tests, consumers and the target's anchor inventory together.
- Retain semantic HTML, labels, keyboard behavior and focus management. An anchor is not an accessible name or a
  substitute for role/name-based tests where those express the intended user interaction.

## Context

Automation and design-to-code integration break when selectors depend on CSS, translated text or layout position.
Stable semantic anchors make important UI regions traceable across restyling and regeneration.

## Alternatives

| Option | Trade-off |
| --- | --- |
| Stable semantic anchors plus accessible semantics | Selected: durable integration without binding to appearance. |
| CSS or positional selectors | No extra attributes; fragile under restyling and list changes. |
| IDs on every element | Exhaustive but noisy; creates unnecessary compatibility commitments. |

## Consequences

- Restyling can preserve automation and design references; anchor inventory and compatibility reviews need upkeep.
- Existing published anchors are preserved rather than renamed merely to match a new naming convention.

## Verification and review

- Check uniqueness and inventory coverage on representative rendered routes, including repeated elements and overlays.
  Run affected interaction tests after restyling; verify labels, keyboard/focus behavior and anchor compatibility.
- Revisit when component reuse or a new generator/testing tool changes selector needs.