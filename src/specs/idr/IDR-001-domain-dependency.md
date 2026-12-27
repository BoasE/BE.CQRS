---
summary: "Maintainers should check which Domain assembly ships with MongoDb."
title: "Domain dependency overlap"
type: idr
status: open
author: "OpenAI Codex"
createdDateTime: "2026-12-27T11:47:48Z"
timestamp: "2026-12-27T11:47:48Z"
---

# IDR-001 — Domain dependency overlap

## Finding and evidence

[MongoDb.csproj](../../Data/BE.CQRS.Data.MongoDb/MongoDb.csproj#L26-L29) references the package `BE.CQRS.Domain`
0.100.0-alpha and the local [Domain project](../../Domain/Domain/Domain.csproj#L3-L8). The latter declares assembly
`BE.CQRS.Domain` and package `BE.CQRS` 0.100.1-alpha.

The two declarations predate setup. Consumers need a predictable Domain contract. The project file alone cannot
establish which assembly resolves or whether packaging fails.

## Next step

Inspect restore assets and the packaged dependencies in a dedicated build. Confirm which source is intended and test a
clean consumer before changing either reference. See [ADR-041](../adr/ADR-041-domain-and-gateway-projects.md).

Found during [guidance adoption](../work/ai-migration-plan.md). See the [Daily Log](../daily-logs/2026-12-27.md).
