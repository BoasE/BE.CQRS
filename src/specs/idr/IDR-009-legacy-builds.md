---
summary: "Standalone adapters and samples build against the current framework."
title: "Legacy project builds"
type: idr
status: resolved
author: "OpenAI Codex"
createdDateTime: "2026-12-27T18:03:38Z"
timestamp: "2026-12-27T18:03:38Z"
---

# IDR-009 — Legacy project builds

## Finding

At 7bd16df UnityDi used retired injection interfaces. WebApiExample requested an older MongoDB driver and contained a namespace collision. The three historical sample solutions referenced earlier framework releases.

## Resolution and checks

Updated the [Unity integration](../../Di/UnityDi/UnityDomainObjectActivator.cs), [Web API setup](../../WebApiExample/Startup/EventsourceStartup.cs) and [sample projects](../../../Samples). Separate Release builds passed. A clean consumer activated a domain object through Unity and Microsoft DI. Sample requests against MongoDB remain untested.

[Daily Log](../daily-logs/2026-12-27.md)
