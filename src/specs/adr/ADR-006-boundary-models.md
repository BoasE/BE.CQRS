---
summary: "Developers should keep transport and storage formats at their owning boundaries."
title: "Boundary models"
type: adr
status: proposed
author: "OpenAI Codex"
owner: "BoasE"
createdDateTime: "2026-12-27T11:47:48Z"
timestamp: "2026-12-27T11:47:48Z"
---

# ADR-006 — Boundary models

## Decision

Own BSON documents and mapping in [MongoDb](../../Data/BE.CQRS.Data.MongoDb/MongoDb.csproj). Own request and response
models in the [web adapter](../../web/BE.CQRS.Web.AspCore/AspCore.csproj). Use explicit mappings where formats or
compatibility differ.

## Context and trade-offs

A single shared type can reduce mapping code but couple stored event evolution to an HTTP contract. Separate
representations add maintenance. Add them only when ownership or compatibility warrants the cost.

## Verification and review

Check round trips and representative historic data before changing field names, identity, missing values or event
serialization. Document any necessary migration.

Adapted from the [portable candidate](../../.beai/blueprint/library/adr/ADR-006-boundary-models.md).
