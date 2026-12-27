---
summary: "Handler completion and durable projection success can differ."
title: "Projection recovery"
type: idr
status: open
author: "OpenAI Codex"
createdDateTime: "2026-12-27T18:03:38Z"
timestamp: "2026-12-27T18:03:38Z"
---

# IDR-008 — Projection recovery

## Finding

The [handler](../../Domain/Domain/Events/Handlers/ConventionEventHandler.cs) logs exceptions when a logger is supplied. Queue acceptance can precede execution. The [gateway](../../Data/BE.CQRS.Data.MongoDb/Streams/MongoStreamPositionGateway.cs) also logs checkpoint errors without propagating them. A successful append can precede a failure in a post-save hook.

## Next check

Define recovery after each failure and test interruption, duplicate delivery and checkpoint writes. Compare [single-object rebuild order](../../Domain/Domain/Denormalization/ProjectionRebuilder.cs) with stream order before changing historical semantics.

[Daily Log](../daily-logs/2026-12-27.md)
