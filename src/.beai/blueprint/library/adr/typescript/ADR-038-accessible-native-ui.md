---
summary: "UI devs: prefer native semantic controls and preserve accessible interaction."
title: accessible native UI
type: adr
status: template
profile: typescript-ui
author: "[FILL: target owner]"
createdDateTime: "[FILL: UTC creation time]"
timestamp: "[FILL: UTC update time]"
---

# ADR-038: accessible native UI

Candidate for browser-rendered TypeScript interfaces; review the target's applicable accessibility requirements.

## Decision

- Prefer semantic HTML and native controls for their corresponding interaction. Associate form controls with clear
  labels, use headings and landmarks according to content structure, and preserve keyboard operation and visible focus.
- Build a custom widget only when native controls do not meet a demonstrated requirement. Follow a maintained,
  accessible interaction pattern for its keyboard, focus and ARIA behavior; expose truthful names, roles and states.
- Do not use ARIA to disguise an unsuitable element or substitute for native behavior, labeling or usable error
  feedback. Keep meaning and status available without relying on color, position or a visual-only icon.
- Treat automated accessibility scans as one signal. Validate important journeys with keyboard use and suitable
  assistive-technology review against the target's selected accessibility standard and supported browsers.

## Context

Custom controls and visual-only layouts can omit built-in keyboard, focus, labeling and assistive-technology behavior.
Adding ARIA attributes or passing an automated scan alone does not establish an accessible interaction.

## Alternatives

| Option | Trade-off |
| --- | --- |
| Native semantics, custom widgets only by need | Selected: browser behavior is reused and exceptions are explicit. |
| Custom controls for every visual design | Full styling freedom; recreates difficult interaction and accessibility behavior. |
| Automated scans as the only check | Fast and repeatable; cannot establish all user or assistive-technology outcomes. |

## Consequences

- Common interactions need less custom behavior; bespoke controls require accessible interaction expertise and tests.
- A target may need additional standards-specific decisions; this candidate does not claim blanket WCAG conformance.

## Verification and review

- Check control names/labels, semantic structure, keyboard reachability, visible focus, status/error feedback and
  custom widget states. Combine automated checks with manual review of representative flows.
- Revisit when the accessibility standard, supported input methods or component library changes.

## References

- [W3C WAI: labeling controls](https://www.w3.org/WAI/tutorials/forms/labels/)
- [WCAG 2.2](https://www.w3.org/TR/WCAG22/)
- [Angular accessibility best practices](https://angular.dev/best-practices/a11y)