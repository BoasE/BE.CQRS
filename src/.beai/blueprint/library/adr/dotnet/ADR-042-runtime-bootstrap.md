---
summary: "Devs: compose runtime dependencies through public gateway registration methods."
title: Runtime and gateway bootstrap
type: adr
status: template
profile: dotnet
author: "[FILL: target owner]"
createdDateTime: "[FILL: UTC creation time]"
timestamp: "[FILL: UTC update time]"
---

# ADR-042: Runtime and gateway bootstrap

## Decision

Each runtime is an application root. It references the projects it needs and uses dependency injection.
Keep the entry point short. Place composition in its `Bootstrap/` folder. Each runtime chooses implementations and supplies configuration.

Keep concrete gateway implementations `internal`. Expose public registration methods from a bootstrap class in the gateway assembly.
For example, `MongoBootstrap` can expose `AddMongoGateways()` when callers need the whole set.
Provide methods like `AddUsersGateways()` and `AddInquiryGateways()` when callers need different subsets.
Callers resolve the registered domain interfaces without naming concrete classes.

When runtimes share wiring, put those registrations in an optional `<Name>.ServiceDefaults` project.
It may reference the domains, SharedKernel, and gateways it composes. Each runtime keeps its final configuration choices.
Integration tests can call the same public registrations with test configuration.

## Context

A Web API, console, worker, and integration test can require the same gateway with different configuration.

## Trade-offs

Registering concrete types in every host duplicates provider knowledge. A public registration method keeps those details in their owning assembly.
A shared defaults project adds a dependency and earns its place when multiple runtimes reuse the wiring.

## Verification

From a runtime or integration test, call the public bootstrap and resolve the required domain interfaces.
For selective registrations, exercise each supported subset independently.
