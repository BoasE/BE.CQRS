---
summary: "Background methods start only when a worker invokes the queued delegate."
title: "Background execution"
type: idr
status: resolved
author: "OpenAI Codex"
createdDateTime: "2026-12-27T18:03:38Z"
timestamp: "2026-12-27T18:03:38Z"
---

# IDR-006 — Background execution

## Finding

At 7bd16df the handler started work before handing the queue an existing task. Queue limits could not control when processing started.

## Resolution and checks

The [handler](../../Domain/Domain/Events/Handlers/ConventionEventHandler.cs) now queues a delegate. A [controlled worker test](../../Domain/Domain.Tests/ConventionEventhandlerTests/WhenQueuing.cs) checks counts before and after execution.

[Daily Log](../daily-logs/2026-12-27.md)
