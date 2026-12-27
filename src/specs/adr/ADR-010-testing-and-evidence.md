---
summary: "Developers should test observable behavior and state verification limits."
title: "Testing and evidence"
type: adr
status: proposed
author: "OpenAI Codex"
owner: "BoasE"
createdDateTime: "2026-12-27T11:47:48Z"
timestamp: "2026-12-27T11:47:48Z"
---

# ADR-010 — Testing and evidence

## Decision

Use the existing [xUnit and FakeItEasy setup](../../Domain/Domain.Tests/Domain.Tests.csproj) and built-in Assert. Give
each test one semantic outcome. Use a focused factory for repeated construction. Control time, I/O and mutable state.

## Context and trade-offs

Broad integration scenarios exercise wiring but make individual failures harder to isolate. Keep unit scenarios
deterministic. Reserve integration tests for provider and runtime behavior that fakes cannot establish.

## Verification and review

Cover meaningful success, empty, invalid and failure paths. Check concurrency or replay when relevant. Report the exact
scope, exclusions and integration prerequisites. A file review cannot establish runtime behavior.

Adapted from the [portable candidate](../../.beai/blueprint/library/adr/dotnet/ADR-010-testing-and-evidence.md).
