---
summary: "Developers should preserve public contracts in focused C# changes."
title: "C# conventions"
type: adr
status: proposed
author: "OpenAI Codex"
owner: "BoasE"
createdDateTime: "2026-12-27T11:47:48Z"
timestamp: "2026-12-27T18:03:38Z"
---

# ADR-009 — C# conventions

## Decision

Follow local C# 15 conventions. Make nullability and failure behavior explicit. Prefer constructor injection,
cancellation-aware async I/O and structured logging without sensitive values. Keep service resolution in composition
code.

## Context and trade-offs

The [Domain package](../../Domain/Domain/Domain.csproj) has external consumers. Broad cleanup would mix style changes
with compatibility risks. Scoped changes ease review and leave older patterns in place.

## Verification and review

Inspect changed symbols and usages in Rider. Check public signatures and package effects. Test cancellation, invalid
inputs and failure states when relevant. Review new dependencies and licenses before adoption.

Adapted from the [portable candidate](../../.beai/blueprint/library/adr/dotnet/ADR-009-csharp-conventions.md).
