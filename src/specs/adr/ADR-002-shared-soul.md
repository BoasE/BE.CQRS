---
summary: "Agents should select relevant guidance from one BE.CQRS soul."
title: "Shared soul"
type: adr
status: proposed
author: "OpenAI Codex"
owner: "BoasE"
createdDateTime: "2026-12-27T11:47:48Z"
timestamp: "2026-12-27T11:47:48Z"
---

# ADR-002 — Shared soul

## Decision

Route each assistant through [llms.txt](../../llms.txt) and the [soul](../soul.project.md). Read
the [glossary](../soul.glossary.md) once per chat. Select context, behavior, governance and tooling by task. Read memory
only for relevant lessons or memory work.

## Context and trade-offs

Six assistants need the same constraints. Independent host manuals would duplicate policy. Thin entries keep ownership
clear but depend on native imports or explicit routes.

## Verification and review

Trace a prose task without coding rules and a C# task through tooling.
Recheck [assistant mappings](../../.beai/setup.md) when hosts change. Verify actual host discovery separately.

Adapted from the [portable candidate](../../.beai/blueprint/library/adr/ADR-002-shared-soul.md).
