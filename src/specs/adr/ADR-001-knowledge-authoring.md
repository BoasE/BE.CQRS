---
summary: "Authors should give each BE.CQRS rule one discoverable owner."
title: "Knowledge authoring"
type: adr
status: proposed
author: "OpenAI Codex"
owner: "BoasE"
createdDateTime: "2026-12-27T11:47:48Z"
timestamp: "2026-12-27T11:47:48Z"
---

# ADR-001 — Knowledge authoring

## Decision

Keep one canonical Markdown source per rule. Start with the audience, scope and action within 100 Unicode characters.
Use a short H1 and blockquote in discovery indexes. Put the summary first in record metadata. Link from the nearest
scoped index.

## Context and trade-offs

The [component guides](../../README.md) already separate responsibilities. Copying rules into every host makes changes
easy to miss. Shared ownership keeps the wording consistent and requires maintaining relative links.

## Verification and review

Follow a new contributor’s route from [llms.txt](../../llms.txt). Check missing facts and broken links. Preserve
accepted decisions when new guidance conflicts.
Apply [STE80](../../.beai/blueprint/library/language/language.pattern.md) within the agreed editing scope.

Adapted from the [portable candidate](../../.beai/blueprint/library/adr/ADR-001-knowledge-authoring.md).
