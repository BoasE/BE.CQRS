---
summary: "An observed version match alone cannot exclude another writer."
title: "Concurrent append isolation"
type: idr
status: open
author: "OpenAI Codex"
createdDateTime: "2026-12-27T18:03:38Z"
timestamp: "2026-12-27T18:03:38Z"
---

# IDR-007 — Concurrent append isolation

## Finding

The [version check](../../Data/BE.CQRS.Data.MongoDb/Commits/MongoCommitRepository.cs) reads before inserting. The [indexes](../../Data/BE.CQRS.Data.MongoDb/Commits/IndexDefinitions.cs) enforce ordinal uniqueness. Two nontransactional writers could both observe the same version.

## Next check

Race two clients with the same expected version on an isolated replica set. Test transaction retries, aborts and ordering before claiming atomic concurrency control. No server race was run.

[Daily Log](../daily-logs/2026-12-27.md)
