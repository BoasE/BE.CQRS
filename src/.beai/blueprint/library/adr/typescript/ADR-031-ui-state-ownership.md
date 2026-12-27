---
summary: "UI devs: in TypeScript UIs, give presentation, state and effects clear owners."
title: UI and state ownership
type: adr
status: template
profile: typescript-ui
author: "[FILL: target owner]"
createdDateTime: "[FILL: UTC creation time]"
timestamp: "[FILL: UTC update time]"
---

# ADR-031: UI and state ownership

Candidate for confirmed TypeScript UI components; review target fit before adoption. Not an accepted target decision.

## Decision

- Prefer cohesive semantic components over large technical views. Name components, view models and their public
  contracts by the user-facing responsibility they represent, not their layout position or a generic technical role.
  Keep pages as presentation/composition shells; extract by responsibility, not solely for line count.
- Prefer MVVM-style separation: the view renders state and forwards user commands; a view model coordinates state
  and actions; model/services own application data and behavior. Use a framework-idiomatic equivalent, such as a
  controller or custom hook, rather than forcing a class hierarchy or a new framework.
- When a UI needs data, delegate data retrieval and its request lifecycle to custom data components/services,
  called through the view model/controller/hook. Presentation components consume typed state and commands, not
  inline requests or parsing. A data-container component may compose a presentation component without mixing their roles.
- Keep transient UI state local. Share state only across consumers that need the same authoritative value, with
  explicit update ownership and reset boundaries. Do not copy server/session state into independent page stores.
- Give timers, subscriptions and media resources an explicit owner and cleanup lifecycle. In React, hooks may own
  that lifecycle; React or a global context/store is not required by this decision.
- Keep shared behavioral settings in typed, owned configuration rather than scattered literals. Separate generated
  visual tokens from application settings when their change owners differ; do not create an unbounded global file.
  Browser-delivered configuration is public, not a secret store; follow [secret management](../ADR-027-secret-management.md).

## Context

Pages that mix rendering, transport, shared state and resource lifetimes are hard to test and unsafe to restyle.
This specializes [boundary models](../ADR-006-boundary-models.md) and
[component lifetimes](../ADR-007-components-and-lifetimes.md) for UI work without selecting a framework.

## Alternatives

| Option | Trade-off |
| --- | --- |
| Semantic components with MVVM-style owners | Selected: rendering, data retrieval and behavior have reviewable seams. |
| Everything in page components | Initially simple; duplicates state and couples layout changes to effects. |
| One global store/config for everything | Convenient access; broad coupling and lifetime/reset ambiguity. |

## Consequences

- Behavior can be tested independently of layout, at the cost of a few purposeful module boundaries.
- Existing target owners and framework idioms take precedence over a forced folder structure or state library.

## Verification and review

- Review component names/boundaries for semantic responsibility and verify presentation has no inline data retrieval.
  Test view-model/data-component success, loading and failure separately from rendering; verify local/shared state,
  configuration consumers and cleanup on unmount/reset with deterministic collaborators.
- Revisit when cross-page sharing, concurrent interactions or generated-code ownership changes.