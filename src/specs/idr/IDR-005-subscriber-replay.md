---
summary: "The subscriber uses an ordered cursor and records only completed commit positions."
title: "Subscriber replay"
type: idr
status: resolved
author: "OpenAI Codex"
createdDateTime: "2026-12-27T18:03:38Z"
timestamp: "2026-12-27T18:03:38Z"
---

# IDR-005 — Subscriber replay

## Finding

At 7bd16df the one-argument MongoDB enumeration overload called itself. The subscriber could also poll an idle stream without waiting. The checkpoint buffer retained every event in the interval and could split a multi-event commit.

## Resolution and checks

The [subscriber](../../Data/BE.CQRS.Data.MongoDb/MongoEventSubscriber.cs) marks the last event per commit. The [checkpoint loop](../../Domain/Domain/Denormalization/EventDenormalizer.cs) retains one pending item. [Tests](../../Domain/Domain.Tests/DenormalizationTests/WhenProjecting.cs) cover final flush, partial delivery and propagated failures. The empty cursor uses a fake driver.

[Daily Log](../daily-logs/2026-12-27.md)
