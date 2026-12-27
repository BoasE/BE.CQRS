---
summary: "Developers should isolate MongoDB details and preserve stored event contracts."
title: "MongoDB boundary"
type: adr
status: proposed
author: "OpenAI Codex"
owner: "BoasE"
createdDateTime: "2026-12-27T11:47:48Z"
timestamp: "2026-12-27T11:47:48Z"
---

# ADR-015 — MongoDB boundary

## Decision

Keep driver types, BSON mapping, collection names, indexes and migrations in
the [MongoDB adapter](../../Data/BE.CQRS.Data.MongoDb/MongoDb.csproj). Expose domain capabilities. Supply connection
configuration at runtime.

## Context and trade-offs

Passing storage objects through Domain would reduce adapter code but make historic data formats a public dependency.
Mapping costs effort and allows provider changes to stay local.

## Verification and review

Check existing and missing fields, stream identity, indexes, cancellation, retries and compatibility. Establish
transaction and retention requirements from actual consumers. Keep unverified delivery guarantees open.

Adapted from the [portable candidate](../../.beai/blueprint/library/profiles/ADR-015-mongodb-boundary.md).
