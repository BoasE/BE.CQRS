---
summary: "Developers should compose runtimes through public gateway registration methods."
title: "Runtime bootstrap"
type: adr
status: proposed
author: "OpenAI Codex"
owner: "BoasE"
createdDateTime: "2026-12-27T11:47:48Z"
timestamp: "2026-12-27T11:47:48Z"
---

# ADR-042 — Runtime bootstrap

## Decision

Keep entry points short. Put runtime selection and configuration in Bootstrap. Let each gateway expose public
registration methods for the required services. Prefer internal implementations for new gateways. Share registrations
across runtimes only when reuse warrants it.

## Context and trade-offs

[WebApplication](../../WebApplication/WebApplication.csproj) references Domain, MongoDb, AspCoreDi and
AspCore. [Startup](../../WebApplication/Startup.cs#L29-L35) calls AddCqrs.
Its [bootstrap](../../WebApplication/Bootstrap/EventsourceStartup.cs#L27-L32) calls AddMongoDomainObjectRepository.
The [gateway](../../Data/BE.CQRS.Data.MongoDb/MongoEventSourceStartup.cs#L25-L44) registers IDomainObjectRepository.
Direct construction would duplicate provider knowledge across hosts.

## Verification and review

Review public compatibility before changing
the [public repository](../../Data/BE.CQRS.Data.MongoDb/MongoDomainObjectRepository.cs#L20). Verify service resolution
with an isolated runtime configuration. The [Testrunner](../../TestFramework/Testrunner/Program.cs#L44) illustrates
resolution. This review only traces source.

Adapted from the [portable candidate](../../.beai/blueprint/library/adr/dotnet/ADR-042-runtime-bootstrap.md).
