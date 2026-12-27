---
summary: "Maintainers should align project pairs and mirror specs in the solution."
title: "Solution organization"
type: adr
status: proposed
author: "OpenAI Codex"
owner: "BoasE"
createdDateTime: "2026-12-27T11:47:48Z"
timestamp: "2026-12-27T11:47:48Z"
---

# ADR-011 — Solution organization

## Decision

Give each production project a companion named `<ProductionProject>.Tests`. Keep both under the same physical parent and
matching solution folder. Mirror nested specs directories and list each direct file once. Keep portable references
separate.

## Context and trade-offs

In [BE.CQRS.sln](../../BE.CQRS.sln), Data contains MongoDb and MongoDb.Tests. Their files
are [Data/BE.CQRS.Data.MongoDb/MongoDb.csproj](../../Data/BE.CQRS.Data.MongoDb/MongoDb.csproj)
and [Data/BE.CQRS.Data.MongoDb.Tests/MongoDb.Tests.csproj](../../Data/BE.CQRS.Data.MongoDb.Tests/MongoDb.Tests.csproj).
Flat folders reduce nesting but obscure pairs. Explicit solution items require updates.

## Verification and review

Compare both views using the [.NET glossary](../dotnet-technical-glossary.md). Review root-level Domain projects and
DiTests separately. Any future move should preserve assembly identities and namespaces unless a rename is approved.

Adapted from the [portable candidate](../../.beai/blueprint/library/adr/dotnet/ADR-011-solution-organization.md).
