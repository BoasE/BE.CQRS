---
summary: "Maintainers should check the sample event secret before reusing its bootstrap."
title: "Embedded sample event secret"
type: idr
status: draft
author: "OpenAI Codex"
createdDateTime: "2026-12-27T11:47:48Z"
timestamp: "2026-12-27T11:47:48Z"
---

# IDR-002 — Embedded sample event secret

## Finding and evidence

The [sample bootstrap](../../WebApplication/Bootstrap/EventsourceStartup.cs#L19-L22) sets the event secret from a
literal. This predates setup. Copying that example unchanged could reuse one value across environments. There is no
evidence here of a deployed credential or production exposure.

## Next step

Confirm the sample boundary and whether consumers reuse the value. Review compatibility with existing streams before
changing configuration. Keep secret values out of records.

Found during [guidance adoption](../work/ai-migration-plan.md). See the [Daily Log](../daily-logs/2026-12-27.md).
