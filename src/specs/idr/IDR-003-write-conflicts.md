---
summary: "Checked MongoDB appends now stop at an observed mismatch."
title: "Rejected appends"
type: idr
status: resolved
author: "OpenAI Codex"
createdDateTime: "2026-12-27T18:03:38Z"
timestamp: "2026-12-27T18:03:38Z"
---

# IDR-003 — Rejected appends

## Finding

At 7bd16df the MongoDB adapter overwrote a conflict with success. The result factory also returned zero for every observed version. The optional session did not cover the read, ordinal allocation or insert.

## Resolution and checks

The [adapter](../../Data/BE.CQRS.Data.MongoDb/Commits/MongoCommitRepository.cs) now returns before insertion on a mismatch. The same session covers all three operations when enabled. [Driver fakes](../../Data/BE.CQRS.Data.MongoDb.Tests/MongoCommitRepositoryTests.cs) and [retry tests](../../Domain/Domain.Tests/ConventionCommandInvokerTests/GivenConventionCommandInvoker.cs) verify these paths. See IDR-007 for isolation limits.

[Daily Log](../daily-logs/2026-12-27.md)
