---
summary: "Developers should direct gateway references toward domain contracts."
title: "Domain and gateway projects"
type: adr
status: proposed
author: "OpenAI Codex"
owner: "BoasE"
createdDateTime: "2026-12-27T11:47:48Z"
timestamp: "2026-12-27T11:47:48Z"
---

# ADR-041 — Domain and gateway projects

## Decision

Keep provider contracts in Domain and implementations in their gateway. A gateway may reference the domain it serves and
a domain-independent SharedKernel if one becomes necessary. Domain may reference that kernel only. Keep the kernel
independent and gateways separate. Record any new peer-domain dependency and its direction first.

## Context and trade-offs

Current project references run from [MongoDb.Tests](../../Data/BE.CQRS.Data.MongoDb.Tests/MongoDb.Tests.csproj) to
MongoDb and Domain, and from [MongoDb](../../Data/BE.CQRS.Data.MongoDb/MongoDb.csproj)
to [Domain](../../Domain/Domain/Domain.csproj). Domain declares no project reference. Direct references between gateways
would save wiring but couple providers.

## Verification and review

Check effective references, shared build inputs, cycles and provider types in contracts.
Review [IDR-001](../idr/IDR-001-domain-dependency.md) before assuming a single Domain assembly.
Use [ADR-042](ADR-042-runtime-bootstrap.md) for composition.

Adapted from the [portable candidate](../../.beai/blueprint/library/adr/dotnet/ADR-041-domain-and-gateway-projects.md).
