---
summary: "The adapters now share the BE.CQRS core package."
title: "Domain dependency overlap"
type: idr
status: resolved
author: "OpenAI Codex"
createdDateTime: "2026-12-27T11:47:48Z"
timestamp: "2026-12-27T18:03:38Z"
---

# IDR-001 — Domain dependency overlap

## Finding and evidence

At 7bd16df the MongoDB restore graph and package manifest contained both `BE.CQRS.Domain` 0.100.0-alpha
and `BE.CQRS` 0.100.1-alpha. The web and mapping adapters also declared both references.

## Resolution

The adapters now reference the [local Domain project](../../Domain/Domain/Domain.csproj) alone.
A clean .NET 11 consumer restored the five adapters and transitive `BE.CQRS` 0.110.0-alpha
from local packages with a fresh cache. It loaded one Domain assembly and resolved an object through both DI adapters.
No packages were published.

See [ADR-041](../adr/ADR-041-domain-and-gateway-projects.md) and the [Daily Log](../daily-logs/2026-12-27.md).
