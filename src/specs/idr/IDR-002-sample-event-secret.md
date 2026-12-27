---
summary: "The sample hosts now read the event secret from configuration."
title: "Embedded sample event secret"
type: idr
status: resolved
author: "OpenAI Codex"
createdDateTime: "2026-12-27T11:47:48Z"
timestamp: "2026-12-27T18:03:38Z"
---

# IDR-002 — Embedded sample event secret

## Finding and evidence

The [sample bootstrap](../../WebApplication/Bootstrap/EventsourceStartup.cs#L19-L22) previously set the event secret from a
literal. This predates setup. Copying that example unchanged could reuse one value across environments. There is no
evidence here of a deployed credential or production exposure.

## Resolution

[WebApplication](../../WebApplication/Bootstrap/EventsourceStartup.cs) reads `events:secret`.
The [console host](../../TestFramework/Testrunner/Program.cs) reads `Events__Secret`.
The examples build. Preserve the existing value for existing streams. No deployed configuration was verified.

Found during [guidance adoption](../work/ai-migration-plan.md). See the [Daily Log](../daily-logs/2026-12-27.md).
