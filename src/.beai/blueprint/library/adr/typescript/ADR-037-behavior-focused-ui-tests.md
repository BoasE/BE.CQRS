---
summary: "UI devs: test user-visible behavior and critical failure paths."
title: behavior-focused UI tests
type: adr
status: template
profile: typescript-ui
author: "[FILL: target owner]"
createdDateTime: "[FILL: UTC creation time]"
timestamp: "[FILL: UTC update time]"
---

# ADR-037: behavior-focused UI tests

Candidate for confirmed TypeScript UI components; choose the target's supported test layers and tools.

## Decision

- Assert the behavior users or another component depend on: accessible controls, visible results, state transitions,
  navigation and actionable failures. Prefer roles, labels and explicit public contracts over styling selectors or
  implementation details; use stable test anchors when no user-facing locator expresses the contract.
- Place tests at the narrowest useful layer: deterministic domain/data logic in unit tests, component interactions
  at the UI boundary, and end-to-end coverage for a small set of important deployed journeys. Do not duplicate every
  unit assertion in a browser test.
- Make asynchronous checks deterministic with controlled fixtures and retrying assertions supported by the test
  framework. Avoid arbitrary sleeps and uncontrolled production dependencies; assert relevant empty, invalid and
  failure outcomes as well as success.
- Keep tests meaningful and focused. Do not use blanket coverage percentages, snapshots or generated test volume
  as proof of quality; tests must detect a plausible regression and explain the expected contract.

## Context

Tests tied to private functions, CSS layout or exact implementation structure can pass while user workflows break,
and fail during harmless refactoring. Uncontrolled timing, remote services and data also make failures hard to trust.

## Alternatives

| Option | Trade-off |
| --- | --- |
| Layered tests of observable contracts | Selected: useful feedback with limited integration cost. |
| End-to-end tests for every code path | Exercises the full stack; slow and brittle for low-level logic. |
| Implementation-only tests or snapshots | Easy to generate; can lock in internals without protecting user behavior. |

## Consequences

- Refactoring can preserve tests when behavior stays stable; realistic fixtures and a smaller E2E set need curation.
- These tests provide evidence for selected journeys, not proof of every browser, device or accessibility mode.

## Verification and review

- Run the relevant test scripts in CI with deterministic data. For critical flows, verify a success path and at least
  one meaningful failure/recovery path using user-facing assertions.
- Revisit when the test framework, deployment topology or critical user journeys change.

## References

- [Playwright: best practices](https://playwright.dev/docs/best-practices)
- [Playwright: assertions](https://playwright.dev/docs/test-assertions)