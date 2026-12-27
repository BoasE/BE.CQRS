---
summary: "Devs: when testing behavior, use isolated scenarios and report the verified scope."
title: testing and evidence
type: adr
status: template
profile: dotnet
author: "[FILL: target owner]"
createdDateTime: "[FILL: UTC creation time]"
timestamp: "[FILL: UTC update time]"
---

# ADR-010: testing and evidence

Candidate. Review target fit before adoption.

## Decision

- **Frameworks and scenarios.** For new .NET projects, propose xUnit, built-in `Assert` and FakeItEasy for useful collaborator seams; do not add
  FluentAssertions by default. Preserve existing target framework decisions when merging. Name scenarios/outcomes
  semantically; use one focused observable assertion concern per test. Reuse small fixture/SUT factories where duplication
  warrants them, keep scenario-specific inputs visible, and own temporary resources.
- **Fixture setup.** Separate non-trivial fixture wiring and fake defaults into a local scenario builder or `GetSut` helper. Facts arrange
  scenario-specific variations, execute the subject and state the expected outcome. Share setup across classes only when
  it genuinely represents the same scenario; avoid broad mock graphs and hidden shared mutable state.
- **Assertions.** One semantic outcome may require several primitive assertions. Keep them together in a named assertion helper;
  independent outcomes belong in separate facts. Name helpers after the expected behavior, not a mocking API or private
  implementation call. Each fact executes independently, even when facts reuse a scenario runner.
- **Reusable factories.** When several tests reuse subject construction, use a focused factory with meaningful state names such as
  `CreateValidScenario` or `CreateUnavailableDependency`. Return only the subject and collaborators needed for assertions;
  keep the action under test visible. Short one-off construction stays local. Put named test classes and reusable support
  types in their own files, preserving test namespaces/accessibility and the target's established organization.
- **Language versions.** For a target already using C# 14 or later with extension-block support, prefer extension blocks for new semantic test
  extensions when the project adopts that convention. Earlier language targets retain compatible extension-method syntax.
  Verify SDK/language support first; do not upgrade a target or migrate unrelated helpers merely to follow this
  preference.
- **Isolation.** Control HTTP, time, random and I/O dependencies. Test meaningful normal, empty, invalid, boundary, cancellation,
  concurrency and failure outcomes relevant to the requested behavior. Tests must be independent of order, network and
  user data. Use protocol snapshots only when they verify a meaningful target contract.
- **Protocol contracts.** For protocol or serialization boundaries, select representative layouts, roundtrips where supported, property/range
  validation and malformed/truncated input from the actual contract. Cover parser/transformation outputs when relevant.
  Do not import a fixed scenario count, test base, payload schema or external-system runner. Use theories or scenario
  variants only when they remove duplication while keeping behavior clear.
- **Evidence.** Document integration target/setup/side effects and report excluded projects or tests. Documentation-only changes use
  document checks; local tests do not prove deployed behavior. Do not add tests for prose or tests mirroring
  implementation details.

## Context

Tests that hide setup or call real user systems produce weak and misleading evidence.

## Consequences

Tests provide useful isolated evidence; integration behavior needs separate execution. Small helpers must not obscure
the scenario.

## Verification

Follow the [shared adoption and verification checks](../ADR-001-knowledge-authoring.md#state-analysis).
