---
summary: "Devs: when changing C#, apply focused readable conventions to affected code."
title: csharp conventions
type: adr
status: template
profile: dotnet
author: "[FILL: target owner]"
createdDateTime: "[FILL: UTC creation time]"
timestamp: "[FILL: UTC update time]"
---

# ADR-009: csharp conventions

Candidate. Review target fit before adoption.

## Decision

- **Contracts and async I/O.** Use nullable references, purposeful guards, constructor injection, immutable inputs/results where appropriate, and one
  clear responsibility. Avoid service locators outside composition roots. Use cancellation-aware async I/O, `Async` naming
  and no `.Result`/`.Wait()` in async flows. Inject controllable time (`TimeProvider` where supported), prefer
  `DateTimeOffset` for timestamps, explicit invariant formatting for machine values and `Path.Combine` for paths.
- **Host and runtime behavior.** Use structured `ILogger<T>` templates without secrets. Distinguish expected results from exceptional failures; do not
  swallow exceptions. Validate options at startup where the host supports it. Use typed serialization and explicit
  boundary policies. Dispose resources at their owner. Optimize after measuring.
- **Failures and state.** Guard invalid reference inputs with supported argument-validation APIs. Use explicit results or `Try*` patterns for
  expected failures; catch at boundaries to translate errors, add context or rethrow. Keep constructor-initialized state
  readonly where practical and do not mutate inputs. Use secure random generators for security-sensitive randomness and
  controllable collaborators for tests. Give caches explicit invalidation rules.
- **Conventions.** Match target naming, namespace and using conventions. Prefer typed JSON over `dynamic`; source generation, spans and
  asynchronous streams are conditional choices justified by compatibility and measurement. Necessary convention
  exceptions name the rule and reason; a comment cannot override an architectural decision or public contract.
- **Structure.** Keep methods and types cohesive and readable. Do not introduce abstractions or split coherent code solely to meet
  arbitrary size limits. Confirm language/framework support and target style before adopting conventions. By default, put
  each class in its own file, regardless of accessibility, and name the file for the class. Keep one public type per file;
  grouping classes in one file needs a clear reason. Prefer semantic names for new code.
- **Optional review budgets.** If the target adopts quantitative review budgets, optional starting points are ten logical statements per method (prefer
  five), two indentation levels, four parameters, 250 lines per class, fourteen public members and 120-character
  lines. These are style preferences, not correctness limits. Preserve coherent code and document justified exceptions;
  do not split methods or refactor unrelated files solely to satisfy a count.
- **Dependencies.** Framework choices, FastEndpoints/MVC conventions, syntax versions and serialization packages remain target decisions; do
  not install dependencies through this ADR.

## Context

Hidden dependencies, blocking I/O and imprecise failure handling reduce correctness and testability.

## Consequences

Readable code and deterministic seams help maintenance. Apply incrementally; exceptions need a reason and cannot
override an architectural contract.

## Verification

Follow the [shared adoption and verification checks](../ADR-001-knowledge-authoring.md#state-analysis).
