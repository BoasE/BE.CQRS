---
summary: "Command and projection bindings now match their declared conventions."
title: "Convention dispatch"
type: idr
status: resolved
author: "OpenAI Codex"
createdDateTime: "2026-12-27T18:03:38Z"
timestamp: "2026-12-27T18:03:38Z"
---

# IDR-004 — Convention dispatch

## Finding

At 7bd16df derived commands missed base handlers, updates without history loaded the stream, and duplicate projector assemblies could fail registration. Command policies could be constructed without their command. A new domain object lacked the state runtime.

## Resolution and checks

The [command tests](../../Domain/Domain.Tests/ConventionCommandPipelineTests/GivenConventionCommandPipeline.cs), [activation tests](../../Domain/Domain.Tests/DomainObjectRepositoryBaseTests/WhenSaving.cs), [policy tests](../../Domain/Domain.Tests/DomainObjectStateRuntimeTests/WhenCreatingState.cs) and [projection tests](../../Domain/Domain.Tests/ConventionEventhandlerTests/WhenEventIsRaised.cs) cover the corrected paths.

[Daily Log](../daily-logs/2026-12-27.md)
